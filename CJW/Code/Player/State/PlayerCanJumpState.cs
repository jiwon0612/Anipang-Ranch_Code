using Code.Animals;
using Code.Animals.State;
using Code.Entities;

namespace Code.Player.State
{
    public class PlayerCanJumpState : PlayerState
    {
        public PlayerCanJumpState(Entity entity, int animationHash) : base(entity, animationHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _input.OnJumpPressedEvent += HandleJumpPressedEvent;
        }

        public override void Exit()
        {
            _input.OnJumpPressedEvent -= HandleJumpPressedEvent;
            base.Exit();
        }

        private void HandleJumpPressedEvent()
        {
            if (_mover.IsGround && _mover.CanManualMovement)
                _player.ChangeState("JUMP");
        }
    }
}