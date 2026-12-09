public class Dead : IComponent
{
    public IComponent Clone()
    {
        return new Dead();
    }
}