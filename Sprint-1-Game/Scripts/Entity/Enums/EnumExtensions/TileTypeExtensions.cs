using System;

public static class TileTypeExtensions
{
    public static string ToCsvToken(this TileType tileType)
    {
        return tileType switch
        {
            TileType.Empty => "_",
            TileType.Dirt => "Dirt",
            TileType.Grass => "Grass",
            TileType.Brick => "Brick",
            TileType.MossyBrick => "MossyBrick",
            TileType.Pit => "Pit",
            TileType.Lava => "Lava",
            TileType.Water => "Water",
            TileType.Ice => "Ice",
            TileType.WaterFilled => "WaterFilled",
            TileType.LavaFilled => "LavaFilled",
            TileType.PitFilled => "PitFilled",
            _ => throw new ArgumentOutOfRangeException(nameof(tileType))
        };
    }

    public static TileType FromCsvToken(string value)
    {
        return value switch
        {
            "_" => TileType.Empty,
            "Dirt" => TileType.Dirt,
            "Grass" => TileType.Grass,
            "Brick" => TileType.Brick,
            "MossyBrick" => TileType.MossyBrick,
            "Pit" => TileType.Pit,
            "Lava" => TileType.Lava,
            "Water" => TileType.Water,
            "Ice" => TileType.Ice,
            "WaterFilled" => TileType.WaterFilled,
            "LavaFilled" => TileType.LavaFilled,
            "PitFilled" => TileType.PitFilled,
            _ => throw new ArgumentException(
                $"Unknown tile type: {value}", nameof(value))
        };
    }
}