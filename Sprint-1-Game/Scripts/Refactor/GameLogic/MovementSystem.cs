using System;
using Microsoft.Xna.Framework;
using Scripts.Game;

public class MovementSystem
{
    private readonly TileGrid _tileGrid;
    private readonly EntityManager _entityManager;
    private readonly PushSystem _pushSystem;
    private readonly TileInteractionSystem _tileInteractionSystem;

    public event Action PlayerDied;

    public MovementSystem(Level level)
    {
        _tileGrid = level.TileGrid;
        _entityManager = level.EntityManager;

        _tileInteractionSystem = new TileInteractionSystem(_tileGrid);
        _pushSystem = new PushSystem(
            _entityManager,
            _tileInteractionSystem);
    }

    public bool TryMove(Entity entity, Direction facing)
    {
        if (!entity.Has<Movable>())
            return false;

        // A dead player cannot move.
        if (entity.EntityType == EntityType.Player &&
            IsDead(entity))
        {
            return false;
        }

        Transform transform = entity.Get<Transform>();
        transform.Facing = facing;

        Point destination = transform.Coord + facing.ToVector();

        if (!TryMoveStep(entity, destination, facing, true))
            return false;

        ResolveTileInteraction(entity, facing);

        return true;
    }

    private bool TryMoveStep(
        Entity entity,
        Point destination,
        Direction facing,
        bool allowPush)
    {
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

            // The pushed entity may itself slide on ice.
            ResolveTileInteraction(other, facing);
        }

        _entityManager.UpdateCoord(entity, destination);
        return true;
    }

    private void ResolveTileInteraction(Entity entity, Direction facing)
    {
        Transform transform = entity.Get<Transform>();

        TileInteractionResult interaction =
            _tileInteractionSystem.GetInteraction(entity, transform.Coord);

        switch (interaction)
        {
            case TileInteractionResult.Death:
                KillPlayer(entity);
                break;

            case TileInteractionResult.Slide:
                Slide(entity, facing);
                break;
        }
    }

    private void Slide(Entity entity, Direction facing)
    {
        while (true)
        {
            if (entity.EntityType == EntityType.Player && IsDead(entity))
                return;

            Transform transform = entity.Get<Transform>();
            Point destination = transform.Coord + facing.ToVector();

            // Sliding stops before an impassable tile or blocking entity.
            if (!TryMoveStep(entity, destination, facing, false))
                return;

            TileInteractionResult interaction =
                _tileInteractionSystem.GetInteraction(entity, destination);

            if (interaction == TileInteractionResult.Death)
            {
                KillPlayer(entity);
                return;
            }

            if (interaction != TileInteractionResult.Slide)
                return;
        }
    }

    private void KillPlayer(Entity entity)
    {
        if (entity.EntityType != EntityType.Player || IsDead(entity))
            return;

        Health health = entity.Get<Health>();

        if (health != null)
            health.Current = 0;

        entity.Add(new Dead());

        PlayerDied?.Invoke();
    }

    private bool IsDead(Entity entity)
    {
        return entity.Has<Dead>();
    }
}
