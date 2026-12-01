public class SwapOnSnap : IComponent
{
    public IComponent Clone()
    {
        return new SwapOnSnap();
    }
}