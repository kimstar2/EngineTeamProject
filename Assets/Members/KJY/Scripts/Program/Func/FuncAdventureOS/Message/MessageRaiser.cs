using System.Collections.Generic;
using _TevLib.ServiceLocatorSystem;
using _TevLib.SoundSystem.Runtime;
using NaughtyAttributes;
using UnityEditor.Animations;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message
{
    public class MessageRaiser : MonoBehaviour
    {
        [SerializeField] private AnimatorController ac;
        [SerializeField] private MessageListSO message;
        [SerializeField] private List<ProgramSystems> systems;
        [SerializeField] private Vector2 pos;
        [SerializeField] private SoundClipSO[] voiceClips;

        public void Raise()
        {
            Debug.Log("raise");
            ServiceLocator.GetService<IMessageRaiser>().Raise(ac,message, pos, systems,voiceClips);
        }
    }
}