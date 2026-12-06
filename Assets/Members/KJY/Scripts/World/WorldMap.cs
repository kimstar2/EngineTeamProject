using Members.JJW._01.Code;
using Members.KJY.Scripts.Core.Saving;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Members.KJY.Scripts.World
{
    public class WorldMap : MonoBehaviour
    {
        [field:SerializeField] public Camera MapCamera {get; private set;} 
        [field:SerializeField] public MapRoadArea[] Loads { get; private set; }
        [field:SerializeField] public Collider2D[] MapColliders { get; private set; }
        [field:SerializeField] public Renderer BackGround { get; private set; }
        [field:SerializeField] public Renderer MaxSizeBackGround { get; private set; }
        [SerializeField] private MapSaveBinding[] savedObjects = global::System.Array.Empty<MapSaveBinding>();

        internal MapSaveBinding BindingFor(Members.KJY.Scripts.Program.Entry.SafeEntry safe) =>
            global::System.Array.Find(savedObjects, b => b.Safe == safe);

        internal MapSaveBinding BindingFor(string id) => global::System.Array.Find(savedObjects, b => b.Id == id);

        internal void Capture(SavedMap state, SaveAssetCatalog assets)
        {
            state.objects.Clear();
            foreach (var binding in savedObjects)
                if (binding.Capture(assets) is SavedMapObject item) state.objects.Add(item);
            if (TryGetComponent(out RainWellJJW well))
            {
                state.waterStage = well.Stage;
                state.wellFilling = well.Filling;
            }
        }

        internal void Restore(SavedMap state, SaveAssetCatalog assets)
        {
            foreach (var binding in savedObjects) binding.Restore(state, assets);
            if (TryGetComponent(out RainWellJJW well)) well.RestoreStage(state.waterStage, state.wellFilling);
        }

        private RenderTexture _mapTexture;
        private int _visibleWindows;
        
#if UNITY_EDITOR
        [ContextMenu("Set Fields")]
        public void SetField()
        {
            MapCamera = GetComponentInChildren<Camera>();
            Loads = GetComponentsInChildren<MapRoadArea>();
            MapColliders = GetComponentsInChildren<Collider2D>();
            EditorUtility.SetDirty(this);
        }
#endif
        
        public bool TryGetBackgroundBounds(Renderer target,out Bounds bounds)
        {
            bounds = default;
            if (target == null) return false;

            if (target is TilemapRenderer && target.TryGetComponent(out Tilemap tilemap))
            {
                tilemap.CompressBounds();
                BoundsInt cells = tilemap.cellBounds;
                if (cells.size.x == 0 || cells.size.y == 0) return false;

                Vector3Int min = cells.min;
                Vector3Int max = new(cells.xMax, cells.yMax, min.z);
                bounds = new Bounds(tilemap.CellToWorld(min), Vector3.zero);
                bounds.Encapsulate(tilemap.CellToWorld(max));
                bounds.Encapsulate(tilemap.CellToWorld(new Vector3Int(max.x, min.y, min.z)));
                bounds.Encapsulate(tilemap.CellToWorld(new Vector3Int(min.x, max.y, min.z)));
            }
            else
            {
                bounds = target.bounds;
            }

            return bounds.size is { x: > 0f, y: > 0f };
        }

        public RenderTexture FrameCamera(Bounds bounds)
        {
            if (MapCamera.targetTexture == null)
            {
                _mapTexture = new RenderTexture(1024, 1024, 24);
                MapCamera.targetTexture = _mapTexture;
            }

            MapCamera.clearFlags = CameraClearFlags.SolidColor;
            MapCamera.backgroundColor = Color.black;
            MapCamera.orthographic = true;
            MapCamera.orthographicSize = bounds.extents.y;
            MapCamera.aspect = bounds.size.x / bounds.size.y;
            MapCamera.transform.position = new Vector3(bounds.center.x, bounds.center.y, MapCamera.transform.position.z);
            MapCamera.enabled = _visibleWindows > 0;
            return MapCamera.targetTexture;
        }

        public void SetWindowVisible(bool visible)
        {
            _visibleWindows += visible ? 1 : -1;
            MapCamera.enabled = _visibleWindows > 0;
        }

        private void OnDestroy()
        {
            if (_mapTexture != null) Destroy(_mapTexture);
        }
    }
}
