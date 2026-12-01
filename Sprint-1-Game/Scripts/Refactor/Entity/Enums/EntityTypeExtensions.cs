using System;

public static class EntityTypeExtensions
{
    public static string ToCsvToken(this EntityType entityType)
    {
        return entityType switch
        {
            EntityType.Empty => "_",
            EntityType.Bugs => "Bugs",
            EntityType.VineSeed => "VineSeed",
            EntityType.PumpkinSeed => "PumpkinSeed",
            EntityType.Rock => "Rock",
            EntityType.Player => "Player",
            EntityType.BlueLizard => "BlueLizard",
            EntityType.RedLizard => "RedLizard",
            EntityType.Skeleton => "Skeleton",
            EntityType.Warlock => "Warlock",
            EntityType.Bat => "Bat",
            EntityType.Frog => "Frog",
            EntityType.Zombie => "Zombie",
            EntityType.Wall => "Wall",
            EntityType.Bomb => "Bomb",
            EntityType.Door => "Door",
            EntityType.Key => "Key",
            EntityType.CornerWall => "CornerWall",
            EntityType.Pumpkin => "Pumpkin",
            EntityType.Vine => "Vine",


            _ => throw new ArgumentOutOfRangeException(nameof(entityType))
        };
    }

    public static EntityType FromCsvToken(string token)
    {
        return token switch
        {
            "_" => EntityType.Empty,
            "Bugs" => EntityType.Bugs,
            "VineSeed" => EntityType.VineSeed,
            "PumpkinSeed" => EntityType.PumpkinSeed,
            "Rock" => EntityType.Rock,
            "Player" => EntityType.Player,
            "BlueLizard" => EntityType.BlueLizard,
            "RedLizard" => EntityType.RedLizard,
            "Skeleton" => EntityType.Skeleton,
            "Warlock" => EntityType.Warlock,
            "Bat" => EntityType.Bat,
            "Frog" => EntityType.Frog,
            "Zombie" => EntityType.Zombie,
            "Wall" => EntityType.Wall,
            "Bomb" => EntityType.Bomb,
            "Door" => EntityType.Door,
            "Key" => EntityType.Key,
            "CornerWall" => EntityType.CornerWall,
            "Pumpkin" => EntityType.Pumpkin,
            "Vine" => EntityType.Vine,
            _ => throw new FormatException($"Unknown entity type: {token}.")
        };
    }
}