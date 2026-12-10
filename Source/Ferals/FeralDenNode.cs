namespace Markwardt.ZombieSurvival;

/// <summary>The den of a wild dog pack on the pavement: rags, bones and what they dragged home, which is gone once searched.</summary>
public sealed partial class FeralDenNode : Node2D
{
    private readonly GameWorld world;

    private readonly Sprite2D nest = new() { Centered = false, Position = new Vector2(-FeralDenArt.Width / 2f, -FeralDenArt.Height + 4f) };

    private bool? shown;

    /// <summary>Makes the node of a pack's den.</summary>
    public FeralDenNode(GameWorld world, FeralPack pack)
    {
        this.world = world;
        Pack = pack;
        Name = $"FeralDen{pack.Zone}";
        Position = pack.Den;
        ZIndex = -1;
        AddChild(nest);
        Refresh();
    }

    /// <summary>Gets the pack whose den this is.</summary>
    public FeralPack Pack { get; }

    /// <inheritdoc />
    public override void _Process(double delta)
        => Refresh();

    private void Refresh()
    {
        bool searched = world.Ferals.Searched(Pack.Zone);
        if (shown != searched)
        {
            shown = searched;
            nest.Texture = FeralDenArt.Den(Pack.Seed, searched);
        }
    }
}
