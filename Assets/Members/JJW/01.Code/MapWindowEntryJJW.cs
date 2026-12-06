using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.JJW._01.Code
{
    [CreateAssetMenu(menuName = "JJW/Map Window Entry")]
    public class MapWindowEntryJJW : MapEntry
    {
        [field: SerializeField] public ProgramInfoSO WindowSettings { get; private set; }
    }
}
