using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.JJW._01.Code
{
    public class DesktopMapWindowsJJW : MonoBehaviour
    {
        [SerializeField] private MapWindowEntryJJW[] maps;
        [SerializeField] private ProgramEntry placeAfter;

        private void Start()
        {
            var applications = ServiceLocator.GetService<IApplicationManager>();
            var previous = placeAfter != null ? transform.Find(placeAfter.name) : null;
            foreach (var map in maps)
            {
                if (map == null || map.WindowSettings == null) continue;
                applications.Make(map.WindowSettings, map);
                var icon = transform.Find(map.name);
                if (previous != null && icon != null)
                    icon.SetSiblingIndex(previous.GetSiblingIndex() + 1);
                previous = icon;
            }
        }
    }
}
