using System.Collections.Generic;
using UnityEngine;

namespace PhoneVR.UI
{
    /// <summary>
    /// Manages floating virtual panels in Real Room Mode.
    /// Panels are overlaid on camera passthrough.
    /// </summary>
    public class PanelManager : MonoBehaviour
    {
        public static PanelManager Instance { get; private set; }

        [Header("Panel Settings")]
        public GameObject panelPrefab;
        public Transform panelContainer;
        public Vector3 defaultPanelSize = new Vector3(1f, 0.75f, 0.01f);
        public float defaultPanelDistance = 2f;

        [Header("State")]
        public List<VirtualPanel> panels = new List<VirtualPanel>();
        public VirtualPanel selectedPanel;

        private PhoneVR.VR.PhoneVRManager _phoneVR;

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
            _phoneVR = FindObjectOfType<PhoneVR.VR.PhoneVRManager>();
        }

        public VirtualPanel CreatePanel(Vector3 position, Quaternion rotation, string contentType = "video")
        {
            if (panelPrefab == null)
            {
                Debug.LogError("[PanelManager] No panel prefab assigned");
                return null;
            }

            var go = Instantiate(panelPrefab, position, rotation, panelContainer);
            var panel = go.GetComponent<VirtualPanel>();

            if (panel == null)
            {
                panel = go.AddComponent<VirtualPanel>();
            }

            panel.Initialize(contentType, defaultPanelSize);
            panel.transform.position = position;
            panel.transform.rotation = rotation;

            panels.Add(panel);
            SelectPanel(panel);

            Debug.Log($"[PanelManager] Created panel: {panel.panelId}");
            return panel;
        }

        public void DeletePanel(VirtualPanel panel)
        {
            if (panel == null) return;

            panels.Remove(panel);
            if (selectedPanel == panel)
            {
                selectedPanel = null;
            }

            Destroy(panel.gameObject);
            Debug.Log($"[PanelManager] Deleted panel: {panel.panelId}");
        }

        public void SelectPanel(VirtualPanel panel)
        {
            if (selectedPanel != null)
            {
                selectedPanel.isSelected = false;
            }

            selectedPanel = panel;
            if (selectedPanel != null)
            {
                selectedPanel.isSelected = true;
            }
        }

        public void MoveSelectedPanel(Vector3 deltaPosition)
        {
            if (selectedPanel == null) return;
            selectedPanel.transform.position += deltaPosition;
        }

        public void RotateSelectedPanel(Quaternion deltaRotation)
        {
            if (selectedPanel == null) return;
            selectedPanel.transform.rotation = deltaRotation * selectedPanel.transform.rotation;
        }

        public void ResizeSelectedPanel(Vector3 newScale)
        {
            if (selectedPanel == null) return;
            selectedPanel.transform.localScale = newScale;
        }

        public void DeselectPanel()
        {
            if (selectedPanel != null)
            {
                selectedPanel.isSelected = false;
                selectedPanel = null;
            }
        }

        public VirtualPanel GetPanelById(System.Guid id)
        {
            foreach (var panel in panels)
            {
                if (panel.panelId == id)
                    return panel;
            }
            return null;
        }

        public int GetPanelCount()
        {
            return panels.Count;
        }

        void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }

    /// <summary>
    /// Represents a single virtual panel in Real Room Mode.
    /// </summary>
    public class VirtualPanel : MonoBehaviour
    {
        public System.Guid panelId = System.Guid.NewGuid();
        public string contentType = "video";
        public bool isSelected = false;
        public bool isDraggable = true;
        public bool isResizable = true;

        private Vector3 _originalSize;
        private bool _isBeingDragged = false;
        private Vector3 _dragStartPosition;
        private Vector3 _dragStartMousePosition;

        public void Initialize(string contentType, Vector3 size)
        {
            this.contentType = contentType;
            _originalSize = size;
            transform.localScale = size;
        }

        void Update()
        {
            HandleSelectionVisuals();
        }

        private void HandleSelectionVisuals()
        {
            // Visual feedback for selected panel
            var renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = isSelected ? Color.yellow : Color.white;
            }
        }

        public void SetContent(Texture texture)
        {
            var renderer = GetComponent<Renderer>();
            if (renderer != null && texture != null)
            {
                renderer.material.mainTexture = texture;
            }
        }

        public void SetVideoSource(string videoPath)
        {
            // Assign video to panel - would use VideoPlayer component
            Debug.Log($"[VirtualPanel] Panel {panelId} video source: {videoPath}");
        }
    }
}
