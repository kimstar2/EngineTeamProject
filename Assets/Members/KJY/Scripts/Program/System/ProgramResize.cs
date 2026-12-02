using Members.KJY.Scripts.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Program.System
{
    [RequireComponent(typeof(Image))]
    public class ProgramResize : ProgramSystemBase, ICanvasRaycastFilter, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private const float EdgeWidth = 15f;
        private Vector2Int _dragDirection;
        private Vector2 _minSize;
        private Vector2 _maxSize;
        private Vector2 _startPointer;
        private Vector2 _startSize;
        private Vector2 _startPosition;
        private int? _pointerId;

        public override void Initialize(ProgramController programCon, ProgramData programData)
        {
            base.Initialize(programCon, programData);
            var entry = programData.Entry;
            var info = programData.ProgramInfo;
            _minSize = entry.GetMinSize(info);
            _maxSize = entry.GetMaxSize(info);
            GetComponent<Image>().enabled = entry.IsSystemButtonVisible(info, ProgramState.Resize)
                && (_minSize.x < _maxSize.x || _minSize.y < _maxSize.y);
        }

        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) =>
            GetDirection(screenPoint, eventCamera) != Vector2Int.zero;

        private Vector2Int GetDirection(Vector2 screenPoint, Camera eventCamera)
        {
            if (ProgramData == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    Rect.Rect, screenPoint, eventCamera, out var point))
                return Vector2Int.zero;

            var bounds = Rect.Rect.rect;
            if (!bounds.Contains(point)) return Vector2Int.zero;
            return new Vector2Int(
                _minSize.x < _maxSize.x ? GetEdge(point.x, bounds.xMin, bounds.xMax) : 0,
                _minSize.y < _maxSize.y ? GetEdge(point.y, bounds.yMin, bounds.yMax) : 0);
        }

        private static int GetEdge(float point, float min, float max)
        {
            float fromMin = point - min;
            float fromMax = max - point;
            if (Mathf.Min(fromMin, fromMax) > EdgeWidth) return 0;
            return fromMin < fromMax ? -1 : 1;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || _pointerId.HasValue ||
                ProgramCon.IsStateChanging || ProgramCon.IsClosing ||
                ProgramCon.SystemStateMachine.CurrentProgramState == ProgramState.Minimized)
                return;

            _dragDirection = GetDirection(eventData.pressPosition, eventData.pressEventCamera);
            if (_dragDirection == Vector2Int.zero || !TryGetPointer(eventData.pressPosition, eventData, out _startPointer)) return;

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
            Vector2 size = _startSize;
            if (_dragDirection.x != 0)
                size.x = Mathf.Clamp(_startSize.x + delta.x * _dragDirection.x, _minSize.x, _maxSize.x);
            if (_dragDirection.y != 0)
                size.y = Mathf.Clamp(_startSize.y + delta.y * _dragDirection.y, _minSize.y, _maxSize.y);

            Vector2 pivotOffset = Rect.Rect.pivot;
            if (_dragDirection.x < 0) pivotOffset.x -= 1f;
            if (_dragDirection.y < 0) pivotOffset.y -= 1f;
            Rect.SetSizeDeltaWithCurrentAnchors(size);
            Rect.SetAnchoredPos(_startPosition + Vector2.Scale(size - _startSize, pivotOffset));
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_pointerId != eventData.pointerId) return;
            if (!ProgramCon.IsStateChanging && !ProgramCon.IsClosing)
                UIUtils.AdjustmentUI(ProgramData.ParentRect.Rect, Rect.Rect); // UI 보정시키는거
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
