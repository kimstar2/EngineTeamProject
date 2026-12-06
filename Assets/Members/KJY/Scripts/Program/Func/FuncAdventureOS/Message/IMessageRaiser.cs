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

        void Raise(RuntimeAnimatorController data, MessageListSO message, Vector2 pos,
            SoundClipSO[] soundClips, List<ProgramSystems> systems = null);
        void PlayerRaise(MessageListSO message, Vector2 pos, List<ProgramSystems> systems = null);

        public void RegisterEvent(MessageEventSO eventID, Action<ProgramController> action);
        public void UnRegisterEvent(MessageEventSO eventID, Action<ProgramController> action);

    }
}
