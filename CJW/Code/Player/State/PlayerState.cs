using Code.Entities;
using Code.FSM;
using UnityEngine.TextCore.Text;

namespace Code.Player.State
{
    public class PlayerState : EntityState
    {
        protected EntityCharacterMovement _mover;
        protected PlayerInputSO _input;
        protected Player _player;
        
        public PlayerState(Entity entity, int animationHash) : base(entity, animationHash)
        {
            _player = entity as Player;
            _mover = entity.GetCompo<EntityCharacterMovement>();
            _input = _player.Input;
        }
    }
}