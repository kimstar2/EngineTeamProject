using System;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Entry
{
    public class SafeEntry : ProgramEntry
    {
        public event Action OnPasswordSuccess;
        public event Action OnClose;
        public event Action OnEnable;
        private bool _opened;

        public void Init(ProgramRenderOrder renderOrder, string dialCode = null)
        {
            RenderOrder = renderOrder;
            BaseProgram = ProgramType.Safe;
            Password = dialCode;
        }

        internal void RestoreOpened() => _opened = true;

        public void Open()
        {
            if (_opened) return;
            _opened = true;
            OnPasswordSuccess?.Invoke();
            Core.Saving.GameSaveSession.RequestPuzzleSave();
        }

        public void Close()
        {
            OnClose?.Invoke();
        }

        public void Enable()
        {
            OnEnable?.Invoke();
        }
    }
}
