
public class PickUpItemCommand : ICommand
{
    private readonly Entity Entity;
    private readonly Entity Player;
    private readonly InventorySystem InventorySystem;

    public PickUpItemCommand(Entity entity,Entity player,InventorySystem inventorySystem)
    {
        Entity = entity;
        Player = player;
        InventorySystem = inventorySystem;
    }

    public bool Execute()
    {
        return InventorySystem.TryPickUp(Entity, Player);
    }
}
