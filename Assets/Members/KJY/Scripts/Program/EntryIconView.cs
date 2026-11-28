using _TevLib.ModuleSystem;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Program
{
    public class EntryIconView : MonoModule
    {
        [SerializeField] private Image icon;
        [SerializeField] private Image lockIcon;
        private ProgramEntry _entry;

        public void Bind(ProgramEntry entry)
        {
            if (_entry != null) _entry.Unlocked -= HideLock;
            _entry = entry;
            lockIcon.enabled = entry.IsLocked;
            if (entry.IsLocked) entry.Unlocked += HideLock;
            SetHidden(false);
        }

        public void SetHidden(bool hidden)
        {
            Color color = icon.color;
            color.a = hidden ? 0.5f : 1f;
            icon.color = color;
        }

        private void HideLock() => lockIcon.enabled = false;

        private void OnDestroy()
        {
            if (_entry != null) _entry.Unlocked -= HideLock;
        }
    }
}
