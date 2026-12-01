public class BeamShooter : IComponent
{
    public IComponent Clone()
    {
        return new BeamShooter();
    }
}