using System;

public class VineGrowth : IComponent
{
    public IComponent Clone()
    {
        return new VineGrowth();
    }
}