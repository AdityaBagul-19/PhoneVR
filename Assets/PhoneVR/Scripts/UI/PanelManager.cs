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
            _phoneVR = FindAnyObjectByType<PhoneVR.VR.PhoneVRManager>();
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
        // Unity cannot serialize System.Guid, so the analyzer flagged the old
        // `public System.Guid panelId` field as silently dropped. The id is now
        // persisted as a string and surfaced as a read-only Guid property.
        [SerializeField] private string panelIdValue = System.Guid.NewGuid().ToString();

        public System.Guid panelId => System.Guid.Parse(panelIdValue);

        public string contentType = "video";
        public bool isSelected = false;
        public bool isDraggable = true;
        public bool isResizable = true;

        private Vector3 _originalSize;
        private Renderer _renderer;
        private MaterialPropertyBlock _propertyBlock;
        private bool _lastSelectionState;

        private static readonly int ColorPropertyId = Shader.PropertyToID("_Color");

        public void Initialize(string contentType, Vector3 size)
        {
            this.contentType = contentType;
            _originalSize = size;
            transform.localScale = size;
            _lastSelectionState = isSelected;
            ApplySelectionVisuals(force: true);
        }

        void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _propertyBlock = new MaterialPropertyBlock();
            _lastSelectionState = isSelected;
        }

        void Update()
        {
            // Only touch the GPU state when the selection actually changed.
            // The previous version called renderer.material every frame, which
            // allocates and churns state on every Update.
            if (isSelected != _lastSelectionState)
            {
                ApplySelectionVisuals(force: false);
            }
        }

        private void ApplySelectionVisuals(bool force)
        {
            _lastSelectionState = isSelected;

            if (_renderer == null)
            {
                return;
            }

            if (_propertyBlock == null)
            {
                _propertyBlock = new MaterialPropertyBlock();
            }

            // MaterialPropertyBlock avoids instantiating a per-object material,
            // so the shared material and its batching stay intact.
            _renderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor(ColorPropertyId, isSelected ? Color.yellow : Color.white);
            _renderer.SetPropertyBlock(_propertyBlock);
        }

        public void SetContent(Texture texture)
        {
            if (_renderer == null)
            {
                _renderer = GetComponent<Renderer>();
            }

            if (_renderer != null && texture != null)
            {
                _renderer.material.mainTexture = texture;
            }
        }

        public void SetVideoSource(string videoPath)
        {
            // Assign video to panel - would use VideoPlayer component
            Debug.Log($"[VirtualPanel] Panel {panelId} video source: {videoPath}");
        }
    }
}
