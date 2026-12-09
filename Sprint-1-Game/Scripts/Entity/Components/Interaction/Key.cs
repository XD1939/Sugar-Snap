public class Key : IComponent
{
    public IComponent Clone()
    {
        return new Key ();
    }
}