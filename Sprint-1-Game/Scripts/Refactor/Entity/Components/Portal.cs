public class Portal : IComponent
{
    public IComponent Clone()
    {
        return new Portal();
    }
}