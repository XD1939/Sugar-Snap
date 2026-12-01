public class Blocking : IComponent
{
    public IComponent Clone()
    {
        return new Blocking();
    }
}