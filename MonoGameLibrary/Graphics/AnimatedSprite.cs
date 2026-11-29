using System;
using Microsoft.Xna.Framework;

namespace MonoGameLibrary.Graphics;

public class AnimatedSprite : Sprite 
{
    private int CurrentFrame;
    private TimeSpan Elapsed;
    private Animation _animation;
    public Animation Animation
    {
        get => _animation;
        set
        {
            _animation = value;
            Region = _animation.Frames[0];
        }
    }
    public AnimatedSprite() { }
    public AnimatedSprite(Animation animation)
    {
        Animation = animation;
    }
    public void Update(GameTime gameTime)
    {
        Elapsed += gameTime.ElapsedGameTime;

        if (Elapsed >= _animation.Delay)
        {
            Elapsed -= _animation.Delay;
            CurrentFrame++;

            if (CurrentFrame >= _animation.Frames.Count)
            {
                CurrentFrame = 0;
            }

            Region = _animation.Frames[CurrentFrame];
        }
    }

}
