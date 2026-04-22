using Code.Entities;
using UnityEngine;

namespace Code.Player.State
{
    public class PlayerMoveState : PlayerCanJumpState
    {
        protected CameraArm _camera;
        
        public PlayerMoveState(Entity entity, int animationHash) : base(entity, animationHash)
        {
            _camera = entity.GetCompo<CameraArm>();
        }

        public override void Update()
        {
            base.Update();
            
            _mover.SetMovementDirection(_input.MovementKey);
            _mover.SetRotation(_camera.CameraTrackingTarget.rotation);
            
            if (Mathf.Approximately(_input.MovementKey.sqrMagnitude,0))
            {
                _player.ChangeState("IDLE");
                return;
            }
        }
    }
}