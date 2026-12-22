using UnityEngine;
using PhoneVR.Tracking;
using PhoneVR.Camera;

namespace PhoneVR.VR
{
    /// <summary>
    /// Manages the PhoneVR headset lifecycle on the phone.
    /// Owns mode state, IPD and recentring, and coordinates the tracking,
    /// camera and stereo rig components.
    ///
    /// The phone owns immediate head tracking and final VR composition; nothing
    /// here waits on the laptop.
    /// </summary>
    [RequireComponent(typeof(TrackingManager))]
    [RequireComponent(typeof(CameraManager))]
    public class PhoneVRManager : MonoBehaviour
    {
        public static PhoneVRManager Instance { get; private set; }

        [Header("Display Settings")]
        [Range(50f, 80f)] public float ipd = 61.3f; // Measured viewer IPD, in mm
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
        private VRRig _vrRig;
        private bool _isInitialized = false;

        public bool IsInitialized => _isInitialized;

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
            _vrRig = GetComponentInChildren<VRRig>(true);

            if (_tracking == null || _camera == null)
            {
                currentMode = PhoneVRMode.Error;
                Debug.LogError("[PhoneVRManager] Missing required components: TrackingManager or CameraManager");
                return;
            }

            if (_vrRig == null)
            {
                Debug.LogWarning("[PhoneVRManager] No VRRig found; stereo cameras will not be configured.");
            }

            // Propagate the measured IPD to the stereo rig.
            ApplyIPD(ipd);

            _isInitialized = true;
            Debug.Log($"[PhoneVRManager] PhoneVR initialized. Mode: {currentMode}, IPD: {ipd}mm");
        }

        /// <summary>
        /// Sets the interpupillary distance used for eye separation.
        /// </summary>
        public void ApplyIPD(float newIPD)
        {
            ipd = Mathf.Clamp(newIPD, 50f, 80f);

            if (_vrRig == null)
            {
                _vrRig = GetComponentInChildren<VRRig>(true);
            }

            if (_vrRig != null)
            {
                _vrRig.ApplyEyeSeparation(ipd);
                Debug.Log($"[PhoneVRManager] IPD applied to rig: {ipd}mm");
                return;
            }

            // No rig yet - the value is retained and VRRig picks it up in Awake().
            Debug.Log($"[PhoneVRManager] IPD stored: {ipd}mm (no VRRig present)");
        }

        public void RecentreTracking()
        {
            if (_tracking != null)
            {
                _tracking.Recentre();
            }
        }

        /// <summary>
        /// Switches between Cinema and Real Room mode.
        /// Media playback state lives in SharedMediaSession and is intentionally
        /// not touched here, so switching modes preserves what is playing.
        /// </summary>
        public void SwitchMode(PhoneVRMode newMode)
        {
            if (newMode == currentMode)
            {
                return;
            }

            var previous = currentMode;
            currentMode = newMode;

            // The phone rear camera is the only passthrough source, and it is only
            // needed in Real Room Mode.
            if (_camera != null)
            {
                if (newMode == PhoneVRMode.RealRoom)
                {
                    _camera.StartCamera();
                }
                else if (previous == PhoneVRMode.RealRoom)
                {
                    _camera.StopCamera();
                }
            }

            Debug.Log($"[PhoneVRManager] Mode {previous} -> {newMode}");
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
