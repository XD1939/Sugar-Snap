using System;
using TexturePackerMonoGameDefinitions;

public static class TileVisualExtensions
{
    public static TileVisual FromCsvToken(string token)
    {
        return token switch
        {
            "Default" => TileVisual.Default,
            "Dirt" => TileVisual.Dirt,
            "Grass" => TileVisual.Grass,
            "Brick" => TileVisual.Brick,
            "MossyBrick" => TileVisual.MossyBrick,
            "Pit" => TileVisual.Pit,
            "Lava" => TileVisual.Lava,
            "Water" => TileVisual.Water,
            "Ice" => TileVisual.Ice,
            "WaterFilledRock" => TileVisual.WaterFilledRock,
            "WaterFilledPumpkin" => TileVisual.WaterFilledPumpkin,
            "LavaFilledRock" => TileVisual.LavaFilledRock,
            "LavaFilledPumpkin" => TileVisual.LavaFilledPumpkin,
            "PitFilledRock" => TileVisual.PitFilledRock,
            "PitFilledPumpkin" => TileVisual.PitFilledPumpkin,
            _ => throw new FormatException($"Unknown tile visual token: {token}")
        };
    }

    public static string ToSpriteKey(this TileVisual visual)
    {
        return visual switch
        {
            TileVisual.Default => RegionName.Tile_dirt,
            TileVisual.Dirt => RegionName.Tile_dirt,
            TileVisual.Brick => RegionName.Tile_brick,
            TileVisual.MossyBrick => RegionName.Tile_mossyBrick,
            TileVisual.Pit => RegionName.Tile_pit,
            TileVisual.Ice => RegionName.Tile_ice,
            TileVisual.PitFilledRock => RegionName.Tile_stoneInPit,
            TileVisual.PitFilledPumpkin => RegionName.Tile_pumpkinInPit,
            _ => null
        };
    }

    public static string ToAnimationKey(this TileVisual visual)
    {
        return visual switch
        {
            TileVisual.Grass => "Grass-animation",
            TileVisual.Lava => "Lava-animation",
            TileVisual.Water => "Water-animation",
            TileVisual.WaterFilledRock => "StoneInWater-animation",
            TileVisual.WaterFilledPumpkin => "PumpkinInWater-animation",
            _ => null
        };
    }
}