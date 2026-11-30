using System.Collections.Generic;
using Microsoft.Xna.Framework;

public class TileGridCell
{
    public Point Position { get; }
    public TileType TileType { get; set; }
    public TileVisual TileVisual { get; set; }
    public TileGridCell(Point position, TileType tileType, TileVisual tileVisual)
    {
        Position = position;
        TileType = tileType;
        TileVisual = tileVisual;
    }
}