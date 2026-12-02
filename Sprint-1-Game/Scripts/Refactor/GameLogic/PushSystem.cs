using Microsoft.Xna.Framework;

public class PushSystem
{
    private readonly EntityManager _entityManager;
    private readonly TileInteractionSystem _tileInteractionSystem;

    public PushSystem(
        EntityManager entityManager,
        TileInteractionSystem tileInteractionSystem)
    {
        _entityManager = entityManager;
        _tileInteractionSystem = tileInteractionSystem;
    }

    public bool TryPush(Entity entity, Direction facing)
    {
        if (!entity.Has<Pushable>())
            return false;

        Transform transform = entity.Get<Transform>();
        Point destination = transform.Coord + facing.ToVector();

        if (!_tileInteractionSystem.CanEnter(entity, destination))
            return false;

        foreach (Entity other in _entityManager.GetEntitiesAt(destination))
        {
            if (other.Id == entity.Id)
                continue;

            if (other.Has<Blocking>())
                return false;
        }

        _entityManager.UpdateCoord(entity, destination);
        return true;
    }
}