using System;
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
        private Vector2 _minSize;
        private Vector2 _maxSize;
        private Vector2 _startPointer;
        private Vector2 _startPosition;
        private int? _pointerId;
        private int _lastResizeFrame = -1;

        private Vector2 _dragMaxSize;

        public event Action OnBeginDragEvent;
        public Vector2Int DragDirection { get; private set; }
        public Vector2 StartSize { get; private set; }
        public bool ResizedThisFrame => _lastResizeFrame == Time.frameCount;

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

            DragDirection = GetDirection(eventData.pressPosition, eventData.pressEventCamera);
            if (DragDirection == Vector2Int.zero || !TryGetPointer(eventData.pressPosition, eventData, out _startPointer)) return;
            ProgramCon.ChangeState(SystemInvoker.ProgramController, ProgramState.Enabled);
            StartSize = Rect.Rect.rect.size;
            _startPosition = Rect.Rect.anchoredPosition;
            _pointerId = eventData.pointerId;

            ProgramCon.ChangeState(SystemInvoker.ProgramController, ProgramState.Resize);

            _dragMaxSize = _maxSize;
            OnBeginDragEvent?.Invoke();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_pointerId != eventData.pointerId || ProgramCon.IsStateChanging || ProgramCon.IsClosing ||
                !TryGetPointer(eventData.position, eventData, out Vector2 pointer)) return;

            Vector2 delta = pointer - _startPointer;
            Vector2 size = StartSize;
            Vector2 minSize = Vector2.Min(_minSize, _dragMaxSize);
            if (DragDirection.x != 0)
                size.x = Mathf.Clamp(StartSize.x + delta.x * DragDirection.x, minSize.x, _dragMaxSize.x);
            if (DragDirection.y != 0)
                size.y = Mathf.Clamp(StartSize.y + delta.y * DragDirection.y, minSize.y, _dragMaxSize.y);

            Vector2 pivotOffset = Rect.Rect.pivot;
            if (DragDirection.x < 0) pivotOffset.x -= 1f;
            if (DragDirection.y < 0) pivotOffset.y -= 1f;
            Rect.SetSizeDeltaWithCurrentAnchors(size);
            Rect.SetAnchoredPos(_startPosition + Vector2.Scale(size - StartSize, pivotOffset));
            _lastResizeFrame = Time.frameCount;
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

        public void LimitDragSize(Vector2 limit)
        {
            _dragMaxSize = Vector2.Min(_dragMaxSize, limit);
        }
    }
}
