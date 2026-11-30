using Microsoft.Xna.Framework;

public class MoveCommand(Entity player, Point directionVec, TileGrid grid):ICommand
{
    public void Execute()
    {
        // player.Movable.DirectionVec = directionVec;
        // Point destination = player.Movable.Destination();
        // if (grid.GetGridCell(destination).CanMoveTo)
        // {
        //     player.Movable.Move();
        // }
    }
}