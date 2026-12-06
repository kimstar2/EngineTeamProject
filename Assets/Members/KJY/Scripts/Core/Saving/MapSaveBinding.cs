using System;
using System.Linq;
using Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message;
using Members.KJY.Scripts.World;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.KJY.Scripts.Core.Saving
{
    // The stable ID belongs to a single map prefab, independently of its scene position or hierarchy.
    [Serializable]
    public sealed class MapSaveBinding
    {
        [SerializeField] private string id;
        [SerializeField] private GameObject target;
        [SerializeField] private FileEntry rewardFolder;
        [SerializeField] private ProgramEntry pickupReward;

        internal SavedMapObject Capture(SaveAssetCatalog assets)
        {
            if (!target) return null;
            var state = new SavedMapObject { id = id, active = target.activeSelf };
            if (target.TryGetComponent(out KeyTrigger trigger))
            {
                state.triggerEnabled = trigger.enabled;
                state.consumed = trigger.Consumed;
            }
            if (target.TryGetComponent(out MessageRaiser dialogue))
                state.dialogue = assets.Id(dialogue.CurrentChange);
            if (target.TryGetComponent(out SafeApplicationSetup safe))
                state.safeOpened = safe.Opened;
            return state;
        }

        internal void Restore(SavedMap map, SaveAssetCatalog assets)
        {
            var state = map.objects?.Find(item => item.id == id);
            if (state == null || !target) return;
            // A one-shot pickup hides before its dialogue gives the item. Let the player retry it.
            bool pendingPickup = state.consumed && rewardFolder && pickupReward &&
                !FileEntryState.Current.GetEntries(rewardFolder).Contains(pickupReward);
            if (target.TryGetComponent(out KeyTrigger trigger))
            {
                trigger.enabled = state.triggerEnabled;
                trigger.RestoreConsumed(state.consumed && !pendingPickup);
            }
            if (target.TryGetComponent(out MessageRaiser dialogue) &&
                assets.Find<MessageChangeEventSO>(state.dialogue) is { } change)
                dialogue.CheckEvent(change);
            if (state.safeOpened && target.TryGetComponent(out SafeApplicationSetup safe))
                safe.RestoreOpened();
            target.SetActive(state.active || pendingPickup);
        }
    }
}
