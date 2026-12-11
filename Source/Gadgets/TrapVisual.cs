namespace Markwardt.ZombieSurvival;

/// <summary>The small sprite of a trap on the ground, drawn on every machine. An alarm shakes while it rings.</summary>
public sealed partial class TrapVisual : Node2D
{
    /// <summary>How long the cans of a tripwire keep swinging after they are struck.</summary>
    public static readonly float RattleSeconds = 1.4f;

    private readonly Sprite2D sprite = new();

    private readonly TrapState trap;

    private float age;

    private readonly PointLight2D? lamp;

    private bool shown;

    private int rattles;

    private float rattleLeft;

    private float rearmLeft;

    private int slack;

    /// <summary>Creates the sprite for a trap.</summary>
    public TrapVisual(TrapState trap)
    {
        this.trap = trap;
        float lift = SortLift(trap.Kind);
        Position = trap.Position - new Vector2(0f, lift);
        sprite.Centered = false;
        sprite.Offset = new Vector2(-TrapArt.Width / 2f, -TrapArt.Height + 3f + lift);
        shown = TrapArt.Spent(trap);
        sprite.Texture = TrapArt.Get(trap.Kind, shown);
        rattles = trap.Rattles;
        rearmLeft = trap.Kind == TrapKind.Tripwire ? trap.Timer : 0f;
        AddChild(sprite);
        if (trap.Kind == TrapKind.Lantern)
        {
            lamp = new PointLight2D { Texture = LightTextures.Radial, TextureScale = LanternLight / 64f, Color = new Color(1f, 0.76f, 0.42f), Position = new Vector2(0f, -8f), Energy = 1.1f };
            AddChild(lamp);
        }
    }

    /// <summary>Returns how far behind its spot a trap is sorted, without moving its picture: what lies flat goes under whoever stands or sleeps on it.</summary>
    public static float SortLift(TrapKind kind)
        => kind is TrapKind.Bedroll or TrapKind.Caltrops or TrapKind.Glass ? 10f : 0f;

    /// <summary>How far the light of a set lantern reaches.</summary>
    public static readonly float LanternLight = 150f;

    /// <summary>Gets whether the cans of a tripwire are swinging now.</summary>
    public bool Rattling => rattleLeft > 0f;

    /// <summary>Gets how slack a struck tripwire still hangs while it cannot go off again: 2 with the wire on the ground, 1 as it draws tight, 0 when it is ready.</summary>
    public int Slack => slack;

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (lamp != null)
        {
            lamp.Energy = 1.1f + (0.08f * MathF.Sin(age * 9f)) + (0.05f * MathF.Sin(age * 23f));
        }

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
            rearmLeft = TrapRules.TripwireRearm;
        }

        // Every machine counts the wait itself from the blow, since only the host's trap timer runs.
        rearmLeft = Math.Max(0f, rearmLeft - (float)delta);
        int hang = SlackOf(rearmLeft);
        if (hang != slack)
        {
            slack = hang;
            if (trap.Kind == TrapKind.Tripwire && rattleLeft <= 0f)
            {
                sprite.Texture = slack == 0 ? TrapArt.Get(trap.Kind, false) : TrapArt.Slack(slack);
            }
        }

        if (trap.Kind == TrapKind.Tripwire && rattleLeft > 0f)
        {
            // The cans are thrown about and settle: two swung pictures in turn, hopping less and less.
            rattleLeft -= (float)delta;
            bool left = (int)(age * 14f) % 2 == 0;
            sprite.Texture = rattleLeft > 0f ? TrapArt.Rattle(left) : slack == 0 ? TrapArt.Get(trap.Kind, false) : TrapArt.Slack(slack);
            float hop = MathF.Abs(MathF.Sin(age * 22f)) * 3f * Math.Max(0f, rattleLeft / RattleSeconds);
            sprite.Position = new Vector2(0f, rattleLeft > 0f ? -MathF.Round(hop) : 0f);
        }
    }

    /// <summary>Returns how slack a tripwire hangs with some seconds of its wait left.</summary>
    public static int SlackOf(float left)
        => left <= 0f ? 0 : left > TrapRules.TripwireRearm * 0.4f ? 2 : 1;
}
