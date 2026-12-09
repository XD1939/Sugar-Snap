using System.Linq;
using Microsoft.Xna.Framework;

public class PushSystem
{
    private readonly EntityManager EntityManager;
    private readonly TileInteractionSystem TileInteractionSystem;

    public PushSystem(
        EntityManager entityManager,
        TileInteractionSystem tileInteractionSystem)
    {
        EntityManager = entityManager;
        TileInteractionSystem = tileInteractionSystem;
    }

    public bool TryPush(Entity entity, Direction facing)
    {
        if (!entity.Has<Pushable>())
            return false;

        Transform transform = entity.Get<Transform>();
        Point destination = transform.Coord + facing.ToVector();

        if (!TileInteractionSystem.CanPushInto(entity, destination))
            return false;

        foreach (Entity other in EntityManager.GetEntitiesAt(destination).ToArray())
        {
            if (other.Id == entity.Id)
                continue;

            if (other.Has<Blocking>())
                return false;
        }

        TileType destinationType = TileInteractionSystem.GetTileType(destination);

        if (destinationType == TileType.Water ||
            destinationType == TileType.Pit ||
            destinationType == TileType.Lava)
        {
            TileInteractionSystem.FillTile(entity, destination);
            EntityManager.RemoveEntity(entity.Id);
            return true;
        }

        EntityManager.UpdateCoord(entity, destination);
        return true;
    }
}