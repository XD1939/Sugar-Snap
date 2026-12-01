
public class DropItemCommand : ICommand
{
    private readonly Entity Player;
    private readonly int InventoryIdx;
    private readonly InventorySystem InventorySystem;

    public DropItemCommand(Entity player, int inventoryIdx, InventorySystem inventorySystem)
    {
        Player = player;
        InventoryIdx = inventoryIdx;
        InventorySystem = inventorySystem;
    }

    public bool Execute()
    {
        return InventorySystem.TryDrop(Player, InventoryIdx);
    }
}
