using System.Collections.Generic;
using _TevLib.ServiceLocatorSystem;
using Members.JJW._01.Code;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message;
using Members.KJY.Scripts.Program.System;
using NaughtyAttributes;
using UnityEngine;
using Members.KJY.Scripts.Core.Saving;
using NotImplementedException = System.NotImplementedException;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS
{
    public class FuncAdventureOS : ProgramFunc, IWindowSaveFeature
    {
        [Header("AdventureOS Life Cycle")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private FuncAdvOS_Intro intro;
        [SerializeField] private FuncAdvOS_Start start;

        [field:Header("In Game")] 
        [field:SerializeField] public FuncMapWindow FuncMapWindow { get; private set; }
        [SerializeField] private MessageListSO startMessage;
        [SerializeField] private List<ProgramSystems> overrideSystems;
        private IMessageRaiser _messageRaiser;
        private IMapManager _mapManager;
        private ProgramSystemBase _closeToken;
        private bool _gameStarted;
        public void CaptureWindow(SavedWindow state, SaveAssetCatalog assets) => state.adventureStarted = _gameStarted;

        public void RestoreWindow(SavedWindow state, SaveAssetCatalog assets)
        {
            if (!state.adventureStarted || _messageRaiser.TutorialCompleted) return;
            intro.StopIntro();
            intro.gameObject.SetActive(false);
            start.EnterImmediately();
            _gameStarted = true;
        }

        public override bool CanClose => _messageRaiser.TutorialCompleted || !_gameStarted;

        public override void Init()
        {
            base.Init();
            _messageRaiser = ServiceLocator.GetService<IMessageRaiser>();
            _mapManager = ServiceLocator.GetService<IMapManager>();
            if (_messageRaiser.TutorialCompleted)
            {
                intro.gameObject.SetActive(false);
                start.EnterImmediately();
                _messageRaiser.RestoreTutorialHandoff(FuncMapWindow.PC);
                return;
            }

            intro.StartIntro();
            start.Init();
            start.OnEndFade += HandleEndFade;
        }

        public void SetCloseToken(ProgramSystemBase closeToken)
        {
            _closeToken = closeToken;
        }

        public void UseCloseToken()
        {
            _closeToken.ExecuteSystem();
        }
        
        public void BeginMapMusic() => _mapManager?.BeginMapMusic();

        private void OnDestroy()
        {
            start.OnEndFade -= HandleEndFade;
            _mapManager?.EndMapMusic();
        }

        private void HandleEndFade()
        {
            _gameStarted = true;
            _messageRaiser.PlayerRaise(startMessage, new Vector2(-950f,-320f), overrideSystems);
        }
    }
}
