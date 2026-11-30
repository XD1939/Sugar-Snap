
using System.Collections.Generic;

namespace Scripts.Game;

public class Level
{
    public string Name { get; }
    public bool FogOfWar { get; }

    public TileGrid TileGrid { get; }
    public EntityManager EntityManager { get; }

    public Level(LevelData levelData, EntityFactory entityFactory)
    {
        Name = levelData.Name;
        FogOfWar = levelData.FogOfWar;

        TileGrid = levelData.TileGrid;
        EntityManager = new EntityManager();

        LoadEntities(levelData.Entities, entityFactory);
    }

    private void LoadEntities(
        List<EntityData> entityDataList,
        EntityFactory entityFactory)
    {
        foreach (EntityData entityData in entityDataList)
        {
            Entity entity = EntityManager.CreateEntity();

            entityFactory.CreateEntity(entityData);

            EntityManager.AddToSpatialIndex(entity);
        }
    }
}
