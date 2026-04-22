using Code.Entities;
using UnityEngine;

namespace Code.Animals.State
{
    public class AnimalChaseState : AnimalState
    {
        public AnimalChaseState(Entity entity, int animationHash) : base(entity, animationHash)
        {
        }

        public override void Update()
        {
            if (_animal.ChaseTarget == null)
            {
                _animal.ChangeState("IDLE");
                return;
            }
            
            Vector3 position =_animal.ChaseTarget.position + (_animal.ChaseTarget.transform.forward * -_data.chaseDistance);
            
            _navMovement.SetDestination(position);
        }
    }
}