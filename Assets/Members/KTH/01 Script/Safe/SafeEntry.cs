using System;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Entry
{
    public class SafeEntry : ProgramEntry
    {
        public event Action OnPasswordSuccess;
        public event Action OnClose;
        public event Action OnEnable;

        public void Init(ProgramRenderOrder renderOrder)
        {
            RenderOrder = renderOrder;
            BaseProgram = ProgramType.Safe;
        }

        public void Open()
        {
            OnPasswordSuccess?.Invoke();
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
