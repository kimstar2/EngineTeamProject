using System.Collections.Generic;
using UnityEngine;

namespace Members.JJW._01.Code
{
    public class PlayerWindowBoundsJJW : MonoBehaviour
    {
        public FuncMapWindow Owner { get; private set; }
        private const float Padding = 0.01f;

        private Rigidbody2D _rb;
        private Collider2D _rbColl;
        private SpriteRenderer _sprite;
        private readonly List<Collider2D> _landingHits = new();

        internal Vector2 Margin
        {
            get
            {
                Bounds body = _rbColl.bounds;
                Vector2 center = body.center;
                if (_sprite != null && _sprite.enabled) body.Encapsulate(_sprite.bounds);
                return Vector2.Max(center - (Vector2)body.min, (Vector2)body.max - center) + Vector2.one * Padding;
            }
        }
        private Vector2 ColliderOffset => _rb.transform.TransformVector(_rbColl.offset);
        internal Vector2 Center => _rb.position + ColliderOffset;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rbColl = GetComponent<Collider2D>();
            _sprite = GetComponent<SpriteRenderer>();
        }

        internal void Initialize(FuncMapWindow owner)
        {
            Owner = owner;
            Physics2D.SyncTransforms();
            _rb.linearVelocity = Vector2.zero;
        }

        internal void PlaceAt(Vector2 center)
        {
            _rb.position = center - ColliderOffset;
        }

        internal bool CanStandAt(Vector2 center, Rect visible, Collider2D[] obstacles)
        {
            Vector2 margin = Margin;
            Vector2 min = visible.min + margin;
            Vector2 max = visible.max - margin;
            if (center.x < min.x || center.y < min.y || center.x > max.x || center.y > max.y)
                return false;

            if (obstacles == null) return true;
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
            Vector2 bodySize = (Vector2)_rbColl.bounds.size + Vector2.one * (2f * Padding);
            Physics2D.OverlapBox(center, bodySize, 0f, filter, _landingHits);
            foreach (Collider2D hit in _landingHits)
            {
                if (hit.attachedRigidbody != _rb && System.Array.IndexOf(obstacles, hit) >= 0 &&
                    !Physics2D.GetIgnoreCollision(_rbColl, hit))
                    return false;
            }
            return true;
        }
    }
}
