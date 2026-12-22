using System;
using System.Collections.Generic;
using UnityEngine;

namespace PhoneVR.Networking
{
    /// <summary>
    /// Manages USB and Wi-Fi connections between phone and laptop.
    /// Automatically selects the healthiest connection based on
    /// latency, packet loss, and stability measurements.
    /// </summary>
    public class ConnectionManager : MonoBehaviour
    {
        public static ConnectionManager Instance { get; private set; }

        [Header("Connection Settings")]
        public bool enableUSB = true;
        public bool enableWiFi = true;
        public float healthCheckInterval = 1f;
        public int maxReconnectAttempts = 5;
        public float reconnectBackoffBase = 2f;

        [Header("Current Connection")]
        public ConnectionType activeConnection = ConnectionType.None;
        public ConnectionState connectionState = ConnectionState.Disconnected;
        public string connectedDeviceId = "";

        [Header("Health Metrics (-1 = not measured)")]
        public float rttMs = -1f;
        public float packetLossPercent = -1f;
        public float jitterMs = -1f;

        private USBConnection _usbConnection;
        private WiFiConnection _wifiConnection;
        private Dictionary<ConnectionType, ConnectionHealth> _healthMetrics;
        private float _lastHealthCheck;
        private int _reconnectAttempts;
        private float _reconnectTimer;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _healthMetrics = new Dictionary<ConnectionType, ConnectionHealth>();
        }

        void Start()
        {
            InitializeConnections();
        }

        void Update()
        {
            UpdateConnectionHealth();
            HandleReconnection();
        }

        private void InitializeConnections()
        {
            if (enableUSB)
            {
                _usbConnection = gameObject.AddComponent<USBConnection>();
                _healthMetrics[ConnectionType.USB] = new ConnectionHealth();
            }

            if (enableWiFi)
            {
                _wifiConnection = gameObject.AddComponent<WiFiConnection>();
                _healthMetrics[ConnectionType.WiFi] = new ConnectionHealth();
            }

            Debug.Log("[ConnectionManager] Connection manager initialized");
        }

        private void UpdateConnectionHealth()
        {
            if (Time.time - _lastHealthCheck < healthCheckInterval) return;
            _lastHealthCheck = Time.time;

            // Measure health for each active connection
            if (_usbConnection != null && _usbConnection.IsConnected)
            {
                UpdateHealth(ConnectionType.USB, _usbConnection.GetRTT(), _usbConnection.GetPacketLoss());
            }

            if (_wifiConnection != null && _wifiConnection.IsConnected)
            {
                UpdateHealth(ConnectionType.WiFi, _wifiConnection.GetRTT(), _wifiConnection.GetPacketLoss());
            }

            // Auto-select best connection if none active
            if (activeConnection == ConnectionType.None)
            {
                SelectBestConnection();
            }
        }

        private void UpdateHealth(ConnectionType type, float rtt, float packetLoss)
        {
            if (!_healthMetrics.ContainsKey(type)) return;

            var health = _healthMetrics[type];

            // -1 means "not measured". Store it as-is rather than coercing to 0,
            // which would look like a perfect connection.
            health.rttMs = rtt;
            health.packetLossPercent = packetLoss;
            health.lastUpdate = Time.time;

            // Mirror onto the public fields so the UI can show "unknown" honestly.
            if (type == activeConnection)
            {
                rttMs = rtt;
                packetLossPercent = packetLoss;
            }
        }

        /// <summary>
        /// Picks a transport to try.
        ///
        /// RTT and packet loss are NOT measured in V1 (GetRTT/GetPacketLoss return
        /// -1 = unknown), so "healthiest connection" scoring cannot be done
        /// honestly. Until real measurements exist this falls back to a fixed
        /// priority: USB first, then Wi-Fi.
        /// </summary>
        private void SelectBestConnection()
        {
            if (_usbConnection != null && _usbConnection.IsConnected)
            {
                Connect(ConnectionType.USB);
                return;
            }

            if (_wifiConnection != null && _wifiConnection.IsConnected)
            {
                Connect(ConnectionType.WiFi);
                return;
            }

            // Neither transport reports a live socket; attempt to open one.
            if (_usbConnection != null && Connect(ConnectionType.USB))
            {
                return;
            }

            if (_wifiConnection != null)
            {
                Connect(ConnectionType.WiFi);
            }
        }

        public bool Connect(ConnectionType type)
        {
            bool success = false;

            switch (type)
            {
                case ConnectionType.USB:
                    if (_usbConnection != null)
                    {
                        success = _usbConnection.Connect();
                        if (success)
                        {
                            activeConnection = ConnectionType.USB;
                            connectionState = ConnectionState.Connected;
                            connectedDeviceId = _usbConnection.DeviceId;
                        }
                    }
                    break;

                case ConnectionType.WiFi:
                    if (_wifiConnection != null)
                    {
                        success = _wifiConnection.Connect();
                        if (success)
                        {
                            activeConnection = ConnectionType.WiFi;
                            connectionState = ConnectionState.Connected;
                            connectedDeviceId = _wifiConnection.DeviceId;
                        }
                    }
                    break;
            }

            if (success)
            {
                Debug.Log($"[ConnectionManager] Connected via {type}");
                _reconnectAttempts = 0;
            }
            else
            {
                Debug.LogWarning($"[ConnectionManager] Failed to connect via {type}");
            }

            return success;
        }

        public void Disconnect()
        {
            if (_usbConnection != null) _usbConnection.Disconnect();
            if (_wifiConnection != null) _wifiConnection.Disconnect();

            activeConnection = ConnectionType.None;
            connectionState = ConnectionState.Disconnected;
            connectedDeviceId = "";
            Debug.Log("[ConnectionManager] Disconnected");
        }

        private void HandleReconnection()
        {
            if (connectionState == ConnectionState.Connected) return;

            if (_reconnectAttempts >= maxReconnectAttempts) return;

            _reconnectTimer += Time.deltaTime;
            float backoff = Mathf.Pow(reconnectBackoffBase, _reconnectAttempts);

            if (_reconnectTimer >= backoff)
            {
                _reconnectTimer = 0f;
                _reconnectAttempts++;

                Debug.Log($"[ConnectionManager] Reconnection attempt {_reconnectAttempts}/{maxReconnectAttempts}");

                // Try the previously active connection first, then fallback
                if (activeConnection != ConnectionType.None)
                {
                    Connect(activeConnection);
                }
                else
                {
                    SelectBestConnection();
                }
            }
        }

        public bool SendMessage(byte[] data, bool reliable = false)
        {
            if (connectionState != ConnectionState.Connected) return false;

            switch (activeConnection)
            {
                case ConnectionType.USB:
                    return _usbConnection.Send(data, reliable);
                case ConnectionType.WiFi:
                    return _wifiConnection.Send(data, reliable);
                default:
                    return false;
            }
        }

        public bool IsConnected()
        {
            return connectionState == ConnectionState.Connected;
        }

        public ConnectionType GetActiveConnection()
        {
            return activeConnection;
        }
    }

    public enum ConnectionType
    {
        None,
        USB,
        WiFi
    }

    public enum ConnectionState
    {
        Disconnected,
        Connecting,
        Connected,
        Error
    }

    public class ConnectionHealth
    {
        public float rttMs;
        public float packetLossPercent;
        public float jitterMs;
        public float lastUpdate;
        public int consecutiveFailures;
    }
}
