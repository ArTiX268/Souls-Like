using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerInput))]
    public class Player : MonoBehaviour
    {
        [SerializeField] private PlayerVisual visual;
        private PlayerMovement movement;
        private PlayerInput    input;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            input    = GetComponent<PlayerInput>();

            input.OnJump += Jump;
            input.OnRoll += Roll;
        }

        private void Update()
        {
            movement.MoveInput = input.MoveInput;
        }

        private void LateUpdate()
        {
            visual.SetVelocity(movement.Velocity);
        }

        private void Jump()
        {
            movement.Jump();
        }

        private void Roll()
        {
            movement.Roll();
        }

        private void OnDestroy()
        {
            input.OnJump -= Jump;
            input.OnRoll -= Roll;
        }
    }
}
