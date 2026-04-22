using System;
using System.Collections.Generic;
using Code.CoreSystem;
using UnityEngine;
using Work.JES.Code.Event;

namespace Code.Entities
{
    public class EntityCharacterMovement : MonoBehaviour, IEntityCompo
    {
        [SerializeField] private float moveSpeed;
        [SerializeField] private float jumpForce;
        [SerializeField] private float gravity;
        [SerializeField] private float rotationSpeed = 8f;

        private List<int> _moveBlockers = new List<int>();
        public bool CanManualMovement { get; set; } = true;
        private Vector3 _autoMovement;

        public bool IsGround => _characterController.isGrounded;
        [SerializeField] private Vector3 _velocity;
        public Vector3 Velocity => _velocity;

        private float _verticalVelocity;
        public Vector3 _movementDirection;
        private Quaternion _frontFacing;

        private CharacterController _characterController;
        public  CharacterController CharacterController => _characterController;
        private Entity _entity;

        public bool IsEnable
        {
            get => _isEnable;
            set
            {
                _isEnable = value;
                _characterController.enabled = value;
            }
        }

        public bool _isEnable;

        public void Initialize(Entity entity)
        {
            _entity = entity;
            Bus<PlayerMoveEvent>.OnEvent += HandleMoveChange;
            _characterController = _entity.GetComponent<CharacterController>();
            IsEnable = true;
        }

        private void OnDestroy()
        {
            Bus<PlayerMoveEvent>.OnEvent -= HandleMoveChange;
        }

        private void HandleMoveChange(PlayerMoveEvent evt)
        {
            if (!evt.CanMove)
            {
                if (!_moveBlockers.Contains(evt.Hash))
                {
                    _moveBlockers.Add(evt.Hash);
                    if (_moveBlockers.Count == 1)
                    {
                        CanManualMovement = false;
                        StopImmediately();
                    }
                }
            }
            else
            {
                if (_moveBlockers.Contains(evt.Hash))
                {
                    _moveBlockers.Remove(evt.Hash);
                    if (_moveBlockers.Count == 0)
                    {
                        CanManualMovement = true;
                    }
                }
            }
        }

        private void FixedUpdate()
        {
            if (!IsEnable) return;
            
            CalculateMovement();
            ApplyGravity();
            Move();
        }

        private void CalculateMovement()
        {
            if (CanManualMovement)
            {
                Quaternion rotation = Quaternion.Euler(0, _frontFacing.eulerAngles.y, 0);

                _velocity = rotation * _movementDirection;
                _velocity *= moveSpeed * Time.deltaTime;
            }
            else
                _velocity = _autoMovement * Time.deltaTime;

            if (_velocity.magnitude > 0 && CanManualMovement)
            {
                Vector3 dir = _velocity;
                dir.y = 0;
                Quaternion lookRotation = Quaternion.LookRotation(dir.normalized);
                _entity.transform.rotation =
                    Quaternion.Lerp(_entity.transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
            }
        }

        private void ApplyGravity()
        {
            if (IsGround && _verticalVelocity < 0)
                _verticalVelocity = -0.03f;
            else
                _verticalVelocity += gravity * Time.deltaTime;

            _velocity.y = _verticalVelocity;
        }

        private void Move() =>
            _characterController.Move(_velocity);

        public void SetMovementDirection(Vector2 moveInput) =>
            _movementDirection = new Vector3(moveInput.x, 0, moveInput.y);

        public void SetRotation(Quaternion rotInput) => _frontFacing = rotInput;
        public void SetAutoMovement(Vector3 autoMovement) => _autoMovement = autoMovement;
        public void StopImmediately() => _movementDirection = Vector3.zero;

        public void Jump()
        {
            _verticalVelocity = jumpForce;
        } 
    }
}