using Code.Entities;
using DG.Tweening;
using UnityEngine;
using UnityEngine.AI;

namespace Code.Animals.State
{
    public class AnimalPetrolState : AnimalState
    {
        public AnimalPetrolState(Entity entity, int animationHash) : base(entity, animationHash)
        {
        }

        public override void Enter()
        {
            base.Enter();

            Vector3 point = new Vector3();

            if (_animal.IsInFence)
            {
                // float x = Random.Range(_animal.CurrentFenceBounds.min.x, _animal.CurrentFenceBounds.max.x);
                // float z = Random.Range(_animal.CurrentFenceBounds.min.z, _animal.CurrentFenceBounds.max.z);
                // randomPosition.x = x;
                // randomPosition.y = z;
                // point = new Vector3(randomPosition.x, _animal.transform.position.y, randomPosition.y);
                point = _animal.CurrentFenceBounds.GetRandomPoint();
            }
            else
            {
                Vector2 randomPosition = new Vector2();
                randomPosition = Random.insideUnitCircle * _data.petrolDistance;
                point = new Vector3(_animal.transform.position.x + randomPosition.x,
                    _animal.transform.position.y, _animal.transform.position.z + randomPosition.y);
            }


            _navMovement.SetDestination(point);

            //int areaMask = 1 << NavMesh.GetAreaFromName(_animal.CurrentPetrolAreaName);

            // if (NavMesh.SamplePosition(point, out NavMeshHit hit, _animal.petrolDistance, areaMask))
            // {
            //     Vector3 dir =  hit.position - _animal.transform.position;
            //     //dir.y = 0;
            //     dir.Normalize();
            //     
            //     Sequence s = DOTween.Sequence();
            //     s.Append(_animal.transform.DORotateQuaternion(Quaternion.LookRotation(dir), .25f));
            //     s.Append(_animal.transform.DOJump(hit.position, 1, 1, 1));
            //     s.AppendCallback(() => _animal.ChangeState("IDLE"));
            // }
            // else
            // {
            //     _animal.ChangeState("IDLE");
            // }
        }

        public override void Update()
        {
            base.Update();
            if (_navMovement.IsArrived)
                _animal.ChangeState("IDLE");
        }
    }
}