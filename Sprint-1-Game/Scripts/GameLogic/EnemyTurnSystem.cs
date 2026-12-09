
using System.Linq;
using Scripts.Game;

public class EnemyTurnSystem
{
    private readonly EntityManager EntityManager;
    private readonly EnemyAttackSystem EnemyAttackSystem;
    private readonly EnemyMovementSystem EnemyMovementSystem;
    private readonly BeamSystem BeamSystem;

    public EnemyTurnSystem(Level level, HealthDamageSystem healthSystem)
    {
        EntityManager = level.EntityManager;

        EnemyAttackSystem = new EnemyAttackSystem(healthSystem);
        EnemyMovementSystem = new EnemyMovementSystem(level, healthSystem);

        BeamSystem = new BeamSystem(
            level.TileGrid,
            EntityManager,
            healthSystem);
    }

    public void TakeTurn(Entity player, bool wasSnap)
    {
        if (player.Has<Dead>())
            return;

        // Red lizards have their own beam attack.
        Entity[] redLizards = EntityManager.GetAllEntities()
            .Where(entity => entity.EntityType == EntityType.RedLizard)
            .ToArray();

        foreach (Entity lizard in redLizards)
        {
            if (EntityManager.GetEntity(lizard.Id) != null)
                BeamSystem.TryShootRedLizard(lizard);
        }

        // Select enemies that can attack.
        Entity[] enemies = EntityManager.GetAllEntities()
            .Where(entity =>
                entity.Has<Attack>() &&
                entity.EntityType != EntityType.RedLizard &&
                entity.EntityType != EntityType.BlueLizard)
            .ToArray();

        foreach (Entity enemy in enemies)
        {
            if (EntityManager.GetEntity(enemy.Id) == null)
                continue;

            // Attack first.
            if (EnemyAttackSystem.TryAttack(enemy, player))
                continue;

            // Enemies without movement AI can still attack.
            if (!enemy.Has<EnemyMoveAI>())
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
