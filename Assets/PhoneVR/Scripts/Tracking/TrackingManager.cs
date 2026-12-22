using UnityEngine;

namespace PhoneVR.Tracking
{
    /// <summary>
    /// Head tracking for the phone.
    ///
    /// SCOPE - read before trusting this component:
    ///   * 3DoF ORIENTATION tracking only, from the gyroscope.
    ///   * There is NO positional (6DoF) tracking. The accelerometer is used
    ///     for nothing here; double-integrating it produces drift, not position,
    ///     and the previous version of this file exposed a fake `position` value
    ///     derived from raw acceleration. That has been removed.
    ///   * ARCore is NOT active. <see cref="CheckARCoreAvailability"/> returns
    ///     false until the exact device is verified.
    ///
    /// Tracking runs entirely on the phone and never waits on the laptop, so the
    /// head response stays local even with the network down.
    /// </summary>
    public class TrackingManager : MonoBehaviour
    {
        [Header("Tracking")]
        public bool useGyroscope = true;
        [Tooltip("Stored for a future tilt-correction pass. Does not produce position.")]
        public bool useAccelerometer = true;
        [Range(0.01f, 1f)] public float smoothingFactor = 0.1f;
        public bool arCoreAvailable = false;

        [Header("State")]
        public bool isTrackingActive = false;
        public TrackingState trackingState = TrackingState.NotAvailable;

        [Header("Pose (orientation only)")]
        public Quaternion rotation = Quaternion.identity;
        [Tooltip("Always zero. PhoneVR V1 has no 6DoF positional tracking.")]
        public Vector3 position = Vector3.zero;

        [Header("Rig")]
        [Tooltip("Transform that receives the head rotation. Defaults to this transform.")]
        public Transform headTransform;

        private Quaternion _baseRotation = Quaternion.identity;
        private Quaternion _currentRotation = Quaternion.identity;
        private float _smoothingAlpha = 0.1f;

        void Awake()
        {
            _smoothingAlpha = Mathf.Clamp(smoothingFactor, 0.01f, 1f);

            if (headTransform == null)
            {
                headTransform = transform;
            }
        }

        void Start()
        {
            InitializeTracking();
        }

        private void InitializeTracking()
        {
            if (SystemInfo.supportsGyroscope && useGyroscope)
            {
                Input.gyro.enabled = true;
                // 60 Hz is the sensor rate most Android phones deliver reliably.
                Input.gyro.updateInterval = 1f / 60f;
                Debug.Log("[TrackingManager] Gyroscope enabled (3DoF orientation only)");
            }
            else
            {
                useGyroscope = false;
                Debug.LogWarning("[TrackingManager] Gyroscope not supported on this device");
            }

            arCoreAvailable = CheckARCoreAvailability();

            // No gyro means no head tracking at all. Do not pretend otherwise.
            trackingState = useGyroscope
                ? (arCoreAvailable ? TrackingState.Ready : TrackingState.Limited)
                : TrackingState.NotAvailable;

            isTrackingActive = useGyroscope;

            Debug.Log($"[TrackingManager] Initialized. Gyro: {useGyroscope}, ARCore: {arCoreAvailable}, State: {trackingState}");
        }

        /// <summary>
        /// ARCore is not wired up. It must be verified against the real handset
        /// before this can report true; returning true here would fake support.
        /// </summary>
        private bool CheckARCoreAvailability()
        {
            return false;
        }

        void Update()
        {
            if (!isTrackingActive)
            {
                return;
            }

            UpdateTracking();
        }

        private void UpdateTracking()
        {
            if (!useGyroscope || !Input.gyro.enabled)
            {
                return;
            }

            // Input.gyro.attitude is right-handed, but Unity is left-handed, so
            // Z and W are negated to move into Unity's coordinate space.
            Quaternion gyroRot = Input.gyro.attitude;
            Quaternion correctedRot = new Quaternion(gyroRot.x, gyroRot.y, -gyroRot.z, -gyroRot.w);

            _currentRotation = Quaternion.Slerp(_currentRotation, correctedRot, _smoothingAlpha);

            rotation = _baseRotation * _currentRotation;

            if (headTransform != null)
            {
                headTransform.localRotation = rotation;
            }
        }

        /// <summary>
        /// Makes the current head orientation the new forward direction.
        /// </summary>
        public void Recentre()
        {
            _baseRotation = Quaternion.Inverse(_currentRotation);
            Debug.Log("[TrackingManager] Recentred");
        }

        public Quaternion GetHeadRotation() => rotation;

        /// <summary>Always Vector3.zero in V1 - no 6DoF.</summary>
        public Vector3 GetHeadPosition() => position;

        public bool IsTrackingStable()
        {
            return isTrackingActive && trackingState != TrackingState.Lost
                && trackingState != TrackingState.NotAvailable;
        }

        void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                isTrackingActive = false;

                if (Input.gyro.enabled)
                {
                    Input.gyro.enabled = false;
                }
            }
            else
            {
                InitializeTracking();
            }
        }

        void OnDestroy()
        {
            if (Input.gyro.enabled)
            {
                Input.gyro.enabled = false;
            }
        }
    }

    public enum TrackingState
    {
        NotAvailable,
        Limited,
        Ready,
        Lost
    }
}
