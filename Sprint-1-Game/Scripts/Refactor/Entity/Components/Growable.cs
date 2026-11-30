public class Growable : IComponent
{
    public IComponent Clone()
    {
        return new Growable();
    }
}