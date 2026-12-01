public class Snapable : IComponent
{
    public IComponent Clone()
    {
        return new Snapable();
    }
}