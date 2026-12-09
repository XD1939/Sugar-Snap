
using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Scripts.Game;

public class InventorySystem
{
    private readonly TileGrid TileGrid;
    private readonly EntityManager EntityManager;
    private readonly TileInteractionSystem TileInteractionSystem;
    public InventorySystem(Level level, TileInteractionSystem tileInteractionSystem)
    {
        TileGrid = level.TileGrid;
        EntityManager = level.EntityManager;
        TileInteractionSystem = tileInteractionSystem;
    }

    public bool TryPickUp(Entity player)
    {
        Inventory inventory = player.Get<Inventory>();

        if (inventory == null)
        {
            return false;
        }

        Transform playerTransform = player.Get<Transform>();
        Point targetCoord = playerTransform.Coord + playerTransform.Facing.ToVector();
        foreach (Entity entity in EntityManager.GetEntitiesAt(targetCoord).ToArray())
        {
            if (!entity.Has<Pickable>())
                continue;

            if (!inventory.AddItem(entity.Id))
                return false;

            EntityManager.RemoveFromSpatialIndex(entity);
        }

        return true;
    }

    public bool TryDrop(Entity player, int inventoryIdx)
    {
        Inventory inventory = player.Get<Inventory>();

        if (inventory == null)
            return false;

        int itemId = inventory.GetItem(inventoryIdx);

        if (itemId == -1)
            return false;

        Entity item = EntityManager.GetEntity(itemId);

        if (item == null)
            return false;

        Transform playerTransform = player.Get<Transform>();
        Transform itemTransform = item.Get<Transform>();

        Point dropCoord = playerTransform.Coord +
                          playerTransform.Facing.ToVector();

        if (!TileGrid.IsValidCoord(dropCoord))
            return false;

        if (EntityManager.HasComponentAt<Blocking>(dropCoord))
            return false;

        if (!TileInteractionSystem.CanEnter(item, dropCoord))
            return false;

        TileType tileType = TileGrid.GetCell(dropCoord).TileType;

        if (item.Has<VineGrowth>() || item.Has<PumpkinGrowth>())
        {
            if (tileType != TileType.Dirt)
                return false;
        }

        inventory.EmptySlot(inventoryIdx);

        itemTransform.Facing = playerTransform.Facing;
        EntityManager.UpdateCoord(item, dropCoord);

        return true;
    }
}
