using _TevLib.CoreLib.EventSystem;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message
{
    public class OnMessageChanged : GameEvent
    {
        public readonly MessageChangeEventSO ChangedEvent;

        public OnMessageChanged(MessageChangeEventSO changedEvent)
        {
            ChangedEvent = changedEvent;
        }
    }
}