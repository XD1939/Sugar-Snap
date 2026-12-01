using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;

public class EntitySpriteRenderSystem
{
    private readonly SpriteFactory SpriteFactory;
    private readonly Dictionary<int, SpriteEntry> SpriteCache = new();
    private readonly List<(int, AnimationState)> FinishedAnimations = new();

    public event Action<int, AnimationState> AnimationFinished;

    public EntitySpriteRenderSystem(SpriteFactory spriteFactory)
    {
        SpriteFactory = spriteFactory;
    }

    public void Update(Entity entity, GameTime gameTime)
    {
        Transform transform = entity.Get<Transform>();

        if (transform == null)
        {
            return;

        }

        if (entity.Has<AnimatedDrawable>())
        {
            UpdateAnimatedSprite(entity, gameTime);
        }

        else if (entity.Has<Drawable>())
        {
            UpdateStaticSprite(entity);
        }


        if (SpriteCache.TryGetValue(entity.Id, out SpriteEntry entry))
        {
            entry.Sprite.Rotation = GetRotation(transform.Facing);
        }

    }

    private void UpdateStaticSprite(Entity entity)
    {
        if (SpriteCache.TryGetValue(entity.Id, out SpriteEntry entry))
        {
            if (entry.Sprite is Sprite && entry.Sprite is not AnimatedSprite)
                return;

            SpriteCache.Remove(entity.Id);
        }

        Drawable drawable = entity.Get<Drawable>();
        Sprite sprite = SpriteFactory.CreateSprite(drawable.SpriteKey);
        sprite.CenterOrigin();

        SpriteCache.Add(entity.Id, new SpriteEntry(sprite));
    }

    private void UpdateAnimatedSprite(Entity entity, GameTime gameTime)
    {
        AnimatedDrawable drawable = entity.Get<AnimatedDrawable>();
        string animationKey = drawable.GetCurrentAnimationKey();

        if (!SpriteCache.TryGetValue(entity.Id, out SpriteEntry entry))
        {
            AnimatedSprite sprite = SpriteFactory.CreateAnimatedSprite(animationKey);

            sprite.CenterOrigin();

            entry = new SpriteEntry(sprite, animationKey);
            SpriteCache.Add(entity.Id, entry);
        }
        else if (entry.AnimationKey != animationKey)
        {
            AnimatedSprite sprite = (AnimatedSprite)entry.Sprite;
            sprite.Animation = SpriteFactory.GetAnimation(animationKey);

            entry.AnimationKey = animationKey;
            entry.CompletionReported = false;
        }

        AnimatedSprite animatedSprite = (AnimatedSprite)entry.Sprite;
        animatedSprite.Update(gameTime);

        if (animatedSprite.IsFinished && !entry.CompletionReported)
        {
            entry.CompletionReported = true;
            FinishedAnimations.Add((entity.Id, drawable.CurrentState));
        }
    }

    public void Draw(Entity entity, SpriteBatch spriteBatch)
    {
        if (!SpriteCache.TryGetValue(entity.Id, out SpriteEntry entry))
            return;

        SpriteTransform transform = entity.Get<SpriteTransform>();

        if (transform == null)
            return;

        entry.Sprite.Draw(spriteBatch, transform.Position);
    }

    public void RemoveInactive(HashSet<int> activeIds)
    {
        List<int> removedIds = new();

        foreach (int id in SpriteCache.Keys)
        {
            if (!activeIds.Contains(id))
            {
                removedIds.Add(id);
            }

        }

        foreach (int id in removedIds)
        {
            SpriteCache.Remove(id);
        }

    }

    public void PublishAnimationFinished()
    {
        foreach (var animation in FinishedAnimations)
        {
            AnimationFinished?.Invoke(animation.Item1, animation.Item2);
        }

        FinishedAnimations.Clear();
    }

    public void Clear()
    {
        SpriteCache.Clear();
        FinishedAnimations.Clear();
    }

    private float GetRotation(Direction facing)
    {
        return ((int)facing - (int)Direction.South) * MathHelper.PiOver2;
    }
}