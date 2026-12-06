using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.Func;
using Members.KJY.Scripts.Program.System;
using Members.KJY.Scripts.World;
using UnityEngine;
using UnityEngine.UI;

namespace Members.JJW._01.Code
{
    public class FuncMapWindow : ProgramFunc
    {
        [SerializeField] private RawImage mapView;
        [SerializeField, Min(1f)] private float uiUnitsPerWorldUnit = 100f;

        public ProgramController PC { get; private set; }
        internal MapWindowSnapJJW Snap { get; private set; }
        public int RoadCount => _worldMap?.Loads?.Length ?? 0;


        private WorldMap _worldMap;
        private MapEntry _entry;
        private IMapManager _mapManager;
        private PlayerWindowBoundsJJW _playerBounds;
        private RectTransform _viewport;
        private Rect _mapArea;
        private ProgramResize _resize;
        private bool _useDragPivot;
        private bool _displayingMap;
        private Camera UICamera => mapView.canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null : mapView.canvas.rootCanvas.worldCamera;

        private void OnEnable()
        {
            mapView.onCullStateChanged.AddListener(OnMapCulled);
            OnMapCulled(mapView.canvasRenderer.cull);
        }

        private void OnDisable()
        {
            mapView.onCullStateChanged.RemoveListener(OnMapCulled);
            OnMapCulled(true);
        }

        private void OnMapCulled(bool culled)
        {
            bool displaying = !culled && _viewport != null;
            if (displaying == _displayingMap) return;
            _displayingMap = displaying;
            if (_worldMap != null) _worldMap.SetWindowVisible(displaying);
        }

        private void OnDestroy()
        {
            if (_resize != null) _resize.ConstrainDrag -= ConstrainMaskResize;
        }

        public void MakeWorldMap(MapEntry entry, ProgramController pc)
        {
            OnMapCulled(true);
            _entry = entry;
            _viewport = null;
            PC = pc;
            _mapManager = ServiceLocator.GetService<IMapManager>();
            _worldMap = _mapManager.GetOrCreate(entry);

            if (_resize != null) _resize.ConstrainDrag -= ConstrainMaskResize;
            pc.ProgramReadonlyDict.TryGetValue(ProgramState.Resize, out var system);
            _resize = system as ProgramResize;
            _useDragPivot = entry.UsePivot;
            if (_resize != null) _resize.ConstrainDrag += ConstrainMaskResize;

            Snap = GetComponent<MapWindowSnapJJW>();
            var spawnPlayer = _worldMap.GetComponentInChildren<PlayerWindowBoundsJJW>();
            if (spawnPlayer != null)
            {
                if (_mapManager.ActivePlayer == null || _mapManager.ActivePlayer == spawnPlayer)
                {
                    _mapManager.SetPlayer(spawnPlayer);
                    _playerBounds = spawnPlayer;
                    _playerBounds.Initialize(this);
                }
                else
                {
                    spawnPlayer.gameObject.SetActive(false);
                    Destroy(spawnPlayer.gameObject);
                }
            }
            FitWindowToMap();
        }

        internal void CaptureView(Members.KJY.Scripts.Core.Saving.SavedWindow state)
        {
            state.mapAnchor = mapView.rectTransform.anchorMin;
            state.mapOffset = mapView.rectTransform.anchoredPosition;
        }

        internal void RestoreView(Members.KJY.Scripts.Core.Saving.SavedWindow state)
        {
            var image = mapView.rectTransform;
            image.anchorMin = image.anchorMax = state.mapAnchor;
            image.anchoredPosition = state.mapOffset;
        }

        private void FitWindowToMap()
        {
            if (_worldMap.MapCamera == null ||
                !_worldMap.TryGetBackgroundBounds(_worldMap.BackGround, out Bounds initial)) return;
            if (!_worldMap.TryGetBackgroundBounds(_worldMap.MaxSizeBackGround, out Bounds full))
                full = initial;

            RectTransform image = mapView.rectTransform;
            _viewport = (RectTransform)image.parent;
            _mapArea = new Rect(full.min, full.size);
            mapView.texture = _worldMap.FrameCamera(full);

            RectTransform panel = PC.ProgramRect.Rect;
            Vector2 originalSize = panel.sizeDelta;
            PC.ProgramRect.SetSizeDeltaWithCurrentAnchors(Vector2.Max((Vector2)initial.size * uiUnitsPerWorldUnit, PC.LastSize));
            Canvas.ForceUpdateCanvases();
            Vector2 frame = panel.rect.size - _viewport.rect.size;
            panel.sizeDelta = originalSize;

            Vector2 viewSize = initial.size;
            if (_entry is MapWindowEntryJJW map && map.WindowSettings != null)
            {
                Vector2 min = map.GetMinSize(map.WindowSettings);
                Vector2 max = map.GetMaxSize(map.WindowSettings);
                Vector2 windowSize = Vector2.Min(Vector2.Max(PC.LastSize, min), max);
                viewSize = Vector2.Min(_mapArea.size, Vector2.Max(Vector2.one, windowSize - frame) / uiUnitsPerWorldUnit);
            }
            Vector2 viewCenter = initial.center;
            if (_playerBounds != null)
            {
                // The player may have walked beyond the original crop before closing this window.
                Vector2 margin = _playerBounds.Margin;
                viewSize = Vector2.Min(_mapArea.size, Vector2.Max(viewSize, 2f * margin));
                Vector2 half = viewSize * 0.5f;
                Vector2 slack = half - margin;
                Vector2 player = _playerBounds.Center;
                viewCenter = Vector2.Max(player - slack, Vector2.Min(viewCenter, player + slack));
            }
            Vector2 halfView = viewSize * 0.5f;
            viewCenter = Vector2.Max(_mapArea.min + halfView, Vector2.Min(viewCenter, _mapArea.max - halfView));
            Vector2 initialView = viewSize * uiUnitsPerWorldUnit;
            PC.SetLastSize(initialView + frame);

            image.anchorMin = image.anchorMax = image.pivot = Vector2.one * 0.5f;
            image.sizeDelta = _mapArea.size * uiUnitsPerWorldUnit;
            image.anchoredPosition = (_mapArea.center - viewCenter) * uiUnitsPerWorldUnit;
            OnMapCulled(!isActiveAndEnabled || mapView.canvasRenderer.cull);
        }

        private void ConstrainMaskResize(Vector2Int direction, ref Vector2 minimum, ref Vector2 maximum)
        {
            if (_viewport == null) return;
            RectTransform panel = PC.ProgramRect.Rect;
            LayoutRebuilder.ForceRebuildLayoutImmediate(panel);
            RectTransform image = mapView.rectTransform;
            Vector2 anchor = (Vector2.one - (Vector2)direction) * 0.5f;
            if (_useDragPivot && image.anchorMin != anchor)
            {
                Vector3 position = image.localPosition;
                image.anchorMin = image.anchorMax = anchor;
                image.localPosition = position;
            }

            Rect view = VisibleMapArea();
            Vector2 size = panel.rect.size;
            Vector2 grow = DragRoom(direction, view.min - _mapArea.min, _mapArea.max - view.max);
            maximum = Vector2.Min(maximum, size + grow * uiUnitsPerWorldUnit);
            if (_playerBounds != null)
            {
                Vector2 center = _playerBounds.Center;
                Vector2 margin = _playerBounds.Margin;
                Vector2 shrink = DragRoom(direction, center - margin - view.min, view.max - (center + margin));
                minimum = Vector2.Max(minimum, size - shrink * uiUnitsPerWorldUnit);
            }
        }

        private Vector2 DragRoom(Vector2Int direction, Vector2 negative, Vector2 positive)
        {
            Vector2 room = _useDragPivot
                ? new Vector2(direction.x < 0 ? negative.x : positive.x, direction.y < 0 ? negative.y : positive.y)
                : Vector2.Min(negative, positive) * 2f;
            return Vector2.Max(room, Vector2.zero);
        }

        internal Vector2 LimitPlayerStep(Vector2 center, Vector2 margin, Vector2 step)
        {
            if (_viewport == null) return Vector2.zero;
            Rect view = VisibleMapArea();
            Vector2 min = Vector2.Min(Vector2.zero, view.min + margin - center);
            Vector2 max = Vector2.Max(Vector2.zero, view.max - margin - center);
            return Vector2.Max(min, Vector2.Min(step, max));
        }

        private Rect VisibleMapArea()
        {
            Rect mask = _viewport.rect;
            Vector2 min = _mapArea.center + (mask.min - (Vector2)mapView.rectTransform.localPosition) / uiUnitsPerWorldUnit;
            return new Rect(min, mask.size / uiUnitsPerWorldUnit);
        }

        internal Vector2 MapWorldToScreen(Vector2 worldPosition)
        {
            Vector2 local = (worldPosition - _mapArea.center) * uiUnitsPerWorldUnit;
            return RectTransformUtility.WorldToScreenPoint(UICamera, mapView.rectTransform.TransformPoint(local));
        }

        private bool IsWindowTransitioning()
        {
            ProgramState state = PC.SystemStateMachine.CurrentProgramState;
            return PC.IsStateChanging || state == ProgramState.Minimized || state == ProgramState.Closed;
        }

        public bool TryMoveByScreenOffset(Vector2 screenOffset)
        {
            if (PC == null || !isActiveAndEnabled || IsWindowTransitioning()) return false;
            RectTransform panel = PC.ProgramRect.Rect;
            if (panel.parent is not RectTransform parent) return false;
            Camera camera = UICamera;
            Vector2 start = RectTransformUtility.WorldToScreenPoint(camera, panel.position);
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, start, camera, out Vector2 from) ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, start + screenOffset, camera, out Vector2 to))
                return false;

            panel.anchoredPosition += to - from;
            return true;
        }

        internal bool TryGetRoadEnd(int index, Vector2Int direction, out MapRoadEnd end)
        {
            end = default;
            if (_viewport == null || !mapView.isActiveAndEnabled || !isActiveAndEnabled ||
                IsWindowTransitioning() || index < 0 || index >= RoadCount) return false;
            var road = _worldMap.Loads[index];
            if (road == null || !road.isActiveAndEnabled || road.AreaCollider == null || !road.AreaCollider.enabled ||
                !road.TryGetOpening(VisibleMapArea(), direction, out Rect opening)) return false;

            Vector2 min = MapWorldToScreen(opening.min);
            Vector2 max = MapWorldToScreen(opening.max);
            Rect screen = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            end = new MapRoadEnd(screen, screen.center, direction.x != 0, direction.x + direction.y);
            return true;
        }

        internal Vector2 PlayerScreenMargin()
        {
            var player = _mapManager?.ActivePlayer;
            if (player == null || _viewport == null) return Vector2.zero;
            return MapWorldToScreen(_mapArea.center + player.Margin) - MapWorldToScreen(_mapArea.center);
        }

        internal bool TryGetLanding(PlayerWindowBoundsJJW player, Vector2 screen, out Vector2 center)
        {
            center = default;
            if (_playerBounds != null || _viewport == null ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(mapView.rectTransform, screen, UICamera, out Vector2 local))
                return false;
            center = _mapArea.center + local / uiUnitsPerWorldUnit;
            Rect visible = VisibleMapArea();
            visible.min = Vector2.Max(visible.min, _mapArea.min);
            visible.max = Vector2.Min(visible.max, _mapArea.max);
            return player.CanStandAt(center, visible, _worldMap.MapColliders);
        }

        internal void TransferPlayerTo(FuncMapWindow destination, Vector2 center)
        {
            var player = _playerBounds;
            _playerBounds = null;
            destination._playerBounds = player;
            player.transform.SetParent(destination._worldMap.transform, true);
            player.Initialize(destination);
            player.PlaceAt(center);
            _mapManager.SetPlayer(player);
            if (destination.PC != null)
                destination.PC.ChangeState(SystemInvoker.ProgramController, ProgramState.Enabled);
        }

        public void StateEnable()
        {
            PC.ChangeState(SystemInvoker.ProgramController, ProgramState.Enabled);
        }

        internal void SetConnectedTo(FuncMapWindow other, bool connected)
        {
            if (_worldMap != null && _worldMap.TryGetComponent(out RainWellJJW well))
                well.SetRainConnection(other._entry, connected);
        }
    }
}
