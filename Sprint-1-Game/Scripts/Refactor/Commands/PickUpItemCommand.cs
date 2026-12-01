
public class PickUpItemCommand : ICommand
{
    private readonly Entity Player;
    private readonly InventorySystem InventorySystem;

    public PickUpItemCommand(Entity player, InventorySystem inventorySystem)
    {
        Player = player;
        InventorySystem = inventorySystem;
    }

    public bool Execute()
    {
        return InventorySystem.TryPickUp(Player);
    }
}
