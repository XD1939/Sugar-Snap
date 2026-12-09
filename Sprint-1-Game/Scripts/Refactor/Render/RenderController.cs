
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;
using Scripts.Game;
using Scripts.GameComponents;

public class RenderController
{
    private readonly SpriteFactory SpriteFactory;
    private readonly UIFontAtlas UIFontAtlas;
    private TileRenderSystem TileSystem;
    private TextRenderSystem TextSystem;

    public RenderController(
        Level level,
        TextureAtlas atlas,
        UIFontAtlas fontAtlas,
        int tileWidth,
        int tileHeight,
        Vector2 offset)
    {
        SpriteFactory = new SpriteFactory(atlas);
        UIFontAtlas = fontAtlas;
        SetLevel(
            level,
            tileWidth,
            tileHeight,
            offset);
    }

    public void SetLevel(
        Level level,
        int tileWidth,
        int tileHeight,
        Vector2 offset)
    {
        if (TileSystem != null)
        {
            TileSystem.Clear();
        }

        TileSystem = new TileRenderSystem(
            level.TileGrid,
            SpriteFactory,
            tileWidth,
            tileHeight,
            offset);

        TextSystem = new TextRenderSystem(
            level.EntityManager,
            UIFontAtlas,
            tileWidth,
            tileHeight,
            offset);
    }

    public void Update(GameTime gameTime)
    {
        TileSystem.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        TileSystem.Draw(spriteBatch);
        TextSystem.Draw(spriteBatch);
    }

    public void Clear()
    {
        TileSystem.Clear();
    }
}
