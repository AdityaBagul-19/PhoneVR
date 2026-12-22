using UnityEngine;
using UnityCamera = UnityEngine.Camera;

namespace PhoneVR.VR
{
    /// <summary>
    /// Configures stereoscopic VR camera rig for the phone display.
    /// Creates separate left and right eye cameras with lens distortion
    /// correction support.
    /// </summary>
    [RequireComponent(typeof(UnityCamera))]
    public class VRRig : MonoBehaviour
    {
        [Header("Eye Cameras")]
        public UnityCamera leftEyeCamera;
        public UnityCamera rightEyeCamera;

        [Header("Rendering")]
        public RenderTexture eyeRenderTexture;
        public bool useDistortionCorrection = true;

        private PhoneVRManager _phoneVR;

        void Awake()
        {
            _phoneVR = FindObjectOfType<PhoneVRManager>();
            if (_phoneVR == null)
            {
                Debug.LogError("[VRRig] PhoneVRManager not found in scene");
            }

            InitializeEyes();
        }

        private void InitializeEyes()
        {
            // Ensure we have left and right eye cameras
            if (leftEyeCamera == null)
            {
                leftEyeCamera = CreateEyeCamera("LeftEyeCamera", UnityCamera.StereoscopicEye.Left);
            }

            if (rightEyeCamera == null)
            {
                rightEyeCamera = CreateEyeCamera("RightEyeCamera", UnityCamera.StereoscopicEye.Right);
            }

            // Apply IPD separation
            ApplyEyeSeparation(_phoneVR?.ipd ?? 61.3f);
        }

        private UnityCamera CreateEyeCamera(string name, UnityCamera.StereoscopicEye eye)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform);
            go.transform.localPosition = Vector3.zero;
            var cam = go.AddComponent<UnityCamera>();
            cam.stereoTargetEye = eye;
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.cullingMask = -1;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 100f;
            return cam;
        }

        public void ApplyEyeSeparation(float ipdMM)
        {
            float ipdMeters = ipdMM / 1000f;
            float halfIPD = ipdMeters / 2f;

            if (leftEyeCamera != null)
            {
                leftEyeCamera.transform.localPosition = new Vector3(-halfIPD, 0f, 0f);
            }

            if (rightEyeCamera != null)
            {
                rightEyeCamera.transform.localPosition = new Vector3(halfIPD, 0f, 0f);
            }
        }

        public void SetEyeRenderTexture(RenderTexture rt)
        {
            eyeRenderTexture = rt;
            if (leftEyeCamera != null) leftEyeCamera.targetTexture = rt;
            if (rightEyeCamera != null) rightEyeCamera.targetTexture = rt;
        }
    }
}
