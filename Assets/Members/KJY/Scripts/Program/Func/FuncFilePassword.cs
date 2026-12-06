using System;
using System.Collections.Generic;
using _TevLib.CoreLib.EventSystem;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.Error;
using Members.KJY.Scripts.Program.System;
using Members.KJY.Scripts.Utils.Mono;
using UnityEngine;
using Members.KJY.Scripts.Core.Saving;
using UnityEngine.Events;
using NotImplementedException = System.NotImplementedException;

namespace Members.KJY.Scripts.Program.Func
{
    public class FuncFilePassword : ProgramFunc, IWindowSaveFeature
    {
        [SerializeField] private ErrorSender errorSender;
        [SerializeField] private MonoInputField inputField;
        [SerializeField] private UnityEvent onFailEvent;
        [SerializeField] private UnityEvent onSuccessEvent;
        private FilePasswordEntry _filePasswordEntry;
        private ProgramSystemBase _closeToken;
        private ProgramSystemBase _enableToken;
        
        public void CaptureWindow(SavedWindow state, SaveAssetCatalog assets) => state.context = inputField.InputField.text;
        public void RestoreWindow(SavedWindow state, SaveAssetCatalog assets) => inputField.InputField.SetTextWithoutNotify(state.context ?? "");

        public void SetPasswordEntry(FilePasswordEntry entry, IReadOnlyDictionary<ProgramState, ProgramSystemBase> systemDict)
        {
            _filePasswordEntry = entry;

            if (systemDict.TryGetValue(ProgramState.Closed, out _closeToken))
                _closeToken.OnExecute += HandleClose;

            if (systemDict.TryGetValue(ProgramState.Enabled, out _enableToken))
                _filePasswordEntry.OnEnable += HandleEnable;

            inputField.InputField.onSubmit.AddListener(HandleCheckPassword);
        }

        private void HandleCheckPassword(string password)
        {
            if (_filePasswordEntry.CheckPassword(password))
            {
                onSuccessEvent?.Invoke();
                _filePasswordEntry.Open();
                _closeToken?.ExecuteSystem();
                GameSaveSession.RequestPuzzleSave();
            }
            else
            {
                onFailEvent?.Invoke();
                inputField.InputField.text = "";
                errorSender.Error("비밀번호가 틀렸습니다.",_filePasswordEntry.RenderOrder);
            }
        }

        private void HandleEnable()
        {
            _enableToken.ExecuteSystem();
        }
        
        private void HandleClose(ProgramSystemBase _)
        {
            inputField.InputField.onSubmit.RemoveListener(HandleCheckPassword);
            _filePasswordEntry.OnEnable -= HandleEnable;
            _closeToken.OnExecute -= HandleClose;
            _filePasswordEntry.Close();
        }
    }
}
