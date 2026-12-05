using Members.KJY.Scripts.Program.Entry;
using UnityEngine;
using UnityEngine.InputSystem;
using DesktopApplication = Members.KJY.Scripts.Program.ApplicationSystem.Application;

namespace Members.JJW._01.Code
{
    public class MapWindowTestJJW : MonoBehaviour
    {
        [SerializeField] private Transform desktop;
        [SerializeField] private MapEntry rainMapEntry;

        private void Update()
        {
            if (Keyboard.current?.nKey.wasPressedThisFrame != true) return;
            if (desktop == null || rainMapEntry == null) return;

            var icon = desktop.Find(rainMapEntry.name);
            if (icon != null && icon.TryGetComponent(out DesktopApplication application))
                application.Opener.OpenProgram();
        }
    }
}
