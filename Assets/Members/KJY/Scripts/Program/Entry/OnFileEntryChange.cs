using _TevLib.CoreLib.EventSystem;

namespace Members.KJY.Scripts.Program.Entry
{
    public enum FileEntryAction { AddEntry, Unlock }

    public sealed class OnFileEntryChange : GameEvent
    {
        public readonly ProgramEntry Target;
        public readonly FileEntryAction Action;
        public readonly ProgramEntry Item;

        public OnFileEntryChange(ProgramEntry target, FileEntryAction action, ProgramEntry item = null)
        {
            Target = target;
            Action = action;
            Item = item;
        }
    }
}
