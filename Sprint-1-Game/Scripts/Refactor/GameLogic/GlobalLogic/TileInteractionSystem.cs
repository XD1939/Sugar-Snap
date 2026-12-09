using Microsoft.Xna.Framework;

public class TileInteractionSystem
{
    private readonly TileGrid TileGrid;
    private readonly EntityManager EntityManager;

    public TileInteractionSystem(TileGrid tileGrid, EntityManager entityManager)
    {
        TileGrid = tileGrid;
        EntityManager = entityManager;
    }

    public bool HasVineAt(Point coord)
    {
        return EntityManager.HasComponentAt<VineGrowth>(coord);
    }

    public bool CanEnter(Entity entity, Point coord)
    {
        if (!TileGrid.IsValidCoord(coord))
            return false;

        TileType tileType = TileGrid.GetCell(coord).TileType;

        if (tileType == TileType.Empty)
            return false;

        if (HasVineAt(coord))
            return true;

        return true;
    }

    public bool CanPushInto(Entity entity, Point coord)
    {
        if (!TileGrid.IsValidCoord(coord))
            return false;

        TileType tileType = TileGrid.GetCell(coord).TileType;

        if (tileType == TileType.Lava)
            return false;

        if (tileType == TileType.Water || tileType == TileType.Pit)
            return entity.Has<TerrainFiller>();

        return CanEnter(entity, coord);
    }

    public void FillTile(Entity entity, Point coord)
    {
        if (!entity.Has<TerrainFiller>())
            return;

        TerrainFiller filler = entity.Get<TerrainFiller>();
        TileGridCell cell = TileGrid.GetCell(coord);

        if (cell.TileType == TileType.Water)
        {
            cell.TileType = TileType.WaterFilled;
            cell.TileVisual = filler.WaterVisual;
        }
        else if (cell.TileType == TileType.Pit)
        {
            cell.TileType = TileType.PitFilled;
            cell.TileVisual = filler.PitVisual;
        }
    }


    public TileInteractionResult GetInteraction(Entity entity, Point coord)
    {
        if (!TileGrid.IsValidCoord(coord))
            return TileInteractionResult.Death;

        // Vine makes dangerous terrain safe to walk on.
        if (HasVineAt(coord))
            return TileInteractionResult.None;

        TileType tileType = TileGrid.GetCell(coord).TileType;

        switch (tileType)
        {
            case TileType.Ice:
                return TileInteractionResult.Slide;

            case TileType.Water:
            case TileType.Lava:
            case TileType.Pit:
                return TileInteractionResult.Death;

            default:
                return TileInteractionResult.None;
        }
    }
    public TileType GetTileType(Point coord)
    {
        return TileGrid.GetCell(coord).TileType;
    }
}