public class DamageSystem
{
    private readonly EntityManager EntityManager;

    public DamageSystem(EntityManager entityManager)
    {
        EntityManager = entityManager;
    }

    public bool ApplyDamage(Entity attacker, Entity target)
    {
        Attack attack = attacker.Get<Attack>();
        Health health = target.Get<Health>();

        if (attack == null || health == null)
            return false;

        health.Current -= attack.Damage;

        if (health.Current <= 0 && target.Has<Destructible>())
        {
            EntityManager.RemoveEntity(target.Id);
        }

        return true;
    }
}