
public class DropItemCommand : ICommand
{
    private readonly Entity Player;
    private readonly int InventoryIdx;
    private readonly PlayerTurnSystem PlayerTurnSystem;

    public DropItemCommand(Entity player, int inventoryIdx, PlayerTurnSystem playerTurnSystem)
    {
        Player = player;
        InventoryIdx = inventoryIdx;
        PlayerTurnSystem = playerTurnSystem;
    }

    public bool Execute()
    {
        return PlayerTurnSystem.TryDrop(Player, InventoryIdx)&& false;
    }
}
