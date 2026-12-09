
using System;
using Microsoft.Xna.Framework;
using Scripts.Game;

public class GameplayController
{
    private Level Level;
    private PlayerTurnSystem PlayerTurnSystem;
    private MovementSystem MovementSystem;
    private InventorySystem InventorySystem;
    private SnapSystem SnapSystem;
    private EnemyTurnSystem EnemyTurnSystem;
    private readonly CommandHistory CommandHistory;
    public event Action PlayerDied;
    private HealthDamageSystem HealthSystem;
    public GameplayController(Level level, CommandHistory commandHistory)
    {
        CommandHistory = commandHistory;
        SetLevel(level);
    }

    public void SetLevel(Level level)
    {
         if (HealthSystem != null)
        HealthSystem.EntityDied -= OnEntityDied;

        Level = level;
        HealthSystem = new HealthDamageSystem(Level.EntityManager);
        HealthSystem.EntityDied += OnEntityDied;

        MovementSystem = new MovementSystem(Level, HealthSystem);
        InventorySystem = new InventorySystem(Level);
        SnapSystem = new SnapSystem(Level, HealthSystem);
        EnemyTurnSystem = new EnemyTurnSystem(Level, HealthSystem);
    }
    private void OnEntityDied(Entity entity)
    {
        if (entity.EntityType == EntityType.Player)
            PlayerDied?.Invoke();
    }
    public bool Execute(ICommand command, bool wasSnap = false)
    {
        if (!CommandHistory.ExecuteCommand(command, Level))
            return false;

        EnemyTurnSystem.TakeTurn(Level.Player, wasSnap);

        return true;
    }

    public bool Move(Direction facing)
    {
        MoveCommand command = new(Level.Player, facing, MovementSystem);
        return Execute(command);
    }

    public bool PickUp()
    {

        PickUpItemCommand command = new(Level.Player, InventorySystem);
        return Execute(command);
    }

    public bool Drop(int inventoryIdx)
    {
        DropItemCommand command = new(Level.Player, inventoryIdx, InventorySystem);
        return Execute(command);
    }
    public bool Snap()
    {
        SnapCommand command = new(Level.Player, SnapSystem);
        return Execute(command, true);
    }
    public Level Undo()
    {
        Level = CommandHistory.Undo(Level);
        SetLevel(Level);
        return Level;
    }
}
