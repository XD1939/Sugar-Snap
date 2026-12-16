
public class PickUpItemCommand : ICommand
{
    private readonly Entity Player;
    private readonly PlayerTurnSystem PlayerTurnSystem;

    public PickUpItemCommand(Entity player, PlayerTurnSystem playerTurnSystem)
    {
        Player = player;
        PlayerTurnSystem = playerTurnSystem;
    }

    public bool Execute()
    {
        return PlayerTurnSystem.TryPickUp(Player) && false;
    }
}
