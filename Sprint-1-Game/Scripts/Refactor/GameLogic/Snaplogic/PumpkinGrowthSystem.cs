public class PumpkinGrowthSystem
{
    private readonly EntityFactory EntityFactory;
    private readonly EntityManager EntityManager;

    public PumpkinGrowthSystem(
        EntityFactory entityFactory,
        EntityManager entityManager)
    {
        EntityFactory = entityFactory;
        EntityManager = entityManager;
    }

    public bool TryGrow(Entity seed)
    {
        Transform transform = seed.Get<Transform>();

        EntityData pumpkinData = new(
            EntityType.Pumpkin,
            transform.Coord,
            transform.Facing
        );

        EntityManager.RemoveEntity(seed.Id);
        EntityFactory.CreateEntity(pumpkinData);

        return true;
    }
}