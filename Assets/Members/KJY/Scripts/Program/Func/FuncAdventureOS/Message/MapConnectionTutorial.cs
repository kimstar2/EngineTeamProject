using System;
using System.Collections;
using System.Linq;
using Members.KJY.Scripts.Core.Saving;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message
{
    [RequireComponent(typeof(PlayerMessageRaiser))]
    public sealed class MapConnectionTutorial : MonoBehaviour, IGameSaveFeature
    {
        private const string SaveKey = "tutorial.mapConnection";

        [SerializeField] private ProgramManager programs;
        [SerializeField] private MapEntry map;

        private Coroutine pending;
        private bool shown;

        private void OnEnable() => programs.WindowOpened += HandleWindowOpened;

        private void OnDisable()
        {
            programs.WindowOpened -= HandleWindowOpened;
            if (pending != null) StopCoroutine(pending);
            pending = null;
        }

        private void HandleWindowOpened(ProgramController window)
        {
            if (!shown && pending == null && window.MyEntry == map)
                pending = StartCoroutine(ShowWhenReady(window));
        }

        private IEnumerator ShowWhenReady(ProgramController window)
        {
            yield return null;
            while (window && !window.IsClosing &&
                   (window.IsStateChanging || GameSaveSession.RestoringWindows ||
                    programs.OpenWindows.Any(open => open.MyEntry is MessageEntry { IsPlayer: true })))
                yield return null;

            pending = null;
            if (!window || window.IsClosing) yield break;

            GetComponent<PlayerMessageRaiser>().Raise();
            shown = true;
            GameSaveSession.RequestPuzzleSave();
        }

        public void Capture(GameSaveData save) => save.WriteSection(SaveKey, new TutorialState { shown = shown });

        public void Restore(GameSaveData save) => shown = save.ReadSection<TutorialState>(SaveKey)?.shown ?? false;

        [Serializable]
        private sealed class TutorialState
        {
            public bool shown;
        }
    }
}
