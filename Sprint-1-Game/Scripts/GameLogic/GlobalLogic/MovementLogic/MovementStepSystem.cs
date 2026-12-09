using System.Linq;
using Microsoft.Xna.Framework;

public class MovementStepSystem
{
    private readonly EntityManager EntityManager;
    private readonly TileInteractionSystem TileInteractionSystem;
    private readonly PushSystem PushSystem;

    public MovementStepSystem(
        EntityManager entityManager,
        TileInteractionSystem tileInteractionSystem,
        PushSystem pushSystem)
    {
        EntityManager = entityManager;
        TileInteractionSystem = tileInteractionSystem;
        PushSystem = pushSystem;
    }

    public bool TryMoveStep(
        Entity entity,
        Point destination,
        Direction facing,
        bool allowPush,
        out Entity pushedEntity)
    {
        pushedEntity = null;

        if (!TileInteractionSystem.CanEnter(entity, destination))
            return false;

        foreach (Entity other in EntityManager.GetEntitiesAt(destination).ToArray())
        {
            if (other.Id == entity.Id || !other.Has<Blocking>())
                continue;

            if (!allowPush || !other.Has<Pushable>())
                return false;

            if (!PushSystem.TryPush(other, facing))
                return false;

            if (EntityManager.GetEntity(other.Id) != null)
                pushedEntity = other;
        }

        EntityManager.UpdateCoord(entity, destination);
        return true;
    }
}