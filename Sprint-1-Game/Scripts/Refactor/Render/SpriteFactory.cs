using MonoGameLibrary.Graphics;

public class SpriteFactory
{
    private readonly TextureAtlas _atlas;

    public SpriteFactory(TextureAtlas atlas)
    {
        _atlas = atlas;
    }

    public Sprite CreateSprite(string spriteKey)
    {
        return _atlas.CreateSprite(spriteKey);
    }

    public AnimatedSprite CreateAnimatedSprite(string animationKey)
    {
        return _atlas.CreateAnimatedSprite(animationKey);
    }

    public Animation GetAnimation(string animationKey)
    {
        return _atlas.GetAnimation(animationKey);
    }
}