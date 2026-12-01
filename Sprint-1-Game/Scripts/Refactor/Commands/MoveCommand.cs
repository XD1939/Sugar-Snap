public class MoveCommand : ICommand
{
    private readonly Entity Entity;
    private readonly Direction Facing;
    private readonly MovementSystem MovementSystem;

    public MoveCommand(Entity entity, Direction facing, MovementSystem movementSystem)
    {
        Entity = entity;
        Facing = facing;
        MovementSystem = movementSystem;
    }

    public bool Execute()
    {
        return MovementSystem.TryMove(Entity, Facing);
    }
}