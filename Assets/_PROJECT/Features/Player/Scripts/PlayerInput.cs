using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ArTiX.SoulsLike.Player
{
    public class PlayerInput : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference moveInput;
        [SerializeField] private InputActionReference jumpInput;
        [SerializeField] private InputActionReference rollInput;

        public Vector2 MoveInput { get; private set; }

        public event Action OnJump;
        public event Action OnRoll;

        private void Awake()
        {
            moveInput.action.Enable();
            jumpInput.action.Enable();
            rollInput.action.Enable();

            jumpInput.action.performed += Jump;
            rollInput.action.performed += Roll;
        }

        private void Update()
        {
            MoveInput = Vector2.ClampMagnitude(moveInput.action.ReadValue<Vector2>(), 1);
        }

        private void Jump(InputAction.CallbackContext ctxt)
        {
            OnJump();
        }

        private void Roll(InputAction.CallbackContext ctxt)
        {
            OnRoll();
        }

        private void OnDestroy()
        {
            jumpInput.action.performed -= Jump;
            rollInput.action.performed -= Roll;
        }
    }
}
