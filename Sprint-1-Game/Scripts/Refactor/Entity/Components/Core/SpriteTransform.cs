using Microsoft.Xna.Framework;

public class SpriteTransform : IComponent
{
    public Vector2 Position { get; set; }
    public Vector2 StartPosition { get; set; }
    public Vector2 TargetPosition { get; set; }

    public float MovementProgress { get; set; }
    public bool IsMoving { get; set; }

    public SpriteTransform(Vector2 position)
    {
        Position = position;
        StartPosition = position;
        TargetPosition = position;
    }

    public IComponent Clone()
    {
        return new SpriteTransform(Position)
        {
            StartPosition = StartPosition,
            TargetPosition = TargetPosition,
            MovementProgress = MovementProgress,
            IsMoving = IsMoving
        };
    }
}