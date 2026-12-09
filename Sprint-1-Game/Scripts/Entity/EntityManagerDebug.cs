using System.Collections.Generic;
using Microsoft.Xna.Framework;

public class EntityManagerDebug(Dictionary<int, Entity> entities, Dictionary<Point, HashSet<int>> spatialIndex)
{
    public string ToString(int width, int height)
    {
        string entityList = "";

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Point coord = new(x, y);

                if (spatialIndex.TryGetValue(coord, out HashSet<int> entityIds))
                {
                    foreach (int id in entityIds)
                    {
                        Entity entity = entities[id];
                        entityList += entity.EntityType.ToCsvToken();
                    }
                }
                else
                {
                    entityList += "_";
                }

                entityList += ", ";
            }

            entityList += "\n";
        }

        return entityList;
    }
}