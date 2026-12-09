using Microsoft.Xna.Framework;
using Scripts.Game;

public class MovementSystem
{
    private readonly TileInteractionSystem TileInteractionSystem;
    private readonly MovementStepSystem MovementStepSystem;
    private readonly SlidingSystem SlidingSystem;
    private readonly HealthDamageSystem HealthDamageSystem;

    public MovementSystem(Level level, HealthDamageSystem healthDamageSystem)
    {
        EntityManager entityManager = level.EntityManager;

        HealthDamageSystem = healthDamageSystem;
        TileInteractionSystem = new TileInteractionSystem(
    level.TileGrid,
    level.EntityManager);

        PushSystem pushSystem = new PushSystem(entityManager, TileInteractionSystem);

        MovementStepSystem = new MovementStepSystem(entityManager, TileInteractionSystem, pushSystem);

        SlidingSystem = new SlidingSystem(MovementStepSystem, TileInteractionSystem, HealthDamageSystem);
    }
    public bool FrontTileIsNotDeath(Entity entity, Direction facing)
    {
        Transform transform = entity.Get<Transform>();
        transform.Facing = facing;
        Point destination = transform.Coord + facing.ToVector();
        return TileInteractionSystem.GetInteraction(entity, destination) != TileInteractionResult.Death;
    }
    public bool TryMove(Entity entity, Direction facing)
    {
        if (!entity.Has<Movable>() || entity.Has<Dead>())
            return false;

        Transform transform = entity.Get<Transform>();
        transform.Facing = facing;

        Point destination = transform.Coord + facing.ToVector();

        if (!MovementStepSystem.TryMoveStep(
            entity,
            destination,
            facing,
            true,
            out Entity pushedEntity))
        {
            return false;
        }

        if (pushedEntity != null)
            ResolveTileInteraction(pushedEntity, facing);

        ResolveTileInteraction(entity, facing);

        return true;
    }

    private void ResolveTileInteraction(Entity entity, Direction facing)
    {
        if (entity.Has<Dead>())
            return;

        Transform transform = entity.Get<Transform>();

        TileInteractionResult interaction =
            TileInteractionSystem.GetInteraction(entity, transform.Coord);

        switch (interaction)
        {
            case TileInteractionResult.Death:
                HealthDamageSystem.Kill(entity);
                break;

            case TileInteractionResult.Slide:
                SlidingSystem.Slide(entity, facing);
                break;
            case TileInteractionResult.None:
                break;
        }
    }
}