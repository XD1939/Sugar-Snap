using System;

public class HealthDamageSystem
{
    private readonly EntityManager EntityManager;

    public event Action<Entity> EntityDied;

    public HealthDamageSystem(EntityManager entityManager)
    {
        EntityManager = entityManager;
    }

    public bool ApplyDamage(Entity attacker, Entity target)
    {
        Attack attack = attacker.Get<Attack>();

        if (attack == null)
        {    
            return false;
        }

        if (target == null || target.Has<Dead>())
        {
            return false;
        }
        
        Health health = target.Get<Health>();

        if (health == null)
        {
            return false;
        }

        health.Current -= attack.Damage;

        if (health.Current <= 0)
        {
            Kill(target);
        }

        return true;
    }

    public void Kill(Entity entity)
    {
        if (entity == null || entity.Has<Dead>())
        {
            return;
        }

        Health health = entity.Get<Health>();

        if (health != null)
        {    
            health.Current = 0;
        }
        
        if (entity.Has<Destructible>())
        {
            EntityManager.RemoveEntity(entity.Id);
            entity.Add(new Dead());
        }

        EntityDied?.Invoke(entity);
    }
}