using UnityEngine;

namespace PhoneVR.Tracking
{
    /// <summary>
    /// Manages head tracking on the phone using IMU sensors (gyroscope,
    /// accelerometer) and ARCore where available.
    /// The phone owns immediate head tracking - this never depends on
    /// laptop response.
    /// </summary>
    [RequireComponent(typeof(PhoneVR.VR.PhoneVRManager))]
    public class TrackingManager : MonoBehaviour
    {
        [Header("Tracking")]
        public bool useGyroscope = true;
        public bool useAccelerometer = true;
        public float smoothingFactor = 0.1f;
        public bool arCoreAvailable = false;

        [Header("State")]
        public bool isTrackingActive = false;
        public TrackingState trackingState = TrackingState.NotAvailable;

        [Header("Pose")]
        public Vector3 position = Vector3.zero;
        public Quaternion rotation = Quaternion.identity;
        public Vector3 velocity = Vector3.zero;

        private Quaternion _baseRotation = Quaternion.identity;
        private Quaternion _currentRotation = Quaternion.identity;
        private float _smoothingAlpha = 0.1f;
        private bool _recentring = false;

        void Awake()
        {
            // Initialize tracking
            _smoothingAlpha = smoothingFactor;
        }

        void Start()
        {
            InitializeTracking();
        }

        private void InitializeTracking()
        {
            // Check if gyroscope is available
            if (SystemInfo.supportsGyroscope)
            {
                Input.gyro.enabled = true;
                useGyroscope = true;
                Debug.Log("[TrackingManager] Gyroscope enabled");
            }
            else
            {
                useGyroscope = false;
                Debug.LogWarning("[TrackingManager] Gyroscope not supported on this device");
            }

            // Check ARCore availability - this is unverified until tested on device
            arCoreAvailable = CheckARCoreAvailability();

            trackingState = arCoreAvailable ? TrackingState.Ready : TrackingState.Limited;
            isTrackingActive = true;

            Debug.Log($"[TrackingManager] Initialized. Gyro: {useGyroscope}, ARCore: {arCoreAvailable}");
        }

        private bool CheckARCoreAvailability()
        {
            // ARCore support must be verified on the exact device.
            // This returns false by default until hardware testing confirms.
            // See HARDWARE_COMPATIBILITY.md for unverified status.
            return false;
        }

        void Update()
        {
            if (!isTrackingActive) return;

            UpdateTracking();
        }

        private void UpdateTracking()
        {
            // Read gyroscope input for local head tracking
            if (useGyroscope)
            {
                Quaternion gyroRot = Input.gyro.attitude;
                // Convert from Unity device space to world space
                // Gyro returns rotation relative to device starting orientation
                Quaternion correctedRot = new Quaternion(
                    gyroRot.x, gyroRot.y, -gyroRot.z, -gyroRot.w);

                // Smooth the rotation
                _currentRotation = Quaternion.Slerp(_currentRotation, correctedRot, _smoothingAlpha);

                // Apply base offset for recentering
                rotation = _baseRotation * _currentRotation;
            }

            // Read accelerometer for tilt compensation
            if (useAccelerometer)
            {
                Vector3 accel = Input.acceleration;
                // Simple tilt correction from gravity vector
                // This is a placeholder - proper sensor fusion needs more work
                position = Vector3.Lerp(position, accel * 0.1f, Time.deltaTime);
            }

            // Apply rotation to the VR rig transform
            transform.localRotation = rotation;
        }

        public void Recentre()
        {
            Debug.Log("[TrackingManager] Recentring tracking");
            _baseRotation = Quaternion.Inverse(_currentRotation);
            _recentring = true;

            // Reset position
            position = Vector3.zero;
        }

        public Quaternion GetHeadRotation()
        {
            return rotation;
        }

        public Vector3 GetHeadPosition()
        {
            return position;
        }

        public bool IsTrackingStable()
        {
            return isTrackingActive && trackingState != TrackingState.Lost;
        }

        void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                isTrackingActive = false;
                if (useGyroscope && Input.gyro.enabled)
                {
                    Input.gyro.enabled = false;
                }
            }
            else
            {
                InitializeTracking();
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
