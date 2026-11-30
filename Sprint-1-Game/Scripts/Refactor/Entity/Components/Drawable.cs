public class Drawable:IComponent
{
    public string AtlasName { get; }
    public string SpriteName { get; }

    public Drawable(string atlasName, string spriteName)
    {
        AtlasName = atlasName;
        SpriteName = spriteName;
    }
    public IComponent Clone()
    {
        return new Drawable(AtlasName, SpriteName);
    }
}