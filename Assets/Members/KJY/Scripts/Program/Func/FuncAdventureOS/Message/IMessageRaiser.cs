using System;
using System.Collections.Generic;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message
{
    public interface IMessageRaiser
    {
        bool TutorialCompleted { get; }
        void RestoreTutorialHandoff(ProgramController program);

        public void Raise(RuntimeAnimatorController data, MessageListSO message, Vector2 pos, List<ProgramSystems> systems,SoundClipSO[] soundClips);
        public void Raise(RuntimeAnimatorController data, MessageListSO message, Vector2 pos, SoundClipSO[] soundClips);

        public void PlayerRaise(MessageListSO message, Vector2 pos, List<ProgramSystems> systems);
        public void PlayerRaise(MessageListSO message, Vector2 pos);
        
        public void RegisterEvent(MessageEventSO eventID, Action<ProgramController> action);
        public void UnRegisterEvent(MessageEventSO eventID, Action<ProgramController> action);

    }
}
