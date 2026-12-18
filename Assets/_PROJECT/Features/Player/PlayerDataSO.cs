using UnityEngine;
using UnityEngine.InputSystem;

namespace ArTiX.SoulsLike.Player
{
    [CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Scriptable Objects/PlayerDataSO")]
    public class PlayerDataSO : ScriptableObject
    {
        [SerializeField] private InputActionReference moveInput;

        public InputAction MoveInput
        {
            get
            {
                moveInput.action.Enable();
                return moveInput.action;
            }
        }

        [SerializeField, Min(0)] private float maxWalkSpeed;
        [SerializeField, Min(0)] private float acceleration;
        [SerializeField, Min(0)] private float desceleration;
        [SerializeField, Min(0)] private float maxSlopeAngle;
        [SerializeField] private LayerMask environmentLayer;

        public float MaxWalkSpeed => maxWalkSpeed;
        public float Acceleration => acceleration;
        public float Desceleration => desceleration;
        public float MaxSlopeAngle => maxSlopeAngle;
        public LayerMask EnvironmentLayer => environmentLayer;
    }
}
