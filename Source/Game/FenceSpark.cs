namespace Markwardt.ZombieSurvival;

/// <summary>The life of one section of the electric fence of the base: a warning lamp on each post that burns while the fence has power, and a small blue spark that jumps along the wires now and then. A dead fence in an outage keeps dark lamps and no sparks. A spark shows a tenth of a second at most about once a second, and not at all when flashing is reduced.</summary>
public sealed partial class FenceSpark : Node2D
{
    private readonly Sprite2D spark;

    private readonly RandomNumberGenerator random = new();

    private readonly bool powered;

    private float wait;

    private float showing;

    public FenceSpark(bool powered, int seed)
    {
        this.powered = powered;
        random.Seed = (ulong)Math.Abs(seed) + 7UL;
        TextureFilter = TextureFilterEnum.Nearest;
        Texture2D lamp = SocialArt.Texture(SocialArt.Lamp(powered));
        foreach (float x in new[] { -24f, 20f })
        {
            AddChild(new Sprite2D { Texture = lamp, Centered = false, Position = new Vector2(x - 2f, -33f) });
            if (powered)
            {
                AddChild(new Sprite2D
                {
                    Texture = BaseMarkerArt.Bulb(4, new Color(1f, 0.3f, 0.2f)),
                    Position = new Vector2(x + 2f, -29f),
                    Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
                    LightMask = 2,
                    Modulate = new Color(1f, 1f, 1f, 0.8f),
                });
            }
        }

        spark = new Sprite2D { Visible = false, Centered = true, Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add }, LightMask = 2 };
        AddChild(spark);
        wait = random.RandfRange(0.3f, 1.4f);
        SetProcess(powered && !GameSettings.Current.ReduceFlashing);
    }

    /// <summary>Gets whether the fence section is live.</summary>
    public bool Powered => powered;

    /// <summary>Gets whether a spark is showing now.</summary>
    public bool Sparking => spark.Visible;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (showing > 0f)
        {
            showing -= dt;
            if (showing <= 0f)
            {
                spark.Visible = false;
            }

            return;
        }

        wait -= dt;
        if (wait > 0f)
        {
            return;
        }

        wait = random.RandfRange(0.7f, 2.2f);
        showing = 0.1f;
        spark.Texture = SocialArt.Texture(SocialArt.Spark(random.RandiRange(0, 2)));
        spark.Position = new Vector2(random.RandfRange(-18f, 16f), random.RandfRange(-21f, -7f));
        spark.Visible = true;
    }
}
