using System;
using Microsoft.Xna.Framework;

public class GameClock
{
    private int MsClock = 0;
    private TimeSpan FormattedClock;
    public string ClockString => $"{FormattedClock:hh\\:mm\\:ss}";
    public void Update(GameTime gameTime)
    {
        MsClock += gameTime.ElapsedGameTime.Milliseconds;
        FormattedClock = TimeSpan.FromMilliseconds(MsClock);
    }
    
            
}