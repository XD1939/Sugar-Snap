public class Pickable : IComponent
{
    public IComponent Clone()
    {
        return new Pickable();
    }
}