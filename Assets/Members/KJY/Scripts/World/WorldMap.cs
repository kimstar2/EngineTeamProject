using Members.JJW._01.Code;
using Unity.VisualScripting;
using UnityEditor;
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
        public RenderTexture CameraTexture { get; private set; }
        public bool IsSetTexture { get; private set; }
        public bool IsActive { get; private set; }
        
        [ContextMenu("Set Fields")]
        public void SetField()
        {
            MapCamera = GetComponentInChildren<Camera>();
            Loads = GetComponentsInChildren<MapRoadArea>();
            MapColliders = GetComponentsInChildren<Collider2D>();
            EditorUtility.SetDirty(this);
        }
        
        public bool TryGetBackgroundBounds(out Bounds bounds)
        {
            bounds = default;
            if (BackGround == null) return false;

            if (BackGround is TilemapRenderer && BackGround.TryGetComponent(out Tilemap tilemap))
            {
                // Read the painted cells before the renderer has built its first chunk.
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
                bounds = BackGround.bounds;
            }

            return bounds.size.x > 0f && bounds.size.y > 0f;
        }

        public void SetTexture(RenderTexture texture)
        {
            CameraTexture = texture;
        }

        public void SetActive(bool isActive)
        {
            IsActive = isActive;
        }
    }
}
