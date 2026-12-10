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
        Sync(loops, l => l.Position.X, loopNodes, low, top, ref budget, (l, _) => new LoopNode(l, high));
    }

    // Steps the frames of the loops the screen shows; the rest sit hidden and cost nothing.
    private void UpdateLoops(Color counter, float night, float dt)
    {
        foreach (LoopNode node in loopNodes.Values)
        {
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

    private readonly AmbientLoop loop;

    private readonly Texture2D[] frames;

    private readonly CritterCall? call;

    private float callTimer;

    private int calls;

    private CritterCall? pending;

    private int shown = -1;

    private readonly PointLight2D? light;

    private readonly float lightEnergy;

    /// <summary>Gets the planned loop this node shows.</summary>
    public AmbientLoop Loop => loop;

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
        Position = loop.Position;
        if (AmbientLoops.Glows(loop.Kind))
        {
            LightMask = 2;
        }

        // A flame or a lit lantern lights what is around it; hidden with the sprite, so it costs nothing off screen.
        if (PropFires.OfLoop(loop.Kind) is { } glow)
        {
            lightEnergy = glow.Energy;
            light = new PointLight2D { Texture = LightTextures.Radial, TextureScale = glow.Radius / 64f, Color = new Color(1f, 0.66f, 0.34f), Position = frames[0].GetSize() / 2f };
            AddChild(light);
        }

        Visible = false;
        parent.AddChild(this);
    }

    /// <summary>Shows the frame of the time, and for glowing kinds sets the color that cancels the scene ambient.</summary>
    public void Step(float time, float cameraX, Color counter, float night, float dt = 0f, WorldEventKind weather = WorldEventKind.None)
    {
        bool near = Math.Abs(loop.Position.X - cameraX) < showRange && AmbientLoops.ShownAt(loop.Kind, night) && !CritterRules.Sheltering(loop.Kind, weather);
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

        int frame = AmbientLoops.Frame(loop.Kind, time, loop.Seed);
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
            Modulate = new Color(counter.R, counter.G, counter.B, strength);
        }
    }
}
