using System;
using System.Collections;
using System.Collections.Generic;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Login;
using Members.KJY.Scripts.MainTitle;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message;
using Members.KJY.Scripts.Utils;
using UnityEngine;

namespace Members.KJY.Scripts.Core.Saving
{
    internal sealed class GameSaveSession
    {
        private static GameSaveSession active;
        internal static void RequestPuzzleSave()
        {
            if (active != null && active.ready && active.writable)
                active.puzzleSavePending = true;
        }

        internal static void SaveBeforeLeaving() => active?.Save();
        internal void End()
        {
            if (active != this) return;
            active = null;
            RestoringWindows = false;
        }
        private static bool newGame;
        private static GameSaveFile selectedFile;
        private static GameSaveData selectedData;
        internal static bool RestoringWindows { get; private set; }
        private readonly GameSaveFile file;
        private readonly GameSaveData data;
        private readonly MapManager maps;
        private readonly SaveAssetCatalog assets;
        private readonly AdvOS_MessageRaiser tutorial;
        private readonly DesktopSave desktop;
        private readonly List<IGameSaveFeature> features = new();
        private readonly bool continuing;
        private readonly bool writable;
        private bool ready;
        private bool puzzleSavePending;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlay()
        {
            active = null;
            ResetSelection();
        }

        private static void ResetSelection()
        {
            newGame = false;
            selectedData = null;
            selectedFile = null;
            RestoringWindows = false;
        }

        internal static void SelectNew()
        {
            ResetSelection();
            newGame = true;
        }

        internal static bool SelectContinue()
        {
            var candidate = new GameSaveFile(GameSaveFile.DefaultPath);
            if (!candidate.TryLoad(out var saved)) return false;
            selectedData = saved;
            selectedFile = candidate;
            newGame = false;
            return true;
        }

        internal GameSaveSession(ProgramManager programs, ApplicationManager apps, MapManager maps,
            AdvOS_MessageRaiser tutorial, SaveAssetCatalog assets, MonoBehaviour[] providers)
        {
            active = this;
            this.assets = assets;
            this.maps = maps;
            this.tutorial = tutorial;
            desktop = new DesktopSave(apps, programs, assets);
            foreach (var provider in providers)
            {
                if (provider is IGameSaveFeature feature) features.Add(feature);
                else Debug.LogError("저장 기능 컴포넌트가 IGameSaveFeature를 구현해야 합니다.", provider);
            }
            file = selectedFile ?? new GameSaveFile(GameSaveFile.DefaultPath);
            var loaded = selectedData;
            // Opening the game scene directly in the editor uses the same resume path as the title.
            continuing = loaded != null || (!newGame && file.TryLoad(out loaded));
            writable = continuing || newGame || !file.Exists;
            data = loaded ?? new GameSaveData { version = GameSaveFile.Version };
            ResetSelection();
            RestoringWindows = continuing;
            FileEntryState.StartSession();
            if (continuing) FileEntryState.Current.Restore(data, assets);
            tutorial.RestoreCompletion(continuing && data.tutorialCompleted);
        }

        internal IEnumerator Start(ApplicationManager apps)
        {
            try
            {
                apps.MakeDefaults();
                if (continuing)
                {
                    foreach (var feature in features) feature.Restore(data);
                    maps.Restore(data, assets);
                    if (data.windows.Count > 0)
                    {
                        var login = UnityEngine.Object.FindAnyObjectByType<LoginUI>(FindObjectsInactive.Include);
                        yield return null;
                        while ((RenderManager.Inst && RenderManager.Inst.IsCoveringDesktop) ||
                               (login && login.isActiveAndEnabled))
                            yield return null;
                    }
                    foreach (var frame in desktop.Restore(data)) yield return frame;
                }
                ready = true;
            }
            finally { if (active == this) RestoringWindows = false; }
        }

        internal void FlushPuzzleSave()
        {
            if (puzzleSavePending && WaitSequencer.RunningCount == 0) Save();
        }

        internal void Save()
        {
            if (!ready || !writable) return;
            puzzleSavePending = false;
            try
            {
                desktop.Capture(data);
                data.tutorialCompleted = tutorial.TutorialCompleted;
                FileEntryState.Current.Capture(data, assets);
                maps.Capture(data, assets);
                foreach (var feature in features) feature.Capture(data);
                file.Write(data);
            }
            catch (Exception e)
            {
                Debug.LogError($"게임 진행 저장 실패: {e}");
            }
        }
    }
}
