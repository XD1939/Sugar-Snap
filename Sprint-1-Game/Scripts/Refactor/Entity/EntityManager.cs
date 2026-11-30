using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

public class EntityManager
{
    private int Next = 0;
    private readonly Dictionary<int, Entity> Entities = new();
    private readonly Dictionary<Point, HashSet<int>> SpatialIndex = new();
    public string toString()
    {
        string entitylist = "";
        foreach (var entity in Entities.Values.ToList()){
            entitylist += entity.EntityType.ToCsvToken() + ", ";
        }
        foreach (var entity in Entities.Values.ToList()){
            entitylist += entity.Id + ", ";
        }
        return entitylist;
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

    public IEnumerable<Entity> GetEntitiesAt(Point position)
    {
        if (!SpatialIndex.TryGetValue(position, out var entityIds))
            return Enumerable.Empty<Entity>();

        return entityIds.Select(id => Entities[id]);
    }

    public void AddToSpatialIndex(Entity entity)
    {
        Point position = entity.Get<Transform>().Coord;

        if (!SpatialIndex.TryGetValue(position, out var entityIds))
        {
            entityIds = new HashSet<int>();
            SpatialIndex.Add(position, entityIds);
        }

        entityIds.Add(entity.Id);
    }

    public void UpdateCoord(Entity entity, Point newPosition)
    {
        Point oldPosition = entity.Get<Transform>().Coord;

        if (oldPosition == newPosition)
            return;

        RemoveFromSpatialIndex(entity.Id, oldPosition);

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
}