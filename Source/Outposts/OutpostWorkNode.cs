namespace Markwardt.ZombieSurvival;

/// <summary>The picture of the work of an outpost, or of its site: repainted as it fills, with a flame on a lit watch fire and a lamp by the cot after dark.</summary>
public sealed partial class OutpostWorkNode : Node2D
{
    private readonly GameWorld world;

    private readonly Sprite2D sprite = new() { Centered = false };

    private FireLight? fire;

    private MarkerGlow? lamp;

    private (OutpostWorkKind? Kind, int Level, bool Mine)? shown;

    public OutpostWorkNode(GameWorld world, int outpost, Vector2 foot)
    {
        this.world = world;
        Outpost = outpost;
        Name = $"OutpostWork{outpost}";
        Position = foot;
        sprite.Position = new Vector2(-OutpostWorkArt.Middle, -OutpostWorkArt.Height + 1);
        AddChild(sprite);
    }

    /// <summary>Gets the outpost this stands at.</summary>
    public int Outpost { get; }

    /// <summary>Gets what is shown: null for a site not built on.</summary>
    public OutpostWorkKind? Kind => shown?.Kind;

    /// <summary>Gets the fill shown.</summary>
    public int Level => shown?.Level ?? 0;

    /// <summary>Gets whether a flame is shown.</summary>
    public bool Burning => fire is { Visible: true };

    /// <summary>Shows the state of the work.</summary>
    /// <param name="work">The work, or null for a site not built on.</param>
    /// <param name="mine">Whether the local player comes back to this cot.</param>
    public void Refresh(OutpostWork? work, bool mine)
    {
        int level = work == null ? 0 : work.Kind == OutpostWorkKind.WatchFire ? (int)MathF.Ceiling(work.Fuel / OutpostWorkRules.PlankSeconds) : work.Stock;
        (OutpostWorkKind?, int, bool) now = (work?.Kind, level, mine);
        if (shown != now)
        {
            shown = now;
            sprite.Texture = OutpostWorkArt.Get(work?.Kind, level, mine);
        }

        bool lit = work?.Lit == true;
        if (lit && fire == null)
        {
            fire = new FireLight(190f, 0.9f, false, Outpost, 1.1f);
            AddChild(fire);
        }

        if (fire != null)
        {
            fire.Visible = lit;
            // The flame sinks with the last of the wood.
            fire.Height = Math.Clamp(0.55f + ((work?.Fuel ?? 0f) / OutpostWorkRules.PlankSeconds), 0.55f, 1.35f);
        }

        if (work?.Kind == OutpostWorkKind.Cot && lamp == null)
        {
            Color warm = new(1f, 0.74f, 0.35f);
            lamp = new MarkerGlow(BaseMarkerArt.Bulb(3, warm), warm, 110f, 0.8f, false) { Position = new Vector2(11f, -21f) };
            AddChild(lamp);
        }
        else if (work?.Kind != OutpostWorkKind.Cot && lamp != null)
        {
            lamp.QueueFree();
            lamp = null;
        }
    }

    public override void _Process(double delta)
    {
        fire?.Apply(world.Lighting);
        lamp?.Apply(world.Lighting);
    }
}
