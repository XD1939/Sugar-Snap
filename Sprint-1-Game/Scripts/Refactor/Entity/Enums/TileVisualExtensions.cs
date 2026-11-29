using System;

public static class TileVisualExtensions
{
    public static string ToCsvToken(this TileVisual visual)
    {
        return visual switch
        {
            TileVisual.Default => "Default",
            _ => throw new ArgumentOutOfRangeException(nameof(visual))
        };
    }

    public static TileVisual FromCsvToken(string value)
    {
        return value switch
        {
            "Default" => TileVisual.Default,
            _ => throw new ArgumentException(
                $"Unknown tile visual: {value}", nameof(value))
        };
    }
}