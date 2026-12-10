namespace Markwardt.ZombieSurvival;

/// <summary>A drawn part of the door in a doorway of a partition wall. It redraws when the door opens, shuts, is barricaded or breaks.</summary>
public abstract partial class DoorwayPiece : Node2D
{
    /// <summary>The painted wood of a door leaf, lighter and warmer than the wall so a door reads as something apart from it.</summary>
    protected static readonly Color Leaf = new(0.66f, 0.46f, 0.25f);

    protected static readonly Color LeafLight = new(0.82f, 0.62f, 0.38f);

    protected static readonly Color LeafDark = new(0.38f, 0.24f, 0.13f);

    protected static readonly Color Outline = new(0.12f, 0.07f, 0.05f);

    /// <summary>Barricade boards are grey and weathered so they do not look like part of the door.</summary>
    protected static readonly Color Board = new(0.5f, 0.45f, 0.38f);

    protected static readonly Color BoardLight = new(0.66f, 0.6f, 0.5f);

    protected static readonly Color BoardDark = new(0.22f, 0.19f, 0.16f);

    protected static readonly Color Nail = new(0.8f, 0.8f, 0.84f);

    protected static readonly Color Brass = new(0.95f, 0.8f, 0.3f);

    private bool lastOpen;

    private int lastBarricade = -1;

    private bool lastBroken;

    protected DoorwayPiece(DoorState door)
    {
        Door = door;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    /// <summary>Gets the area in zone coordinates this part hides what stands behind it, or null while it hides nothing, so it can turn see-through like tall furniture.</summary>
    public virtual Rect2? CoverArea => null;

    protected DoorState Door { get; }

    /// <summary>Gets whether the leaf stands shut in the gap.</summary>
    protected bool Shut => !Door.Open && !Door.Broken;

    public override void _Process(double delta)
    {
        if (Door.Open != lastOpen || Door.Barricade != lastBarricade || Door.Broken != lastBroken)
        {
            Remember();
            QueueRedraw();
        }
    }

    public override void _Ready()
        => Remember();

    /// <summary>Returns a stable pseudo random number from a seed, for splinters that must not change between redraws.</summary>
    protected static int Hash(int value)
        => (int)(((uint)value * 2654435761u) >> 20) & 0xFFF;

    private void Remember()
    {
        lastOpen = Door.Open;
        lastBarricade = Door.Barricade;
        lastBroken = Door.Broken;
    }
}
