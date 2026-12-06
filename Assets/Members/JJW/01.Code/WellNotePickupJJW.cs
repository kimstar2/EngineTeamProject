using System.Linq;
using _TevLib.CoreLib.EventSystem;
using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Saving;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Members.JJW._01.Code
{
    public class WellNotePickupJJW : MonoBehaviour
    {
        [SerializeField] private NotepadEntry note;
        [SerializeField] private FileEntry inventory;
        [SerializeField] private EventChannelSO eventChannel;
        [SerializeField] private WellEndingJJW endingPrefab;
        [SerializeField] private Sprite pickupIcon;
        [SerializeField] private SpriteRenderer keyHint;
        [SerializeField, Min(0f)] private float reach = 1.1f;

        private IMapManager _maps;
        private WorldMap _world;
        private bool HasNote => FileEntryState.Current.GetEntries(inventory).Contains(note);

        internal void SetWaterFull(bool full)
        {
            gameObject.SetActive(full && !HasNote);
        }

        private void Start()
        {
            _maps = ServiceLocator.GetService<IMapManager>();
            _world = GetComponentInParent<WorldMap>();
        }

        private void Update()
        {
            var player = _maps?.ActivePlayer;
            var window = player != null ? player.Owner : null;
            bool canReach = Time.timeScale > 0f && window != null && window.isActiveAndEnabled &&
                            window.PC != null && !window.PC.IsStateChanging &&
                            window.PC.SystemStateMachine.CurrentProgramState == ProgramState.Enabled &&
                            player.transform.IsChildOf(_world.transform) &&
                            (player.Center - (Vector2)transform.position).sqrMagnitude <= reach * reach;

            keyHint.enabled = canReach;
            if (!canReach || Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;

            eventChannel.Raise(new OnFileEntryChange(inventory, FileEntryAction.AddEntry, note));
            if (!HasNote) return;

            gameObject.SetActive(false);
            GameSaveSession.RequestPuzzleSave();
            Instantiate(endingPrefab);
            ServiceLocator.GetService<IProgramAddedManager>()?.ProgramRaise(pickupIcon, note.ProgramName);
        }
    }
}
