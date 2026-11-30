using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message
{
    [CreateAssetMenu(fileName = "VoiceClipList", menuName = "KJY/Adventure OS/VoiceClipList", order = 0)]
    public class VoiceClipListSO : ScriptableObject
    {
        public SoundClipSO[] voiceClips;
    }
}