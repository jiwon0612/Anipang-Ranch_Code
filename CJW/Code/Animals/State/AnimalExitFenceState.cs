using Code.Entities;
using UnityEngine;

namespace Code.Animals.State
{
    public class AnimalExitFenceState : AnimalState
    {
        public AnimalExitFenceState(Entity entity, int animationHash) : base(entity, animationHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _navMovement.StopJump();
            Vector3 position =_animal.ChaseTarget.position + (_animal.ChaseTarget.transform.forward * -_data.chaseDistance);
            
            _navMovement.WarpToPosition(position, 5f);
            _animal.ChangeState("CHASE");
        }
    }
}