using Members.KJY.Scripts.Program;
using UnityEngine;

namespace Members.JJW._01.Code
{
    public class PlayerMoveJJW : MonoBehaviour
    {
        public Rigidbody2D RbCompo { get; private set; }
        [SerializeField] private float _moveSpeed = 5f;
        
        private Vector2 _xyMove;
        private PlayerWindowBoundsJJW _windowBounds;

        private void Awake()
        {
            RbCompo = GetComponent<Rigidbody2D>();
            _windowBounds = GetComponent<PlayerWindowBoundsJJW>();
        }

        public void SetMove(Vector2 xyMove)
        {
            _xyMove = xyMove;
        }

        private void FixedUpdate()
        {
            FuncMapWindow owner = _windowBounds.Owner;
            if (owner == null || !owner.isActiveAndEnabled || owner.PC == null ||
                owner.PC.IsStateChanging || owner.PC.SystemStateMachine.CurrentProgramState != ProgramState.Enabled)
            {
                _xyMove = Vector2.zero;
                RbCompo.linearVelocity = Vector2.zero;
                return;
            }

            float dt = Time.fixedDeltaTime;
            Vector2 step = _xyMove * (_moveSpeed * dt);
            if (step != Vector2.zero && owner.Snap != null)
                step *= owner.Snap.WalkAcross(_windowBounds, _windowBounds.Center, step);

            // WalkAcross can transfer the player to a different mask during this step.
            step = _windowBounds.Owner.LimitPlayerStep(_windowBounds.Center, _windowBounds.Margin, step);
            RbCompo.linearVelocity = step / dt;
        }
    }
}
