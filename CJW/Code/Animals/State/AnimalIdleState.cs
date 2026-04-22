using Code.Entities;
using UnityEngine;

namespace Code.Animals.State
{
    public class AnimalIdleState : AnimalState
    {
        private float _petrolTimer;
        
        public AnimalIdleState(Entity entity, int animationHash) : base(entity, animationHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _navMovement.SetStop(true);
            _petrolTimer = Random.Range(_data.petrolTime - _data.petrolTimeWindow, _data.petrolTime + _data.petrolTimeWindow);
        }
        
        public override void Exit()
        {
            _navMovement.SetStop(false);
            base.Exit();
        }

        public override void Update()
        {
            base.Update();
            _petrolTimer -= Time.deltaTime;
            if (_petrolTimer <= 0)
            {
                _animal.ChangeState("PETROL");
                return;
            }
        }

    }
}