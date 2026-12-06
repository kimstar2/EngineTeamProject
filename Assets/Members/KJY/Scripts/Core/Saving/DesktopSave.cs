using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Members.JJW._01.Code;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.ApplicationSystem;
using Members.KJY.Scripts.Program.Func.FuncAdventureOS;
using Members.KJY.Scripts.Program.Func.FuncFileExplorer;
using Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message;
using Members.KJY.Scripts.Utils;
using UnityEngine;

namespace Members.KJY.Scripts.Core.Saving
{
    internal sealed class DesktopSave
    {
        private readonly ApplicationManager apps;
        private readonly ProgramManager programs;
        private readonly SaveAssetCatalog assets;

        private readonly RuntimeWindowSave runtime;
        public DesktopSave(ApplicationManager apps, ProgramManager programs, SaveAssetCatalog assets,
            MapManager maps, AdvOS_MessageRaiser messages)
        {
            this.apps = apps;
            this.programs = programs;
            this.assets = assets;
            runtime = new RuntimeWindowSave(assets, maps, messages);
        }

        private static FuncMapWindow Map(ProgramController window)
        {
            foreach (var func in window.FuncList)
            {
                if (func is FuncMapWindow map) return map;
                if (func is FuncAdventureOS adventure) return adventure.FuncMapWindow;
            }
            return null;
        }

        public void Capture(GameSaveData data)
        {
            var open = programs.OpenWindows.Where(w => w && !w.IsClosing)
                .OrderBy(w => w.ProgramBar.GameObject.transform.GetSiblingIndex()).ToList();
            var windows = new List<SavedWindow>(open.Count);
            var maps = new List<MapWindowSnapJJW>();
            var savedIndices = new int[open.Count];
            for (int i = 0; i < open.Count; i++)
            {
                var window = open[i];
                string entry = assets.Id(window.MyEntry);
                var info = window.SystemStateMachine.ProgramData.ProgramInfo;
                var state = new SavedWindow { entry = entry, info = assets.Id(info.Definition ? info.Definition : info),
                    clonedInfo = info.Definition,
                    minimized = window.SystemStateMachine.CurrentProgramState == ProgramState.Minimized,
                    order = window.ProgramParent.GetSiblingIndex(), focused = programs.FocusedWindow == window };
                if (entry == null && !runtime.Capture(window.MyEntry, state, open))
                {
                    // An unregistered transient window has no restore index.
                    savedIndices[i] = open.Count;
                    continue;
                }
                savedIndices[i] = windows.Count;
                state.desktopSize = window.SystemStateMachine.ProgramData.ParentRect.Rect.rect.size;
                var rect = window.ProgramRect.Rect;
                bool useTarget = state.minimized || window.IsStateChanging;
                state.position = useTarget ? window.LastPosition : rect.anchoredPosition;
                state.size = useTarget ? window.LastSize : rect.rect.size;
                var map = Map(window);
                if (map) map.CaptureView(state);
                maps.Add(map ? map.Snap : null);
                foreach (var func in window.FuncList)
                    if (func is IWindowSaveFeature feature) feature.CaptureWindow(state, assets);
                windows.Add(state);
            }
            for (int i = 0; i < maps.Count; i++)
                if (maps[i]) maps[i].CaptureLinks(i, maps, windows[i].links);
            foreach (var state in windows)
                if (state.kind == WindowKind.Password && state.ownerWindow >= 0)
                    state.ownerWindow = savedIndices[state.ownerWindow];
            data.windows = windows;
            data.desktopFolders = apps.DesktopFolders.Select(folder => assets.Id(folder)).Where(id => id != null).ToList();
        }

        private ProgramController OpenWindow(SavedWindow state, ProgramController[] restored)
        {
            if (state.kind == WindowKind.Password) return runtime.OpenPassword(state, restored, apps, programs);
            var entry = runtime.Resolve(state);
            if (!entry) return null;
            var info = assets.Find<ProgramInfoSO>(state.info);
            if (entry is FileEntry folder)
                info = apps.OpenerFor(folder)?.Info ?? apps.CreateFolderProgram(folder);
            else
            {
                if (!info && !apps.ProgramDict.TryGetValue(entry.BaseProgram, out info)) return null;
                if (state.clonedInfo)
                {
                    var opener = apps.OpenerFor(entry);
                    if (!opener)
                        opener = restored.Where(w => w).SelectMany(w => w.FuncList).OfType<FuncFileExplorer>()
                            .Select(explorer => explorer.OpenerFor(entry)).OfType<ApplicationOpener>().FirstOrDefault();
                    info = opener && opener.Info.Definition == info ? opener.Info : info.Copy();
                }
            }
            return programs.MakeChain(info, entry);
        }

        public void Restore(GameSaveData data)
        {
            foreach (var id in data.desktopFolders ?? new List<string>())
                if (assets.Find<FileEntry>(id) is FileEntry folder) apps.MakeFile(folder);

            var restored = new ProgramController[data.windows.Count];
            // A password window needs its explorer and its current folder to exist first.
            foreach (int i in Enumerable.Range(0, restored.Length).OrderBy(i => data.windows[i].kind == WindowKind.Password))
            {
                var state = data.windows[i];
                var window = OpenWindow(state, restored);
                if (!window) continue;
                restored[i] = window;
                window.ProgramTween?.Complete();
                window.ProgramRect.SetSizeDeltaWithCurrentAnchors(state.size);
                window.ProgramRect.SetAnchoredPos(state.position);
                var parent = window.SystemStateMachine.ProgramData.ParentRect.Rect;
                if (state.desktopSize != Vector2.zero && parent.rect.size != state.desktopSize)
                    UIUtils.AdjustmentUI(parent, window.ProgramRect.Rect);
                window.SetLastPosition(window.ProgramRect.Rect.anchoredPosition);
                window.SetLastSize(state.size);
                var map = Map(window);
                if (map) map.RestoreView(state);
                foreach (var func in window.FuncList)
                    if (func is IWindowSaveFeature feature) feature.RestoreWindow(state, assets);
                if (state.minimized)
                {
                    window.ChangeState(SystemInvoker.ProgramManager, ProgramState.Minimized);
                    window.ProgramTween?.Complete();
                }
            }
            foreach (int index in Enumerable.Range(0, restored.Length).OrderBy(i => data.windows[i].order))
            {
                var window = restored[index];
                if (!window) continue;
                window.ProgramParent.SetAsLastSibling();
                if (data.windows[index].focused && !data.windows[index].minimized)
                    window.ChangeState(SystemInvoker.ProgramManager, ProgramState.Enabled);
            }
            for (int i = 0; i < restored.Length; i++)
                if (restored[i]) restored[i].ProgramBar.GameObject.transform.SetAsLastSibling();
            Canvas.ForceUpdateCanvases();
            for (int i = 0; i < restored.Length; i++)
            {
                if (!restored[i] || data.windows[i].links == null) continue;
                var source = Map(restored[i]);
                if (!source || !source.Snap) continue;
                foreach (var link in data.windows[i].links)
                {
                    if (link.other <= i || link.other >= restored.Length || !restored[link.other]) continue;
                    var destination = Map(restored[link.other]);
                    if (destination && destination.Snap) source.Snap.RestoreLink(link, destination.Snap);
                }
            }
        }
    }
}
