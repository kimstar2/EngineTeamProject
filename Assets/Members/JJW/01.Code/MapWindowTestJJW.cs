using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Members.JJW._01.Code
{
    public class MapWindowTestJJW : MonoBehaviour
    {
        [SerializeField] private ProgramManager programManager;
        [SerializeField] private ProgramInfoSO secondMapData;
        [SerializeField] private MapEntry rainMapEntry;

        private void Update()
        {
            if (programManager == null || secondMapData == null || rainMapEntry == null)
                return;

            if (Keyboard.current?.nKey.wasPressedThisFrame == true)
                programManager.MakeChain(secondMapData, rainMapEntry);
        }
    }
}
