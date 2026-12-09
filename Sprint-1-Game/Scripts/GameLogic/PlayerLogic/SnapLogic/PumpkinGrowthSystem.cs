using Microsoft.Xna.Framework;

namespace Script.GameLogic.PlayerLogic.SnapLogic;

public class PumpkinGrowthSystem
{
    private readonly EntityFactory EntityFactory;
    private readonly EntityManager EntityManager;
    private readonly TileGrid TileGrid;

    public PumpkinGrowthSystem(
        EntityFactory entityFactory,
        EntityManager entityManager,
        TileGrid tileGrid)
    {
        EntityFactory = entityFactory;
        EntityManager = entityManager;
        TileGrid = tileGrid;
    }

    public bool TryGrow(Entity seed)
    {
        Transform transform = seed.Get<Transform>();
        Point coord = transform.Coord;

        if (!TileGrid.IsValidCoord(coord))
            return false;

        if (TileGrid.GetCell(coord).TileType != TileType.Dirt)
            return false;

        EntityData pumpkinData = new(
            EntityType.Pumpkin,
            coord,
            transform.Facing);

        EntityManager.RemoveEntity(seed.Id);
        EntityFactory.CreateEntity(pumpkinData);

        return true;
    }
}