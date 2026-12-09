using System;
using Microsoft.Xna.Framework;

public class EnemyAttackSystem
{
    private readonly HealthDamageSystem HealthDamageSystem;

    public EnemyAttackSystem(HealthDamageSystem healthDamageSystem)
    {
        HealthDamageSystem = healthDamageSystem;
    }

    public bool TryAttack(Entity enemy, Entity target)
    {
        Attack attack = enemy.Get<Attack>();

        if (attack == null)
            return false;

        Point enemyCoord = enemy.Get<Transform>().Coord;
        Point playerCoord = target.Get<Transform>().Coord;

        int distance =
            Math.Abs(enemyCoord.X - playerCoord.X) +
            Math.Abs(enemyCoord.Y - playerCoord.Y);

        if (distance > attack.Range)
            return false;

        HealthDamageSystem.ApplyDamage(enemy, target);

        return true;
    }
}