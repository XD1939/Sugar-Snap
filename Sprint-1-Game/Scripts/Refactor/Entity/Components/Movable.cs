using Microsoft.Xna.Framework;

public class Movable : IComponent
{
    public IComponent Clone()
    {
        return new Movable();
    }
}