using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;

public class TileRenderSystem
{
    private readonly TileGrid TileGrid;
    private readonly SpriteFactory SpriteFactory;

    private readonly Dictionary<TileVisual, Sprite> Sprites = new();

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

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int y = 0; y < TileGrid.Height; y++)
        {
            for (int x = 0; x < TileGrid.Width; x++)
            {
                TileGridCell cell =
                    TileGrid.GetCell(new Point(x, y));

                if (!Sprites.TryGetValue(cell.TileVisual, out Sprite sprite))
                {
                    sprite = SpriteFactory.CreateSprite(
                        cell.TileVisual.ToSpriteKey());

                    Sprites.Add(cell.TileVisual, sprite);
                }

                Vector2 position = Offset + new Vector2(
                    x * TileWidth,
                    y * TileHeight);

                sprite.Draw(spriteBatch, position);
            }
        }
    }
}