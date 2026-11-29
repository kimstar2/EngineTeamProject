using Members.KJY.Scripts.Program.Func.FuncFileExplorer;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Entry
{
    public class FilePropEntry : ProgramEntry
    {
        public OnSelectedFileProperty FilePropEvent { get; private set; }

        public void SetFileProp(OnSelectedFileProperty filePropEvent)
        {
            FilePropEvent = filePropEvent;
            RenderOrder = filePropEvent.SendingEntry.RenderOrder;
            BaseProgram = ProgramType.FileProp;
        }
    }
}