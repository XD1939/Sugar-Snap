public class EnemyMoveAI : IComponent
{
    public EnemyMovementBehavior MovementBehavior { get; }

    public EnemyMoveAI(EnemyMovementBehavior movementBehavior)
    {
        MovementBehavior = movementBehavior;
    }

    public IComponent Clone()
    {
        return new EnemyMoveAI(MovementBehavior);
    }
}