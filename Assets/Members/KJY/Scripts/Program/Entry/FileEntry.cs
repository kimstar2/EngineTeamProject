using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Members.KJY.Scripts.Program.Entry
{
    [CreateAssetMenu(fileName = "File Entry", menuName = "KJY/Program/Program Entry/File Entry", order = 0)]
    public class FileEntry : ProgramEntry
    {
        [field:SerializeField] public List<ProgramEntry> ProgramList { get; private set; } = new();
        [field:SerializeField] public List<ProgramEntry> HideProgramEntryList { get; private set; } = new();

        [field: SerializeField] public UnityEvent InFile {get; private set;}
    }
}
