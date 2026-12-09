using Microsoft.Xna.Framework;

public class SlidingSystem
{
    private readonly MovementStepSystem MovementStepSystem;
    private readonly TileInteractionSystem TileInteractionSystem;
    private readonly HealthDamageSystem HealthDamageSystem;

    public SlidingSystem(
        MovementStepSystem movementStepSystem,
        TileInteractionSystem tileInteractionSystem,
        HealthDamageSystem healthDamageSystem)
    {
        MovementStepSystem = movementStepSystem;
        TileInteractionSystem = tileInteractionSystem;
        HealthDamageSystem = healthDamageSystem;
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
            if (!MovementStepSystem.TryMoveStep(
                entity,
                destination,
                facing,
                false,
                out _))
            {
                return;
            }

            TileInteractionResult interaction =
                TileInteractionSystem.GetInteraction(entity, destination);

            if (interaction == TileInteractionResult.Death)
            {
                HealthDamageSystem.Kill(entity);
                return;
            }

            if (interaction != TileInteractionResult.Slide)
                return;
        }
    }
}