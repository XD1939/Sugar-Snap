using Microsoft.Xna.Framework;

public class TileInteractionSystem
{
    private readonly TileGrid _tileGrid;

    public TileInteractionSystem(TileGrid tileGrid)
    {
        _tileGrid = tileGrid;
    }

    public bool CanEnter(Entity entity, Point coord)
    {
        if (!_tileGrid.IsValidCoord(coord))
            return false;

        TileType tileType = _tileGrid.GetCell(coord).TileType;

        // Add other impassable tile types here if needed.
        return tileType != TileType.Empty;
    }

    public TileInteractionResult GetInteraction(Entity entity, Point coord)
    {
        if (!_tileGrid.IsValidCoord(coord))
            return TileInteractionResult.None;

        TileType tileType = _tileGrid.GetCell(coord).TileType;

        if (tileType == TileType.Ice)
            return TileInteractionResult.Slide;

        if (entity.EntityType == EntityType.Player &&
            (tileType == TileType.Water ||
             tileType == TileType.Lava ||
             tileType == TileType.Pit))
        {
            return TileInteractionResult.Death;
        }

        return TileInteractionResult.None;
    }
}