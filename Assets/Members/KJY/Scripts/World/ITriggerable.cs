using UnityEngine;

namespace Members.KJY.Scripts.World
{
    public interface ITriggerable
    {
        void Enter(Collider2D collider);
        void Exit(Collider2D collider);
    }
}