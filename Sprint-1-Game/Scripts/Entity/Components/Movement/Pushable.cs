public class Pushable : IComponent
{
    public IComponent Clone()
    {
        return new Pushable();
    }
}