using System;
using TexturePackerMonoGameDefinitions;

public static class TileVisualExtensions
{
    public static TileVisual FromCsvToken(string token)
    {
        switch (token)
        {
            case "Default":
                return TileVisual.Default;

            case "Dirt":
                return TileVisual.Dirt;

            case "Grass":
                return TileVisual.Grass;

            case "Brick":
                return TileVisual.Brick;

            case "MossyBrick":
                return TileVisual.MossyBrick;

            case "Pit":
                return TileVisual.Pit;

            case "Lava":
                return TileVisual.Lava;

            case "Water":
                return TileVisual.Water;

            case "Ice":
                return TileVisual.Ice;

            case "WaterFilledRock":
                return TileVisual.WaterFilledRock;

            case "WaterFilledPumpkin":
                return TileVisual.WaterFilledPumpkin;

            case "LavaFilledRock":
                return TileVisual.LavaFilledRock;

            case "LavaFilledPumpkin":
                return TileVisual.LavaFilledPumpkin;

            default:
                throw new FormatException(
                    $"Unknown tile visual token: {token}");
        }
    }

    public static string ToSpriteKey(this TileVisual visual)
    {
        switch (visual)
        {
            case TileVisual.Default:
            case TileVisual.Dirt:
                return RegionName.Tile_dirt;

            case TileVisual.Brick:
                return RegionName.Tile_brick;

            case TileVisual.MossyBrick:
                return RegionName.Tile_mossyBrick;

            case TileVisual.Pit:
                return RegionName.Tile_pit;

            case TileVisual.Ice:
                return RegionName.Tile_ice;

            case TileVisual.LavaFilledRock:
            case TileVisual.LavaFilledPumpkin:
                throw new NotSupportedException(
                    $"No atlas region is assigned to {visual}.");

            default:
                throw new NotSupportedException(
                    $"{visual} uses an animation, not a static sprite.");
        }
    }

    public static string ToAnimationKey(this TileVisual visual)
    {
        switch (visual)
        {
            case TileVisual.Grass:
                return "Grass-animation";

            case TileVisual.Lava:
                return "Lava-animation";

            case TileVisual.Water:
                return "Water-animation";

            case TileVisual.WaterFilledRock:
                return "StoneInWater-animation";

            case TileVisual.WaterFilledPumpkin:
                return "PumpkinInWater-animation";

            default:
                return null;
        }
    }
}