using Microsoft.Xna.Framework;

public class MovementStepSystem
{
    private readonly EntityManager _entityManager;
    private readonly TileInteractionSystem _tileInteractionSystem;
    private readonly PushSystem _pushSystem;

    public MovementStepSystem(
        EntityManager entityManager,
        TileInteractionSystem tileInteractionSystem,
        PushSystem pushSystem)
    {
        _entityManager = entityManager;
        _tileInteractionSystem = tileInteractionSystem;
        _pushSystem = pushSystem;
    }

    public bool TryMoveStep(
        Entity entity,
        Point destination,
        Direction facing,
        bool allowPush,
        out Entity pushedEntity)
    {
        pushedEntity = null;

        if (!_tileInteractionSystem.CanEnter(entity, destination))
            return false;

        foreach (Entity other in _entityManager.GetEntitiesAt(destination))
        {
            if (other.Id == entity.Id || !other.Has<Blocking>())
                continue;

            if (!allowPush || !other.Has<Pushable>())
                return false;

            if (!_pushSystem.TryPush(other, facing))
                return false;

            pushedEntity = other;
        }

        _entityManager.UpdateCoord(entity, destination);
        return true;
    }
}