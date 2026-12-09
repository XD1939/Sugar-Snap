using Microsoft.Xna.Framework;

namespace Script.GameLogic.PlayerLogic.SnapLogic;


public class WarlockSystem
{
    private readonly EntityManager EntityManager;

    public WarlockSystem(EntityManager entityManager)
    {
        EntityManager = entityManager;
    }

    public bool TrySwap(Entity warlock, Entity player)
    {
        if (player.Has<Dead>())
        {
            return false;
        }
        Transform warlockTransform = warlock.Get<Transform>();
        Transform playerTransform = player.Get<Transform>();

        Point warlockCoord = warlockTransform.Coord;
        Point playerCoord = playerTransform.Coord;

        EntityManager.UpdateCoord(player, warlockCoord);
        EntityManager.UpdateCoord(warlock, playerCoord);

        return true;
    }
}