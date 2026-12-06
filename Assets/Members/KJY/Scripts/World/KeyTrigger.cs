using System;
using Members.KJY.Scripts.Utils.Mono;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Members.KJY.Scripts.World
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class KeyTrigger : TriggerObject
    {
        [SerializeField] private bool once;
        [SerializeField] private Key key;
        [SerializeField] private SpriteRenderer keyImage;
        
        [Header("Event Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private UnityEvent onKeyPressed;

        private bool _canKeyInput = true;
        internal bool Consumed => once && !_canKeyInput;
        internal void RestoreConsumed(bool consumed) => _canKeyInput = !consumed;


        private void Update()
        {
            if (Time.timeScale == 0f || !IsEntered || !_canKeyInput) return;

            if (!Keyboard.current[key].wasPressedThisFrame)
                return;
            onKeyPressed?.Invoke();
            keyImage.enabled = _canKeyInput = !once;
        }

        public void ResetKeyInput()
        {
            _canKeyInput = IsEntered;
            keyImage.enabled = IsEntered;
        }

        public override void Enter(Collider2D collider)
        {
            base.Enter(collider);
            keyImage.enabled = true;
        }

        public override void Exit(Collider2D collider)
        {
            base.Exit(collider);
            keyImage.enabled = false;
        }
    }
}
