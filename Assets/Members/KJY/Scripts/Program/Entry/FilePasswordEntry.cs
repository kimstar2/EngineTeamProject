using System;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Entry
{
    public class FilePasswordEntry : ProgramEntry
    {
        public event Action OnPasswordSuccess;
        public event Action OnClose;
        public event Action OnEnable;

        public void Init(string pw, ProgramRenderOrder renderOrder)
        {
            RenderOrder = renderOrder;
            Password = pw;
            BaseProgram = ProgramType.FilePassword;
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
