using System;
using System.Collections;
using Code.Entities;
using UnityEngine;
using UnityEngine.AI;

namespace Code.Animals
{
    public class AnimalNavMovement : MonoBehaviour, IEntityCompo
    {
        [SerializeField] private float moveSpeed;
        [SerializeField] private float rotationSpeed;
        [SerializeField] private float jumpDuration;
        [SerializeField] private float jumpForce;
        [SerializeField] private float jumpDelay;
        [SerializeField] private float stopOffset = 0.05f;
        [SerializeField] private LayerMask whatIsGround;

        private NavMeshAgent _agent;
        private Entity _entity;

        private Coroutine _jumpCoroutine;
        private Coroutine _rotateCoroutine;
        
        private bool _isJumping;

        public bool IsArrived
        {
            get
            {
                if (!_agent.isOnNavMesh) return false;
                return !_agent.pathPending && _agent.remainingDistance < _agent.stoppingDistance + stopOffset;
            } 
        } 

        //public bool IsArrived => !_agent.pathPending && Vector3.Distance(transform.position, _agent.destination) < stopOffset;
        
        public void Initialize(Entity entity)
        {
            _entity =  entity;
            _agent = _entity.GetComponent<NavMeshAgent>();
            _agent.updateRotation = false;
            _agent.updatePosition = false;
            //_agent.speed = 0;
        }
        
        public void SetDestination(Vector3 destination)
        {
            if (_agent.isOnNavMesh)
                _agent.SetDestination(destination);
        }

        public void SetStop(bool isStop)
        {
            // if (_jumpCoroutine != null)
            //     StopCoroutine(_jumpCoroutine);
            // if (_rotateCoroutine != null)
            //     StopCoroutine(_rotateCoroutine);
            
            if (IsArrived)
                _agent.isStopped = isStop;
        }

        public void StopJump()
        {
            if (_jumpCoroutine != null)
                StopCoroutine(_jumpCoroutine);
            
            if (_rotateCoroutine != null)
                StopCoroutine(_rotateCoroutine);
            _isJumping = false;
        }

        private void Update()
        {
            if (_agent == null || !_agent.isOnNavMesh || !_agent.enabled)
            {
                return;
            }
            
            if (!IsArrived)
            {
                if (!_isJumping && _agent.remainingDistance > stopOffset)
                {
                    Vector3 dir = _agent.desiredVelocity.normalized;
                    if (dir.sqrMagnitude > 0.1f)
                    {
                        float distance = Vector3.Distance(transform.position, _agent.destination);
                        float jumpStep = Mathf.Min(moveSpeed, distance);

                        Vector3 nextPoint = transform.position + dir * jumpStep;
                        if (NavMesh.SamplePosition(nextPoint, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                        {
                            _rotateCoroutine = StartCoroutine(RotateToDirection(dir));
                            _jumpCoroutine = StartCoroutine(JumpTo(hit.position));
                        }
                    }
                }
            }
        }

        private IEnumerator RotateToDirection(Vector3 direction, Action endCallback = null)
        {
            if (direction.sqrMagnitude < 0.1f)
                yield break;
            
            Quaternion startRot = transform.rotation;
            Quaternion endRot = Quaternion.LookRotation(direction);
            
            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime * rotationSpeed;
                
                transform.rotation = Quaternion.Lerp(startRot, endRot, t);
                yield return null;
            }
            transform.rotation = endRot;
            endCallback?.Invoke();
        }
        
        private IEnumerator JumpTo(Vector3 endPoint, Action endCallback = null)
        {
            _isJumping = true;
            Vector3 startPoint = transform.position;
            //Vector3 endPoint = startPoint + direction * moveSpeed;
            
            float t = 0f;

            while (t < jumpDuration)
            {
                t += Time.deltaTime;
                float normalizeTime  = t / jumpDuration;
                
                float jumpOffset = Mathf.Sin(normalizeTime * Mathf.PI) * jumpForce;
                transform.position = Vector3.Lerp(startPoint,endPoint,normalizeTime) + Vector3.up * jumpOffset;
                _agent.nextPosition = transform.position;
                yield return null;
            }
            
            yield return new WaitForSeconds(jumpDelay);
            _isJumping = false;
            endCallback?.Invoke();
        }

        public void WarpToPosition(Vector3 position, float maxDistance = 2f)
        {
            if (NavMesh.SamplePosition(position, out NavMeshHit hit, maxDistance, NavMesh.AllAreas))
            {
                _agent.Warp(hit.position);
                _agent.nextPosition = transform.position;
            }
        } 
    }
}