using _TevLib.CoreLib.EventSystem;
using NaughtyAttributes;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Entry
{
    public class FileEntryEventSender : MonoBehaviour
    {
        [SerializeField] private EventChannelSO eventChannel;
        [SerializeField] private ProgramEntry targetEntry;
        [SerializeField] private FileEntryAction action;
        [ShowIf(nameof(IsAdd)), SerializeField] private ProgramEntry item;

        private bool IsAdd => action == FileEntryAction.AddEntry;

        public void Raise() => RaiseWithItem(item);

        public void RaiseWithItem(ProgramEntry entry)
        {
            eventChannel.Raise(new OnFileEntryChange(targetEntry, action, IsAdd ? entry : null));
        }
    }
}
