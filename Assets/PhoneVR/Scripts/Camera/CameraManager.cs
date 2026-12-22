using UnityEngine;

namespace PhoneVR.Camera
{
    /// <summary>
    /// Manages phone rear camera passthrough for Real Room Mode.
    /// The phone rear camera is the ONLY camera source - laptop camera
    /// is never used.
    /// Passthrough is monocular (single camera), not true stereo.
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
        private string _cameraDeviceName = "";

        void Awake()
        {
            // Initialize camera manager
        }

        void Start()
        {
            InitializeCamera();
        }

        private void InitializeCamera()
        {
            if (!WebCamTexture.devices.Length == 0)
            {
                Debug.LogError("[CameraManager] Camera not supported on this device");
                return;
            }

            // Request camera permission - handled via Android manifest and runtime
            // Permission request is platform-specific
            Debug.Log("[CameraManager] Camera manager initialized. Waiting for camera activation.");
        }

        public bool StartCamera()
        {
            if (cameraActive) return true;

            // Find rear camera
            if (WebCamTexture.devices.Length == 0)
            {
                Debug.LogError("[CameraManager] No camera devices found");
                return false;
            }

            // Prefer rear camera (back-facing)
            foreach (var device in WebCamTexture.devices)
            {
                if (!device.isFrontFacing)
                {
                    _cameraDeviceName = device.name;
                    break;
                }
            }

            if (string.IsNullOrEmpty(_cameraDeviceName))
            {
                // Fallback to first available device
                _cameraDeviceName = WebCamTexture.devices[0].name;
            }

            cameraTexture = new WebCamTexture(_cameraDeviceName, targetWidth, targetHeight, targetFPS);
            cameraTexture.Play();

            cameraActive = true;
            cameraAvailable = true;

            Debug.Log($"[CameraManager] Camera started: {_cameraDeviceName} ({targetWidth}x{targetHeight}@{targetFPS}fps)");
            return true;
        }

        public void StopCamera()
        {
            if (cameraTexture != null)
            {
                cameraTexture.Stop();
                cameraTexture = null;
            }
            cameraActive = false;
            Debug.Log("[CameraManager] Camera stopped");
        }

        public Texture2D GetCameraFrame()
        {
            if (cameraTexture != null && cameraTexture.didUpdateThisFrame)
            {
                var frame = new Texture2D(cameraTexture.width, cameraTexture.height);
                frame.SetPixels(cameraTexture.GetPixels());
                frame.Apply();
                return frame;
            }
            return null;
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
    }
}
