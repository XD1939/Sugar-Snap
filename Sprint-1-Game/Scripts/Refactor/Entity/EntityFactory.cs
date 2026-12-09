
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
                EntityConfigs.ConfigureSkeleton(entity);
                break;
            case EntityType.BlueLizard:
                EntityConfigs.ConfigureBlueLizard(entity);
                break;
            case EntityType.RedLizard:
                EntityConfigs.ConfigureBlueLizard(entity);
                break;
            case EntityType.Bat:
                EntityConfigs.ConfigureBat(entity);
                break;
            case EntityType.Frog:
                EntityConfigs.ConfigureFrog(entity);
                break;
            case EntityType.Zombie:
                EntityConfigs.ConfigureZombie(entity);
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
                EntityConfigs.ConfigurePumpkinSeed(entity);
                break;
            case EntityType.VineSeed:
                EntityConfigs.ConfigureVineSeed(entity);
                break;

            case EntityType.Bugs:
                EntityConfigs.ConfigureBugs(entity);
                break;
            case EntityType.Pumpkin:
                EntityConfigs.ConfigurePumpkin(entity);
                break;
            case EntityType.Vine:
                EntityConfigs.ConfigureVine(entity);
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
