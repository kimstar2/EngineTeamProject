using System;
using System.Collections.Generic;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.ServiceLocatorSystem.TimeService;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Core.Saving;
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message;
using UnityEngine;

namespace Members.KJY.Scripts.Core
{
    [DefaultExecutionOrder(-1000)]
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Service Setting")]
        [SerializeField] private ProgramManager programManager;
        [SerializeField] private ApplicationManager applicationManager;
        [SerializeField] private TimeService timeService;
        [SerializeField] private AdvOS_MessageRaiser messageRaiser;
        [SerializeField] private MapManager mapManager;
        [SerializeField] private ScreenManager screenManager;
        [SerializeField] private ProgramAddedManager programAddedManager;

        [Header("Other Setting")]
        [SerializeField] private int startFrameRate = 60;
        [SerializeField] private float startTimeScale = 1f;
        [Header("Save Game")]
        [SerializeField] private bool enableSaving;
        [SerializeField] private MonoBehaviour[] saveFeatures = Array.Empty<MonoBehaviour>();
        [SerializeField, HideInInspector] private SaveAssetCatalog saveAssets = new();
        private GameSaveSession _save;
#if UNITY_EDITOR
        public void BakeSaveAssets()
        {
            if (enableSaving) saveAssets.Bake(gameObject.scene.path);
        }
#endif
        private void Awake()
        {
            ServiceLocator.RegisterService<IProgramManager>(programManager);
            ServiceLocator.RegisterService<IApplicationManager>(applicationManager);
            ServiceLocator.RegisterService<ITimeService>(timeService);
            ServiceLocator.RegisterService<ITickService>(timeService);
            ServiceLocator.RegisterService<IMessageRaiser>(messageRaiser);
            ServiceLocator.RegisterService<IMapManager>(mapManager);
            ServiceLocator.RegisterService<IScreenManager>(screenManager);
            ServiceLocator.RegisterService<IProgramAddedManager>(programAddedManager);
            if (enableSaving)
            {
                saveAssets.Initialize();
                _save = new GameSaveSession(programManager, applicationManager, mapManager, messageRaiser, saveAssets, saveFeatures);
            }
        }

        private void Start()
        {
            timeService.SetTimeScale(startTimeScale);
            Application.targetFrameRate = startFrameRate;
            
            applicationManager.Init();
            if (_save != null) StartCoroutine(_save.Start(applicationManager));
            else applicationManager.MakeDefaults();
            
        }

        private void LateUpdate() => _save?.FlushPuzzleSave();
        private void OnApplicationQuit() => _save?.Save();

#if UNITY_EDITOR
        private const string ResetSaveMenu = "Tools/게임 데이터/저장 데이터 초기화";

        [UnityEditor.MenuItem(ResetSaveMenu, true)]
        private static bool CanResetData() => !UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode;

        [UnityEditor.MenuItem(ResetSaveMenu)]
        private static void ResetData()
        {
            var file = new GameSaveFile(GameSaveFile.DefaultPath);
            if (!file.Exists)
            {
                UnityEditor.EditorUtility.DisplayDialog("게임 데이터 초기화", "초기화할 저장 데이터가 없습니다.", "확인");
                return;
            }
            if (UnityEditor.EditorUtility.DisplayDialog("게임 데이터 초기화",
                    $"게임 진행도와 백업을 삭제할까요?\n{GameSaveFile.DefaultPath}", "초기화", "취소"))
                file.Delete();
        }
#endif

        private void OnDestroy()
        {
            _save?.End();
            ServiceLocator.UnregisterService<IProgramManager>();
            ServiceLocator.UnregisterService<IApplicationManager>();
            ServiceLocator.UnregisterService<ITimeService>();
            ServiceLocator.UnregisterService<ITickService>();
            ServiceLocator.UnregisterService<IMessageRaiser>();
            ServiceLocator.UnregisterService<IMapManager>();
            ServiceLocator.UnregisterService<IScreenManager>();
            ServiceLocator.UnregisterService<IProgramAddedManager>();
        }
    }
}
