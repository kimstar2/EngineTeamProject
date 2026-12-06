using System;
using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.JJW._01.Code
{
    public class DesktopMapWindowsJJW : MonoBehaviour
    {
        [Serializable]
        private struct MapShortcut
        {
            public MapEntry entry;
            public ProgramInfoSO settings;
        }

        [SerializeField] private MapShortcut[] shortcuts;
        [SerializeField] private ProgramEntry placeAfter;
        [SerializeField] private FileEntry inventory;

        private void Start()
        {
            var applications = ServiceLocator.GetService<IApplicationManager>();
            var previous = placeAfter != null ? transform.Find(placeAfter.name) : null;
            foreach (var shortcut in shortcuts)
            {
                if (shortcut.entry == null || shortcut.settings == null) continue;
                applications.Make(shortcut.settings, shortcut.entry);
                var icon = transform.Find(shortcut.entry.name);
                if (previous != null && icon != null)
                    icon.SetSiblingIndex(previous.GetSiblingIndex() + 1);
                previous = icon;
            }
            if (inventory != null) applications.MakeFile(inventory);
        }
    }
}
