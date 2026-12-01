using System;

public static class TileVisualExtensions
{

    public static TileVisual FromCsvToken(string value)
    {
        return value switch
        {
            "Default" => TileVisual.Default,
            _ => throw new ArgumentException(
                $"Unknown tile visual: {value}", nameof(value))
        };
    }
    public static string ToSpriteKey(this TileVisual tileVisual)
    {
        return tileVisual switch
        {
            TileVisual.Default => "DefaultTile",
            TileVisual.WaterFilledRock => "WaterFilledRock",
            TileVisual.LavaFilledRock => "LavaFilledRock",
            TileVisual.WaterFilledPumpkin => "WaterFilledPumpkin",
            TileVisual.LavaFilledPumpkin => "LavaFilledPumpkin",
            _ => throw new ArgumentOutOfRangeException(
                nameof(tileVisual), tileVisual, null)
        };
    }
}