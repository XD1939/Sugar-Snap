using System;
using System.Collections.Generic;

public class Entity
{
    public int Id { get; }
    private readonly Dictionary<Type, IComponent> Components = new();

    public EntityType EntityType { get; set; }

    public Entity(int id)
    {
        Id = id;
    }

    public void Add<T>(T component) where T : class, IComponent
    {
        Components[typeof(T)] = component;
    }

    public T Get<T>() where T : class, IComponent
    {
        if (Components.TryGetValue(typeof(T), out var component))
        {
            return (T)component;
        }

        return null;
    }

    public bool Has<T>() where T : class, IComponent
    {
        return Components.ContainsKey(typeof(T));
    }

    public void Remove<T>() where T : class, IComponent
    {
        Components.Remove(typeof(T));
    }

    public Entity Clone()
    {
        Entity clone = new(Id);

        foreach (var component in Components.Values)
        {
            IComponent componentClone = component.Clone();

            clone.Components.Add(componentClone.GetType(), componentClone);
        }

        clone.EntityType = EntityType;

        return clone;
    }
}