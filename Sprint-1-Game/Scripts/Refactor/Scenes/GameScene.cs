using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Input;
using MonoGameLibrary.Scenes;
using Scripts.Game;

namespace Refactor.Scenes;
public class GameScene : Scene
{
    private Level Level;
    private MovementSystem MovementSystem;
    public void LoadLevel(string filePath)
    {
        LevelFileParser parser = new();
        LevelData levelData = parser.Parse(filePath);
        Level = new Level(levelData);
        MovementSystem = new MovementSystem(Level);
    }

    public override void Initialize()
    {
        // LoadContent is called during base.Initialize().
        base.Initialize();

    }
    public override void LoadContent()
    {
        LoadLevel("Content/levels/RefactorLevel1.csv");
        // Create the texture atlas from the XML configuration file.
        //TextureAtlas atlas = TextureAtlas.FromFile(Core.Content, "images/atlas-definition.xml");
                    Console.WriteLine($"{Level.EntityManager.toString()}");

    }
    public override void Update(GameTime gameTime)
    {
        CheckKeyboardInput();

    }

    private void CheckKeyboardInput()
    {
        // Get a reference to the keyboard inof
        KeyboardInfo keyboard = Core.Input.Keyboard;

        // If the escape key is pressed, return to the title screen.
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Escape))
        {
            Core.ChangeScene(new TitleScene());
        }

    }


    public override void Draw(GameTime gameTime)
    {
        // Clear the back buffer.
        Core.GraphicsDevice.Clear(Color.CornflowerBlue);

        // Begin the sprite batch to prepare for rendering.
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);

        
        Core.SpriteBatch.End();
    }

}
