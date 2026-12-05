using System.Collections.Generic;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.System;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func
{
    public class FuncSafe : ProgramFunc
    {
        [SerializeField] private SafeDialController dialController;

        private SafeEntry _safeEntry;
        private ProgramSystemBase _closeToken;

        public void SetSafeEntry(SafeEntry entry, IReadOnlyDictionary<ProgramState, ProgramSystemBase> systemDict)
        {
            _safeEntry = entry;

            systemDict.TryGetValue(ProgramState.Closed, out _closeToken);

            if (dialController == null)
                return;

            dialController.SetCodeOverride(entry.Password);
            dialController.OnCorrect -= HandleCorrect;
            dialController.OnCorrect += HandleCorrect;

            if (_closeToken != null)
            {
                _closeToken.OnExecute -= HandleClose;
                _closeToken.OnExecute += HandleClose;
            }
        }

        private void HandleCorrect()
        {
            if (_safeEntry == null)
                return;

            dialController.OnCorrect -= HandleCorrect;
            _closeToken?.ExecuteSystem();
            _safeEntry.Open();
        }

        private void HandleClose(ProgramSystemBase system)
        {
            UnsubscribeEvents();
            _safeEntry?.Close();
        }

        private void UnsubscribeEvents()
        {
            if (dialController != null)
                dialController.OnCorrect -= HandleCorrect;

            if (_closeToken != null)
                _closeToken.OnExecute -= HandleClose;
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }
    }
}
