using System;
using Microsoft.Xna.Framework;

public class TileGrid
{
    private readonly TileGridCell[,] _tileGridArray;

    public int Width { get; }
    public int Height { get; }

    public TileGrid(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentOutOfRangeException();

        Width = width;
        Height = height;

        _tileGridArray = new TileGridCell[Width, Height];

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                Point coord = new(x, y);

                _tileGridArray[x, y] = new TileGridCell(
                    coord,
                    TileType.Empty,
                    TileVisual.Default
                );
            }
        }
    }

    public bool IsValidCoord(Point coord)
    {
        return coord.X >= 0 && coord.X < Width &&
               coord.Y >= 0 && coord.Y < Height;
    }

    public TileGridCell GetCell(Point coord)
    {
        if (!IsValidCoord(coord))
            throw new ArgumentOutOfRangeException(nameof(coord));

        return _tileGridArray[coord.X, coord.Y];
    }

    public void SetTileType(Point coord, TileType tileType)
    {
        GetCell(coord).TileType = tileType;
    }

    public void SetTileVisual(Point coord, TileVisual tileVisual)
    {
        GetCell(coord).TileVisual = tileVisual;
    }
    public TileGrid Clone()
    {
        TileGrid clone = new(Width, Height);

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                clone._tileGridArray[x, y] =
                    _tileGridArray[x, y].Clone();
            }
        }

        return clone;
    }
}