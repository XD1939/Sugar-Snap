using System;

public class Vine : IComponent
{
    public IComponent Clone()
    {
        return new Vine();
    }
}