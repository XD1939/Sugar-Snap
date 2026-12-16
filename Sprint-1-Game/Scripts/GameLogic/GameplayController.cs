
using System;
using Microsoft.Xna.Framework;
using Scripts.Game;

public class GameplayController
{
    private Level Level;
    private PlayerTurnSystem PlayerTurnSystem;
    private TileInteractionSystem TileInteractionSystem;
    private MovementSystem MovementSystem;
    private EnemyTurnSystem EnemyTurnSystem;
    private readonly CommandHistory CommandHistory;
    public event Action PlayerDied;
    private HealthDamageSystem HealthDamageSystem;
    public GameplayController(Level level, CommandHistory commandHistory)
    {
        CommandHistory = commandHistory;
        SetLevel(level);
    }

    public void SetLevel(Level level)
    {
        if (HealthDamageSystem != null)
            HealthDamageSystem.EntityDied -= OnEntityDied;

        Level = level;
        HealthDamageSystem = new HealthDamageSystem(Level.EntityManager);
        HealthDamageSystem.EntityDied += OnEntityDied;

        TileInteractionSystem = new TileInteractionSystem(
            level.TileGrid,
            level.EntityManager);
        MovementSystem = new MovementSystem(Level, HealthDamageSystem);
        PlayerTurnSystem = new PlayerTurnSystem(Level, HealthDamageSystem, TileInteractionSystem);
        EnemyTurnSystem = new EnemyTurnSystem(Level, HealthDamageSystem);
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
    public bool SetFacing(Direction facing)
    {
        FacingCommand command = new(Level.Player, facing, PlayerTurnSystem);
        return CommandHistory.ExecuteCommand(command, Level);
    }
    public bool PickUp()
    {

        PickUpItemCommand command = new(Level.Player, PlayerTurnSystem);
        return Execute(command);
    }

    public bool Drop(int inventoryIdx)
    {
        DropItemCommand command = new(Level.Player, inventoryIdx, PlayerTurnSystem);
        return Execute(command);
    }
    public bool Snap()
    {
        SnapCommand command = new(Level.Player, PlayerTurnSystem);
        return Execute(command, true);
    }
    public Level Undo()
    {
        Level = CommandHistory.Undo(Level);
        SetLevel(Level);
        return Level;
    }
}
