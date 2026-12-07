using System.Linq;
using Scripts.Game;

public class EnemyTurnSystem
{
    private readonly EntityManager EntityManager;
    private readonly EnemyAttackSystem AttackSystem;
    private readonly EnemyMovementSystem MovementSystem;

    public EnemyTurnSystem(Level level, HealthSystem healthSystem)
    {
        EntityManager = level.EntityManager;

        AttackSystem = new EnemyAttackSystem(EntityManager, healthSystem);
        MovementSystem = new EnemyMovementSystem(level, healthSystem);
    }

    public void TakeTurn(Entity player, bool wasSnap)
    {
        Entity[] enemies = EntityManager
            .GetAllEntities()
            .Where(entity => entity.Has<EnemyAI>())
            .ToArray();

        foreach (Entity enemy in enemies)
        {
            if (EntityManager.GetEntity(enemy.Id) == null)
                continue;

            // Attack if the player is within range.
            if (AttackSystem.TryAttack(enemy, player))
                continue;

            EnemyAI ai = enemy.Get<EnemyAI>();

            bool canMove = false;

            switch (ai.MovementBehavior)
            {
                case EnemyMovementBehavior.Stationary:
                    canMove = false;
                    break;

                case EnemyMovementBehavior.Random:
                    canMove = true;
                    break;

                case EnemyMovementBehavior.RandomAfterSnap:
                    canMove = wasSnap;
                    break;
            }

            if (canMove)
            {
                MovementSystem.TryMoveRandom(enemy);
            }
        }
    }
}