using System.Collections.Generic;
using UnityEngine;

namespace Members.JJW._01.Code
{
    public class MapRoadArea : MonoBehaviour
    {
        [field:SerializeField] public CompositeCollider2D AreaCollider { get; private set; }

        public Bounds WorldBounds => AreaCollider.bounds;

        private readonly List<Vector2> _path = new();
        private readonly List<float> _intersections = new();

        // Intersect the walkable polygon with a line just inside the visible edge.
        public bool TryGetOpening(Rect view, Vector2Int direction, out Rect passage)
        {
            passage = default;
            int axis = direction.x != 0 ? 0 : 1;
            int cross = 1 - axis;
            int sign = direction[axis];
            Bounds bounds = WorldBounds;
            Vector2 min = Vector2.Max(view.min, bounds.min);
            Vector2 max = Vector2.Min(view.max, bounds.max);
            if (min.x >= max.x || min.y >= max.y) return false;

            const float tolerance = 0.001f;
            float edge = sign > 0 ? max[axis] : min[axis];
            float viewEdge = sign > 0 ? view.max[axis] : view.min[axis];
            if (Mathf.Abs(viewEdge - edge) > tolerance) return false;
            float slice = edge - sign * Mathf.Min(tolerance, (max[axis] - min[axis]) * 0.5f);

            _intersections.Clear();
            for (int path = 0; path < AreaCollider.pathCount; path++)
            {
                AreaCollider.GetPath(path, _path);
                if (_path.Count < 3) continue;
                Vector2 a = AreaCollider.transform.TransformPoint(_path[^1] + AreaCollider.offset);
                foreach (Vector2 local in _path)
                {
                    Vector2 b = AreaCollider.transform.TransformPoint(local + AreaCollider.offset);
                    if ((a[axis] > slice) != (b[axis] > slice))
                        _intersections.Add(Mathf.Lerp(a[cross], b[cross], (slice - a[axis]) / (b[axis] - a[axis])));
                    a = b;
                }
            }

            _intersections.Sort();
            float widest = 0f;
            for (int i = 1; i < _intersections.Count; i += 2)
            {
                float low = Mathf.Max(min[cross], _intersections[i - 1]);
                float high = Mathf.Min(max[cross], _intersections[i]);
                if (high - low <= widest) continue;
                widest = high - low;
                Vector2 start = min, end = max;
                start[cross] = low;
                end[cross] = high;
                passage = Rect.MinMaxRect(start.x, start.y, end.x, end.y);
            }
            return widest > 0f;
        }
    }
}

