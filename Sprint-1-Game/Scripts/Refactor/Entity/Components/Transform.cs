using Microsoft.Xna.Framework;

public class Transform : IComponent
{
    public Point Coord { get; set; } = Point.Zero;
    public Direction Facing { get; set; } = Direction.South;
    public Transform()
    {
    }
    public Transform(Point coord, Direction facing)
    {
        Coord = coord;
        Facing = facing;
    }
    public IComponent Clone()
    {
        return new Transform(Coord, Facing);
    }
}