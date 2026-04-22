using Code.Entities;
using UnityEngine;

namespace Code.Player.State
{
    public class PlayerIdleState : PlayerCanJumpState
    {
        public PlayerIdleState(Entity entity, int animationHash) : base(entity, animationHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _mover.StopImmediately();
        }

        public override void Update()
        {
            base.Update();
            if (!Mathf.Approximately(_input.MovementKey.sqrMagnitude,0) && _mover.CanManualMovement)
            {
                _player.ChangeState("MOVE");
                return;
            }
        }
    }
}