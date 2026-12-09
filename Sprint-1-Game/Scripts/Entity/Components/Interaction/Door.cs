public class Door : IComponent
{
    public bool IsOpen { get; set; }

    public IComponent Clone()
    {
        return new Door { IsOpen = IsOpen };
    }
}