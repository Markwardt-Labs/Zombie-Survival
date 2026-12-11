namespace Markwardt.ZombieSurvival;

public sealed partial class AmbientLife
{
    private readonly Dictionary<int, LoopNode> loopNodes = [];

    private IReadOnlyList<AmbientLoop>? loops;

    // Builds the looping sprites near the camera, a few per refresh, and frees the ones that are far behind.
    private void RefreshLoops(float low, float top)
    {
        loops ??= AmbientLoops.Plan(world.City, zone);
        if (loops.Count == 0)
        {
            return;
        }

        int budget = 4;
        Sync(loops, l => l.Position.X, loopNodes, low, top, ref budget, (l, _) =>
        {
            AmbientLoop? hung = Hung(world.City, zone.Id, l);
            return new LoopNode(hung ?? l, l.Foot > 0f ? view.Entities : high) { NowhereToHang = hung == null, Mains = AmbientLoops.NeedsPower(l.Kind) || LampPlan.MothsNeedPower(l, zone) };
        });
    }

    /// <summary>Returns a loop of a street where it is drawn: one hung on a front is moved off the name boards (see <see cref="LoopHang"/>), or null when there is no clear place for it.</summary>
    public static AmbientLoop? Hung(CityMap city, int zone, AmbientLoop loop)
    {
        if (loop.Kind == AmbientLoopKind.StreetMoths)
        {
            return EntranceLampRules.Moths(city, zone, loop);
        }

        if (!LoopHang.OnFront(loop.Kind))
        {
            return loop;
        }

        Vector2 size = AmbientArt.Texture(AmbientArt.Loop(loop.Kind, 0, loop.Variant)).GetSize();
        List<Rect2> boards = [];
        Rect2? front = null;
        float middle = loop.Position.X + (size.X / 2f);
        foreach (BuildingInfo building in city.Buildings.Where(b => b.Street == zone && !b.IsManor && Math.Abs(b.CenterX - middle) < (b.Width / 2f) + 100f))
        {
            FacadeInfo facade = ArtLibrary.Facade(building);
            Vector2 corner = new(building.CenterX - (facade.Width / 2f), CityMap.BaseY - facade.Height);
            if (facade.SignArea.Size.X > 0)
            {
                boards.Add(new Rect2(corner + facade.SignArea.Position, facade.SignArea.Size));
            }

            if (Math.Abs(building.CenterX - middle) <= building.Width / 2f)
            {
                front = new Rect2(corner, facade.Width, facade.Height);
            }
        }

        return front is not { } wall ? loop : LoopHang.Clear(loop.Position, size, boards, wall) is { } at ? loop with { Position = at.Round() } : null;
    }

    // Steps the frames of the loops the screen shows; the rest sit hidden and cost nothing.
    private void UpdateLoops(Color counter, float night, float dt)
    {
        foreach (LoopNode node in loopNodes.Values)
        {
            // The jet of a drinking fountain stops with its water.
            node.Silenced = node.Loop is { Kind: AmbientLoopKind.FountainSplash, Variant: 1 } && world.FountainStopped(zone.Id, node.Loop.Position);
            node.Step(WeatherRules.WindMoves(node.Loop.Kind) ? windTime : time, cameraX, counter, night, dt, world.ActiveEvent);
            if (node.TakeCall() is { } call)
            {
                world.PlaySound(call.Sound, node.Loop.Position, zone.Id, call.Volume);
            }
        }
    }
}

/// <summary>One looping ambient sprite: it swaps between the textures of its frames at the fixed pace of its kind, glows unaffected by the night ambient for flames and warning lights, and hides itself off screen.</summary>
internal sealed partial class LoopNode : Sprite2D
{
    private static readonly float showRange = 400f;

    private static readonly int darkNeonFrame = 2;

    private readonly AmbientLoop loop;

    private readonly Texture2D[] frames;

    private readonly CritterCall? call;

    private float callTimer;

    private int calls;

    private CritterCall? pending;

    private int shown = -1;

    private readonly PointLight2D? light;

    private readonly float lightEnergy;

    /// <summary>Gets the planned loop this node shows, where it is drawn.</summary>
    public AmbientLoop Loop => loop;

    /// <summary>Gets or sets whether the front it was planned on has no place clear of the name boards, so it is not hung at all.</summary>
    public bool NowhereToHang { get; init; }

    /// <summary>Gets or sets whether the loop is gone, or dark, while the mains are out.</summary>
    public bool Mains { get; init; }

    /// <summary>Gets or sets whether what the loop shows has stopped, so it is not drawn.</summary>
    public bool Silenced { get; set; }

    /// <summary>Returns the sound the loop made since the last ask, or null.</summary>
    public CritterCall? TakeCall()
    {
        CritterCall? made = pending;
        pending = null;
        return made;
    }

    public LoopNode(AmbientLoop loop, Node2D parent)
    {
        this.loop = loop;
        call = AmbientLoops.Call(loop.Kind);
        callTimer = call == null ? 0f : call.MinGap * ((loop.Seed % 7) / 7f);
        frames = [.. Enumerable.Range(0, AmbientLoops.Frames(loop.Kind)).Select(f => AmbientArt.Texture(AmbientArt.Loop(loop.Kind, f, loop.Variant)))];
        Centered = false;
        FlipH = loop.Flip;
        TextureFilter = TextureFilterEnum.Nearest;

        // The node stands on its foot, which the street sorts it by, and the picture is drawn up where the loop is.
        Position = loop.Foot > 0f ? new Vector2(loop.Position.X, loop.Foot + 0.5f) : loop.Position;
        Offset = loop.Position - Position;
        if (AmbientLoops.Glows(loop.Kind))
        {
            LightMask = 2;
        }

        // A flame or a lit lantern lights what is around it; hidden with the sprite, so it costs nothing off screen.
        if (PropFires.OfLoop(loop.Kind) is { } glow)
        {
            lightEnergy = glow.Energy;
            light = new PointLight2D { Texture = LightTextures.Radial, TextureScale = glow.Radius / 64f, Color = new Color(1f, 0.66f, 0.34f), Position = Offset + (frames[0].GetSize() / 2f) };
            AddChild(light);
        }

        Visible = false;
        parent.AddChild(this);
    }

    /// <summary>Shows the frame of the time, and for glowing kinds sets the color that cancels the scene ambient.</summary>
    public void Step(float time, float cameraX, Color counter, float night, float dt = 0f, WorldEventKind weather = WorldEventKind.None)
    {
        // A neon sign is a thing on the wall and stays, dark; the other electric loops are only light and are gone with the power.
        bool dead = weather is WorldEventKind.Blackout or WorldEventKind.PowerOutage && Mains;
        bool near = !Silenced && !NowhereToHang && (!dead || loop.Kind == AmbientLoopKind.NeonFlicker) && Math.Abs(loop.Position.X - cameraX) < showRange && AmbientLoops.ShownAt(loop.Kind, night) && !CritterRules.Sheltering(loop.Kind, weather);
        if (Visible != near)
        {
            Visible = near;
        }

        if (!near)
        {
            return;
        }

        if (call != null)
        {
            callTimer -= dt;
            if (callTimer <= 0f)
            {
                pending = call;
                callTimer = call.MinGap + ((call.MaxGap - call.MinGap) * FigureMath.Hash(loop.Seed, calls++));
            }
        }

        int frame = dead ? darkNeonFrame : AmbientLoops.Frame(loop.Kind, time, loop.Seed);
        if (frame != shown)
        {
            shown = frame;
            Texture = frames[frame];
        }

        if (light != null)
        {
            float flicker = GameSettings.Current.ReduceFlashing ? 0f : (0.1f * MathF.Sin((time * 13f) + loop.Seed)) + (0.06f * MathF.Sin((time * 31f) + (loop.Seed * 2)));
            light.Energy = lightEnergy * (0.3f + (0.7f * night)) * (1f + flicker);
        }

        if (AmbientLoops.Glows(loop.Kind))
        {
            float strength = AmbientLoops.GlowStrength(loop.Kind, night);
            LightMask = dead ? 1 : 2;
            Modulate = dead ? Colors.White : new Color(counter.R, counter.G, counter.B, strength);
        }
    }
}
