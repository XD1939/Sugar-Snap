
using System;
using Microsoft.Xna.Framework;

public class EntityFactory
{
    private readonly EntityManager EntityManager;

    public EntityFactory(EntityManager entityManager)
    {
        EntityManager = entityManager;
    }

    public Entity CreateEntity(EntityData entityData)
    {
        Entity entity = EntityManager.CreateEntity();

        entity.Add(new Transform(entityData.Coord, entityData.Facing));

        ConfigureEntity(entity, entityData.EntityType);

        EntityManager.AddToSpatialIndex(entity);

        return entity;
    }

    private void ConfigureEntity(Entity entity, EntityType entityType)
    {
        entity.EntityType = entityType;
        switch (entityType)
        {
            case EntityType.Empty:
                break;

            case EntityType.Player:
                EntityConfigs.ConfigurePlayer(entity);
                break;

            case EntityType.Skeleton:
            case EntityType.BlueLizard:
            case EntityType.RedLizard:
            case EntityType.Bat:
            case EntityType.Frog:
            case EntityType.Zombie:
                EntityConfigs.ConfigureEnemy(entity);
                break;

            case EntityType.Warlock:
                EntityConfigs.ConfigureWarlock(entity);
                break;

            case EntityType.Wall:
                EntityConfigs.ConfigureWall(entity);
                break;

            case EntityType.Bomb:
                EntityConfigs.ConfigureBomb(entity);
                break;

            case EntityType.Door:
                EntityConfigs.ConfigureDoor(entity);
                break;

            case EntityType.Key:
                EntityConfigs.ConfigureKey(entity);
                break;

            case EntityType.Rock:
                EntityConfigs.ConfigureRock(entity);
                break;

            case EntityType.PumpkinSeed:
            case EntityType.VineSeed:
                EntityConfigs.ConfigureSeed(entity);
                break;

            case EntityType.Bugs:
                EntityConfigs.ConfigureBugs(entity);
                break;

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(entityType),
                    entityType,
                    "Unsupported entity type."
                );
        }
    }
}
