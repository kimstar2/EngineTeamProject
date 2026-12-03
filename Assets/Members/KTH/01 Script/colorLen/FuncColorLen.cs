
using System.Collections.Generic;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.System;
using UnityEngine;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Program.Func.FuncColorLens
{
    public class FuncColorLens : ProgramFunc
    {
        private DefaultEntry _entry;
        private IReadOnlyDictionary<ProgramState, ProgramSystemBase> _systemDict;

        private ColorLens _colorLens;
        private Image _lensImage;
        private ProgramSystemBase _closeToken;

        public void SetColorLensEntry(DefaultEntry entry, IReadOnlyDictionary<ProgramState, ProgramSystemBase> systemDict)
        {
            _entry = entry;
            _systemDict = systemDict;
        }

        public override void Init()
        {
            if (_entry == null || _systemDict == null)
                return;

            if (!_systemDict.TryGetValue(ProgramState.Closed, out _closeToken))
                return;

            _colorLens = FindAnyObjectByType<ColorLens>();

            if (_colorLens == null)
                return;

            _lensImage = _colorLens.GetComponent<Image>();

            if (_lensImage == null)
                return;

            _closeToken.OnExecute += HandleClose;

            _lensImage.enabled = true;
        }

        private void HandleClose(ProgramSystemBase system)
        {
            if (_closeToken != null)
                _closeToken.OnExecute -= HandleClose;

            if (_lensImage != null)
                _lensImage.enabled = false;
        }

        private void OnDestroy()
        {
            if (_closeToken != null)
                _closeToken.OnExecute -= HandleClose;

            if (_lensImage != null)
                _lensImage.enabled = false;
        }
    }
}
dd