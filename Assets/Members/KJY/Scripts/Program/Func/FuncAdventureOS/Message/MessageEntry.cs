using System;
using System.Linq;
using Members.KJY.Scripts.Core.Saving;
using Members.KJY.Scripts.Program.System;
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

        private MessageListSO _source;
        internal int Line { get; set; }
        internal bool Presented { get; set; }

        internal void Raise(MessageEventSO evt, ProgramController window)
        {
            if (!evt) return;
            if (EventDict.TryGetValue(evt, out var listeners))
                foreach (var listener in listeners) listener(window);
            if (evt.CompletesPuzzle) GameSaveSession.RequestPuzzleSave();
        }

        internal DialogueSave Capture(SaveAssetCatalog assets)
        {
            var saved = new DialogueSave { list = assets.Id(_source), animator = assets.Id(AnimCon),
                voices = SoundClips?.Select(clip => assets.Id(clip)).ToArray(), player = overrideInstanceLimit,
                line = Line, presented = Presented,
                advanceReady = Line < Message.Length && Message[Line].UseAdvanceEvent && Message[Line].AdvanceEvent.CanMoveNext };
            if (IsSystemOverride)
                foreach (var system in programSystems)
                    saved.systems.Add(new SavedSystem { state = system.ProgramState,
                        definition = assets.Id(system.System), hideButton = system.HideButton });
            return saved;
        }

        internal static MessageEntry Restore(DialogueSave saved, SaveAssetCatalog assets,
            Dictionary<MessageEventSO, List<Action<ProgramController>>> listeners)
        {
            var list = assets.Find<MessageListSO>(saved.list);
            if (!list || saved.line < 0 || saved.line >= list.MessageList.Length) return null;
            var result = CreateInstance<MessageEntry>();
            foreach (var system in saved.systems)
            {
                var definition = assets.Find<SystemStateSO>(system.definition);
                if (definition) result.programSystems.Add(new ProgramSystems(system.state, definition, system.hideButton));
            }
            result.Initialize(assets.Find<RuntimeAnimatorController>(saved.animator), list, listeners,
                saved.voices?.Select(assets.Find<SoundClipSO>).Where(clip => clip).ToArray(),
                saved.player, result.programSystems);
            result.Line = saved.line;
            result.Presented = saved.presented;
            var line = result.Message[result.Line];
            if (line.UseAdvanceEvent)
            {
                if (saved.advanceReady) line.AdvanceEvent.On();
                else line.AdvanceEvent.Reset();
            }
            return result;
        }

        internal void Initialize(RuntimeAnimatorController animator, MessageListSO list,
            Dictionary<MessageEventSO, List<Action<ProgramController>>> listeners,
            SoundClipSO[] clips, bool player, List<ProgramSystems> systems)
        {
            _source = list;
            RenderOrder = list.renderOrder;
            BaseProgram = ProgramType.Message;
            AnimCon = animator;
            Message = list.MessageList;
            EventDict = listeners;
            SoundClips = clips;
            overrideInstanceLimit = player;
            onlyOneProgram = player;
            IsSystemOverride = systems is { Count: > 0 };
            if (IsSystemOverride) programSystems = systems;
        }
    }
}
