using System.Linq;
using System.Net.Http.Headers;
using Microsoft.Xna.Framework;
using Scripts.Game;
using Script.GameLogic.PlayerLogic.SnapLogic;

public class SnapSystem
{
    private readonly TileGrid TileGrid;
    private readonly EntityManager EntityManager;

    private readonly BombSystem BombSystem;
    private readonly WarlockSystem WarlockSystem;
    private readonly VineGrowthSystem VineGrowthSystem;
    private readonly PumpkinGrowthSystem PumpkinGrowthSystem;
    private readonly BeamSystem BeamSystem;
    private readonly BugRotationSystem BugRotationSystem;

    public SnapSystem(Level level, HealthDamageSystem healthSystem)
    {
        TileGrid = level.TileGrid;
        EntityManager = level.EntityManager;

        EntityFactory entityFactory = new(EntityManager);

        BombSystem = new BombSystem(TileGrid, EntityManager, healthSystem);

        BeamSystem = new BeamSystem(TileGrid, EntityManager, healthSystem);

        WarlockSystem = new WarlockSystem(EntityManager);

        VineGrowthSystem = new VineGrowthSystem(TileGrid, EntityManager, entityFactory);

        PumpkinGrowthSystem = new PumpkinGrowthSystem(
    entityFactory,
    EntityManager,
    TileGrid);

        BeamSystem = new BeamSystem(TileGrid, EntityManager, healthSystem);
        BugRotationSystem = new BugRotationSystem(EntityManager);
    }

    public bool TrySnap(Entity player)
    {
        if (player.Has<Dead>())
        {
            return false;
        }
        if (!player.Has<Snapable>())
        {
            return false;
        }

        Entity[] warlocks = EntityManager.GetAllEntities()
            .Where(entity => entity.Has<SwapOnSnap>())
            .ToArray();

        foreach (Entity warlock in warlocks)
        {
            if (EntityManager.GetEntity(warlock.Id) != null)
                WarlockSystem.TrySwap(warlock, player);
        }

        Entity[] bugs = EntityManager.GetAllEntities()
            .Where(entity => entity.Has<SnapRotation>())
            .ToArray();

        foreach (Entity bug in bugs)
        {
            if (EntityManager.GetEntity(bug.Id) != null)
                BugRotationSystem.TryRotate(bug);
        }

        Entity[] vineSeeds = EntityManager.GetEntitiesInWorld()
            .Where(entity => entity.Has<VineGrowth>())
            .ToArray();

        foreach (Entity seed in vineSeeds)
        {
            if (EntityManager.GetEntity(seed.Id) != null)
                VineGrowthSystem.TryGrow(seed);
        }

        Entity[] pumpkinSeeds = EntityManager.GetEntitiesInWorld()
            .Where(entity => entity.Has<PumpkinGrowth>())
            .ToArray();

        foreach (Entity seed in pumpkinSeeds)
        {
            if (EntityManager.GetEntity(seed.Id) != null)
                PumpkinGrowthSystem.TryGrow(seed);
        }

        Entity[] bombs = EntityManager.GetEntitiesInWorld()
            .Where(entity =>
                entity.Has<Explosive>())
            .ToArray();

        foreach (Entity bomb in bombs)
        {
            if (EntityManager.GetEntity(bomb.Id) != null)
                BombSystem.TryExplode(bomb);
        }

        // 8. Blue lizards attack.
        // Blue lizards attack when player snaps.
        Entity[] blueLizards = EntityManager.GetAllEntities()
            .Where(entity => entity.EntityType == EntityType.BlueLizard)
            .ToArray();

        foreach (Entity lizard in blueLizards)
        {
            if (EntityManager.GetEntity(lizard.Id) != null)
                BeamSystem.TryShoot(lizard);
        }

        return true;
    }
}