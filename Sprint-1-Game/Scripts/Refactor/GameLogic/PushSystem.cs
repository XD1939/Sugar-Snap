using Microsoft.Xna.Framework;

public class PushSystem
{
    private readonly EntityManager EntityManager;

    public PushSystem(EntityManager entityManager)
    {
        EntityManager = entityManager;
    }

    public bool TryPush(Entity entity, Direction facing)
    {
        if (!entity.Has<Pushable>())
        {
            return false;
        }

        Transform transform = entity.Get<Transform>();

        Point destination = transform.Coord + facing.ToVector();

        EntityManager.UpdateCoord(entity, destination);

        return true;
    }
}