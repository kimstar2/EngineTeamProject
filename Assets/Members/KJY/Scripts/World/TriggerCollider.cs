using System;
using Members.KJY.Scripts.Utils.Mono;
using UnityEngine;

namespace Members.KJY.Scripts.World
{
    public class TriggerCollider : MonoBase<Collider2D>
    {
        public Collider2D Collider => compo;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out ITriggerable triggerable))
                triggerable.Enter(Collider);
        }
        
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent(out ITriggerable triggerable))
                triggerable.Exit(Collider);
        }
    }
}
