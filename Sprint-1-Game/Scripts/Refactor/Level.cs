
using System.Collections.Generic;

namespace Scripts.Game;

public class Level
{
    public string Name { get; }
    public bool FogOfWar { get; }

    public TileGrid TileGrid { get; }
    public EntityManager EntityManager { get; }
    public Entity Player { get; private set; }

    public Level(LevelData levelData)
    {
        Name = levelData.Name;
        FogOfWar = levelData.FogOfWar;

        TileGrid = levelData.TileGrid;
        EntityManager = new EntityManager();

        LoadEntities(levelData.Entities);
    }
    private Level(string name,bool fogOfWar,TileGrid tileGrid,EntityManager entityManager)
    {
        Name = name;
        FogOfWar = fogOfWar;
        TileGrid = tileGrid;
        EntityManager = entityManager;
        foreach (Entity entity in EntityManager.GetAllEntities())
        {
            if (entity.EntityType == EntityType.Player)
            {
                Player = entity;
                break;
            }
        }
    }
    private void LoadEntities(List<EntityData> entityDataList)
    {
        EntityFactory entityFactory = new(EntityManager);
        foreach (EntityData entityData in entityDataList)
        {
            Entity entity = entityFactory.CreateEntity(entityData);

            EntityManager.AddToSpatialIndex(entity);
            if (entityData.EntityType == EntityType.Player)
            {
                Player = entity;
            }
        }
    }
    public Level Clone()
    {
        return new Level(
        Name,
        FogOfWar,
        TileGrid.Clone(),
        EntityManager.Clone()
        );
    }
}
