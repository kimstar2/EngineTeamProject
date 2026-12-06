using System;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Entry
{
    public class FilePasswordEntry : ProgramEntry
    {
        public event Action OnPasswordSuccess;
        public event Action OnClose;
        public event Action OnEnable;

        internal AbstractOpener Source { get; private set; }
        internal ProgramEntry Target { get; private set; }

        public void Init(string pw, ProgramRenderOrder renderOrder, AbstractOpener source = null, ProgramEntry target = null)
        {
            RenderOrder = renderOrder;
            Source = source;
            Target = target;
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
