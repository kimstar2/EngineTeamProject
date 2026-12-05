using System;
using System.Collections.Generic;
using _TevLib.CoreLib.EventSystem;
using _TevLib.SoundSystem.Runtime;
using Members.KJY.Scripts.Player;
using UnityEditor.Animations;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message
{
    public class AdvOS_MessageRaiser : MonoBehaviour , IMessageRaiser
    {
        [SerializeField] private EventChannelSO eventChannel;
        [SerializeField] private AnimatorController playerData;
        [SerializeField] private VoiceClipListSO playerSoundClips;
        private readonly Dictionary<MessageEventSO,List<Action<ProgramController>>> _messageDict = new();

        public bool TutorialCompleted { get; private set; }

        public void CompleteTutorial() => TutorialCompleted = true;

        public void Raise(AnimatorController data, MessageListSO message, Vector2 pos,SoundClipSO[] soundClips)
        {
            eventChannel.Raise(new OnMessage(data, message, pos, _messageDict, soundClips,false));
        }
        
        public void Raise(AnimatorController data, MessageListSO message, Vector2 pos,List<ProgramSystems> systems,SoundClipSO[] soundClips)
        {
            eventChannel.Raise(new OnMessage(data, message, pos, _messageDict, systems, soundClips,false));
        }


        public void PlayerRaise(MessageListSO message, Vector2 pos)
        {
            eventChannel.Raise(new OnMessage(playerData, message, pos,_messageDict,playerSoundClips.voiceClips,true));
        }  
        public void PlayerRaise(MessageListSO message, Vector2 pos, List<ProgramSystems> systems)
        {
            eventChannel.Raise(new OnMessage(playerData, message, pos,_messageDict,systems,playerSoundClips.voiceClips,true));
        }

        public void RegisterEvent(MessageEventSO eventID, Action<ProgramController> action)
        {
            if (_messageDict.TryGetValue(eventID,out List<Action<ProgramController>> list))
                list.Add(action);
            else
                _messageDict.Add(eventID,new List<Action<ProgramController>>{action});
        }

        public void UnRegisterEvent(MessageEventSO eventID, Action<ProgramController> action)
        {
            if (_messageDict.TryGetValue(eventID,out List<Action<ProgramController>> list))
                list.Remove(action);
        }
    }
}
