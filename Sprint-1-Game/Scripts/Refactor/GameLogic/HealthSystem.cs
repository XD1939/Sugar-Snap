using System;

public class HealthSystem
{
    private readonly EntityManager _entityManager;

    public event Action<Entity> EntityDied;

    public HealthSystem(EntityManager entityManager)
    {
        _entityManager = entityManager;
    }

    public bool ApplyDamage(Entity target, int damage)
    {
        if (target == null || target.Has<Dead>())
            return false;

        Health health = target.Get<Health>();

        if (health == null)
            return false;

        health.Current -= damage;

        if (health.Current <= 0)
            Kill(target);

        return true;
    }

    public void Kill(Entity entity)
    {
        if (entity == null || entity.Has<Dead>())
            return;

        Health health = entity.Get<Health>();

        if (health != null)
            health.Current = 0;


        if (entity.Has<Destructible>())
        {
            _entityManager.RemoveEntity(entity.Id);
            entity.Add(new Dead());
        }
            
        

        EntityDied?.Invoke(entity);
    }
}