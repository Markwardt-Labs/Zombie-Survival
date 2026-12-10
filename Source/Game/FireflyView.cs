namespace Markwardt.ZombieSurvival;

/// <summary>The fireflies of a dusk (<see cref="SkyHappeningKind.Fireflies"/>), drifting around the bushes, planters and trees of a view and glowing on their own. Purely local decoration.</summary>
public sealed partial class FireflyView : Node2D
{
    /// <summary>The fireflies around one piece of greenery.</summary>
    public static readonly int PerSpot = 9;

    private static readonly float halfRange = 400f;

    private static readonly HashSet<string> greenery = ["flowering_bush", "flower_pots", "flower_box", "planter", "planter_trees", "planter_wall", "maple_tree", "willow_tree", "tree", "hedge", "hedge_row", "potted_tree", "roof_garden", "garden_shed", "garden_gnomes"];

    private readonly IReadOnlyList<Vector2> spots;

    private SkyHappening? happening;

    private float cameraX;

    public FireflyView(IReadOnlyList<Vector2> spots)
    {
        this.spots = spots;
        ZIndex = 50;
        Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        Visible = false;
    }

    /// <summary>Gets where the greenery stands that they gather about.</summary>
    public IReadOnlyList<Vector2> Spots => spots;

    /// <summary>Returns the feet of the greenery among the pieces of a street or roof.</summary>
    public static IReadOnlyList<Vector2> Greenery(IEnumerable<StreetProp> props)
        => [.. props.Where(p => greenery.Contains(p.Id)).Select(p => p.Position)];

    /// <summary>Shows the fireflies of a happening, or none.</summary>
    public void Show(SkyHappening? now)
    {
        happening = now;
        Visible = now != null && spots.Count > 0;
        if (Visible)
        {
            QueueRedraw();
        }
    }

    /// <summary>Draws only those near a camera centre x.</summary>
    public void Follow(float x)
        => cameraX = x;

    public override void _Draw()
    {
        if (happening is not { } now)
        {
            return;
        }

        Texture2D texture = SkyHappeningArt.Texture(SkyHappeningKind.Fireflies, 0);
        float edge = Math.Clamp(Math.Min(now.Elapsed, now.Duration - now.Elapsed) / 4f, 0f, 1f);
        for (int s = 0; s < spots.Count; s++)
        {
            Vector2 spot = spots[s];
            if (Math.Abs(spot.X - cameraX) > halfRange)
            {
                continue;
            }

            for (int i = 0; i < PerSpot; i++)
            {
                float a = FigureMath.Hash(now.Seed, (s * 31) + i, 1);
                float b = FigureMath.Hash(now.Seed, (s * 31) + i, 2);
                float t = now.Elapsed;
                Vector2 at = spot + new Vector2(
                    ((a - 0.5f) * 56f) + (MathF.Sin((t * (0.4f + b)) + (a * 9f)) * 9f),
                    -8f - (b * 38f) + (MathF.Sin((t * (0.6f + a)) + (b * 7f)) * 6f));
                // Each glows and fades slowly in its own time.
                float glow = Math.Max(0f, MathF.Sin((t * (1.1f + (a * 0.8f))) + (b * Mathf.Tau)));
                if (glow > 0.05f)
                {
                    DrawCircle(at.Round(), 5f, new Color(0.6f, 0.85f, 0.2f, 0.14f * glow * edge));
                    DrawTexture(texture, at.Round() - new Vector2(3f, 3f), new Color(1f, 1f, 1f, glow * edge));
                }
            }
        }
    }
}
