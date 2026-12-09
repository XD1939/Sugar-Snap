using System.Collections.Generic;
using Microsoft.Xna.Framework;

public class TileGridCell
{
    public Point Coord { get; }
    public TileType TileType { get; set; }
    public TileVisual TileVisual { get; set; }
    public TileGridCell(Point coord, TileType tileType, TileVisual tileVisual)
    {
        Coord = coord;
        TileType = tileType;
        TileVisual = tileVisual;
    }
    public TileGridCell Clone()
    {
        return new TileGridCell(Coord, TileType, TileVisual);
    }
}