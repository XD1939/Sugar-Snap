using Microsoft.Xna.Framework;

namespace Script.GameLogic.PlayerLogic.SnapLogic;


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

        if (!TileGrid.IsValidCoord(coord))
            return false;

        if (TileGrid.GetCell(coord).TileType != TileType.Dirt)
            return false;

        Direction facing = transform.Facing;
        Point offset = facing.ToVector();

        EntityManager.RemoveEntity(seed.Id);
        CreateVine(coord, facing);

        Point nextCoord = coord + offset;

        while (TileGrid.IsValidCoord(nextCoord))
        {
            if (EntityManager.HasComponentAt<Blocking>(nextCoord))
                break;

            TileGridCell cell = TileGrid.GetCell(nextCoord);

            if (cell.TileType == TileType.Ice)
            {
                cell.TileType = TileType.Dirt;
                cell.TileVisual = TileVisual.Dirt;
                CreateVine(nextCoord, facing);
                break;
            }

            if (!EntityManager.HasComponentAt<VineGrowth>(nextCoord))
                CreateVine(nextCoord, facing);

            nextCoord += offset;
        }

        return true;
    }

    private void CreateVine(Point coord, Direction facing)
    {
        EntityData vineData = new(EntityType.Vine, coord, facing);
        EntityFactory.CreateEntity(vineData);
    }
}