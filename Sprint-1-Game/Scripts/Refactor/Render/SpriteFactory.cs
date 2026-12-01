using MonoGameLibrary.Graphics;

public class SpriteFactory
{
    private readonly TextureAtlas Atlas;

    public SpriteFactory(TextureAtlas atlas)
    {
        Atlas = atlas;
    }

    public Sprite CreateSprite(string spriteKey)
    {
        return Atlas.CreateSprite(spriteKey);
    }

    public AnimatedSprite CreateAnimatedSprite(string animationKey)
    {
        return Atlas.CreateAnimatedSprite(animationKey);
    }

    public Animation GetAnimation(string animationKey)
    {
        return Atlas.GetAnimation(animationKey);
    }
}