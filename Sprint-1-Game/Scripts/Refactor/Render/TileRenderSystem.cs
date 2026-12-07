using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;

public class TileRenderSystem
{
    private readonly TileGrid TileGrid;
    private readonly SpriteFactory SpriteFactory;

    private readonly Dictionary<TileVisual, Sprite> SpriteCache = new();
    private readonly Dictionary<TileVisual, AnimatedSprite> AnimatedSpriteCache = new();

    private readonly int TileWidth;
    private readonly int TileHeight;
    private readonly Vector2 Offset;

    public TileRenderSystem(
        TileGrid tileGrid,
        SpriteFactory spriteFactory,
        int tileWidth,
        int tileHeight,
        Vector2 offset)
    {
        TileGrid = tileGrid;
        SpriteFactory = spriteFactory;
        TileWidth = tileWidth;
        TileHeight = tileHeight;
        Offset = offset;
    }

    public void Update(GameTime gameTime)
    {
        foreach (AnimatedSprite sprite in AnimatedSpriteCache.Values)
        {
            sprite.Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int y = 0; y < TileGrid.Height; y++)
        {
            for (int x = 0; x < TileGrid.Width; x++)
            {
                TileGridCell cell = TileGrid.GetCell(new Point(x, y));

                Sprite sprite = GetSprite(cell.TileVisual);

                Vector2 position = Offset + new Vector2(
                    x * TileWidth,
                    y * TileHeight);

                sprite.Draw(spriteBatch, position);
            }
        }
    }

    private Sprite GetSprite(TileVisual visual)
    {
        if (SpriteCache.TryGetValue(visual, out Sprite sprite))
        {
            return sprite;
        }

        string animationKey = visual.ToAnimationKey();

        if (animationKey != null)
        {
            AnimatedSprite animatedSprite =
                SpriteFactory.CreateAnimatedSprite(animationKey);

            AnimatedSpriteCache.Add(visual, animatedSprite);
            SpriteCache.Add(visual, animatedSprite);

            return animatedSprite;
        }

        sprite = SpriteFactory.CreateSprite(visual.ToSpriteKey());

        SpriteCache.Add(visual, sprite);

        return sprite;
    }

    public void Clear()
    {
        SpriteCache.Clear();
        AnimatedSpriteCache.Clear();
    }
}