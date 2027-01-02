using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class WalkState : PlayerMovementState
    {
        public WalkState(PlayerDataSO datas, PlayerMovement movement) : base(datas, movement)
        {
        }

        public override void EnterState()
        {
            movement.Gravity = 0;
            Debug.Log("enter walk state");
        }

        public override void Update()
        {
            Vector2 inputVector = datas.MoveInput.ReadValue<Vector2>();

            Vector3 moveDirection = GetMoveDirection();

            Vector3 acceleration = inputVector != Vector2.zero ?
                moveDirection * datas.Acceleration : -movement.Velocity * datas.Desceleration;

            movement.Acceleration = acceleration;
            movement.MaxSpeedMultiplier = inputVector.magnitude;
        }
    }
}
