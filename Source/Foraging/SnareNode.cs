namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a snare in a street: a stake and a wire loop, with the animal in it once it has caught one.</summary>
public sealed partial class SnareNode : Node2D
{
    private readonly Sprite2D sprite = new() { Centered = false };

    private int shown = -1;

    public SnareNode(Snare snare)
    {
        Snare = snare;
        Name = $"Snare{snare.Id}";
        Position = snare.Position;
        AddChild(sprite);
        sprite.Position = new Vector2(-8f, -15f);
        Refresh(null);
    }

    /// <summary>Gets the snare this node shows.</summary>
    public Snare Snare { get; }

    /// <summary>Shows the snare empty or with the animal it caught.</summary>
    public void Refresh(SnareGame? caught)
    {
        int state = caught is { } game ? (int)game + 1 : 0;
        if (state == shown)
        {
            return;
        }

        shown = state;
        sprite.Texture = ForageArt.SnareSet(caught);
    }
}
