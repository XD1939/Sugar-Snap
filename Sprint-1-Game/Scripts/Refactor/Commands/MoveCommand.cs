public class MoveCommand : ICommand
{
    private readonly Entity Entity;
    private readonly Direction Facing;
    private readonly MovementSystem MovementSystem;

    public MoveCommand(Entity entity,Direction facing,MovementSystem movementSystem)
    {
        Entity = entity;
        Facing = facing;
        MovementSystem = movementSystem;
    }

    public void Execute()
    {
         MovementSystem.TryMove(Entity, Facing);
    }
}