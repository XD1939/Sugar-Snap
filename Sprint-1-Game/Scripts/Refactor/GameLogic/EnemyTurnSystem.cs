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
        Entity[] enemies = EntityManager
            .GetAllEntities()
            .Where(entity => entity.Has<EnemyMoveAI>())
            .ToArray();

        foreach (Entity enemy in enemies)
        {
            if (EntityManager.GetEntity(enemy.Id) == null)
            {    
                continue;
            }

            // Attack if the player is within range.
            if (EnemyAttackSystem.TryAttack(enemy, player))
            {    
                continue;
            }

            EnemyMoveAI ai = enemy.Get<EnemyMoveAI>();

            bool canMove = false;

            switch (ai.MovementBehavior)
            {

                case EnemyMovementBehavior.Random:
                    canMove = true;
                    break;

                case EnemyMovementBehavior.RandomAfterSnap:
                    canMove = wasSnap;
                    break;
            }

            if (canMove)
            {
                EnemyMovementSystem.TryMoveRandom(enemy);
            }
        }
    }
}