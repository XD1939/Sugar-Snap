using System;
using Microsoft.Xna.Framework;

public class EnemyAttackSystem
{
    private readonly DamageSystem DamageSystem;

    public EnemyAttackSystem(EntityManager entityManager, HealthSystem healthSystem)
    {
        DamageSystem = new DamageSystem(healthSystem);
    }

    public bool TryAttack(Entity enemy, Entity player)
    {
        Attack attack = enemy.Get<Attack>();

        if (attack == null)
            return false;

        Point enemyCoord = enemy.Get<Transform>().Coord;
        Point playerCoord = player.Get<Transform>().Coord;

        int distance =
            Math.Abs(enemyCoord.X - playerCoord.X) +
            Math.Abs(enemyCoord.Y - playerCoord.Y);

        if (distance > attack.Range)
            return false;

        DamageSystem.ApplyDamage(enemy, player);

        return true;
    }
}