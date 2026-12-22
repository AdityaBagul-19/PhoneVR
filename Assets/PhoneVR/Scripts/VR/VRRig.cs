using UnityEngine;
using UnityCamera = UnityEngine.Camera;

namespace PhoneVR.VR
{
    /// <summary>
    /// Builds and drives the two eye cameras for the phone display.
    ///
    /// IMPORTANT: this rig produces two independent monoscopic eye images and
    /// composites them into the left and right halves of the screen. It is the
    /// "manual stereo" path used when the Google Cardboard XR plugin is not
    /// driving the display. Lens distortion correction is *not* implemented in
    /// shader code yet - <see cref="useDistortionCorrection"/> and the barrel
    /// coefficients are stored for the future distortion pass.
    ///
    /// `UnityCamera` aliases UnityEngine.Camera because the sibling namespace
    /// `PhoneVR.Camera` would otherwise shadow the type name inside `PhoneVR.VR`.
    /// </summary>
    public class VRRig : MonoBehaviour
    {
        [Header("Eye Cameras")]
        public UnityCamera leftEyeCamera;
        public UnityCamera rightEyeCamera;

        [Header("Rendering")]
        [Tooltip("Per-eye render target. Both eyes need their own image; sharing one " +
                 "texture would render the same view twice.")]
        public RenderTexture leftEyeRenderTexture;
        public RenderTexture rightEyeRenderTexture;

        [Tooltip("Reserved for the future barrel-distortion pass. Currently unused.")]
        public bool useDistortionCorrection = true;

        [Header("Optics")]
        [Range(50f, 80f)] public float ipdMM = 61.3f;
        public float nearClipPlane = 0.01f;
        public float farClipPlane = 100f;

        private PhoneVRManager _phoneVR;

        void Awake()
        {
            _phoneVR = PhoneVRManager.Instance != null
                ? PhoneVRManager.Instance
                : FindAnyObjectByType<PhoneVRManager>();
            if (_phoneVR == null)
            {
                Debug.LogWarning("[VRRig] PhoneVRManager not found in scene; using local IPD value.");
            }

            InitializeEyes();
        }

        private void InitializeEyes()
        {
            if (_phoneVR != null)
            {
                ipdMM = _phoneVR.ipd;
            }

            if (leftEyeCamera == null)
            {
                leftEyeCamera = CreateEyeCamera("LeftEyeCamera", StereoTargetEyeMask.Left);
            }

            if (rightEyeCamera == null)
            {
                rightEyeCamera = CreateEyeCamera("RightEyeCamera", StereoTargetEyeMask.Right);
            }

            ApplyEyeSeparation(ipdMM);
        }

        /// <summary>
        /// Creates one eye camera.
        ///
        /// `Camera.stereoTargetEye` is of type `StereoTargetEyeMask`, not
        /// `Camera.StereoscopicEye` - the previous signature took the latter and
        /// failed to compile (CS0029: cannot implicitly convert).
        /// </summary>
        private UnityCamera CreateEyeCamera(string cameraName, StereoTargetEyeMask targetEye)
        {
            var go = new GameObject(cameraName);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;

            var cam = go.AddComponent<UnityCamera>();

            // With the Cardboard XR plugin active, XR owns eye assignment and this
            // mask is ignored. On the manual path it tags which eye this camera is.
            cam.stereoTargetEye = targetEye;

            // `CameraClearFlags` must be qualified: the bare name `Camera` inside
            // namespace PhoneVR.VR resolves to the PhoneVR.Camera namespace, so
            // `CameraClearFlags` would not be found (CS0234).
            cam.clearFlags = UnityEngine.CameraClearFlags.Skybox;
            cam.backgroundColor = Color.black;
            cam.cullingMask = ~0;
            cam.nearClipPlane = nearClipPlane;
            cam.farClipPlane = farClipPlane;
            cam.depth = targetEye == StereoTargetEyeMask.Left ? 0 : 1;
            cam.allowHDR = false;
            cam.allowMSAA = false;

            return cam;
        }

        /// <summary>
        /// Places the eye cameras at +/- IPD/2 on the local X axis.
        /// </summary>
        public void ApplyEyeSeparation(float ipdMillimetres)
        {
            ipdMM = Mathf.Clamp(ipdMillimetres, 50f, 80f);

            float halfIPD = (ipdMM / 1000f) / 2f;

            if (leftEyeCamera != null)
            {
                leftEyeCamera.transform.localPosition = new Vector3(-halfIPD, 0f, 0f);
            }

            if (rightEyeCamera != null)
            {
                rightEyeCamera.transform.localPosition = new Vector3(halfIPD, 0f, 0f);
            }
        }

        /// <summary>
        /// Assigns distinct render targets per eye.
        /// </summary>
        public void SetEyeRenderTextures(RenderTexture left, RenderTexture right)
        {
            leftEyeRenderTexture = left;
            rightEyeRenderTexture = right;

            if (leftEyeCamera != null)
            {
                leftEyeCamera.targetTexture = left;
            }

            if (rightEyeCamera != null)
            {
                rightEyeCamera.targetTexture = right;
            }
        }

        /// <summary>
        /// Convenience overload kept for callers that build the two textures from
        /// one width/height pair.
        /// </summary>
        public void CreateEyeRenderTextures(int width, int height, int depthBits = 24)
        {
            var desc = new RenderTextureDescriptor(width, height, RenderTextureFormat.Default, depthBits);

            var left = new RenderTexture(desc);
            var right = new RenderTexture(desc);

            left.name = "PhoneVR_LeftEye";
            right.name = "PhoneVR_RightEye";

            left.Create();
            right.Create();

            SetEyeRenderTextures(left, right);
        }

        void OnDestroy()
        {
            DestroyIfOwned(leftEyeRenderTexture);
            DestroyIfOwned(rightEyeRenderTexture);

            leftEyeRenderTexture = null;
            rightEyeRenderTexture = null;
        }

        private static void DestroyIfOwned(RenderTexture rt)
        {
            if (rt == null)
            {
                return;
            }

            rt.Release();
            Destroy(rt);
        }
    }
}
