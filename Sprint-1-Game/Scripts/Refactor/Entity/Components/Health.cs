using System;

public class Health : IComponent
{
    public int Current { get; set; }
    public int Maximum { get; set; }

    public Health(int maximum)
    {
        Maximum = maximum;
        Current = maximum;
    }
    public IComponent Clone()
    {
        Health healthClone = new Health(Maximum);
        healthClone.Current = Current;
        return healthClone;
    }
}