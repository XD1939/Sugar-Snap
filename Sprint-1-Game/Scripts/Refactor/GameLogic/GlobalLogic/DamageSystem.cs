public class DamageSystem
{
    private readonly HealthSystem _healthSystem;

    public DamageSystem(HealthSystem healthSystem)
    {
        _healthSystem = healthSystem;
    }

    public bool ApplyDamage(Entity attacker, Entity target)
    {
        Attack attack = attacker.Get<Attack>();

        if (attack == null)
            return false;

        return _healthSystem.ApplyDamage(target, attack.Damage);
    }
}