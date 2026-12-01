public class PumpkinGrowth : IComponent
{
    public IComponent Clone()
    {
        return new PumpkinGrowth();
    }
}