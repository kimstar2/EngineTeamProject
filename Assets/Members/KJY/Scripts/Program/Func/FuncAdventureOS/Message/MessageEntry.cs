using System;
using Members.KJY.Scripts.Core.Saving;
using System.Collections.Generic;
using _TevLib.SoundSystem.Runtime;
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
        internal bool IsPlayer { get; private set; }

        internal void Raise(MessageEventSO evt, ProgramController window)
        {
            if (!evt) return;
            if (EventDict.TryGetValue(evt, out var listeners))
                foreach (var listener in listeners) listener(window);
            if (evt.CompletesPuzzle) GameSaveSession.RequestPuzzleSave();
        }

        internal void Initialize(RuntimeAnimatorController animator, MessageListSO list,
            Dictionary<MessageEventSO, List<Action<ProgramController>>> listeners,
            SoundClipSO[] clips, bool player, List<ProgramSystems> systems)
        {
            RenderOrder = list.renderOrder;
            BaseProgram = ProgramType.Message;
            AnimCon = animator;
            Message = list.MessageList;
            EventDict = listeners;
            SoundClips = clips;
            IsPlayer = player;
            overrideInstanceLimit = player;
            onlyOneProgram = player;
            IsSystemOverride = systems is { Count: > 0 };
            if (IsSystemOverride) programSystems = systems;
        }
    }
}
