using ArTiX.Utils;
using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public abstract class PlayerMovementState : IState
    {
        protected readonly PlayerDataSO datas;
        protected readonly PlayerMovement movement;

        protected Vector3 GetMoveDirection()
        {
            Vector3 camForward = Camera.main.transform.forward;
            camForward.y = 0;
            camForward.Normalize();
            Vector3 camRight = Camera.main.transform.right;
            camRight.y = 0;
            camRight.Normalize();

            return Vector3.ClampMagnitude(
                vector: camRight * movement.MoveInput.x + camForward * movement.MoveInput.y,
                maxLength: 1
            );
        }

        public PlayerMovementState(PlayerDataSO datas, PlayerMovement movement)
        {
            this.datas = datas;
            this.movement = movement;
        }

        public virtual void EnterState() { }
        public virtual void Update() { }
        public virtual void ExitState() { }
    }
}
