using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

public class EffectManager
{
    private readonly SpriteFactory SpriteFactory;
    private readonly List<VisualEffect> Effects = new();

    private readonly int TileWidth;
    private readonly int TileHeight;
    private readonly Vector2 Offset;

    public EffectManager(SpriteFactory spriteFactory, int tileWidth, int tileHeight, Vector2 offset)
    {
        SpriteFactory = spriteFactory;
        TileWidth = tileWidth;
        TileHeight = tileHeight;
        Offset = offset;
    }

    public void AddAnimatedEffect(string animationKey, Point coord, float duration)
    {
        AnimatedSprite sprite =
            SpriteFactory.CreateAnimatedSprite(animationKey);

        sprite.CenterOrigin();

        Vector2 position = CoordToScreen(coord);

        Effects.Add(new VisualEffect(
            position,
            sprite,
            duration));
    }

    public void AddSpriteEffect(string spriteKey, Point coord, float duration)
    {
        Sprite sprite = SpriteFactory.CreateSprite(spriteKey);
        sprite.CenterOrigin();

        Vector2 position = CoordToScreen(coord);

        Effects.Add(new VisualEffect(
            position,
            sprite,
            duration));
    }

    public void Update(GameTime gameTime)
    {
        foreach (VisualEffect effect in Effects)
        {
            effect.Elapsed +=
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (effect.Sprite is AnimatedSprite animatedSprite)
                animatedSprite.Update(gameTime);
        }

        Effects.RemoveAll(effect =>
            effect.Elapsed >= effect.Duration);
    }

    public void Draw(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch)
    {
        foreach (VisualEffect effect in Effects)
        {
            effect.Sprite.Draw(spriteBatch, effect.Position);
        }
    }

    public void Clear()
    {
        Effects.Clear();
    }

    private Vector2 CoordToScreen(Point coord)
    {
        return Offset + new Vector2(
            coord.X * TileWidth + TileWidth / 2f,
            coord.Y * TileHeight + TileHeight / 2f);
    }
}