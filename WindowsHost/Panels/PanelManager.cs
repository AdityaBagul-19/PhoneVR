using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PhoneVR.WindowsHost.Panels
{
    /// <summary>
    /// Panel manager for the Windows host.
    /// Manages virtual panels displayed in the VR environment
    /// or on a virtual desktop.
    /// </summary>
    public class PanelManager
    {
        public struct PanelInfo
        {
            public Guid PanelId;
            public string Title;
            public Vector2 Size; // Width, Height in virtual meters
            public Vector3 Position; // In VR/local space
            public Quaternion Rotation;
            public bool IsVisible;
            public string ContentType; // "video", "web", "media-player", etc.
        }

        private readonly List<PanelInfo> _panels = new List<PanelInfo>();
        private Guid _selectedPanelId = Guid.Empty;

        public Guid SelectedPanelId => _selectedPanelId;

        public Task InitializeAsync()
        {
            Console.WriteLine($"[PANEL] Panel manager initialized with {_panels.Count} default panel(s)");
            return Task.CompletedTask;
        }

        public PanelManager()
        {
            // Initialize with default panels
            _panels.Add(new PanelInfo
            {
                PanelId = Guid.NewGuid(),
                Title = "Cinema Screen",
                Size = new Vector2(20f, 11.25f),
                Position = new Vector3(0f, 0f, -5f),
                Rotation = Quaternion.identity,
                IsVisible = true,
                ContentType = "video"
            });

            _panels.Add(new PanelInfo
                {
                PanelId = Guid.NewGuid(),
                Title = "Media Controls",
                Size = new Vector2(4f, 2.25f),
                Position = new Vector3(0f, -3f, -5f),
                Rotation = Quaternion.identity,
                IsVisible = true,
                ContentType = "media-player"
            });
        }

        public PanelInfo GetPanelById(Guid panelId)
        {
            foreach (var panel in _panels)
            {
                if (panel.PanelId == panelId)
                    return panel;
            }
            return new PanelInfo();
        }

        public List<PanelInfo> GetAllPanels() => new List<PanelInfo>(_panels);

        public void CreatePanel(PanelInfo panel)
        {
            if (_panels.Exists(p => p.PanelId == panel.PanelId))
            {
                Console.WriteLine($"[PANEL] Panel already exists: {panel.PanelId}");
                return;
            }

            _panels.Add(panel);
            Console.WriteLine($"[PANEL] Created panel: {panel.PanelId}");
        }

        public void UpdatePanel(PanelInfo panel)
        {
            var idx = _panels.FindIndex(p => p.PanelId == panel.PanelId);
            if (idx >= 0)
            {
                _panels[idx] = panel;
                Console.WriteLine($"[PANEL] Updated panel: {panel.PanelId}");
            }
        }

        public void DeletePanel(Guid panelId)
        {
            var idx = _panels.FindIndex(p => p.PanelId == panelId);
            if (idx >= 0)
            {
                _panels.RemoveAt(idx);
                Console.WriteLine($"[PANEL] Deleted panel: {panelId}");
            }
        }

        public void SelectPanel(Guid panelId)
        {
            _selectedPanelId = panelId;
            Console.WriteLine($"[PANEL] Selected panel: {panelId}");
        }

        public void DeselectPanel()
        {
            _selectedPanelId = Guid.Empty;
        }

        public bool HasPanel(Guid panelId) => _panels.Exists(p => p.PanelId == panelId);

        public void Update()
        {
            // Update panel states, positions, visibility
        }

        public void Shutdown()
        {
            Console.WriteLine("[PANEL] Panel manager shutdown");
        }
    }

    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y) { this.x = x; this.y = y; }
    }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
    }

    public struct Quaternion
    {
        public float x, y, z, w;
        public Quaternion(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; }
        public static Quaternion identity => new Quaternion(0f, 0f, 0f, 1f);
    }
}
