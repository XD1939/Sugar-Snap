using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class EntityRenderSystem
{
    private readonly EntityManager EntityManager;
    private readonly EntityMovementRenderSystem MovementSystem;
    private readonly EntitySpriteRenderSystem SpriteSystem;
    public bool IsMoving
    {
        get
        {
            return EntityManager.GetAllEntities().Any(entity => entity.Get<SpriteTransform>()?.IsMoving == true);
        }
    }
    public event Action<int, AnimationState> AnimationFinished
    {
        add => SpriteSystem.AnimationFinished += value;
        remove => SpriteSystem.AnimationFinished -= value;
    }

    public EntityRenderSystem(
        EntityManager entityManager,
        SpriteFactory spriteFactory,
        int tileWidth,
        int tileHeight,
        Vector2 offset,
        float movementDuration = 0.15f)
    {
        EntityManager = entityManager;

        MovementSystem = new EntityMovementRenderSystem(
            tileWidth,
            tileHeight,
            offset,
            movementDuration);

        SpriteSystem = new EntitySpriteRenderSystem(spriteFactory);
    }

    public void Update(GameTime gameTime)
    {
        Entity[] entities = EntityManager
            .GetAllEntities()
            .ToArray();

        HashSet<int> activeIds = new();

        foreach (Entity entity in entities)
        {
            if (!entity.Has<Drawable>() &&
                !entity.Has<AnimatedDrawable>())
                continue;

            activeIds.Add(entity.Id);

            MovementSystem.Update(entity, gameTime);
            SpriteSystem.Update(entity, gameTime);
        }

        SpriteSystem.RemoveInactive(activeIds);
        SpriteSystem.PublishAnimationFinished();
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (Entity entity in EntityManager.GetAllEntities())
        {
            if (!entity.Has<Drawable>() &&
                !entity.Has<AnimatedDrawable>())
                continue;

            SpriteSystem.Draw(entity, spriteBatch);
        }
    }

    public void SynchronizePositions()
    {
        foreach (Entity entity in EntityManager.GetAllEntities())
        {
            if (entity.Has<Drawable>() ||
                entity.Has<AnimatedDrawable>())
            {
                MovementSystem.Synchronize(entity);
            }
        }
    }

    public void Clear()
    {
        SpriteSystem.Clear();
    }
}