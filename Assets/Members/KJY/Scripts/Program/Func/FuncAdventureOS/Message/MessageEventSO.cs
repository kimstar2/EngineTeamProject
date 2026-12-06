using UnityEngine;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message
{
    [CreateAssetMenu(fileName = "Message Event", menuName = "KJY/Adventure OS/Message Event", order = 0)]
    public class MessageEventSO : ScriptableObject
    {
        [field: SerializeField] public bool CompletesPuzzle { get; private set; }
    }
}
