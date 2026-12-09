using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using Gum.Forms;
using Gum.Forms.Controls;
using Refactor.Scenes;

namespace Sprint_1_Game.Scripts;

public class Game1 : Core
{
    private static readonly string Name = "Sprint-1-Game";
    private static readonly int ScreenWidth = 1280;
    private static readonly int ScreenHeight = 720;
    private static readonly bool IsFullScreen = false;
    private static readonly Color BackgroundColor = Color.Black;
    // private readonly Setup Setup;
    // private SceneManager SceneManager;

    public Game1() : base(Name, ScreenWidth, ScreenHeight, IsFullScreen)
    {
    }

    protected override void Initialize()
    {
        ChangeScene(new TitleScene());
        base.Initialize();
    }

    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(BackgroundColor);

        SpriteBatch.Begin(SpriteSortMode.FrontToBack);

        SpriteBatch.End();

        base.Draw(gameTime);
    }

}
