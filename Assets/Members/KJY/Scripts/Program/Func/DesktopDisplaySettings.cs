using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Program.Func
{
    public sealed class DesktopDisplaySettings : MonoBehaviour
    {
        private const string FullscreenKey = "Display.Fullscreen";
        private const string CrtKey = "Display.Crt";
        [SerializeField] private Volume targetVolume;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Toggle crtToggle;

        private readonly List<VolumeComponent> crtEffects = new();
        public bool CrtEnabled { get; private set; }
        public bool Fullscreen { get; private set; }

        private void Awake()
        {
            if (targetVolume == null) targetVolume = GetComponent<Volume>();
            foreach (var effect in targetVolume.profile.components)
            {
                if (effect.active && effect is ChromaticAberration or FilmGrain or LensDistortion or PaniniProjection or Vignette)
                    crtEffects.Add(effect);
            }

            ApplyCrt(PlayerPrefs.GetInt(CrtKey, 1) != 0);
            Fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) != 0;
            if (Fullscreen != Screen.fullScreen) Screen.fullScreen = Fullscreen;
        }

        private void OnEnable()
        {
            if (fullscreenToggle != null && crtToggle != null)
                BindToggles(fullscreenToggle, crtToggle);
        }

        private void OnDisable()
        {
            if (fullscreenToggle != null && crtToggle != null)
                UnbindToggles(fullscreenToggle, crtToggle);
        }

        public void BindToggles(Toggle fullscreen, Toggle crt)
        {
            fullscreen.SetIsOnWithoutNotify(Fullscreen);
            crt.SetIsOnWithoutNotify(CrtEnabled);
            fullscreen.onValueChanged.AddListener(SetFullscreen);
            crt.onValueChanged.AddListener(SetCrt);
        }

        public void UnbindToggles(Toggle fullscreen, Toggle crt)
        {
            fullscreen.onValueChanged.RemoveListener(SetFullscreen);
            crt.onValueChanged.RemoveListener(SetCrt);
        }

        public void SetFullscreen(bool enabled)
        {
            Fullscreen = enabled;
            Screen.fullScreen = enabled;
            PlayerPrefs.SetInt(FullscreenKey, enabled ? 1 : 0);
        }

        public void SetCrt(bool enabled)
        {
            ApplyCrt(enabled);
            PlayerPrefs.SetInt(CrtKey, enabled ? 1 : 0);
        }

        private void ApplyCrt(bool enabled)
        {
            CrtEnabled = enabled;
            foreach (var effect in crtEffects) effect.active = enabled;
        }
    }
}
