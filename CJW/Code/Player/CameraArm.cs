using System;
using Code.CoreSystem;
using Code.Entities;
using UnityEngine;
using Work.JES.Code.Event;

namespace Code.Player
{
    public class CameraArm : MonoBehaviour, IEntityCompo
    {
        [SerializeField] private float xRotationSpeed;
        [SerializeField] private float yRotationSpeed;
        [SerializeField] private float maxYRotation;
        private float _multiplier = 1f;
        
        private float _xRotation;
        private float _yRotation;
        
        private bool _canRotate;
        [SerializeField] private Vector3 offset;

        [SerializeField] private PlayerInputSO input;
        [field: SerializeField] public Transform CameraTrackingTarget { get; private set; }

        private Entity _entity;

        public void Initialize(Entity entity)
        {
            _entity = entity;
            
            Bus<CameraSensitivityEvent>.OnEvent+=HandleChnageSensitivity;
            Bus<OnOffCursorEvent>.OnEvent += HandleOnOffCursor;
            
            CameraTrackingTarget.parent = null;
        }

        private void HandleOnOffCursor(OnOffCursorEvent evt)
        {
            _canRotate = !evt.IsOn;
        }

        private void OnDestroy()
        {
            Bus<OnOffCursorEvent>.OnEvent -= HandleOnOffCursor;
            Bus<CameraSensitivityEvent>.OnEvent-=HandleChnageSensitivity;
        }

        private void HandleChnageSensitivity(CameraSensitivityEvent evt)
        {
            _multiplier = evt.Sensitivity;
        }

        private void FixedUpdate()
        {
            TrackingTargetPosition();
            
        }

        private void Update()
        {
            CameraLookRotation();
            
        }

        private void LateUpdate()
        {
            
        }

        private void TrackingTargetPosition()
        {
            if (_entity == null || Camera.main == null) return;

            Vector3 camForward = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;
            Vector3 camRight = Vector3.Cross(Vector3.up, camForward);
            Vector3 up = Vector3.up;

            CameraTrackingTarget.position = _entity.transform.position
                                            + camRight * offset.x
                                            + up * offset.y
                                            + camForward * offset.z;
        }

        private void CameraLookRotation()
        {
            // if (Mathf.Approximately(input.MouseDelta.SqrMagnitude(), 0)) return;
            // Vector3 eulerRotate = new Vector3(-input.MouseDelta.y * yRotationSpeed * Time.deltaTime,
            //     input.MouseDelta.x * xRotationSpeed * Time.deltaTime, 0);
            // eulerRotate *=_multiplier;
            //
            // eulerRotate.x = Mathf.Clamp(eulerRotate.x, -_maxYRotation, _maxYRotation);
            // eulerRotate.y = Mathf.Clamp(eulerRotate.y, -_maxXRotation, _maxXRotation);
            //
            // Quaternion rotation = Quaternion.Euler(eulerRotate);
            // CameraTrackingTarget.transform.rotation *= rotation;

            if (!_canRotate) return;
            
            Vector2 delta = input.MouseDelta;
            if (Mathf.Approximately(delta.sqrMagnitude, 0)) return;

            _xRotation += delta.x * xRotationSpeed * _multiplier;
            _yRotation -= delta.y * yRotationSpeed * _multiplier;

            _yRotation = Mathf.Clamp(_yRotation, -maxYRotation, maxYRotation);

            CameraTrackingTarget.rotation = Quaternion.Euler(_yRotation, _xRotation, 0);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.TransformPoint(offset), 0.2f);
        }
    }
}