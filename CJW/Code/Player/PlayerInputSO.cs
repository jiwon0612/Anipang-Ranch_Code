using System;
using Code.Core.Interacts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Player
{
    [CreateAssetMenu(fileName = "PlayerInputSO", menuName = "SO/Input/PlayerInput", order = 0)]
    public class PlayerInputSO : ScriptableObject, Console.IPlayerActions
    {
        [SerializeField] private LayerMask interactionLayer;
        [SerializeField] private float interactionDistance;
        
        public event Action<bool> OnAttackEvent;
        public event Action OnJumpPressedEvent;
        public event Action OnInteractPressedEvent;
        public event Action OnPausePressedEvent;
        public event Action OnESCPressedEvent;
        public event Action OnTabPressedEvent;
        public event Action OnBuildModePressedEvent;
        public event Action<int> OnSelectBuildingEvent;
        public event Action<int> OnRotateBuildingEvent;
        public event Action OnInventoryKeyEvent;

        public Vector2 MouseDelta { get; private set; }
        public Vector2 MovementKey { get; private set; }

        private Console _console;
        private Vector2 _screenPosition;
        private Vector3 _worldPosition;

        private void OnEnable()
        {
            if (_console == null)
            {
                _console = new  Console();
                _console.Player.SetCallbacks(this);
            }
            _console.Player.Enable();
        }

        private void OnDisable()
        {
            _console.Player.Disable();
        }

        public void ClearAction()
        {
            OnJumpPressedEvent = null;
            OnInteractPressedEvent = null;
            OnPausePressedEvent = null;
            OnESCPressedEvent = null;
            OnTabPressedEvent = null;
            OnBuildModePressedEvent = null;
            OnSelectBuildingEvent = null;
            OnSelectBuildingEvent = null;
            OnRotateBuildingEvent = null;
            OnInventoryKeyEvent = null;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MovementKey = context.ReadValue<Vector2>();

            if (context.performed)
            {
                if (MovementKey.x > 0)
                    OnSelectBuildingEvent?.Invoke(1);
                else if (MovementKey.x < 0)
                    OnSelectBuildingEvent?.Invoke(-1);
            }
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            _screenPosition = context.ReadValue<Vector2>();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnAttackEvent?.Invoke(true);
            else if (context.canceled)
                OnAttackEvent?.Invoke(false);
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnInteractPressedEvent?.Invoke();
                Camera camera = Camera.main;
                Ray cameraRay = camera.ScreenPointToRay(_screenPosition);
                if (Physics.Raycast(cameraRay, out RaycastHit hit, interactionDistance, interactionLayer.value))
                {
                    if (hit.collider.TryGetComponent(out IInteractable interactable))
                    {
                        interactable.Interact();
                    }
                }
            }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnJumpPressedEvent?.Invoke();
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            
        }

        public void OnMouseDelta(InputAction.CallbackContext context)
        {
            MouseDelta =  context.ReadValue<Vector2>();
        }

        public void OnESC(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnESCPressedEvent?.Invoke();
                OnPausePressedEvent?.Invoke();
            }
        }

        public void OnTAB(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnTabPressedEvent?.Invoke();
        }

        public void OnBuildMode(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnBuildModePressedEvent?.Invoke();
        }

        public void OnRotationLeft(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnRotateBuildingEvent?.Invoke(-1);
        }

        public void OnRotationRight(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnRotateBuildingEvent?.Invoke(1);
        }

        public void OnInventoryKey(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnInventoryKeyEvent?.Invoke();
        }
    }
}