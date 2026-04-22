using Code.Entities;
using UnityEngine;

namespace Code.Animals.State
{
    public class AnimalEnterFenceState : AnimalState
    {
        public AnimalEnterFenceState(Entity entity, int animationHash) : base(entity, animationHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _navMovement.StopJump();
            // float x = Random.Range(_animal.CurrentFenceBounds.min.x, _animal.CurrentFenceBounds.max.x);
            // float z = Random.Range(_animal.CurrentFenceBounds.min.z, _animal.CurrentFenceBounds.max.z);
            
            //Debug.Log($"{x} {z}");

            Vector3 point = _animal.CurrentFenceBounds.GetRandomPoint();
            
            _navMovement.SetDestination(_animal.transform.position);
            _navMovement.WarpToPosition(point);
            
            _navMovement.SetStop(false);
            
            _animal.ChangeState("IDLE");
        }
    }
}