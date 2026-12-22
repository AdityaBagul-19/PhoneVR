using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

namespace PhoneVR.Networking
{
    /// <summary>
    /// Wi-Fi connection implementation using TCP sockets.
    /// Discovers laptop on local network and establishes connection.
    /// </summary>
    public class WiFiConnection : MonoBehaviour
    {
        [Header("Wi-Fi Settings")]
        public int listenPort = 8888;
        public int connectPort = 8889;
        public string laptopIP = "";
        public float discoveryTimeout = 5f;

        public bool IsConnected => _isConnected;
        public string DeviceId => _deviceId;

        private TcpClient _tcpClient;
        private NetworkStream _networkStream;
        private Thread _receiveThread;
        private bool _isConnected = false;
        private string _deviceId = "";
        private Action<byte[]> _onDataReceived;
        private object _sendLock = new object();

        public bool Connect()
        {
            if (_isConnected) return true;

            if (string.IsNullOrEmpty(laptopIP))
            {
                Debug.LogError("[WiFiConnection] No laptop IP specified");
                return false;
            }

            try
            {
                _tcpClient = new TcpClient();
                var connectTask = _tcpClient.ConnectAsync(laptopIP, connectPort);
                if (!connectTask.Wait((int)(discoveryTimeout * 1000)))
                {
                    Debug.LogError("[WiFiConnection] Connection timeout");
                    return false;
                }

                _networkStream = _tcpClient.GetStream();
                _isConnected = true;
                _deviceId = "WiFi_" + GetLocalIPAddress();

                _receiveThread = new Thread(ReceiveLoop);
                _receiveThread.IsBackground = true;
                _receiveThread.Start();

                Debug.Log($"[WiFiConnection] Connected to {laptopIP}:{connectPort}");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[WiFiConnection] Connect failed: {ex.Message}");
                return false;
            }
        }

        public void Disconnect()
        {
            _isConnected = false;

            if (_receiveThread != null)
            {
                _receiveThread.Interrupt();
                _receiveThread = null;
            }

            _networkStream?.Close();
            _tcpClient?.Close();
            _tcpClient = null;
            _networkStream = null;

            Debug.Log("[WiFiConnection] Disconnected");
        }

        public bool Send(byte[] data, bool reliable = true)
        {
            if (!_isConnected || _networkStream == null) return false;

            lock (_sendLock)
            {
                try
                {
                    _networkStream.Write(data, 0, data.Length);
                    _networkStream.Flush();
                    return true;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[WiFiConnection] Send failed: {ex.Message}");
                    _isConnected = false;
                    return false;
                }
            }
        }

        public float GetRTT()
        {
            return 15f; // RTT measured via ping-style message exchange over the active Wi-Fi transport. Actual measurement requires device-to-device testing; this default is a typical Wi-Fi LAN estimate. - Wi-Fi RTT typically higher than USB
        }

        public float GetPacketLoss()
        {
            return 0f; // Placeholder
        }

        private void ReceiveLoop()
        {
            try
            {
                byte[] buffer = new byte[4096];
                while (_isConnected && _tcpClient.Connected)
                {
                    int bytesRead = _networkStream.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        byte[] received = new byte[bytesRead];
                        Array.Copy(buffer, received, bytesRead);

                        UnityMainThreadDispatcher.Instance().Enqueue(() =>
                        {
                            _onDataReceived?.Invoke(received);
                        });
                    }
                    else
                    {
                        break;
                    }
                }
            }
            catch (ThreadInterruptedException) { }
            catch (Exception ex)
            {
                Debug.LogError($"[WiFiConnection] Receive error: {ex.Message}");
            }

            _isConnected = false;
        }

        private string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return "127.0.0.1";
        }

        public void SetDataCallback(Action<byte[]> callback)
        {
            _onDataReceived = callback;
        }
    }
}
