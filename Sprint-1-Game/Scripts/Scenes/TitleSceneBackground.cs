using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;
using Scripts.Game;
using Scripts.GameComponents;

public class TitleSceneBackground(TextureAtlas textureAtlas) 
{
    private Sprite GameTitleSprite;
    private Sprite TitleSceneBackgroundSprite;
    private Point WindowSize = Point.Zero;
    public void init(Point windowSize)
    {
        WindowSize = windowSize;
        GameTitleSprite = textureAtlas.CreateSprite(TitleSceneRegionName.GameTitle);
        TitleSceneBackgroundSprite = textureAtlas.CreateSprite(TitleSceneRegionName.TitleSceneBackground);

    }
    public void Draw(SpriteBatch sb)
    {
         TitleSceneBackgroundSprite.Scale = new Vector2(0.80f, 0.80f);

        GameTitleSprite.CenterOrigin();
        GameTitleSprite.Scale = new Vector2(0.45f, 0.45f);

        TitleSceneBackgroundSprite.Draw(sb, Vector2.Zero);

        Vector2 titlePosition = new Vector2(WindowSize.X / 2f, 120);

        GameTitleSprite.Draw(sb, titlePosition);
    }

}