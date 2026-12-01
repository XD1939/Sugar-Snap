public class SnapCommand : ICommand
{
    private readonly Entity _player;
    private readonly SnapSystem _snapSystem;

    public SnapCommand(Entity player, SnapSystem snapSystem)
    {
        _player = player;
        _snapSystem = snapSystem;
    }

    public bool Execute()
    {
        return _snapSystem.TrySnap(_player);
    }
}