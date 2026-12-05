using UnityEngine;
using UnityEngine.Events;

namespace Members.KJY.Scripts.Program.Entry
{
    public class FileUnlockEventReceiver : MonoBehaviour
    {
        [SerializeField] private ProgramEntry targetEntry;
        [SerializeField] private bool invokeIfAlreadyUnlocked;
        [SerializeField] private UnityEvent onUnlocked;

        private ProgramEntry _subscribedEntry;

        private void OnEnable()
        {
            _subscribedEntry = targetEntry;
            if (_subscribedEntry == null) return;
            _subscribedEntry.Unlocked += onUnlocked.Invoke;
            if (invokeIfAlreadyUnlocked && !_subscribedEntry.IsLocked)
                onUnlocked.Invoke();
        }

        private void OnDisable()
        {
            if (_subscribedEntry != null)
                _subscribedEntry.Unlocked -= onUnlocked.Invoke;
            _subscribedEntry = null;
        }
    }
}
