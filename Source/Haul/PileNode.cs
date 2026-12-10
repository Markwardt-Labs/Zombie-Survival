namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a salvage pile on its pallet, bare once it has been taken.</summary>
public sealed partial class PileNode : Node2D
{
    private readonly Sprite2D sprite = new() { Centered = false, Position = new Vector2(-HaulArt.PileWidth / 2f, -HaulArt.PileHeight + 2f) };

    public PileNode(SalvagePile pile)
    {
        Id = pile.Id;
        Name = $"Salvage{pile.Id}";
        Position = pile.Position;
        AddChild(sprite);
    }

    /// <summary>Gets the number of the pile this node shows.</summary>
    public int Id { get; }

    /// <summary>Draws the pile from the synced state.</summary>
    public void Refresh(SalvagePile pile)
        => sprite.Texture = HaulArt.Pile(pile.Kind, pile.Present);
}
