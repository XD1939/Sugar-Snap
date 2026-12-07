using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;
using Scripts.Game;

public class RenderController
{
    private readonly SpriteFactory SpriteFactory;

    private TileRenderSystem TileSystem;
    private EntityRenderSystem EntitySystem;

    public bool IsMoving
    {
        get
        {
            return EntitySystem.IsMoving;
        }
    }

    public event Action<int, AnimationState> AnimationFinished;

    public RenderController(
        Level level,
        TextureAtlas atlas,
        int tileWidth,
        int tileHeight,
        Vector2 offset,
        float movementDuration = 0.15f)
    {
        SpriteFactory = new SpriteFactory(atlas);
if (level == null)
    throw new Exception("Level is null.");

if (level.TileGrid == null)
    throw new Exception("Level.TileGrid is null.");

if (level.EntityManager == null)
    throw new Exception("Level.EntityManager is null.");
    if (atlas == null)
    throw new Exception("TextureAtlas is null.");
        SetLevel(
            level,
            tileWidth,
            tileHeight,
            offset,
            movementDuration);
    }

    public void SetLevel(
        Level level,
        int tileWidth,
        int tileHeight,
        Vector2 offset,
        float movementDuration = 0.15f)
    {
        if (EntitySystem != null)
        {
            EntitySystem.AnimationFinished -= OnAnimationFinished;
            EntitySystem.Clear();
        }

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

        EntitySystem = new EntityRenderSystem(
            level.EntityManager,
            SpriteFactory,
            tileWidth,
            tileHeight,
            offset,
            movementDuration);

        EntitySystem.AnimationFinished += OnAnimationFinished;
    }

    public void Update(GameTime gameTime)
    {
        TileSystem.Update(gameTime);
        EntitySystem.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        TileSystem.Draw(spriteBatch);
        EntitySystem.Draw(spriteBatch);
    }

    public void SynchronizePositions()
    {
        EntitySystem.SynchronizePositions();
    }

    public void Clear()
    {
        TileSystem.Clear();
        EntitySystem.Clear();
    }

    private void OnAnimationFinished(int entityId, AnimationState state)
    {
        AnimationFinished?.Invoke(entityId, state);
    }
}