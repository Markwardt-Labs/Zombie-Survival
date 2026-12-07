namespace Markwardt.ZombieSurvival;

/// <summary>The small sprite of a trap on the ground, drawn on every machine. An alarm shakes while it rings.</summary>
public sealed partial class TrapVisual : Node2D
{
    private readonly Sprite2D sprite = new();

    private readonly TrapState trap;

    private float age;

    private bool shown;

    /// <summary>Creates the sprite for a trap.</summary>
    public TrapVisual(TrapState trap)
    {
        this.trap = trap;
        Position = trap.Position;
        sprite.Centered = false;
        sprite.Offset = new Vector2(-TrapArt.Width / 2f, -TrapArt.Height + 3f);
        sprite.Texture = TrapArt.Get(trap.Kind, trap.Sprung);
        shown = trap.Sprung;
        AddChild(sprite);
    }

    /// <summary>Gets the id of the trap this draws.</summary>
    public int TrapId => trap.Id;

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (trap.Sprung != shown)
        {
            shown = trap.Sprung;
            sprite.Texture = TrapArt.Get(trap.Kind, shown);
        }

        if (trap.Kind == TrapKind.Noise && trap.Timer > 0f)
        {
            sprite.Position = new Vector2(MathF.Round(MathF.Sin(age * 60f)), 0f);
        }
    }
}
