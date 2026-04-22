using Code.Entities;
using UnityEngine;

namespace Code.Player.State
{
    public class PlayerJumpState : PlayerState
    {
        private bool _isJump;
        protected CameraArm _camera;
        
        public PlayerJumpState(Entity entity, int animationHash) : base(entity, animationHash)
        {
            _camera = entity.GetCompo<CameraArm>();
        }

        public override void Enter()
        {
            base.Enter();
            _isJump = false;
            _animatorTrigger.OnAnimationJumpTrigger += HandleJumpTrigger;
        }

        public override void Exit()
        {
            _animatorTrigger.OnAnimationJumpTrigger -= HandleJumpTrigger;
            base.Exit();
        }

        private void HandleJumpTrigger()
        {
            _mover.Jump();
            _isJump = true;
        }

        public override void Update()
        {
            base.Update();
            _mover.SetMovementDirection(_input.MovementKey);
            _mover.SetRotation(_camera.CameraTrackingTarget.rotation);

            if (_mover.IsGround && _mover.Velocity.y < 0 && _mover.CharacterController.velocity.y < 0 && _isJump)
            {
                _player.ChangeState("IDLE");
                return;
            }
        }
    }
}