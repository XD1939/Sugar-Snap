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
    private GameState _gameState = GameState.Playing;
    private GameplayController GameplayController;
    private RenderController RenderController;
    private CommandHistory CommandHistory = new();
    public void LoadLevelFromCsv(string filePath)
    {
        LevelFileParser parser = new();
        LevelData levelData = parser.Parse(filePath);
        Level = new Level(levelData);
        GameplayController = new GameplayController(Level, CommandHistory);

    }
    // public void LoadSpriteFromFile(string filePath)
    // {
    //     RenderController = new RenderController(
    //         Level,
    //         _atlas,
    //         TileWidth,
    //         TileHeight,
    //         RenderOffset);
    // }

    public override void Initialize()
    {
        // LoadContent is called during base.Initialize().
        base.Initialize();

    }
    public override void LoadContent()
    {
                LoadLevelFromCsv("Content/levels/RefactorLevel1.csv");
System.Diagnostics.Debug.WriteLine(
    $"Entities in EntityManager: {Level.EntityManager.Entities.Count}");
        TextureAtlas atlas = TextureAtlas.FromFile(Content,"Images/image-def.xml");
        RenderController = new RenderController(
            Level,
            atlas,
            64,
            64,
            Vector2.One);
        // Create the texture atlas from the XML configuration file.
        //TextureAtlas atlas = TextureAtlas.FromFile(Core.Content, "images/atlas-definition.xml");
        Console.WriteLine($"{Level.EntityManager.ToString(Level.TileGrid.Width, Level.TileGrid.Height)}");

    }
    public override void Update(GameTime gameTime)
    {
        bool inputReceived = CheckKeyboardInput();
RenderController.Update(gameTime);
        //RenderController.Update(gameTime);

        if (inputReceived)
        {
            Console.WriteLine(Level.EntityManager.ToString(Level.TileGrid.Width, Level.TileGrid.Height));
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
        // if (RenderController.IsMoving)
        // return false;
        if (keyboard.WasKeyJustPressed(Keys.W))
        {
            return GameplayController.Move(Direction.North);
        }
        if (keyboard.WasKeyJustPressed(Keys.S))
        {
            return GameplayController.Move(Direction.South);
        }
        if (keyboard.WasKeyJustPressed(Keys.A))
        {
            return GameplayController.Move(Direction.West);
        }
        if (keyboard.WasKeyJustPressed(Keys.D))
        {
            return GameplayController.Move(Direction.East);
        }
        if (keyboard.WasKeyJustPressed(Keys.G))
        {
            return GameplayController.PickUp();
        }
        if (keyboard.WasKeyJustPressed(Keys.D1))
        {
            return GameplayController.Drop(0);
        }
        if (keyboard.WasKeyJustPressed(Keys.D2))
        {
            return GameplayController.Drop(1);
        }
        if (keyboard.WasKeyJustPressed(Keys.D3))
        {
            return GameplayController.Drop(2);
        }
        if (keyboard.WasKeyJustPressed(Keys.F))
        {
            return GameplayController.Snap();
        }
        if (keyboard.WasKeyJustPressed(Keys.Z))
        {
            Level = GameplayController.Undo();
            //RenderController.SetLevel(Level);
            return true;
        }
        return false;
    }
    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(Color.CornflowerBlue);
        //RenderController.Draw(Core.SpriteBatch);
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
RenderController.Draw(Core.SpriteBatch);

        Core.SpriteBatch.End();
    }

}
