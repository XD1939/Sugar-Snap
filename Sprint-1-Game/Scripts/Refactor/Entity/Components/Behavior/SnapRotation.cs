public class SnapRotation : IComponent
{
    public bool Clockwise { get; }

    public SnapRotation(bool clockwise)
    {
        Clockwise = clockwise;
    }

    public IComponent Clone()
    {
        return new SnapRotation(Clockwise);
    }
}