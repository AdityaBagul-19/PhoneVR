using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using PhoneVR.WindowsHost.Host;
using PhoneVR.WindowsHost.Panels;

namespace PhoneVR.WindowsHost.VirtualEnvironment
{
    /// <summary>
    /// Owns the two environment modes and routes panel updates to whichever
    /// mode is active. Named `...Service` because a type named
    /// `VirtualEnvironment` inside namespace `...VirtualEnvironment` shadows
    /// itself at every use site.
    /// </summary>
    public class VirtualEnvironmentService
    {
        private readonly CinemaMode _cinemaMode = new CinemaMode();
        private readonly RealRoomMode _realRoomMode = new RealRoomMode();

        private bool _isRealRoomActive;

        public bool IsRealRoomActive => _isRealRoomActive;

        public Task InitializeAsync()
        {
            // Cinema mode is the default: it needs no camera and no room data.
            _cinemaMode.Activate();
            Console.WriteLine("[ENV] Virtual environment initialized (Cinema Mode)");
            return Task.CompletedTask;
        }

        public void Update()
        {
            if (_isRealRoomActive)
            {
                _realRoomMode.Render();
            }
            else
            {
                _cinemaMode.Render();
            }
        }

        public void SwitchToCinemaMode()
        {
            _realRoomMode.Deactivate();
            _cinemaMode.Activate();
            _isRealRoomActive = false;
            Console.WriteLine("[ENV] Switched to Cinema Mode");
        }

        public void SwitchToRealRoomMode()
        {
            _cinemaMode.Deactivate();
            _realRoomMode.Activate();
            _isRealRoomActive = true;
            Console.WriteLine("[ENV] Switched to Real Room Mode");
        }

        /// <summary>
        /// Panels are pushed only to the active mode, so a hidden mode never
        /// holds stale layout state.
        /// </summary>
        public void UpdatePanels(List<PanelManager.PanelInfo> panels)
        {
            if (_isRealRoomActive)
            {
                _realRoomMode.UpdatePanels(panels);
            }
            else
            {
                _cinemaMode.UpdatePanels(panels);
            }
        }

        public void Shutdown()
        {
            _cinemaMode.Deactivate();
            _realRoomMode.Deactivate();
            Console.WriteLine("[ENV] Virtual environment shut down");
        }
    }

    /// <summary>
    /// Cinema mode environment - virtual theater with a large screen.
    /// </summary>
    public class CinemaMode
    {
        public bool IsActive { get; private set; }

        public void Activate() => IsActive = true;

        public void Deactivate() => IsActive = false;

        public void UpdatePanels(List<PanelManager.PanelInfo> panels)
        {
            // Cinema mode pins the video to the large screen; auxiliary panels
            // are laid out relative to it.
        }

        public void Render()
        {
            // Rendering of the virtual theater happens on the phone. The host
            // only supplies layout data, so there is nothing to draw here yet.
        }
    }

    /// <summary>
    /// Real room mode environment - camera passthrough with panels.
    /// The passthrough image comes from the PHONE rear camera, never the laptop.
    /// </summary>
    public class RealRoomMode
    {
        public bool IsActive { get; private set; }

        public void Activate() => IsActive = true;

        public void Deactivate() => IsActive = false;

        public void UpdatePanels(List<PanelManager.PanelInfo> panels)
        {
            // Panels are overlaid on the phone's passthrough view.
        }

        public void Render()
        {
            // Passthrough composition is done by the phone, not the host.
        }
    }

    /// <summary>
    /// Console dashboard for the Windows host.
    /// Shows connection status and host state.
    /// </summary>
    public class HostDashboard
    {
        private readonly PhoneVRHost _host;
        private int _tick;

        public HostDashboard(PhoneVRHost host)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
        }

        public void Update()
        {
            // Redraw the status bar roughly once a second instead of every frame.
            if (++_tick % 60 != 0)
            {
                return;
            }

            RenderStatusBar();
        }

        public void Render() => RenderStatusBar();

        private void RenderStatusBar()
        {
            bool connected = _host.GetNetworkService()?.IsConnected() ?? false;

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"[PhoneVR Host] Connection: {(connected ? "CONNECTED" : "DISCONNECTED")} | ");
            Console.ResetColor();
        }
    }
}
