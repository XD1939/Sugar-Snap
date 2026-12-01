using MonoGameLibrary.Graphics;

public class SpriteEntry
{
    public Sprite Sprite { get; set; }
    public string AnimationKey { get; set; }
    public bool CompletionReported { get; set; }

    public SpriteEntry(Sprite sprite, string animationKey = null)
    {
        Sprite = sprite;
        AnimationKey = animationKey;
        CompletionReported = false;
    }
}