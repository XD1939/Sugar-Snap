public class Hostile : IComponent
{
    public IComponent Clone()
    {
        return new Hostile();
    }
}