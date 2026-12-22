using System.Collections;
using UnityEngine;

namespace PhoneVR.Camera
{
    /// <summary>
    /// Manages phone rear camera passthrough for Real Room Mode.
    /// The phone rear camera is the ONLY camera source - the laptop camera
    /// is never used.
    ///
    /// Passthrough is MONOCULAR (one physical camera feeding both eyes).
    /// It is not true stereo, and no depth information is recovered from it.
    /// </summary>
    [RequireComponent(typeof(PhoneVR.VR.PhoneVRManager))]
    public class CameraManager : MonoBehaviour
    {
        [Header("Camera Settings")]
        public int targetWidth = 1920;
        public int targetHeight = 1080;
        public int targetFPS = 30;
        public bool enablePassthrough = true;

        [Header("State")]
        public bool cameraAvailable = false;
        public bool cameraActive = false;
        public WebCamTexture cameraTexture;

        [Header("Passthrough")]
        public Material passthroughMaterial;
        public RenderTexture passthroughRenderTexture;

        private bool _permissionGranted = false;
        private bool _permissionRequested = false;
        private string _cameraDeviceName = "";

        // Reused CPU readback buffer. Allocating a Texture2D every frame leaked
        // memory in the previous version of this class.
        private Texture2D _readbackBuffer;

        void Start()
        {
            InitializeCamera();
        }

        private void InitializeCamera()
        {
            // NOTE: the previous version of this method read
            //     if (!WebCamTexture.devices.Length == 0)
            // which does not compile: operator '!' cannot be applied to an int.
            // The intent was "no camera devices -> report and stop".
            if (WebCamTexture.devices.Length == 0)
            {
                cameraAvailable = false;
                Debug.LogError("[CameraManager] No camera devices reported by the platform.");
                return;
            }

            cameraAvailable = true;
            RequestCameraPermission();
        }

        /// <summary>
        /// Requests the runtime camera permission. On Android this is mandatory
        /// from API 23 onward; declaring CAMERA in the manifest is not enough.
        /// </summary>
        public void RequestCameraPermission()
        {
            if (_permissionRequested)
            {
                return;
            }

            _permissionRequested = true;

#if UNITY_ANDROID && !UNITY_EDITOR
            if (UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera))
            {
                _permissionGranted = true;
                Debug.Log("[CameraManager] Camera permission already granted.");
                return;
            }

            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Camera);
            Debug.Log("[CameraManager] Camera permission requested.");
#else
            // Non-Android (Editor / desktop): Unity gates webcam access through
            // Application.HasUserAuthorization.
            if (Application.HasUserAuthorization(UserAuthorization.WebCam))
            {
                _permissionGranted = true;
            }
            else
            {
                StartCoroutine(RequestDesktopWebCamPermission());
            }
#endif
        }

        private IEnumerator RequestDesktopWebCamPermission()
        {
            yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
            _permissionGranted = Application.HasUserAuthorization(UserAuthorization.WebCam);
            Debug.Log($"[CameraManager] Desktop webcam authorization: {_permissionGranted}");
        }

        /// <summary>
        /// Starts the rear camera. Returns false when no usable device exists or
        /// the permission has not been granted yet.
        /// </summary>
        public bool StartCamera()
        {
            if (cameraActive && cameraTexture != null && cameraTexture.isPlaying)
            {
                return true;
            }

            if (WebCamTexture.devices.Length == 0)
            {
                Debug.LogError("[CameraManager] No camera devices found.");
                return false;
            }

#if UNITY_ANDROID && !UNITY_EDITOR
            if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera))
            {
                Debug.LogWarning("[CameraManager] Camera permission not granted yet; not starting.");
                return false;
            }
            _permissionGranted = true;
#endif

            if (!_permissionGranted && !Application.HasUserAuthorization(UserAuthorization.WebCam))
            {
                Debug.LogWarning("[CameraManager] Camera permission not granted; not starting.");
                return false;
            }

            _cameraDeviceName = SelectRearCamera();

            if (string.IsNullOrEmpty(_cameraDeviceName))
            {
                Debug.LogError("[CameraManager] No rear-facing camera found.");
                return false;
            }

            ReleaseCameraTexture();

            cameraTexture = new WebCamTexture(_cameraDeviceName, targetWidth, targetHeight, targetFPS);
            cameraTexture.Play();

            cameraActive = true;
            cameraAvailable = true;

            Debug.Log($"[CameraManager] Camera started: {_cameraDeviceName} ({targetWidth}x{targetHeight}@{targetFPS}fps)");
            return true;
        }

        /// <summary>
        /// Picks a back-facing device. `isFrontFacing` is the primary signal;
        /// name heuristics cover Android devices that report the flag wrongly.
        /// </summary>
        private string SelectRearCamera()
        {
            var devices = WebCamTexture.devices;

            // 1. Trust the platform flag.
            foreach (var device in devices)
            {
                if (!device.isFrontFacing)
                {
                    return device.name;
                }
            }

            // 2. Fall back to name heuristics (Android exposes "camera2 0, facing back").
            foreach (var device in devices)
            {
                string n = device.name.ToLowerInvariant();
                bool looksFront = n.Contains("front") || n.Contains("facing front");
                bool looksBack = n.Contains("back") || n.Contains("rear") || n.Contains("facing back");

                if (looksBack && !looksFront)
                {
                    return device.name;
                }
            }

            // 3. Last resort: first device. Logged because it may be the selfie
            //    camera, which would violate the "rear camera only" constraint.
            Debug.LogWarning($"[CameraManager] No rear camera identified; falling back to '{devices[0].name}'.");
            return devices[0].name;
        }

        public void StopCamera()
        {
            ReleaseCameraTexture();

            cameraActive = false;
            Debug.Log("[CameraManager] Camera stopped");
        }

        private void ReleaseCameraTexture()
        {
            if (cameraTexture != null)
            {
                if (cameraTexture.isPlaying)
                {
                    cameraTexture.Stop();
                }

                // WebCamTexture is a Texture; Destroy (not just nulling the field)
                // is required or the native camera handle stays open.
                Destroy(cameraTexture);
                cameraTexture = null;
            }

            if (_readbackBuffer != null)
            {
                Destroy(_readbackBuffer);
                _readbackBuffer = null;
            }
        }

        /// <summary>
        /// CPU readback of the current camera frame.
        ///
        /// WARNING: this is a synchronous GPU->CPU copy and costs tens of
        /// milliseconds at 1080p. It exists for capture/debug paths only.
        /// The passthrough render path must sample <see cref="cameraTexture"/>
        /// directly on the GPU instead of calling this per frame.
        /// </summary>
        public Texture2D GetCameraFrame()
        {
            if (cameraTexture == null || !cameraTexture.isPlaying || !cameraTexture.didUpdateThisFrame)
            {
                return null;
            }

            int w = cameraTexture.width;
            int h = cameraTexture.height;
            if (w <= 0 || h <= 0)
            {
                return null;
            }

            if (_readbackBuffer == null || _readbackBuffer.width != w || _readbackBuffer.height != h)
            {
                if (_readbackBuffer != null)
                {
                    Destroy(_readbackBuffer);
                }

                _readbackBuffer = new Texture2D(w, h, TextureFormat.RGBA32, false);
            }

            _readbackBuffer.SetPixels32(cameraTexture.GetPixels32());
            _readbackBuffer.Apply(false);
            return _readbackBuffer;
        }

        /// <summary>
        /// Binds the live camera texture to the passthrough material so the
        /// environment can be drawn without any CPU copy.
        /// </summary>
        public bool ApplyToPassthroughMaterial()
        {
            if (passthroughMaterial == null)
            {
                return false;
            }

            if (cameraTexture == null || !cameraTexture.isPlaying)
            {
                return false;
            }

            // "_MainTex" is the standard URP/legacy unlit sampler.
            passthroughMaterial.mainTexture = cameraTexture;
            return true;
        }

        public bool IsCameraReady()
        {
            return cameraActive && cameraTexture != null && cameraTexture.isPlaying;
        }

        void OnDestroy()
        {
            StopCamera();
        }

        void OnApplicationQuit()
        {
            StopCamera();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                StopCamera();
            }
            else if (enablePassthrough && cameraActive == false)
            {
                StartCamera();
            }
        }
    }
}
