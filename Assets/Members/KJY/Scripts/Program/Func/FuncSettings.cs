using System;
using Members.KJY.Scripts.Program.TaskBar;
using UnityEngine;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Program.Func
{
    public sealed class FuncSettings : ProgramFunc
    {
        [Serializable]
        private sealed class VolumeControl
        {
            [SerializeField] private Slider slider;
            private Slider source;

            public void Bind(Slider channel)
            {
                source = channel;
                slider.SetValueWithoutNotify(source.value);
                slider.onValueChanged.AddListener(SetVolume);
                source.onValueChanged.AddListener(slider.SetValueWithoutNotify);
            }

            private void SetVolume(float value) => source.value = value;

            public void Unbind()
            {
                if (source != null)
                    source.onValueChanged.RemoveListener(slider.SetValueWithoutNotify);
                slider.onValueChanged.RemoveListener(SetVolume);
            }
        }

        [SerializeField] private VolumeControl master;
        [SerializeField] private VolumeControl bgm;
        [SerializeField] private VolumeControl sfx;
        [SerializeField] private Toggle fullscreen;
        [SerializeField] private Toggle crt;
        private DesktopDisplaySettings _display;

        public override void Init()
        {
            var tray = FindAnyObjectByType<DesktopTray>();
            _display = FindAnyObjectByType<DesktopDisplaySettings>();
            master.Bind(tray.Master);
            bgm.Bind(tray.Bgm);
            sfx.Bind(tray.Sfx);
            _display.BindToggles(fullscreen, crt);
        }

        private void OnDestroy()
        {
            master.Unbind();
            bgm.Unbind();
            sfx.Unbind();
            if (_display == null) return;
            _display.UnbindToggles(fullscreen, crt);
        }
    }
}
