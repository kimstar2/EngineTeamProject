using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Func.FuncFileExplorer;
using Members.KJY.Scripts.Program.System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Utils
{
    [RequireComponent(typeof(InputSystemUIInputModule))]
    public sealed class DesktopCursor : MonoBehaviour
    {
        [SerializeField] private Texture2D arrow, link, move, grab, text, unavailable;
        [SerializeField] private Texture2D horizontal, vertical, diagonalDown, diagonalUp;

        private InputSystemUIInputModule _input;
        private Texture2D _current;
        private GameObject _hit;
        private Selectable _control;
        private FilePath _path;
        private ProgramResize _resize, _pressedResize;
        private ProgramDragger _title, _pressedTitle;
        private bool _clickable;

        private void Awake() => _input = GetComponent<InputSystemUIInputModule>();

        private void LateUpdate()
        {
            var mouse = Mouse.current;
            if (mouse == null || !_input.isActiveAndEnabled || !UnityEngine.Application.isFocused)
                return;

            var hit = _input.GetLastRaycastResult(mouse.deviceId);
            if (!ReferenceEquals(hit.gameObject, _hit))
                CacheTarget(hit.gameObject);

            if (mouse.leftButton.wasPressedThisFrame)
            {
                _pressedResize = _resize;
                _pressedTitle = _title;
            }
            if (!mouse.leftButton.isPressed)
            {
                _pressedResize = null;
                _pressedTitle = null;
            }
            if (_pressedResize && _pressedResize.ActiveDirection != Vector2Int.zero)
                Apply(ResizeCursor(_pressedResize.ActiveDirection));
            else if (_pressedTitle && _pressedTitle.isActiveAndEnabled && _pressedTitle.IsDragging)
                Apply(grab);
            else
                Apply(HoverCursor(hit, mouse.position.ReadValue()));
        }

        private void CacheTarget(GameObject hit)
        {
            _hit = hit;
            _control = null;
            _path = null;
            _resize = null;
            _title = null;
            _clickable = false;
            for (var node = hit ? hit.transform : null; node; node = node.parent)
            {
                // The window root also handles presses, solely to bring the window forward.
                if (node.TryGetComponent<ProgramController>(out _)) return;
                if (node.TryGetComponent(out _control) || node.TryGetComponent(out _resize) ||
                    node.TryGetComponent(out _title) || node.TryGetComponent(out _path))
                    return;

                if (ExecuteEvents.CanHandleEvent<IPointerClickHandler>(node.gameObject) ||
                    node.TryGetComponent<PointerEvent>(out var pointer) && pointer.isActiveAndEnabled && pointer.HandlesPress ||
                    node.TryGetComponent<RLPointerEvent>(out var buttons) && buttons.isActiveAndEnabled && buttons.HandlesPress)
                {
                    _clickable = true;
                    return;
                }
            }
        }

        private Texture2D HoverCursor(RaycastResult hit, Vector2 position)
        {
            if (!_hit) return arrow;
            if (_control)
            {
                if (!_control.isActiveAndEnabled || !_control.IsInteractable()) return unavailable;
                if (_control is TMP_InputField tmp) return tmp.readOnly ? arrow : text;
                if (_control is InputField field) return field.readOnly ? arrow : text;
                return link;
            }
            if (_resize && _resize.isActiveAndEnabled)
                return ResizeCursor(_resize.GetDirection(position, hit.module.eventCamera));
            if (_title && _title.isActiveAndEnabled) return move;
            return _clickable || (_path && _path.isActiveAndEnabled && _path.CanClick) ? link : arrow;
        }

        private Texture2D ResizeCursor(Vector2Int direction)
        {
            if (direction == Vector2Int.zero) return arrow;
            if (direction.x == 0) return vertical;
            if (direction.y == 0) return horizontal;
            return direction.x == direction.y ? diagonalUp : diagonalDown;
        }

        private void Apply(Texture2D texture)
        {
            if (_current == texture) return;
            _current = texture;
            var hotspot = new Vector2(15, 15);
            if (texture == arrow) hotspot = new Vector2(10, 6);
            else if (texture == link) hotspot = new Vector2(13, 5);
            Cursor.SetCursor(texture, hotspot, CursorMode.Auto);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) ResetCursor();
        }

        private void OnDisable() => ResetCursor();

        private void ResetCursor()
        {
            _pressedResize = null;
            _pressedTitle = null;
            _current = null;
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
    }
}
