using System.Linq;
using Scripts.Game;

public class PlayerTurnSystem
{
    private readonly InventorySystem InventorySystem;
    private readonly SnapSystem SnapSystem;
    private readonly FacingSystem FacingSystem;
    public PlayerTurnSystem(Level level, HealthDamageSystem healthDamageSystem, TileInteractionSystem tileInteractionSystem)
    {
        InventorySystem = new InventorySystem(level, tileInteractionSystem);
        SnapSystem = new SnapSystem(level, healthDamageSystem);
        FacingSystem = new FacingSystem();
    }
    public bool TrySnap(Entity player)
    {
        return SnapSystem.TrySnap(player);
    }
    public bool TryPickUp(Entity player)
    {
        return InventorySystem.TryPickUp(player);
    }
    public bool TryDrop(Entity player, int inventoryIdx)
    {
        return InventorySystem.TryDrop(player, inventoryIdx);
    }
    public bool TrySetFacing(Entity player, Direction facing)
    {
        return FacingSystem.TrySetFacing(player, facing);
    }
}