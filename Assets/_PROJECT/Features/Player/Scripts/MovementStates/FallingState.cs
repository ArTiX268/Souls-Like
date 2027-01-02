using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class FallingState : PlayerMovementState
    {
        public FallingState(PlayerDataSO datas, PlayerMovement movement) : base(datas, movement)
        {
        }

        public override void EnterState()
        {
            movement.Gravity = datas.Gravity;
            Debug.Log("enter fall state");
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
