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
    private void UpdateLoops(Color counter, float night)
    {
        foreach (LoopNode node in loopNodes.Values)
        {
            node.Step(WeatherRules.WindMoves(node.Loop.Kind) ? windTime : time, cameraX, counter, night);
        }
    }
}

/// <summary>One looping ambient sprite: it swaps between the textures of its frames at the fixed pace of its kind, glows unaffected by the night ambient for flames and warning lights, and hides itself off screen.</summary>
internal sealed partial class LoopNode : Sprite2D
{
    private static readonly float showRange = 400f;

    private readonly AmbientLoop loop;

    private readonly Texture2D[] frames;

    private int shown = -1;

    /// <summary>Gets the planned loop this node shows.</summary>
    public AmbientLoop Loop => loop;

    public LoopNode(AmbientLoop loop, Node2D parent)
    {
        this.loop = loop;
        frames = [.. Enumerable.Range(0, AmbientLoops.Frames(loop.Kind)).Select(f => AmbientArt.Texture(AmbientArt.Loop(loop.Kind, f, loop.Variant)))];
        Centered = false;
        FlipH = loop.Flip;
        Position = loop.Position;
        if (AmbientLoops.Glows(loop.Kind))
        {
            LightMask = 2;
        }

        Visible = false;
        parent.AddChild(this);
    }

    /// <summary>Shows the frame of the time, and for glowing kinds sets the color that cancels the scene ambient.</summary>
    public void Step(float time, float cameraX, Color counter, float night)
    {
        bool near = Math.Abs(loop.Position.X - cameraX) < showRange;
        if (Visible != near)
        {
            Visible = near;
        }

        if (!near)
        {
            return;
        }

        int frame = AmbientLoops.Frame(loop.Kind, time, loop.Seed);
        if (frame != shown)
        {
            shown = frame;
            Texture = frames[frame];
        }

        if (AmbientLoops.Glows(loop.Kind))
        {
            float strength = AmbientLoops.GlowStrength(loop.Kind, night);
            Modulate = new Color(counter.R, counter.G, counter.B, strength);
        }
    }
}
