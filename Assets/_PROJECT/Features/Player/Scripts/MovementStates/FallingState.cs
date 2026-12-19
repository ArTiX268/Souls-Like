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
        }
    }
}
