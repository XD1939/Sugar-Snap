
using Microsoft.Xna.Framework;
using Scripts.Game;

public class GameplayController
{
    private Level Level;
    private MovementSystem MovementSystem;
    private InventorySystem InventorySystem;

    private readonly CommandHistory CommandHistory;

    public GameplayController(Level level,CommandHistory commandHistory)
    {
        CommandHistory = commandHistory;
        SetLevel(level);
    }

    public void SetLevel(Level level)
    {
        Level = level;
        MovementSystem = new MovementSystem(Level);
        InventorySystem = new InventorySystem(Level);
    }

    public bool Execute(ICommand command)
    {
        return CommandHistory.ExecuteCommand(command, Level);
    }

    public bool Move(Direction facing)
    {
        MoveCommand command = new(Level.Player,facing,MovementSystem);
        return Execute(command);
    }

    public bool PickUp()
    {
        Transform playerTransform = Level.Player.Get<Transform>();

        Point targetCoord = playerTransform.Coord + playerTransform.Facing.ToVector();

        foreach (Entity entity in Level.EntityManager.GetEntitiesAt(targetCoord))
        {
            if (!entity.Has<Pickable>())
                continue;
            PickUpItemCommand command = new(entity,Level.Player,InventorySystem);
            return Execute(command);
        }
        return false;
    }

    public bool Drop(int inventoryIdx)
    {
        DropItemCommand command = new(Level.Player,inventoryIdx,InventorySystem);
        return Execute(command);
    }

    public Level Undo()
    {
        Level = CommandHistory.Undo(Level);
        SetLevel(Level);
        return Level;
    }
}
