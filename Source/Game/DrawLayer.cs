namespace Markwardt.ZombieSurvival;

/// <summary>A node that paints a back layer of a zone with a callback.</summary>
public sealed partial class DrawLayer : Node2D
{
    private readonly Action<DrawLayer> painter;

    public DrawLayer(Action<DrawLayer> painter, int z)
    {
        this.painter = painter;
        ZIndex = z;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    public override void _Draw()
        => painter(this);
}
