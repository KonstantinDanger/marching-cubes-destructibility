namespace Entity.Components.StateMachine
{ 
    public class PlayerStateMachine : StateMachine
    {
        public PlayerStateMachine(Player player)
        {
            AddState(new PlayerMovementState(player, this))
            .AddState(new PlayerAirborneState(player, this))
            .AddState(new PlayerCrouchState(player, this))
            .StartWith<PlayerMovementState>();
        }
    }
}
