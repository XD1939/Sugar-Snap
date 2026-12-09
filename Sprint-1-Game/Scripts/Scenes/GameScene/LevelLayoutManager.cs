
using System;
using Microsoft.Xna.Framework;

namespace Scripts.Game;

public class LevelLayoutManager
{
    private const float LevelSceneRatio = 4f / 5f;

    private Point WindowSize;

    public int TileWidth { get; private set; }
    public int TileHeight { get; private set; }

    public int PuzzleOffsetX { get; private set; }
    public int PuzzleOffsetY { get; private set; }

    public LevelLayoutManager(Point windowSize)
    {
        WindowSize = windowSize;
    }

    public void Init(Point levelSize, Point rawTileSize)
    {
        float availableWidth = WindowSize.X * LevelSceneRatio;
        float availableHeight = WindowSize.Y;

        float levelWidth = levelSize.X * rawTileSize.X;
        float levelHeight = levelSize.Y * rawTileSize.Y;

        float scaleX = availableWidth / levelWidth;
        float scaleY = availableHeight / levelHeight;

        float scale = Math.Min(scaleX, scaleY);

        TileWidth = (int)Math.Floor(rawTileSize.X * scale);
        TileHeight = (int)Math.Floor(rawTileSize.Y * scale);

        float renderedWidth = levelSize.X * TileWidth;
        float renderedHeight = levelSize.Y * TileHeight;

        PuzzleOffsetX = (int)Math.Floor(
            (availableWidth - renderedWidth) / 2f);

        PuzzleOffsetY = (int)Math.Floor(
            (availableHeight - renderedHeight) / 2f);
    }

    public void UpdateWindowSize(Point windowSize)
    {
        WindowSize = windowSize;
    }

    public Vector2 GetLevelOffset()
    {
        return new Vector2(PuzzleOffsetX, PuzzleOffsetY);
    }
}

