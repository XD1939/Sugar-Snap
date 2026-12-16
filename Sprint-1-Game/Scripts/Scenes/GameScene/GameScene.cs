using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Input;
using MonoGameLibrary.Scenes;
using Gum.Wireframe;
using Scripts.Game;
using Scripts.GameComponents;
using Gum;
using GUMProject.Screens;
using Gum.Managers;

namespace Refactor.Scenes;

public class GameScene : Scene
{
    private Level Level;
    private GameState GameState = GameState.Playing;
    private GameplayController GameplayController;
    private RenderController RenderController;
    private LevelLayoutManager GameLayoutManager;
    private CommandHistory CommandHistory = new();
    private Point DefaultGridSize = new Point(64, 64);
    private Point CurrentWindowSize => new Point(Core.GraphicsDevice.Viewport.Width, Core.GraphicsDevice.Viewport.Height);
    private int CurrentLevelIndex = 1;
    private const int TotalLevels = 11;
    private GraphicalUiElement Screen;
    private GameClock GameClock = new();
    public void LoadLevelFromCsv(string filePath)
    {
        LevelFileParser parser = new();
        LevelData levelData = parser.Parse(filePath);
        Level = new Level(levelData);
        GameplayController = new GameplayController(Level, CommandHistory);

    }

    public override void Initialize()
    {
        GumService.Default.Root.Children.Clear();
        Screen = ObjectFinder.Self.GumProjectSave.Screens[0].ToGraphicalUiElement();
        Screen.AddToRoot();
        base.Initialize();

    }
    public override void LoadContent()
    {
        UIFontAtlas fontAtlas = UIFontAtlas.FromFile(Content, "DungeonFont", "Font/DungeonDepths-owJWV");

        LoadLevelFromCsv("Content/levels/Level1.csv");

        TextureAtlas atlas = TextureAtlas.FromFile(Content, "Images/image-def.xml");

        GameLayoutManager = new LevelLayoutManager(CurrentWindowSize);
        GameLayoutManager.Init(new Point(Level.TileGrid.Width, Level.TileGrid.Height), DefaultGridSize);
        RenderController = new RenderController(
            Level,
            atlas,
            fontAtlas,
            GameLayoutManager.TileWidth,
            GameLayoutManager.TileHeight,
            GameLayoutManager.GetLevelOffset());
    }
    private void SwitchLevel()
    {
        CurrentLevelIndex++;

        if (CurrentLevelIndex > TotalLevels)
        {
            CurrentLevelIndex = 1;
        }

        string filePath = $"Content/levels/Level{CurrentLevelIndex}.csv";

        LoadLevelFromCsv(filePath);
        CommandHistory.Clear();
        GameLayoutManager.Init(new Point(Level.TileGrid.Width, Level.TileGrid.Height), DefaultGridSize);
        RenderController.SetLevel(
            Level,
            GameLayoutManager.TileWidth,
            GameLayoutManager.TileHeight,
            GameLayoutManager.GetLevelOffset()
        );
    }
    public override void Update(GameTime gameTime)
    {
        bool inputReceived = CheckKeyboardInput();
        RenderController.Update(gameTime);
        GameClock.Update(gameTime);
        foreach(var item in GumService.Default.Root.Children)
        {
            if(item is InteractiveGue asInteractiveGue)
            {
                (asInteractiveGue.FormsControlAsObject as ILevelScreen)?.FetchLevel(Level);
                (asInteractiveGue.FormsControlAsObject as IClockScreen)?.FetchClock(GameClock);
                (asInteractiveGue.FormsControlAsObject as IUpdateScreen)?.Update(gameTime);
                
            }
        }
    }

    private bool CheckKeyboardInput()
    {
        KeyboardInfo keyboard = Core.Input.Keyboard;
        bool shiftHeld = keyboard.IsKeyDown(Keys.LeftShift) || keyboard.IsKeyDown(Keys.RightShift);
        if (keyboard.WasKeyJustPressed(Keys.Escape))
        {
            GumService.Default.Root.Children.Clear();
            Core.ChangeScene(new TitleScene());

            return false;
        }
        if (keyboard.WasKeyJustPressed(Keys.B))
        {
            SwitchLevel();
            return true;
        }
        if (keyboard.WasKeyJustPressed(Keys.W))
        {
            if (shiftHeld)
                return GameplayController.SetFacing(Direction.North);

            return GameplayController.Move(Direction.North);
        }

        if (keyboard.WasKeyJustPressed(Keys.S))
        {
            if (shiftHeld)
                return GameplayController.SetFacing(Direction.South);

            return GameplayController.Move(Direction.South);
        }

        if (keyboard.WasKeyJustPressed(Keys.A))
        {
            if (shiftHeld)
                return GameplayController.SetFacing(Direction.West);

            return GameplayController.Move(Direction.West);
        }

        if (keyboard.WasKeyJustPressed(Keys.D))
        {
            if (shiftHeld)
                return GameplayController.SetFacing(Direction.East);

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
            RenderController.SetLevel(
                Level,
                GameLayoutManager.TileWidth,
                GameLayoutManager.TileHeight,
                GameLayoutManager.GetLevelOffset()
                );
            return true;
        }
        return false;
    }
    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(Color.CornflowerBlue);
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        RenderController.Draw(Core.SpriteBatch);

        Core.SpriteBatch.End();
    }

}
