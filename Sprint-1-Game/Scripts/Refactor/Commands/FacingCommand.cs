public class FacingCommand : ICommand
{
    private readonly Entity Entity;
    private readonly Direction Facing;
    private readonly PlayerTurnSystem PlayerTurnSystem;

    public FacingCommand(Entity entity, Direction facing, PlayerTurnSystem playerTurnSystem)
    {
        Entity = entity;
        Facing = facing;
        PlayerTurnSystem = playerTurnSystem;
    }

    public bool Execute()
    {
        return PlayerTurnSystem.TrySetFacing(Entity, Facing);
    }
}