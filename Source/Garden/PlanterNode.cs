namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a planter box standing in a street, yard or roof. While a can is poured over it drops fall into the soil, and a ripe or leafy crop shakes with hands in it.</summary>
public sealed partial class PlanterNode : Node2D
{
    private static readonly Color drop = new(0.62f, 0.8f, 0.94f);

    private static readonly Color clod = new(0.36f, 0.25f, 0.16f);

    private static readonly Color seed = new(0.93f, 0.85f, 0.6f);

    private readonly Sprite2D sprite = new() { Centered = false };

    private int shown = -1;

    private float time;

    private bool watered;

    private bool sown;

    private bool picked;

    private static readonly float toppleSeconds = 0.5f;

    private bool knocked;

    private float topple;

    public PlanterNode(Planter planter)
    {
        Id = planter.Id;
        Name = $"Planter{planter.Id}";
        Position = planter.Position;
        sprite.Position = new Vector2(-PlanterArt.Width / 2f, -PlanterArt.Height + 1f);
        AddChild(sprite);
        SetProcess(false);
    }

    /// <summary>Gets the number of the box this node shows.</summary>
    public int Id { get; }

    /// <summary>Gets whether drops are falling on the box now.</summary>
    public bool Watered => watered;

    /// <summary>Draws the box from the synced state.</summary>
    public void Refresh(Planter planter)
    {
        if (shown == planter.Look)
        {
            return;
        }

        // Seen going over, the soil flies; one found lying just lies.
        bool fell = shown >= 0 && planter.Knocked && !knocked;
        shown = planter.Look;
        knocked = planter.Knocked;
        sprite.Texture = knocked ? PlanterArt.Knocked(planter.Crop) : PlanterArt.Texture(planter.Crop, planter.Stage, planter.Wet);
        if (fell)
        {
            topple = toppleSeconds;
            SetProcess(true);
        }
    }

    /// <summary>Tells the node what hands are doing at it: pouring a can, pressing in seed or picking.</summary>
    public void Tend(bool pouring, bool sowing, bool picking)
    {
        if (pouring == watered && sowing == sown && picking == picked)
        {
            return;
        }

        watered = pouring;
        sown = sowing;
        picked = picking;
        bool animate = watered || sown || picked;
        SetProcess(animate || topple > 0f);
        if (!animate)
        {
            time = 0f;
            sprite.Position = new Vector2(-PlanterArt.Width / 2f, -PlanterArt.Height + 1f);
        }

        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        time += (float)delta;
        float sway = picked ? MathF.Round(MathF.Sin(time * 12f)) : 0f;
        topple = Math.Max(0f, topple - (float)delta);
        float hop = MathF.Round(MathF.Sin(topple / toppleSeconds * MathF.PI) * 5f);
        sprite.Position = new Vector2((-PlanterArt.Width / 2f) + sway, -PlanterArt.Height + 1f - hop);
        if (topple <= 0f && !(watered || sown || picked))
        {
            SetProcess(false);
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        if (topple > 0f)
        {
            // Clods thrown out as it goes over.
            float share = 1f - (topple / toppleSeconds);
            for (int i = 0; i < 8; i++)
            {
                float side = i % 3 == 0 ? -1f : 1f;
                float x = side * (6f + (share * (8f + (i * 2f))));
                float y = -4f - (MathF.Sin(share * MathF.PI) * (6f + (i % 4 * 3f)));
                DrawRect(new Rect2(MathF.Round(x), MathF.Round(y), 2f, 2f), clod);
            }
        }

        if (watered)
        {
            // A shower of drops from the spout down to the soil.
            for (int i = 0; i < 7; i++)
            {
                float t = (time * 2.2f) + (i * 0.29f);
                float phase = t - MathF.Floor(t);
                float x = -8f + (i * 2.6f) + (MathF.Sin(i * 2.1f) * 1.5f);
                DrawRect(new Rect2(MathF.Round(x), MathF.Round(-24f + (phase * phase * 16f)), 1f, 2f), drop);
            }
        }

        if (sown)
        {
            for (int i = 0; i < 4; i++)
            {
                float t = (time * 1.6f) + (i * 0.31f);
                float phase = t - MathF.Floor(t);
                DrawRect(new Rect2(MathF.Round(-9f + (i * 6f)), MathF.Round(-18f + (phase * 9f)), 1f, 1f), seed);
            }
        }
    }
}
