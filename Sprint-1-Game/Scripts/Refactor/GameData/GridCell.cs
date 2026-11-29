using System.Collections.Generic;
using Microsoft.Xna.Framework;

public class GridCell
{
    public Point Position { get; }
    public TileType TileType { get; set; }
    public TileVisual TileVisual { get; set; }
    public GridCell(Point position, TileType tileType, TileVisual tileVisual)
    {
        Position = position;
        TileType = tileType;
        TileVisual = tileVisual;
    }
}