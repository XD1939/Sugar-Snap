
using System;
using Microsoft.Xna.Framework;
using Scripts.Game;

public class GameplayController
{
    private Level Level;
    private MovementSystem MovementSystem;
    private InventorySystem InventorySystem;
    private SnapSystem SnapSystem;
    private EnemyTurnSystem EnemyTurnSystem;
    private readonly CommandHistory CommandHistory;
    public event Action PlayerDied;
    public GameplayController(Level level, CommandHistory commandHistory)
    {
        CommandHistory = commandHistory;
        SetLevel(level);
    }

    public void SetLevel(Level level)
    {
        Level = level;

        MovementSystem = new MovementSystem(Level);
        MovementSystem.PlayerDied += OnPlayerDied;
        InventorySystem = new InventorySystem(Level);
        SnapSystem = new SnapSystem(Level);
        EnemyTurnSystem = new EnemyTurnSystem(Level);
    }
    private void OnPlayerDied()
    {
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
