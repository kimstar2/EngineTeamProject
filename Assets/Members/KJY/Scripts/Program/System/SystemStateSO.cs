using System;
using UnityEngine;

namespace Members.KJY.Scripts.Program.System
{
    [CreateAssetMenu(fileName = "System State", menuName = "KJY/Program/System/System State", order = 0)]
    public class SystemStateSO : ScriptableObject
    {
        [SerializeField] private GameObject programPrefab;

        public ProgramSystemBase Program
        {
            get
            {
                if (programPrefab == null)
                    throw new InvalidOperationException($"{name} has no program prefab assigned.");
                if (!programPrefab.TryGetComponent(out ProgramSystemBase system))
                    throw new InvalidOperationException($"{programPrefab.name} in {name} needs a ProgramSystemBase on its root.");
                return system;
            }
        }
    }
}