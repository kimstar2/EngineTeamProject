using UnityEngine;
using Members.KJY.Scripts.Core.Saving;

namespace Members.KJY.Scripts.Utils
{
    public class Instantiator : MonoBehaviour, IGameSaveFeature
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private Transform parent;

        [SerializeField] private string saveKey;
        [global::System.Serializable] private class State { public int count; }
        private int count;

        public void Capture(GameSaveData save) => save.WriteSection(saveKey, new State { count = count });

        public void Restore(GameSaveData save)
        {
            var state = save.ReadSection<State>(saveKey);
            if (state == null) return;
            while (count < state.count) Instantiate();
        }

        public void Instantiate()
        {
            Instantiate(prefab, parent);
            count++;
        }
    }
}