using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

public class BeamSystem
{
    private readonly TileGrid TileGrid;
    private readonly EntityManager EntityManager;
    private readonly HealthDamageSystem HealthDamageSystem;

    public IReadOnlyList<Point> LastBeamPath { get; private set; } = new List<Point>();

    public BeamSystem(TileGrid tileGrid, EntityManager entityManager, HealthDamageSystem healthDamageSystem)
    {
        TileGrid = tileGrid;
        EntityManager = entityManager;
        HealthDamageSystem = healthDamageSystem;
    }

    public bool TryShoot(Entity shooter)
    {
        if (!shooter.Has<BeamShooter>() || !shooter.Has<Attack>())
            return false;

        Transform transform = shooter.Get<Transform>();
        Attack attack = shooter.Get<Attack>();

        Point offset = transform.Facing.ToVector();
        Point coord = transform.Coord + offset;

        List<Point> beamPath = new();

        int distance = 0;

        while (TileGrid.IsValidCoord(coord))
        {
            if (attack.Range > 0 && distance >= attack.Range)
                break;

            beamPath.Add(coord);

            Entity[] targets = EntityManager
                .GetEntitiesAt(coord)
                .Where(entity => entity.Id != shooter.Id)
                .ToArray();

            bool hitBlockingEntity = false;

            foreach (Entity target in targets)
            {
                if (target.Has<Blocking>())
                    hitBlockingEntity = true;

                HealthDamageSystem.ApplyDamage(shooter, target);
            }

            if (hitBlockingEntity)
                break;

            coord += offset;
            distance++;
        }

        LastBeamPath = beamPath;

        return true;
    }

    public bool TryShootRedLizard(Entity shooter)
    {
        if (shooter.EntityType != EntityType.RedLizard)
            return false;

        if (!shooter.Has<BeamShooter>() || !shooter.Has<Attack>())
            return false;

        Transform transform = shooter.Get<Transform>();

        Point offset = transform.Facing.ToVector();
        Point targetCoord = transform.Coord + offset;

        if (!TileGrid.IsValidCoord(targetCoord))
            return false;

        Entity[] targets = EntityManager
            .GetEntitiesAt(targetCoord)
            .Where(entity => entity.Id != shooter.Id)
            .ToArray();

        bool hasDestructible = false;

        foreach (Entity target in targets)
        {
            if (target.Has<Destructible>())
            {
                hasDestructible = true;
                break;
            }
        }

        if (!hasDestructible)
            return false;

        return TryShoot(shooter);
    }

}