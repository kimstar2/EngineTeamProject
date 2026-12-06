using System.Collections.Generic;
using System.Linq;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message;
using Members.KJY.Scripts.Program.Func.FuncFileExplorer;
using UnityEngine;

namespace Members.KJY.Scripts.Core.Saving
{
    // Some windows are created with runtime entries containing callbacks. Restore their source
    // assets or their actual opener so confirming a resumed puzzle reaches the original receiver.
    internal sealed class RuntimeWindowSave
    {
        private readonly SaveAssetCatalog assets;
        private readonly MapManager maps;
        private readonly AdvOS_MessageRaiser messages;

        public RuntimeWindowSave(SaveAssetCatalog assets, MapManager maps, AdvOS_MessageRaiser messages)
        {
            this.assets = assets;
            this.maps = maps;
            this.messages = messages;
        }

        public bool Capture(ProgramEntry entry, SavedWindow state, List<ProgramController> windows)
        {
            state.layer = entry.RenderOrder;
            switch (entry)
            {
                case MessageEntry message:
                    state.kind = WindowKind.Dialogue;
                    state.dialogue = message.Capture(assets);
                    return state.dialogue.list != null;
                case FilePasswordEntry password when password.Source:
                    state.kind = WindowKind.Password;
                    state.target = assets.Id(password.Target);
                    state.ownerWindow = windows.IndexOf(password.Source.GetComponentInParent<ProgramController>());
                    return state.target != null;
                case SafeEntry safe:
                    state.kind = WindowKind.Safe;
                    foreach (var pair in maps.MapDict)
                    {
                        var binding = pair.Value.BindingFor(safe);
                        if (binding == null) continue;
                        state.context = assets.Id(pair.Key);
                        state.target = binding.Id;
                        return state.context != null;
                    }
                    return false;
                case ErrorEntry error:
                    state.kind = WindowKind.Error;
                    state.context = error.ErrorMessage;
                    return true;
                case FilePropEntry property:
                    state.kind = WindowKind.Properties;
                    state.target = assets.Id(property.FilePropEvent.SendingEntry);
                    state.context = property.FilePropEvent.Path;
                    return state.target != null;
                default:
                    return false;
            }
        }

        public ProgramEntry Resolve(SavedWindow state)
        {
            switch (state.kind)
            {
                case WindowKind.Application:
                    return assets.Find<ProgramEntry>(state.entry);
                case WindowKind.Dialogue:
                    return messages.RestoreDialogue(state.dialogue, assets);
                case WindowKind.Safe:
                    var map = assets.Find<MapEntry>(state.context);
                    return map ? maps.GetOrCreate(map).BindingFor(state.target)?.Safe : null;
                case WindowKind.Properties:
                    var target = assets.Find<ProgramEntry>(state.target);
                    if (!target) return null;
                    var contents = target is FileEntry folder ? FileEntryState.Current.GetAllEntries(folder).ToArray() : null;
                    var property = ScriptableObject.CreateInstance<FilePropEntry>();
                    property.SetFileProp(new OnSelectedFileProperty(target, contents, state.context));
                    return property;
                case WindowKind.Error:
                    var error = ScriptableObject.CreateInstance<ErrorEntry>();
                    error.SetErrorMessage(state.context, state.layer);
                    return error;
                default:
                    return null;
            }
        }

        public ProgramController OpenPassword(SavedWindow state, ProgramController[] restored,
            ApplicationManager apps, ProgramManager programs)
        {
            var target = assets.Find<ProgramEntry>(state.target);
            if (!target || !target.IsLocked) return null;
            AbstractOpener opener = null;
            if (state.ownerWindow < 0) opener = apps.OpenerFor(target);
            else if (state.ownerWindow < restored.Length && restored[state.ownerWindow])
                opener = restored[state.ownerWindow].FuncList.OfType<FuncFileExplorer>().FirstOrDefault()?.OpenerFor(target);
            if (!opener) return null;
            opener.OpenProgram();
            return programs.OpenWindows.FirstOrDefault(w => w.MyEntry is FilePasswordEntry prompt && prompt.Source == opener);
        }
    }
}
