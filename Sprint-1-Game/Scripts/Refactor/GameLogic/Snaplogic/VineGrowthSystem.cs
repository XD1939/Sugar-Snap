using Microsoft.Xna.Framework;
using Scripts.Game;

public class VineGrowthSystem
{
    private readonly TileGrid TileGrid;
    private readonly EntityManager EntityManager;
    private readonly EntityFactory EntityFactory;

    public VineGrowthSystem(
        TileGrid tileGrid,
        EntityManager entityManager,
        EntityFactory entityFactory)
    {
        TileGrid = tileGrid;
        EntityManager = entityManager;
        EntityFactory = entityFactory;
    }

    public bool TryGrow(Entity seed)
    {
        Transform transform = seed.Get<Transform>();

        Point coord = transform.Coord;
        Point offset = transform.Facing.ToVector();

        Point nextCoord = coord + offset;

        bool grew = false;

        while (TileGrid.IsValidCoord(nextCoord))
        {
            bool blocked = false;

            foreach (Entity entity in EntityManager.GetEntitiesAt(nextCoord))
            {
                if (entity.Has<Blocking>())
                {
                    blocked = true;
                    break;
                }
            }

            if (blocked)
                break;

            EntityData vineData = new(
                EntityType.Vine,
                nextCoord,
                transform.Facing
            );

            EntityFactory.CreateEntity(vineData);

            grew = true;
            nextCoord += offset;
        }

        if (grew)
        {
            EntityManager.RemoveEntity(seed.Id);
        }

        return grew;
    }
}