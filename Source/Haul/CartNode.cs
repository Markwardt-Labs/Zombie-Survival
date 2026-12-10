namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a handcart. A held one swings round to the side its holder faces and its wheel turns as it rolls.</summary>
public sealed partial class CartNode : Node2D
{
    private readonly Sprite2D sprite = new() { Centered = false };

    private float turn;

    public CartNode(int id)
    {
        Id = id;
        Name = $"Cart{id}";
        AddChild(sprite);
    }

    /// <summary>Gets the number of the cart this node shows.</summary>
    public int Id { get; }

    /// <summary>Gets how many loads are drawn.</summary>
    public int ShownLoads { get; private set; }

    /// <summary>Draws the cart at a place, with the wheel turned by how far it has rolled since the last time.</summary>
    public void Show(IReadOnlyList<SalvageKind> loads, Vector2 position, bool facingRight, bool held)
    {
        float rolled = Position.DistanceTo(position);
        if (rolled < 40f)
        {
            turn += rolled / 5f;
        }

        Position = position;
        ShownLoads = loads.Count;
        Texture2D texture = HaulArt.Cart(loads, (int)turn % HaulArt.WheelFrames, held);
        sprite.Texture = texture;
        sprite.FlipH = !facingRight;
        int middle = facingRight ? HaulArt.CartMiddle : HaulArt.CartWidth - HaulArt.CartMiddle;
        sprite.Position = new Vector2(-middle, -HaulArt.CartHeight + 2f);
    }
}
