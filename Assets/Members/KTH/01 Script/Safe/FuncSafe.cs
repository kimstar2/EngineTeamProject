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

        public override void Init()
        {
            transform.SetAsFirstSibling();
        }

        public void SetSafeEntry(SafeEntry entry, IReadOnlyDictionary<ProgramState, ProgramSystemBase> systemDict)
        {
            _safeEntry = entry;

            systemDict.TryGetValue(ProgramState.Closed, out _closeToken);

            if (dialController == null)
                return;

            dialController.OnCorrect += HandleCorrect;

            if (_closeToken != null)
                _closeToken.OnExecute += HandleClose;
        }

        private void HandleCorrect()
        {
            if (_safeEntry == null)
                return;

            _safeEntry.Open();
            _closeToken?.ExecuteSystem();
        }

        private void HandleClose(ProgramSystemBase system)
        {
            if (dialController != null)
                dialController.OnCorrect -= HandleCorrect;

            if (_closeToken != null)
                _closeToken.OnExecute -= HandleClose;

            _safeEntry?.Close();
        }

        private void OnDestroy()
        {
            if (dialController != null)
                dialController.OnCorrect -= HandleCorrect;

            if (_closeToken != null)
                _closeToken.OnExecute -= HandleClose;
        }
    }
}
