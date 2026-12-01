public class EnemyAI : IComponent
{
    public EnemyMovementBehavior MovementBehavior { get; }

    public EnemyAI(EnemyMovementBehavior movementBehavior)
    {
        MovementBehavior = movementBehavior;
    }

    public IComponent Clone()
    {
        return new EnemyAI(MovementBehavior);
    }
}