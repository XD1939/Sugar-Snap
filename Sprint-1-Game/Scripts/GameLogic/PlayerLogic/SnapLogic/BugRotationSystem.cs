using System.Linq;

namespace Script.GameLogic.PlayerLogic.SnapLogic;

public class BugRotationSystem
{
    private readonly EntityManager EntityManager;

    public BugRotationSystem(EntityManager entityManager)
    {
        EntityManager = entityManager;
    }

    public bool TryRotate(Entity bug)
    {
        Transform bugTransform = bug.Get<Transform>();
        SnapRotation rotation = bug.Get<SnapRotation>();

        if (rotation == null)
            return false;

        int amount = rotation.Clockwise ? 1 : 3;

        Rotate(bugTransform, amount);

        Entity[] entitiesOnBug = EntityManager
            .GetEntitiesAt(bugTransform.Coord)
            .Where(entity => entity.Id != bug.Id)
            .ToArray();

        foreach (Entity entity in entitiesOnBug)
        {
            if (!entity.Has<Rotatable>())
                continue;

            Rotate(entity.Get<Transform>(), amount);
        }

        return true;
    }

    private void Rotate(Transform transform, int amount)
    {
        transform.Facing = (Direction)(
            ((int)transform.Facing + amount) % 4
        );
    }
}