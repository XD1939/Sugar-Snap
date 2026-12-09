using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

public class EntityManager
{
    private int Next = 0;
    public readonly Dictionary<int, Entity> Entities = new();
    private readonly Dictionary<Point, HashSet<int>> SpatialIndex = new();
    public string ToString(int width, int height)
    {
        string entityList = "";

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Point coord = new(x, y);

                if (SpatialIndex.TryGetValue(coord, out HashSet<int> entityIds))
                {
                    foreach (int id in entityIds)
                    {
                        Entity entity = Entities[id];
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
    public Entity CreateEntity()
    {
        Entity entity = new(Next++);
        Entities.Add(entity.Id, entity);

        return entity;
    }

    public Entity GetEntity(int id)
    {
        return Entities.TryGetValue(id, out var entity)
            ? entity
            : null;
    }

    public IEnumerable<Entity> GetAllEntities()
    {
        return Entities.Values;
    }
    public IEnumerable<Entity> GetEntitiesInWorld()
    {
        foreach (HashSet<int> entityIds in SpatialIndex.Values)
        {
            foreach (int id in entityIds)
            {
                if (Entities.TryGetValue(id, out Entity entity))
                    yield return entity;
            }
        }
    }
    public IEnumerable<Entity> GetEntitiesAt(Point position)
    {
        if (!SpatialIndex.TryGetValue(position, out var entityIds))
            return Enumerable.Empty<Entity>();

        return entityIds.Select(id => Entities[id]);
    }
    public bool HasComponentAt<T>(Point position) where T : class, IComponent
    {
        foreach (Entity entity in GetEntitiesAt(position))
        {
            if (entity.Has<T>())
                return true;
        }

        return false;
    }
    public void AddToSpatialIndex(Entity entity)
    {
        Point Coord = entity.Get<Transform>().Coord;

        if (!SpatialIndex.TryGetValue(Coord, out var entityIds))
        {
            entityIds = new HashSet<int>();
            SpatialIndex.Add(Coord, entityIds);
        }

        entityIds.Add(entity.Id);
    }

    public void UpdateCoord(Entity entity, Point newPosition)
    {
        Point oldCoord = entity.Get<Transform>().Coord;

        if (oldCoord == newPosition)
        {
            AddToSpatialIndex(entity);
            return;
        }

        RemoveFromSpatialIndex(entity.Id, oldCoord);

        entity.Get<Transform>().Coord = newPosition;

        AddToSpatialIndex(entity);
    }

    private void RemoveFromSpatialIndex(int entityId, Point position)
    {
        if (!SpatialIndex.TryGetValue(position, out var entityIds))
            return;

        entityIds.Remove(entityId);

        if (entityIds.Count == 0)
            SpatialIndex.Remove(position);
    }

    public void RemoveEntity(int id)
    {
        if (!Entities.TryGetValue(id, out var entity))
            return;

        if (entity.Get<Transform>() is Transform transform)
            RemoveFromSpatialIndex(id, transform.Coord);

        Entities.Remove(id);
    }
    public void RemoveFromSpatialIndex(Entity entity)
    {
        if (entity.Get<Transform>() is Transform transform)
        {
            RemoveFromSpatialIndex(entity.Id, transform.Coord);
        }
    }

    public EntityManager Clone()
    {
        EntityManager clone = new();
        clone.Next = Next;

        foreach (Entity entity in Entities.Values)
        {
            Entity entityClone = entity.Clone();
            clone.Entities.Add(entityClone.Id, entityClone);
        }

        foreach (var entry in SpatialIndex)
        {
            Point coord = entry.Key;

            foreach (int entityId in entry.Value)
            {
                Entity entityClone = clone.Entities[entityId];

                clone.AddToSpatialIndex(entityClone);
            }
        }

        return clone;
    }
}