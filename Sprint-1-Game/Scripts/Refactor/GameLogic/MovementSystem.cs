using Microsoft.Xna.Framework;
using Scripts.Game;

public class MovementSystem
{
    private readonly TileInteractionSystem _tileInteractionSystem;
    private readonly MovementStepSystem _movementStepSystem;
    private readonly SlidingSystem _slidingSystem;
    private readonly HealthSystem _healthSystem;

    public MovementSystem(Level level, HealthSystem healthSystem)
    {
        EntityManager entityManager = level.EntityManager;

        _healthSystem = healthSystem;
        _tileInteractionSystem = new TileInteractionSystem(level.TileGrid);

        PushSystem pushSystem = new PushSystem(
            entityManager,
            _tileInteractionSystem);

        _movementStepSystem = new MovementStepSystem(
            entityManager,
            _tileInteractionSystem,
            pushSystem);

        _slidingSystem = new SlidingSystem(
            _movementStepSystem,
            _tileInteractionSystem,
            _healthSystem);
    }

    public bool TryMove(Entity entity, Direction facing)
    {
        if (!entity.Has<Movable>() || entity.Has<Dead>())
            return false;

        Transform transform = entity.Get<Transform>();
        transform.Facing = facing;

        Point destination = transform.Coord + facing.ToVector();

        if (!_movementStepSystem.TryMoveStep(
            entity,
            destination,
            facing,
            true,
            out Entity pushedEntity))
        {
            return false;
        }

        // Resolve the pushed entity first.
        if (pushedEntity != null)
            ResolveTileInteraction(pushedEntity, facing);

        // Then resolve the entity that initiated movement.
        ResolveTileInteraction(entity, facing);

        return true;
    }

    private void ResolveTileInteraction(Entity entity, Direction facing)
    {
        if (entity.Has<Dead>())
            return;

        Transform transform = entity.Get<Transform>();

        TileInteractionResult interaction =
            _tileInteractionSystem.GetInteraction(entity, transform.Coord);

        switch (interaction)
        {
            case TileInteractionResult.Death:
                _healthSystem.Kill(entity);
                break;

            case TileInteractionResult.Slide:
                _slidingSystem.Slide(entity, facing);
                break;
        }
    }
}