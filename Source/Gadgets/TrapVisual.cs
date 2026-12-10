namespace Markwardt.ZombieSurvival;

/// <summary>The small sprite of a trap on the ground, drawn on every machine. An alarm shakes while it rings.</summary>
public sealed partial class TrapVisual : Node2D
{
    /// <summary>How long the cans of a tripwire keep swinging after they are struck.</summary>
    public static readonly float RattleSeconds = 1.4f;

    private readonly Sprite2D sprite = new();

    private readonly TrapState trap;

    private float age;

    private bool shown;

    private int rattles;

    private float rattleLeft;

    /// <summary>Creates the sprite for a trap.</summary>
    public TrapVisual(TrapState trap)
    {
        this.trap = trap;
        Position = trap.Position;
        sprite.Centered = false;
        sprite.Offset = new Vector2(-TrapArt.Width / 2f, -TrapArt.Height + 3f);
        shown = TrapArt.Spent(trap);
        sprite.Texture = TrapArt.Get(trap.Kind, shown);
        rattles = trap.Rattles;
        AddChild(sprite);
    }

    /// <summary>Gets whether the cans of a tripwire are swinging now.</summary>
    public bool Rattling => rattleLeft > 0f;

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (TrapArt.Spent(trap) != shown)
        {
            shown = TrapArt.Spent(trap);
            sprite.Texture = TrapArt.Get(trap.Kind, shown);
        }

        if (trap.Kind == TrapKind.Noise && trap.Timer > 0f)
        {
            sprite.Position = new Vector2(MathF.Round(MathF.Sin(age * 60f)), 0f);
        }

        if (trap.Rattles != rattles)
        {
            rattles = trap.Rattles;
            rattleLeft = RattleSeconds;
        }

        if (trap.Kind == TrapKind.Tripwire && rattleLeft > 0f)
        {
            // The cans are thrown about and settle: two swung pictures in turn, hopping less and less.
            rattleLeft -= (float)delta;
            bool left = (int)(age * 14f) % 2 == 0;
            sprite.Texture = rattleLeft > 0f ? TrapArt.Rattle(left) : TrapArt.Get(trap.Kind, false);
            float hop = MathF.Abs(MathF.Sin(age * 22f)) * 3f * Math.Max(0f, rattleLeft / RattleSeconds);
            sprite.Position = new Vector2(0f, rattleLeft > 0f ? -MathF.Round(hop) : 0f);
        }
    }
}
