
using TexturePackerMonoGameDefinitions;

public static class EntityConfigs
{
    public static void ConfigurePlayer(Entity entity)
    {
        entity.Add(new Movable());
        entity.Add(new Rotatable());
        entity.Add(new Blocking());
        entity.Add(new Health(100));
        entity.Add(new Snapable());
        entity.Add(new Destructible());
        entity.Add(new Inventory());

    }


    public static void ConfigureWall(Entity entity)
    {
        entity.Add(new Blocking());
    }

    public static void ConfigureDoor(Entity entity)
{
    entity.Add(new Door());
    entity.Add(new Blocking());
}

    public static void ConfigureKey(Entity entity)
    {
        entity.Add(new Blocking());
        entity.Add(new Key());
        entity.Add(new Pickable());
    }

    public static void ConfigureWarlock(Entity entity)
    {
        entity.Add(new Blocking());
        entity.Add(new Health(100));
        entity.Add(new Destructible());
        entity.Add(new Hostile());
        entity.Add(new SwapOnSnap());
        entity.Add(new Hostile());

    }

    public static void ConfigureRock(Entity entity)
    {
        entity.Add(new Movable());
        entity.Add(new Blocking());
        entity.Add(new Health(100));
        entity.Add(new Pushable());
        entity.Add(new Destructible());
        entity.Add(new TerrainFiller(
            TileVisual.WaterFilledRock,
            TileVisual.PitFilledRock));
    }

    public static void ConfigurePumpkin(Entity entity)
    {
        entity.Add(new Movable());
        entity.Add(new Blocking());
        entity.Add(new Health(100));
        entity.Add(new Pushable());
        entity.Add(new Destructible());
        entity.Add(new TerrainFiller(
            TileVisual.WaterFilledPumpkin,
            TileVisual.PitFilledPumpkin));
    }
    public static void ConfigureVine(Entity entity)
    {
        entity.Add(new Vine());
    }

    public static void ConfigureBugs(Entity entity)
    {
        entity.Add(new Rotatable());
        entity.Add(new SnapRotation(false));
    }
    public static void ConfigureBomb(Entity entity)
    {
        entity.Add(new Movable());
        entity.Add(new Blocking());
        entity.Add(new Attack(100));
        entity.Add(new Explosive());
        entity.Add(new Pushable());
        entity.Add(new Pickable());
    }

    public static void ConfigureVineSeed(Entity entity)
    {
        entity.Add(new Rotatable());
        entity.Add(new Pickable());
        entity.Add(new VineGrowth());
    }

    public static void ConfigurePumpkinSeed(Entity entity)
    {
        entity.Add(new Pickable());
        entity.Add(new PumpkinGrowth());
    }

    public static void ConfigureBlueLizard(Entity entity)
    {
        entity.Add(new Rotatable());
        entity.Add(new Blocking());
        entity.Add(new Attack(100));
        entity.Add(new Health(100));
        entity.Add(new Destructible());
        entity.Add(new Pushable());
        entity.Add(new BeamShooter());
        entity.Add(new Hostile());

    }
    public static void ConfigureRedLizard(Entity entity)
    {
        entity.Add(new Rotatable());
        entity.Add(new Blocking());
        entity.Add(new Attack(100));
        entity.Add(new Health(100));
        entity.Add(new Destructible());
        entity.Add(new Pushable());
        entity.Add(new BeamShooter());
        entity.Add(new Hostile());
    }
    public static void ConfigureBat(Entity entity)
    {
        entity.Add(new Movable());
        entity.Add(new Blocking());
        entity.Add(new Health(100));
        entity.Add(new Attack(100, 1));
        entity.Add(new Destructible());
        entity.Add(new EnemyMoveAI(EnemyMovementBehavior.ChaseTarget));
        entity.Add(new Hostile());
    }

    public static void ConfigureFrog(Entity entity)
    {
        entity.Add(new Movable());
        entity.Add(new Rotatable());
        entity.Add(new Blocking());
        entity.Add(new Health(100));
        entity.Add(new Attack(100, 1));
        entity.Add(new Destructible());
        entity.Add(new EnemyMoveAI(EnemyMovementBehavior.RandomAfterSnap));
        entity.Add(new Hostile());
    }

    public static void ConfigureZombie(Entity entity)
    {
        entity.Add(new Movable());
        entity.Add(new Rotatable());
        entity.Add(new Blocking());
        entity.Add(new Health(100));
        entity.Add(new Attack(100, 1));
        entity.Add(new Destructible());
        entity.Add(new EnemyMoveAI(EnemyMovementBehavior.Random));
        entity.Add(new Hostile());
    }

    public static void ConfigureSkeleton(Entity entity)
    {
        entity.Add(new Blocking());
        entity.Add(new Health(100));
        entity.Add(new Attack(100, 1));
        entity.Add(new Destructible());
        entity.Add(new Hostile());
    }
}
