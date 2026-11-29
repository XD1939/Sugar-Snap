using System;
using System.IO;
using Microsoft.Xna.Framework;

namespace Scripts.Game;

public class LevelFileParser()
{
    private readonly string Delimiter = ",";
    private readonly string SecondaryDelimiter = ".";
    private readonly int NameIdx = 0;
    private readonly int WidthIdx = 1;
    private readonly int HeightIdx = 2;
    private readonly int FogOfWarIdx = 3;
    private readonly int NumOfSpacerRow = 1;
    private readonly int NumOfMegaDataRow = 1;
    private readonly int TileTypeIdx = 0;
    private readonly int TileVisualIdx = 0;

    public int GridWidth;
    public int GridHeight;

    public string GetLevelName(string[] levelFile)
    {
        string[] headerParts = levelFile[0].Split(Delimiter);
        return headerParts[NameIdx];
    }

    public int GetLevelWidth(string[] levelFile)
    {
        string[] headerParts = levelFile[0].Split(Delimiter);
        return int.Parse(headerParts[WidthIdx]);
    }

    public int GetLevelHeight(string[] levelFile)
    {
        string[] headerParts = levelFile[0].Split(Delimiter);
        return int.Parse(headerParts[HeightIdx]);
    }

    public bool GetFogOfWar(string[] levelFile)
    {
        string[] headerParts = levelFile[0].Split(Delimiter);
        string fogOfWarIndicator = headerParts[FogOfWarIdx];
        return fogOfWarIndicator.Equals("Dark");
    }

    public string[] TokenizeFromFile(string filePath)
    {
        string content = File.ReadAllText(filePath);

        return content
            .Replace("\r\n", ",")
            .Replace('\r', ',')
            .Replace('\n', ',')
            .Split(Delimiter);
    }
    public GridCell NewGridCellFromFile(int x, int y, string[] levelFile)
    {
        GridWidth = int.Parse(levelFile[WidthIdx]);
        GridHeight = int.Parse(levelFile[HeightIdx]);
        int tileIdx = (y + NumOfSpacerRow) * GridWidth + x;
        int entityIdx = (y + GridHeight + NumOfSpacerRow + NumOfMegaDataRow) * GridWidth + x;
        string tileToken = levelFile[tileIdx];
        string[] tileConfigs = TileConfigsTonkenizer(tileToken);
        string entityToken = levelFile[entityIdx];
        return new GridCell(new Point(x, y), TileTypeExtensions.FromCsvToken(tileConfigs[TileTypeIdx]), TileVisualExtensions.FromCsvToken(tileConfigs[TileVisualIdx]));
    }
    private string[] TileConfigsTonkenizer(string tileToken)
    {
        return tileToken.Split(SecondaryDelimiter);
    }
   
}
