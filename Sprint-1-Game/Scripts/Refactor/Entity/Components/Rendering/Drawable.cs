public class Drawable : IComponent
{
    public string SpriteKey { get; }

    public Drawable(string spriteKey)
    {
        SpriteKey = spriteKey;
    }

    public IComponent Clone()
    {
        return new Drawable(SpriteKey);
    }
}