using UnityEngine;
using UnityEngine.AI;

namespace Code.Entities
{
    public class EntityNavMovement : MonoBehaviour, IEntityCompo
    {
        [SerializeField] private float stopOffset = 0.05f;
        [SerializeField] private float rotateSpeed = 10f;
        [SerializeField] private bool isUpdateRotation = false;
        [SerializeField] private LayerMask whatIsWall;
        
        private NavMeshAgent _agent;
        private Entity _entity;
        private Transform _lookAtTarget;
        
        public void Initialize(Entity entity)
        {
            _entity = entity;
            _agent = _entity.GetComponent<NavMeshAgent>();
            _agent.updateRotation = isUpdateRotation;
        }
        
        private void Update()
        {
            if (_lookAtTarget != null)
            {
                LookAtTarget(_lookAtTarget.position);
            }
            else if (_agent.hasPath && _agent.isStopped == false)
            {
                LookAtTarget(_agent.steeringTarget);
            }
        }

        private Quaternion LookAtTarget(Vector3 target, bool isSmooth = true)
        {
            Vector3 direction = target - _entity.transform.position;
            direction.y = 0;
            Quaternion lookRotation = Quaternion.LookRotation(direction.normalized);

            if (isSmooth)
            {
                _entity.transform.rotation = Quaternion.Slerp(_entity.transform.rotation, 
                    lookRotation, Time.deltaTime * rotateSpeed);
            }
            else
            {
                _entity.transform.rotation = lookRotation; 
            }

            return lookRotation;
        }
        
        public void SetLookAtTarget(Transform target)
        {
            _lookAtTarget = target;
            //UpdateRotation = _lookAtTarget == null;
        }
        
        public void SetStop(bool isStop) => _agent.isStopped = isStop;
        public void SetSpeed(float speed) => _agent.speed = speed;
        public void SetDestination(Vector3 destination) => _agent.SetDestination(destination);
        public void WarpToPosition(Vector3 position) => _agent.Warp(position);
    }
}