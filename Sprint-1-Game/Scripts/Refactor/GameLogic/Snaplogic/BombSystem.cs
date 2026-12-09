using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

public class BombSystem
{
    private readonly TileGrid TileGrid;
    private readonly EntityManager EntityManager;
    private readonly HealthDamageSystem HealthDamageSystem;

    public BombSystem(TileGrid tileGrid, 
    EntityManager entityManager, 
    HealthDamageSystem healthDamageSystem)
    {
        TileGrid = tileGrid;
        EntityManager = entityManager;
        HealthDamageSystem = healthDamageSystem;
    }

    public bool TryExplode(Entity bomb)
    {
        if (!bomb.Has<Explosive>() || !bomb.Has<Attack>())
            return false;

        Queue<Entity> bombsToExplode = new();
        HashSet<int> processedBombIds = new();

        bombsToExplode.Enqueue(bomb);

        while (bombsToExplode.Count > 0)
        {
            Entity currentBomb = bombsToExplode.Dequeue();

            if (processedBombIds.Contains(currentBomb.Id))
                continue;

            if (EntityManager.GetEntity(currentBomb.Id) == null)
                continue;

            processedBombIds.Add(currentBomb.Id);

            Explosive explosive = currentBomb.Get<Explosive>();
            Point center = currentBomb.Get<Transform>().Coord;

            for (int x = center.X - explosive.Radius;
                 x <= center.X + explosive.Radius;
                 x++)
            {
                for (int y = center.Y - explosive.Radius;
                     y <= center.Y + explosive.Radius;
                     y++)
                {
                    Point coord = new(x, y);

                    if (!TileGrid.IsValidCoord(coord))
                        continue;

                    Entity[] targets = EntityManager
                        .GetEntitiesAt(coord)
                        .Where(entity => entity.Id != currentBomb.Id)
                        .ToArray();

                    foreach (Entity target in targets)
                    {
                        if (EntityManager.GetEntity(target.Id) == null)
                            continue;

                        // Trigger another bomb instead of directly damaging it.
                        if (target.Has<Explosive>())
                        {
                            if (!processedBombIds.Contains(target.Id))
                                bombsToExplode.Enqueue(target);

                            continue;
                        }

                        HealthDamageSystem.ApplyDamage(currentBomb, target);
                    }
                }
            }

            EntityManager.RemoveEntity(currentBomb.Id);
        }

        return true;
    }
}