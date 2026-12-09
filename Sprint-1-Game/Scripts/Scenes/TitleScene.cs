using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Scenes;
using Scripts.GameComponents;

namespace Refactor.Scenes;

public class TitleScene : Scene
{
    private TitleSceneBackground TitleSceneBackground;
    private UIFont Instruction;
    public override void Initialize()
    {
        
        base.Initialize();
        Core.ExitOnEscape = false;
    }
    public override void LoadContent()
    {
        UIFontAtlas fontAtlas = UIFontAtlas.FromFile(Content, "DungeonFont", "Font/DungeonDepths-owJWV");
        Instruction = new UIFont(fontAtlas);
        

        TextureAtlas textureAtlas = TextureAtlas.FromFile(Content, "Images/TitleScene-def.xml");
        TitleSceneBackground = new TitleSceneBackground(textureAtlas);
        TitleSceneBackground.init(
        new Point(Core.GraphicsDevice.Viewport.Width,
                  Core.GraphicsDevice.Viewport.Height));
    }
    public override void Update(GameTime gameTime)
    {
        // If the user presses enter, switch to the game scene.
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Enter))
        {
            Core.ChangeScene(new GameScene());
        }
        
    }
    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(new Color(32, 40, 78, 255));

        // Begin the sprite batch to prepare for rendering.
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        TitleSceneBackground.Draw(Core.SpriteBatch);

        Instruction.Text ="Press Enter to Start";
        Instruction.Scale = new Vector2(2f, 2f);
        Instruction.OriginEnum = UIFont.GenericOrigin.Center;
        Instruction.Pos = new Vector2(640, 400);
        Instruction.Color = Color.Gold;
        Instruction.Draw( Core.SpriteBatch);
 

        // Always end the sprite batch when finished.
        Core.SpriteBatch.End();
    }


}
