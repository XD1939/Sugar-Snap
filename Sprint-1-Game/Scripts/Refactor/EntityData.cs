using Microsoft.Xna.Framework;

public class EntityData
{
    public EntityType EntityType { get; }
    public Point Coord { get; }
    public Direction Facing { get; }

    public EntityData(EntityType entityType, Point coord, Direction direction)
    {
        EntityType = entityType;
        Coord = coord;
        Facing = direction;
    }
}