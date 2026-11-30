using _TevLib.CoreLib.EventSystem;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Inventory
{
    public class InventoryItemAdd : MonoBehaviour
    {
        [SerializeField] private EventChannelSO eventChannel;

        public void Add(ProgramEntry addEntry)
        {
            eventChannel.Raise(new OnAddItem(addEntry));
        }
    }
}