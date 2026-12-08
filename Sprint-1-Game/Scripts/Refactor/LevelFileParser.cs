
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;

namespace Scripts.Game;

public class LevelFileParser
{
    private const char Delimiter = ',';
    private const char SecondaryDelimiter = '.';

    private const int NameIdx = 0;
    private const int WidthIdx = 1;
    private const int HeightIdx = 2;
    private const int FogOfWarIdx = 3;

    private const int TileStartRow = 1;
    private const int SeparatorRowCount = 1;

    public LevelData Parse(string filePath)
    {
        string[][] rows = TokenizeFromFile(filePath);

        string[] header = rows[0];

        string name = header[NameIdx];
        int width = int.Parse(header[WidthIdx]);
        int height = int.Parse(header[HeightIdx]);
        bool fogOfWar = header[FogOfWarIdx] == "Dark";

        TileGrid tileGrid = ParseTiles(rows, width, height);
        List<EntityData> entities = ParseEntities(rows, width, height);

        return new LevelData(name, fogOfWar, tileGrid, entities);
    }

    private string[][] TokenizeFromFile(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        string[][] rows = new string[lines.Length][];

        for (int i = 0; i < lines.Length; i++)
        {
            rows[i] = lines[i].Split(
                Delimiter,
                StringSplitOptions.TrimEntries);
        }

        return rows;
    }

    private TileGrid ParseTiles(string[][] rows, int width, int height)
    {
        TileGrid tileGrid = new(width, height);

        for (int y = 0; y < height; y++)
        {
            string[] tileTokens = rows[TileStartRow + y];

            for (int x = 0; x < width; x++)
            {
                Point coord = new(x, y);
                ParseTile(tileTokens[x], coord, tileGrid);
            }
        }

        return tileGrid;
    }

    private List<EntityData> ParseEntities(string[][] rows, int width, int height)
    {
        List<EntityData> entities = new();

        int entityStartRow = TileStartRow + height + SeparatorRowCount;

        for (int y = 0; y < height; y++)
        {
            string[] entityTokens = rows[entityStartRow + y];

            for (int x = 0; x < width; x++)
            {
                Point coord = new(x, y);

                if (TryParseEntity(entityTokens[x], coord, out EntityData entityData))
                {
                    entities.Add(entityData);

                }

            }
        }

        return entities;
    }

    private void ParseTile(string token, Point coord, TileGrid tileGrid)
    {
        string[] parts = token.Split(SecondaryDelimiter);

        TileType tileType = TileTypeExtensions.FromCsvToken(parts[0]);

        TileVisual tileVisual = TileVisual.Default;

        if (parts.Length > 1)
        {
            tileVisual = TileVisualExtensions.FromCsvToken(parts[1]);
        }

        TileGridCell cell = tileGrid.GetCell(coord);

        cell.TileType = tileType;
        cell.TileVisual = tileVisual;
    }

    private bool TryParseEntity(
        string token,
        Point coord,
        out EntityData entityData)
    {
        entityData = null;

        if (token == "_")
        {
            return false;
        }

        string[] parts = token.Split(SecondaryDelimiter);

        EntityType entityType = EntityTypeExtensions.FromCsvToken(parts[0]);

        Direction direction = Direction.South;

        if (parts.Length > 1)
        {
            direction = DirectionExtensions.FromCsvToken(parts[1]);
        }

        entityData = new EntityData(entityType, coord, direction);

        return true;
    }
}
