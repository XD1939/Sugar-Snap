using System.Collections.Generic;

public class LevelData
{
    public string Name { get; }
    public bool FogOfWar { get; }
    public TileGrid TileGrid { get; }
    public List<EntityData> Entities { get; }

    public LevelData(string name,bool fogOfWar,TileGrid tileGrid,List<EntityData> entities)
    {
        Name = name;
        FogOfWar = fogOfWar;
        TileGrid = tileGrid;
        Entities = entities;
    }
    
}