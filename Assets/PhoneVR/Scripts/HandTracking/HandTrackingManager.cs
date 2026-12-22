using System.Collections.Generic;
using UnityEngine;

namespace PhoneVR.HandTracking
{
    /// <summary>
    /// Manages hand tracking on the phone using MediaPipe or ARCore.
    /// Basic gestures run locally on the phone. Laptop inference is optional.
    /// </summary>
    public class HandTrackingManager : MonoBehaviour
    {
        public static HandTrackingManager Instance { get; private set; }

        [Header("Tracking")]
        public bool enableHandTracking = true;
        public float confidenceThreshold = 0.6f;
        public bool useMediaPipe = false; // Requires MediaPipe plugin

        [Header("State")]
        public bool handDetected = false;
        public float handConfidence = 0f;
        public HandGesture currentGesture = HandGesture.None;
        public Vector3 handPosition = Vector3.zero;
        public Quaternion handRotation = Quaternion.identity;

        [Header("Gesture History")]
        public int gestureHistorySize = 10;
        private Queue<HandGesture> _gestureHistory;
        private HandGesture _stableGesture = HandGesture.None;
        private int _stableFrameCount = 0;
        private int _stableFramesRequired = 3;

        [Header("Pinch Detection")]
        public float pinchThreshold = 0.05f; // Normalized distance
        public float pinchReleaseThreshold = 0.08f;
        private bool _isPinching = false;
        private bool _pinchStarted = false;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _gestureHistory = new Queue<HandGesture>();
        }

        void Start()
        {
            InitializeHandTracking();
        }

        private void InitializeHandTracking()
        {
            Debug.Log($"[HandTrackingManager] Initialized. MediaPipe: {useMediaPipe}");
        }

        void Update()
        {
            if (!enableHandTracking) return;

            UpdateHandDetection();
            DetectGesture();
        }

        private void UpdateHandDetection()
        {
            // Hand detection would come from MediaPipe or ARCore hand tracking API
            // This is a placeholder structure - actual implementation depends on
            // the chosen hand tracking library being available on the device.

            // For now, simulate no hand detected until hardware testing
            handDetected = false;
            handConfidence = 0f;
        }

        private void DetectGesture()
        {
            if (!handDetected || handConfidence < confidenceThreshold)
            {
                // No valid hand - cancel any active gesture
                if (currentGesture != HandGesture.None)
                {
                    currentGesture = HandGesture.None;
                    _isPinching = false;
                    _pinchStarted = false;
                }
                return;
            }

            // Detect pinch based on thumb-index distance
            // Actual landmark positions would come from the hand tracking API
            bool isPinchingNow = DetectPinch();

            if (isPinchingNow && !_isPinching)
            {
                // Pinch started
                _isPinching = true;
                _pinchStarted = true;
                currentGesture = HandGesture.PinchStart;
            }
            else if (!isPinchingNow && _isPinching)
            {
                // Pinch released
                _isPinching = false;
                if (_pinchStarted)
                {
                    currentGesture = HandGesture.PinchRelease;
                    _pinchStarted = false;
                }
                else
                {
                    currentGesture = HandGesture.None;
                }
            }
            else if (_isPinching)
            {
                // Holding pinch
                currentGesture = HandGesture.PinchHold;
            }
            else
            {
                // Pointing or open hand
                currentGesture = HandGesture.Point;
            }

            // Stabilize gesture
            StabilizeGesture(currentGesture);
        }

        private bool DetectPinch()
        {
            // Would calculate distance between thumb tip and index tip
            // from hand landmarks. Placeholder returns false.
            return false;
        }

        private void StabilizeGesture(HandGesture gesture)
        {
            _gestureHistory.Enqueue(gesture);
            if (_gestureHistory.Count > gestureHistorySize)
                _gestureHistory.Dequeue();

            // Check if gesture is stable across recent frames
            if (_gestureHistory.Count >= _stableFramesRequired)
            {
                bool allSame = true;
                foreach (var g in _gestureHistory)
                {
                    if (g != gesture)
                    {
                        allSame = false;
                        break;
                    }
                }

                if (allSame && gesture != _stableGesture)
                {
                    _stableGesture = gesture;
                    _stableFrameCount = 0;
                }
                else if (gesture == _stableGesture)
                {
                    _stableFrameCount++;
                }
            }
        }

        public HandGesture GetStableGesture()
        {
            return _stableGesture;
        }

        public bool IsPinching()
        {
            return _isPinching;
        }

        public bool IsTrackingConfident()
        {
            return handDetected && handConfidence >= confidenceThreshold;
        }

        /// <summary>
        /// Call this when hand tracking confidence drops too low.
        /// Safely cancels any active gesture.
        /// </summary>
        public void CancelActiveGesture()
        {
            currentGesture = HandGesture.None;
            _isPinching = false;
            _pinchStarted = false;
            _stableGesture = HandGesture.None;
            Debug.Log("[HandTrackingManager] Active gesture cancelled due to low confidence");
        }
    }

    public enum HandGesture
    {
        None,
        Point,
        PinchStart,
        PinchHold,
        PinchRelease,
        Grab,
        Swipe
    }
}
