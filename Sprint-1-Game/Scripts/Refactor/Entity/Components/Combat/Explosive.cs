public class Explosive : IComponent
{
    public int Radius { get; }

    public Explosive(int radius = 1)
    {
        Radius = radius;
    }

    public IComponent Clone()
    {
        return new Explosive(Radius);
    }
}