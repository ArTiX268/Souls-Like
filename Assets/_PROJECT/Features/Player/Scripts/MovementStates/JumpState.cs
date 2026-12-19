
using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class JumpState : PlayerMovementState
    {
        public JumpState(PlayerDataSO datas, PlayerMovement movement) : base(datas, movement)
        {
        }

        public override void EnterState()
        {
            Debug.Log("Jump");

            movement.Gravity = datas.Gravity;
            movement.SetYVelocity(datas.InitialJumpVelocity);

            movement.IsJumping = true;
        }

        public override void ExitState()
        {
            movement.IsJumping = false;
            movement.Gravity = 0;
        }
    }
}
