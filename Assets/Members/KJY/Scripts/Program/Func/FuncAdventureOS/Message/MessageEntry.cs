using System;
using System.Collections.Generic;
using _TevLib.SoundSystem.Runtime;
using Cysharp.Threading.Tasks;
using Members.KJY.Scripts.Player;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message
{
    public class MessageEntry : ProgramEntry
    {
        public RuntimeAnimatorController AnimCon { get; private set; }
        public MessageGroup[] Message { get; private set; }
        public Dictionary<MessageEventSO,List<Action<ProgramController>>> EventDict { get; private set; }

        public SoundClipSO[] SoundClips { get; private set; }

        public void SetAudio(SoundClipSO[] soundClips)
        {
            SoundClips = soundClips;
        }

        public void IsPlayer()
        {
            overrideInstanceLimit = true;
            onlyOneProgram = true;
        }


        public void SetMessageData(RuntimeAnimatorController pcData, MessageListSO msgList,  Dictionary<MessageEventSO,List<Action<ProgramController>>> eventDict)
        {
            RenderOrder = msgList.renderOrder;
            BaseProgram = ProgramType.Message;
            AnimCon = pcData;
            Message = msgList.MessageList;
            EventDict = eventDict;
        }    
        public void SetMessageData(RuntimeAnimatorController pcData, MessageListSO msgList,  Dictionary<MessageEventSO,List<Action<ProgramController>>> eventDict,List<ProgramSystems> systems)
        {
            IsSystemOverride = true;
            programSystems = systems;
            RenderOrder = msgList.renderOrder;
            BaseProgram = ProgramType.Message;
            AnimCon = pcData;
            Message = msgList.MessageList;
            EventDict = eventDict;
        }
    }
}