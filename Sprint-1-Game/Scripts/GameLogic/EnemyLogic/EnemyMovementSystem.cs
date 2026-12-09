using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Scripts.Game;

public class EnemyMovementSystem
{
    private readonly Level Level;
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
        Level = level;
        MovementSystem = new MovementSystem(level, healthSystem);
    }

    public bool TryMoveRandom(Entity enemy)
    {
        if (!enemy.Has<Movable>())
            return false;

        Direction[] directions = (Direction[])Directions.Clone();

        for (int i = directions.Length - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);

            Direction temp = directions[i];
            directions[i] = directions[j];
            directions[j] = temp;
        }

        foreach (Direction direction in directions)
        {
            if (!MovementSystem.FrontTileIsNotDeath(enemy, direction))
                continue;

            if (MovementSystem.TryMove(enemy, direction))
                return true;
        }

        return false;
    }

    public bool TryChaseTarget(Entity enemy, Entity player)
    {
        if (!enemy.Has<Movable>())
            return false;

        if (player.Has<Dead>())
            return false;

        Point start = enemy.Get<Transform>().Coord;
        Point target = player.Get<Transform>().Coord;

        Queue<Point> queue = new();
        Dictionary<Point, Point> previous = new();

        queue.Enqueue(start);
        previous.Add(start, start);

        bool foundTarget = false;

        while (queue.Count > 0)
        {
            Point current = queue.Dequeue();

            if (current == target)
            {
                foundTarget = true;
                break;
            }

            foreach (Direction direction in Directions)
            {
                Point next = current + direction.ToVector();

                if (previous.ContainsKey(next))
                    continue;

                if (!Level.TileGrid.IsValidCoord(next))
                    continue;

                // Allow the player coordinate to be the BFS destination.
                if (next != target &&
                    Level.EntityManager.HasComponentAt<Blocking>(next))
                    continue;

                previous.Add(next, current);
                queue.Enqueue(next);
            }
        }

        if (!foundTarget)
            return false;

        Point step = target;

        while (previous[step] != start)
        {
            step = previous[step];
        }

        Point difference = step - start;
        Direction moveDirection = Direction.North;

        foreach (Direction direction in Directions)
        {
            if (direction.ToVector() == difference)
            {
                moveDirection = direction;
                break;
            }
        }

        if (!MovementSystem.FrontTileIsNotDeath(enemy, moveDirection))
            return false;

        return MovementSystem.TryMove(enemy, moveDirection);
    }
}