using Microsoft.Xna.Framework;

public class MovementSystem
{
    private readonly TileGrid TileGrid;
    private readonly EntityManager EntityManager;
    private readonly PushSystem PushSystem;

    public MovementSystem(TileGrid tileGrid, EntityManager entityManager)
    {
        TileGrid = tileGrid;
        EntityManager = entityManager;

        PushSystem = new PushSystem(entityManager);
    }

    public bool TryMove(Entity entity, Direction facing)
    {
        if (!entity.Has<Movable>())
        {
            return false;
        }

        Transform transform = entity.Get<Transform>();
        transform.Facing = facing;

        Point destination = transform.Coord + facing.ToVector();

        if (!TileGrid.IsValidCoord(destination))
        {
            return false;
        }

        foreach (Entity other in EntityManager.GetEntitiesAt(destination))
        {
            if (other.Id == entity.Id || !other.Has<Blocking>())
            {
                continue;
            }

            if (!other.Has<Pushable>())
            {
                return false;
            }

            Point pushDestination = other.Get<Transform>().Coord + facing.ToVector();

            if (!TileGrid.IsValidCoord(pushDestination))
            {
                return false;
            }

            foreach (Entity pushedObstacle in EntityManager.GetEntitiesAt(pushDestination))
            {
                if (pushedObstacle.Has<Blocking>())
                {
                    return false;
                }
            }

            if (!PushSystem.TryPush(other, facing))
            {
                return false;
            }
        }

        EntityManager.UpdateCoord(entity, destination);

        return true;
    }
}
