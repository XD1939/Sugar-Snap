public class TerrainFiller : IComponent
{
    public TileVisual WaterVisual { get; }
    public TileVisual PitVisual { get; }

    public TerrainFiller(TileVisual waterVisual, TileVisual pitVisual)
    {
        WaterVisual = waterVisual;
        PitVisual = pitVisual;
    }

    public IComponent Clone()
    {
        return new TerrainFiller(WaterVisual, PitVisual);
    }
}