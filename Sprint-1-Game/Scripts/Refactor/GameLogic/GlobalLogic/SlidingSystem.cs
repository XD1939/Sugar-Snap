using Microsoft.Xna.Framework;

public class SlidingSystem
{
    private readonly MovementStepSystem _movementStepSystem;
    private readonly TileInteractionSystem _tileInteractionSystem;
    private readonly HealthDamageSystem _healthSystem;

    public SlidingSystem(
        MovementStepSystem movementStepSystem,
        TileInteractionSystem tileInteractionSystem,
        HealthDamageSystem healthSystem)
    {
        _movementStepSystem = movementStepSystem;
        _tileInteractionSystem = tileInteractionSystem;
        _healthSystem = healthSystem;
    }

    public void Slide(Entity entity, Direction facing)
    {
        while (true)
        {
            if (entity.Has<Dead>())
                return;

            Transform transform = entity.Get<Transform>();
            Point destination = transform.Coord + facing.ToVector();

            // Sliding does not push other entities.
            if (!_movementStepSystem.TryMoveStep(
                entity,
                destination,
                facing,
                false,
                out _))
            {
                return;
            }

            TileInteractionResult interaction =
                _tileInteractionSystem.GetInteraction(entity, destination);

            if (interaction == TileInteractionResult.Death)
            {
                _healthSystem.Kill(entity);
                return;
            }

            if (interaction != TileInteractionResult.Slide)
                return;
        }
    }
}