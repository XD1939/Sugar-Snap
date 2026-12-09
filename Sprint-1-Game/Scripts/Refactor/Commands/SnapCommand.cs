public class SnapCommand : ICommand
{
    private readonly Entity Player;
    private readonly PlayerTurnSystem PlayerTurnSystem;

    public SnapCommand(Entity player, PlayerTurnSystem playerTurnSystem)
    {
        Player = player;
        PlayerTurnSystem = playerTurnSystem;
    }

    public bool Execute()
    {
        return PlayerTurnSystem.TrySnap(Player);
    }
}