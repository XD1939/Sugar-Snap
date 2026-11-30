public class Rotatable : IComponent
{
    public IComponent Clone()
    {
        return new Rotatable();
    }
}