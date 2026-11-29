using _TevLib.CoreLib.EventSystem;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Inventory
{
    public class OnAddItem : GameEvent
    {
        public readonly ProgramEntry AddEntry;
        public OnAddItem(ProgramEntry addEntry)
        {
            AddEntry = addEntry;
        }

    }
}