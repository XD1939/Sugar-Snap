using System;
using Microsoft.Xna.Framework;

namespace MonoGameLibrary.Graphics;

public class AnimatedSprite : Sprite
{
    private int CurrentFrame;
    private TimeSpan Elapsed;
    private Animation _animation;

    public bool IsFinished { get; private set; }

    public Animation Animation
    {
        get => _animation;
        set
        {
            _animation = value;
            CurrentFrame = 0;
            Elapsed = TimeSpan.Zero;
            IsFinished = false;

            if (_animation != null && _animation.Frames.Count > 0)
                Region = _animation.Frames[0];
        }
    }

    public AnimatedSprite()
    {
    }

    public AnimatedSprite(Animation animation)
    {
        Animation = animation;
    }

    public void Update(GameTime gameTime)
    {
        if (_animation == null ||
            _animation.Frames.Count == 0 ||
            IsFinished)
            return;

        if (_animation.Delay <= TimeSpan.Zero)
            return;

        Elapsed += gameTime.ElapsedGameTime;

        while (Elapsed >= _animation.Delay)
        {
            Elapsed -= _animation.Delay;

            if (CurrentFrame + 1 >= _animation.Frames.Count)
            {
                if (_animation.Loop)
                {
                    CurrentFrame = 0;
                }
                else
                {
                    IsFinished = true;
                    break;
                }
            }
            else
            {
                CurrentFrame++;
            }

            Region = _animation.Frames[CurrentFrame];
        }
    }
}
