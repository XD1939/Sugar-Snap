using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

public class VisualEffect
{
    public Vector2 Position { get; }
    public Sprite Sprite { get; }

    public float Duration { get; }
    public float Elapsed { get; set; }

    public VisualEffect(
        Vector2 position,
        Sprite sprite,
        float duration)
    {
        Position = position;
        Sprite = sprite;
        Duration = duration;
    }
}