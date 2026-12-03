using Members.KJY.Scripts.World;
using NaughtyAttributes;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Entry
{
    [CreateAssetMenu(fileName = "Map Entry", menuName = "KJY/Program/Program Entry/Map Entry", order = 0)]
    public class MapEntry : ProgramEntry
    {
        [field:SerializeField] public WorldMap WorldMap { get; private set; }
        [field:SerializeField] public Vector2 Position { get; private set; }
        [field:SerializeField] public bool UsePivot {get; private set;}
        [field:ShowIf(nameof(UsePivot))] public Vector2 Pivot { get; private set; }
        
    }
}