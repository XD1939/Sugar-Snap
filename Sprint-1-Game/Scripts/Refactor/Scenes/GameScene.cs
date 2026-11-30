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
    private CommandHistory CommandHistory = new();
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
                    Console.WriteLine($"{Level.EntityManager.ToString(Level.TileGrid.Width, Level.TileGrid.Height)}");

    }
    public override void Update(GameTime gameTime)
    {
        bool inputReceived = CheckKeyboardInput();

        if (inputReceived)
        {
            Console.WriteLine(
                Level.EntityManager.ToString(
                    Level.TileGrid.Width,
                    Level.TileGrid.Height
                )
            );
        }
    }

    private bool CheckKeyboardInput()
    {
        KeyboardInfo keyboard = Core.Input.Keyboard;
        if (keyboard.WasKeyJustPressed(Keys.Escape))
        {
            Core.ChangeScene(new TitleScene());
            return false;
        }

        if (keyboard.WasKeyJustPressed(Keys.W))
        {
            MovePlayer(Direction.North);
            return true;
        }

        if (keyboard.WasKeyJustPressed(Keys.S))
        {
            MovePlayer(Direction.South);
            return true;
        }

        if (keyboard.WasKeyJustPressed(Keys.A))
        {
            MovePlayer(Direction.West);
            return true;
        }

        if (keyboard.WasKeyJustPressed(Keys.D))
        {
            MovePlayer(Direction.East);
            return true;
        }
        if (keyboard.WasKeyJustPressed(Keys.Z))
        {
            Undo();
            return true;
        }
        return false;


    }
    private void MovePlayer(Direction facing)
    {
        MoveCommand command = new(Level.Player,facing,MovementSystem);
        if (CommandHistory.ExecuteCommand(command, Level))
        {
            Console.WriteLine("Movement successful");
        }
    }
    private void Undo()
    {
        Level restoredLevel = CommandHistory.Undo(Level);

        RestoreLevel(restoredLevel);
    }
    private void RestoreLevel(Level restoredLevel)
    {
        Level = restoredLevel;
        MovementSystem = new MovementSystem(Level);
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
