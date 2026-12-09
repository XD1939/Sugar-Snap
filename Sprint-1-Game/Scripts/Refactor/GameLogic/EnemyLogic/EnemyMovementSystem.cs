using System;
using Microsoft.Xna.Framework;
using Scripts.Game;

public class EnemyMovementSystem
{
    private readonly MovementSystem MovementSystem;

    private static readonly Direction[] Directions =
    {
        Direction.North,
        Direction.East,
        Direction.South,
        Direction.West
    };

    public EnemyMovementSystem(Level level, HealthDamageSystem healthSystem)
    {
        MovementSystem = new MovementSystem(level, healthSystem);
    }

    public bool TryMoveRandom(Entity enemy)
    {
        if (!enemy.Has<Movable>())
            return false;

        Direction[] directions = (Direction[])Directions.Clone();

        // Shuffle the directions.
        for (int i = directions.Length - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);

            Direction temp = directions[i];
            directions[i] = directions[j];
            directions[j] = temp;
        }

        foreach (Direction direction in directions)
        {
            if (MovementSystem.TryMove(enemy, direction) && MovementSystem.FrontTileIsNotDeath(enemy, direction))
                return true;
        }

        return false;
    }
}