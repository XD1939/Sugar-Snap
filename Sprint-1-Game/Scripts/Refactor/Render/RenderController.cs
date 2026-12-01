using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;
using Scripts.Game;

public class RenderController
{
    private readonly SpriteFactory SpriteFactory;

    private readonly int TileWidth;
    private readonly int TileHeight;
    private readonly Vector2 Offset;
    private readonly float MovementDuration;

    private TileRenderSystem TileRenderSystem;
    private EntityRenderSystem EntityRenderSystem;

    public event Action<int, AnimationState> AnimationFinished;
    public bool IsMoving => EntityRenderSystem.IsMoving;
    public RenderController(
        Level level,
        TextureAtlas atlas,
        int tileWidth,
        int tileHeight,
        Vector2 offset,
        float movementDuration = 0.15f)
    {
        SpriteFactory = new SpriteFactory(atlas);

        TileWidth = tileWidth;
        TileHeight = tileHeight;
        Offset = offset;
        MovementDuration = movementDuration;

        SetLevel(level);
    }

    public void SetLevel(Level level)
    {
        TileRenderSystem = new TileRenderSystem(
            level.TileGrid,
            SpriteFactory,
            TileWidth,
            TileHeight,
            Offset);

        EntityRenderSystem = new EntityRenderSystem(
            level.EntityManager,
            SpriteFactory,
            TileWidth,
            TileHeight,
            Offset,
            MovementDuration);

        EntityRenderSystem.AnimationFinished +=
            ForwardAnimationFinished;
    }

    public void Update(GameTime gameTime)
    {
        EntityRenderSystem.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        TileRenderSystem.Draw(spriteBatch);
        EntityRenderSystem.Draw(spriteBatch);
    }

    public void Clear()
    {
        EntityRenderSystem.Clear();
    }

    private void ForwardAnimationFinished(
        int entityId,
        AnimationState animationState)
    {
        AnimationFinished?.Invoke(entityId, animationState);
    }
}