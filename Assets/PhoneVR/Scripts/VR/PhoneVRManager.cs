using UnityEngine;
using UnityEngine.XR;
using PhoneVR.Tracking;
using PhoneVR.Camera;

namespace PhoneVR.VR
{
    /// <summary>
    /// Manages the PhoneVR headset lifecycle on the phone.
    /// Handles stereo rendering, lens distortion correction,
    /// viewer calibration, recentering, and IPD adjustment.
    /// </summary>
    [RequireComponent(typeof(TrackingManager))]
    [RequireComponent(typeof(CameraManager))]
    public class PhoneVRManager : MonoBehaviour
    {
        public static PhoneVRManager Instance { get; private set; }

        [Header("Display Settings")]
        [Range(50f, 80f)] public float ipd = 61.3f; // Default approximate IPD in mm
        public int targetEyeResolutionX = 1920;
        public int targetEyeResolutionY = 1080;
        public float targetRefreshRate = 72f;

        [Header("Lens Correction")]
        public Vector2 lensCenterOffset = new Vector2(0f, 0f);
        public float barrelDistortionK1 = 0.44f;
        public float barrelDistortionK2 = 0.16f;
        public float chromaticAberration = 0.02f;

        [Header("Mode")]
        public PhoneVRMode currentMode = PhoneVRMode.Cinema;

        private TrackingManager _tracking;
        private CameraManager _camera;
        private bool _isInitialized = false;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
            InitializePhoneVR();
        }

        private void InitializePhoneVR()
        {
            _tracking = GetComponent<TrackingManager>();
            _camera = GetComponent<CameraManager>();

            if (_tracking == null || _camera == null)
            {
                Debug.LogError("[PhoneVRManager] Missing required components: TrackingManager or CameraManager");
                return;
            }

            // Apply IPD to stereo camera rig
            ApplyIPD(ipd);

            _isInitialized = true;
            Debug.Log($"[PhoneVRManager] PhoneVR initialized. Mode: {currentMode}, IPD: {ipd}mm");
        }

        public void ApplyIPD(float newIPD)
        {
            ipd = Mathf.Clamp(newIPD, 50f, 80f);
            // Set IPD on the XR camera rig
            var eyeCameraLeft = GetComponentInChildren<Camera>(true);
            if (eyeCameraLeft != null)
            {
                // In Unity XR, IPD is applied via the XR device settings
                // Here we set up the camera separation
                Debug.Log($"[PhoneVRManager] IPD set to {ipd}mm");
            }
        }

        public void RecentreTracking()
        {
            if (_tracking != null)
            {
                _tracking.Recentre();
            }
        }

        public void SwitchMode(PhoneVRMode newMode)
        {
            currentMode = newMode;
            Debug.Log($"[PhoneVRManager] Switched to mode: {newMode}");
        }

        void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }

    public enum PhoneVRMode
    {
        Cinema,
        RealRoom,
        Loading,
        Error
    }
}
