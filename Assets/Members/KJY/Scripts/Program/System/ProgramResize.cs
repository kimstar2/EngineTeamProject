using Members.KJY.Scripts.Utils;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Members.KJY.Scripts.Program.System
{
    public class ProgramResize : ProgramSystemBase, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private Vector2 _minSize;
        private Vector2 _maxSize;
        private Vector2 _startPointer;
        private Vector2 _startSize;
        private Vector2 _startPosition;
        private int? _pointerId;

        public override void Initialize(ProgramController programCon, ProgramData programData)
        {
            base.Initialize(programCon, programData);
            transform.SetParent(programCon.BottomBar.transform);

            var entry = programData.Entry;
            var info = programData.ProgramInfo;
            _minSize = entry.GetMinSize(info);
            _maxSize = entry.GetMaxSize(info);
            bool canResize = _minSize.x < _maxSize.x || _minSize.y < _maxSize.y;

            bool visible = canResize && entry.IsSystemButtonVisible(info, ProgramState.Resize);
            if (visible)
                programCon.BottomBar.gameObject.SetActive(true);
            
            gameObject.SetActive(visible);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || _pointerId.HasValue ||
                ProgramCon.IsStateChanging || ProgramCon.IsClosing ||
                ProgramCon.SystemStateMachine.CurrentProgramState == ProgramState.Minimized)
                return;

            if (!TryGetPointer(eventData.pressPosition, eventData, out _startPointer)) return;

            ProgramCon.ChangeState(SystemInvoker.ProgramController, ProgramState.Enabled);
            _startSize = Rect.Rect.rect.size;
            _startPosition = Rect.Rect.anchoredPosition;
            _pointerId = eventData.pointerId;
            ProgramCon.ChangeState(SystemInvoker.ProgramController, ProgramState.Resize);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_pointerId != eventData.pointerId || ProgramCon.IsStateChanging || ProgramCon.IsClosing ||
                !TryGetPointer(eventData.position, eventData, out Vector2 pointer)) return;

            Vector2 delta = pointer - _startPointer;
            var size = new Vector2(
                Mathf.Clamp(_startSize.x + delta.x, _minSize.x, _maxSize.x),
                Mathf.Clamp(_startSize.y - delta.y, _minSize.y, _maxSize.y));

            Vector2 pivotOffset = Rect.Rect.pivot - Vector2.up;
            Rect.SetSizeDeltaWithCurrentAnchors(size);
            Rect.SetAnchoredPos(_startPosition + Vector2.Scale(size - _startSize, pivotOffset));
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_pointerId != eventData.pointerId) return;
            if (!ProgramCon.IsStateChanging && !ProgramCon.IsClosing)
                UIUtils.AdjustmentUI(ProgramData.ParentRect.Rect, Rect.Rect);
            EndGesture();
        }

        private bool TryGetPointer(Vector2 position, PointerEventData eventData, out Vector2 pointer) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                ProgramData.ParentRect.Rect, position, eventData.pressEventCamera, out pointer);

        private void OnDisable() => EndGesture();

        private void EndGesture()
        {
            if (!_pointerId.HasValue) return;
            _pointerId = null;
            ExitSystem();
        }
    }
}
