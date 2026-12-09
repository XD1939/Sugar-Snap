using Microsoft.Xna.Framework;

public class TileInteractionSystem
{
    private readonly TileGrid TileGrid;

    public TileInteractionSystem(TileGrid tileGrid)
    {
        TileGrid = tileGrid;
    }

    public bool CanEnter(Entity entity, Point coord)
    {
        if (!TileGrid.IsValidCoord(coord))
            return false;

        TileType tileType = TileGrid.GetCell(coord).TileType;

        // Add other impassable tile types here if needed.
        return tileType != TileType.Empty;
    }

    public TileInteractionResult GetInteraction(Entity entity, Point coord)
    {
        if (!TileGrid.IsValidCoord(coord))
            return TileInteractionResult.None;

        TileType tileType = TileGrid.GetCell(coord).TileType;

        if (tileType == TileType.Ice)
            return TileInteractionResult.Slide;

        if (
            tileType == TileType.Water ||
             tileType == TileType.Lava ||
             tileType == TileType.Pit)
        {
            return TileInteractionResult.Death;
        }

        return TileInteractionResult.None;
    }
}