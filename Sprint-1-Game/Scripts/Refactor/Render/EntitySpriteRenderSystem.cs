using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;

public class EntitySpriteRenderSystem
{
    private readonly SpriteFactory _spriteFactory;
    private readonly Dictionary<int, SpriteEntry> _spriteCache = new();
    private readonly List<(int, AnimationState)> _finishedAnimations = new();

    public event Action<int, AnimationState> AnimationFinished;

    public EntitySpriteRenderSystem(SpriteFactory spriteFactory)
    {
        _spriteFactory = spriteFactory;
    }

    public void Update(Entity entity, GameTime gameTime)
    {
        Transform transform = entity.Get<Transform>();

        if (transform == null)
            return;

        if (entity.Has<AnimatedDrawable>())
            UpdateAnimatedSprite(entity, gameTime);
        else if (entity.Has<Drawable>())
            UpdateStaticSprite(entity);

        if (_spriteCache.TryGetValue(entity.Id, out SpriteEntry entry))
            entry.Sprite.Rotation = GetRotation(transform.Facing);
    }

    private void UpdateStaticSprite(Entity entity)
    {
        if (_spriteCache.TryGetValue(entity.Id, out SpriteEntry entry))
        {
            if (entry.Sprite is Sprite && entry.Sprite is not AnimatedSprite)
                return;

            _spriteCache.Remove(entity.Id);
        }

        Drawable drawable = entity.Get<Drawable>();
        Sprite sprite = _spriteFactory.CreateSprite(drawable.SpriteKey);
        sprite.CenterOrigin();

        _spriteCache.Add(entity.Id, new SpriteEntry(sprite));
    }

    private void UpdateAnimatedSprite(Entity entity, GameTime gameTime)
    {
        AnimatedDrawable drawable = entity.Get<AnimatedDrawable>();
        string animationKey = drawable.GetCurrentAnimationKey();

        if (!_spriteCache.TryGetValue(entity.Id, out SpriteEntry entry))
        {
            AnimatedSprite sprite =
                _spriteFactory.CreateAnimatedSprite(animationKey);

            sprite.CenterOrigin();

            entry = new SpriteEntry(sprite, animationKey);
            _spriteCache.Add(entity.Id, entry);
        }
        else if (entry.AnimationKey != animationKey)
        {
            AnimatedSprite sprite = (AnimatedSprite)entry.Sprite;
            sprite.Animation = _spriteFactory.GetAnimation(animationKey);

            entry.AnimationKey = animationKey;
            entry.CompletionReported = false;
        }

        AnimatedSprite animatedSprite = (AnimatedSprite)entry.Sprite;
        animatedSprite.Update(gameTime);

        if (animatedSprite.IsFinished && !entry.CompletionReported)
        {
            entry.CompletionReported = true;
            _finishedAnimations.Add((entity.Id, drawable.CurrentState));
        }
    }

    public void Draw(Entity entity, SpriteBatch spriteBatch)
    {
        if (!_spriteCache.TryGetValue(entity.Id, out SpriteEntry entry))
            return;

        SpriteTransform transform = entity.Get<SpriteTransform>();

        if (transform == null)
            return;

        entry.Sprite.Draw(spriteBatch, transform.Position);
    }

    public void RemoveInactive(HashSet<int> activeIds)
    {
        List<int> removedIds = new();

        foreach (int id in _spriteCache.Keys)
        {
            if (!activeIds.Contains(id))
                removedIds.Add(id);
        }

        foreach (int id in removedIds)
            _spriteCache.Remove(id);
    }

    public void PublishAnimationFinished()
    {
        foreach (var animation in _finishedAnimations)
        {
            AnimationFinished?.Invoke(animation.Item1, animation.Item2);
        }

        _finishedAnimations.Clear();
    }

    public void Clear()
    {
        _spriteCache.Clear();
        _finishedAnimations.Clear();
    }

    private float GetRotation(Direction facing)
    {
        return ((int)facing - (int)Direction.South) *
               MathHelper.PiOver2;
    }
}