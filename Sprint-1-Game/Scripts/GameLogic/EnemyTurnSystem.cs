using System.Linq;
using Scripts.Game;

public class EnemyTurnSystem
{
    private readonly EntityManager EntityManager;
    private readonly EnemyAttackSystem EnemyAttackSystem;
    private readonly EnemyMovementSystem EnemyMovementSystem;

    public EnemyTurnSystem(Level level, HealthDamageSystem healthSystem)
    {
        EntityManager = level.EntityManager;

        EnemyAttackSystem = new EnemyAttackSystem(EntityManager, healthSystem);
        EnemyMovementSystem = new EnemyMovementSystem(level, healthSystem);
    }

    public void TakeTurn(Entity player, bool wasSnap)
    {
        if (player.Has<Dead>())
            return;

        Entity[] enemies = EntityManager
            .GetAllEntities()
            .Where(entity => entity.Has<EnemyMoveAI>())
            .ToArray();

        foreach (Entity enemy in enemies)
        {
            if (EntityManager.GetEntity(enemy.Id) == null)
                continue;

            // Attack if the player is within range.
            if (EnemyAttackSystem.TryAttack(enemy, player))
                continue;

            EnemyMoveAI ai = enemy.Get<EnemyMoveAI>();

            switch (ai.MovementBehavior)
            {
                case EnemyMovementBehavior.Random:
                    EnemyMovementSystem.TryMoveRandom(enemy);
                    break;

                case EnemyMovementBehavior.ChaseTarget:
                    EnemyMovementSystem.TryChaseTarget(enemy, player);
                    break;

                case EnemyMovementBehavior.RandomAfterSnap:
                    if (wasSnap)
                        EnemyMovementSystem.TryMoveRandom(enemy);
                    break;
            }
        }
    }
}