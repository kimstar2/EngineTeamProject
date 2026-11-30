using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

namespace Members.KJY.Scripts.World
{
    public abstract class TriggerObject : MonoBehaviour , ITriggerable
    {
        [Header("Event Setting")]
        [HorizontalLine(color: EColor.Gray)]
        public UnityEvent onEnterEvent;
        public UnityEvent onExitEvent;
        public bool IsEntered {get; private set;}
        
        public virtual void Enter(Collider2D collider)
        {
            IsEntered = true;
            onEnterEvent?.Invoke();
        }

        public virtual void Exit(Collider2D collider)
        {
            IsEntered = false;
            onExitEvent?.Invoke();
        }
    }
}