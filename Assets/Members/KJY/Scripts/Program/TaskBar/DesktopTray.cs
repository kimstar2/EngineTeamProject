using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Program.TaskBar
{
    [DefaultExecutionOrder(50)]
    public sealed class DesktopTray : MonoBehaviour
    {
        [SerializeField] private RectTransform volumePanel;
        [SerializeField] private Slider master;
        [SerializeField] private Slider bgm;
        [SerializeField] private Slider sfx;
        [SerializeField] private GameObject muteMark;

        [SerializeField] private ProgramEntry settingsEntry;
        [SerializeField] private ProgramInfoSO settingsInfo;

        public Slider Master => master;
        public Slider Bgm => bgm;
        public Slider Sfx => sfx;

        private RectTransform openPanel;
        private RectTransform trayRect;
        private Canvas canvas;

        private void Awake()
        {
            trayRect = (RectTransform)transform;
            canvas = GetComponentInParent<Canvas>().rootCanvas;
        }

        private void Start()
        {
            master.onValueChanged.Invoke(master.value);
            bgm.onValueChanged.Invoke(bgm.value);
            sfx.onValueChanged.Invoke(sfx.value);
        }

        public void OpenSettings()
        {
            Close();
            ServiceLocator.GetService<IProgramManager>().MakeChain(settingsInfo, settingsEntry);
        }

        public void ToggleVolume() => Toggle(volumePanel);
        public void Close() => Show(null);
        public void IndicateMute(float value) => muteMark.SetActive(value <= 0f);

        private void Toggle(RectTransform panel) => Show(openPanel == panel ? null : panel);

        private void Show(RectTransform panel)
        {
            if (openPanel == panel) return;
            if (openPanel != null) openPanel.gameObject.SetActive(false);
            openPanel = panel;
            if (openPanel != null) openPanel.gameObject.SetActive(true);
        }

        private void OnDisable() => Close();

        private void Update()
        {
            if (openPanel == null) return;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Close();
                return;
            }

            var pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;
            var position = pointer.position.ReadValue();
            var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (!RectTransformUtility.RectangleContainsScreenPoint(trayRect, position, camera) &&
                !RectTransformUtility.RectangleContainsScreenPoint(openPanel, position, camera))
                Close();
        }
    }
}
