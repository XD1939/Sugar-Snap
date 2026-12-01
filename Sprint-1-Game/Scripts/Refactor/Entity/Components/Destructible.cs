public class Destructible : IComponent
{
    public IComponent Clone()
    {
        return new Destructible();
    }
}