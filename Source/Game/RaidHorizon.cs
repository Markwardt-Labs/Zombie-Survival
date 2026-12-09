namespace Markwardt.ZombieSurvival;

/// <summary>The raiders of a base raid far down the street: small dark figures with torches that march along the skyline toward the base during the warning, one look for each raid type. It follows the camera at the pace of the nearest skyline rank, fades in and out, and is a few dozen rectangles redrawn only while shown.</summary>
public sealed partial class RaidHorizon : Node2D
{
    private static readonly float parallax = 0.25f;

    private static readonly float travel = 900f;

    private readonly float baseline;

    private readonly DrawLayer figures;

    private readonly DrawLayer glow;

    private float cameraX;

    private float age;

    private float strength;

    private float march;

    private bool wanted;

    private RaidType type;

    private float doorX;

    private int side;

    private float nearOffset = 1100f;

    /// <summary>Creates the horizon for a street, with its figures standing at a skyline height.</summary>
    public RaidHorizon(float baseline)
    {
        this.baseline = baseline;
        Visible = false;
        TextureFilter = TextureFilterEnum.Nearest;
        figures = new DrawLayer(PaintFigures, 0);
        AddChild(figures);
        glow = new DrawLayer(PaintGlow, 1) { Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add }, LightMask = 2 };
        AddChild(glow);
    }

    /// <summary>Gets whether the figures are meant to show.</summary>
    public bool Wanted => wanted;

    /// <summary>Gets how visible the figures are now, from 0 to 1.</summary>
    public float Strength => strength;

    /// <summary>Gets how far along their march the figures are, from 0 at the edge of the view to 1 near the base.</summary>
    public float March => march;

    /// <summary>Gets the type the figures are drawn for.</summary>
    public RaidType Type => type;

    /// <summary>Sets what to show: the stage of the raid, its type, where the base door is and the side or sides the raiders come from (see <see cref="RaidLook.Side"/>) and half the width of the base front, where the march ends. The march starts again when a warning begins.</summary>
    public void Set(RaidStage stage, RaidType raid, float door, int sideOf, float halfWidth)
    {
        bool on = RaidLook.Marching(stage);
        if (stage == RaidStage.Warning && (!wanted || raid != type))
        {
            age = 0f;
        }

        wanted = on;
        type = raid;
        doorX = door;
        side = sideOf;
        nearOffset = (Math.Max(halfWidth, 240f) + 30f) / parallax;
        if (stage == RaidStage.Raid)
        {
            age = Math.Max(age, RaidLook.MarchSeconds(raid));
        }
    }

    /// <summary>Remembers the camera so the figures drift at the pace of the skyline.</summary>
    public void Follow(float centerX)
        => cameraX = centerX;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        float target = wanted ? 1f : 0f;
        strength = Math.Clamp(strength + (Math.Sign(target - strength) * dt * 0.4f), 0f, 1f);
        Visible = strength > 0.01f;
        if (!Visible)
        {
            return;
        }

        age += dt;
        march = Math.Clamp(age / RaidLook.MarchSeconds(type), 0f, 1f);
        figures.QueueRedraw();
        glow.QueueRedraw();
    }

    private IEnumerable<(float X, float Y, int Index, int Dir)> Marchers()
    {
        int figuresPerSide = RaidLook.Figures(type);
        for (int s = 0; s < 2; s++)
        {
            if (side != 2 && side != s)
            {
                continue;
            }

            int dir = s == 0 ? -1 : 1;
            for (int i = 0; i < figuresPerSide; i++)
            {
                float lag = i * 0.045f;
                float eased = Math.Clamp(march - lag, 0f, 1f);
                eased = eased * eased * (3f - (2f * eased));
                float offset = Mathf.Lerp(nearOffset + travel + (i * 90f), nearOffset + (i * 40f), eased);
                float anchor = doorX + (dir * offset);
                float x = cameraX + ((anchor - cameraX) * parallax);
                float y = baseline - ((i * 7) % 5);
                yield return (MathF.Round(x), MathF.Round(y), i, dir);
            }
        }
    }

    private void PaintFigures(DrawLayer layer)
    {
        Color body = new(0.05f, 0.045f, 0.06f, strength * 0.92f);
        Color cloth = new(0.4f, 0.1f, 0.08f, strength * 0.9f);
        RaidFigure figure = RaidLook.FigureOf(type);
        foreach ((float x, float y, int i, int dir) in Marchers())
        {
            float stride = MathF.Sin((age * (type == RaidType.RunnerSwarm ? 9f : 4f)) + (i * 1.7f)) > 0f ? 1f : 0f;
            switch (figure)
            {
                case RaidFigure.Crawler:
                    layer.DrawRect(new Rect2(x - 4f, y - 3f, 8f, 3f), body);
                    layer.DrawRect(new Rect2(x + (dir * 4f), y - 4f, 2f, 2f), body);
                    layer.DrawRect(new Rect2(x - 4f + (stride * 2f), y, 3f, 1f), body);
                    break;
                case RaidFigure.Shield:
                    layer.DrawRect(new Rect2(x - 1f, y - 10f, 3f, 10f), body);
                    layer.DrawRect(new Rect2(x - 1f, y - 13f, 3f, 3f), body);
                    layer.DrawRect(new Rect2(x + (dir * -3f), y - 11f, 2f, 10f), new Color(0.12f, 0.12f, 0.16f, strength * 0.95f));
                    if (i == 2)
                    {
                        layer.DrawRect(new Rect2(x + 3f, y - 22f, 1f, 22f), body);
                        layer.DrawRect(new Rect2(x + 4f, y - 22f, 5f, 6f), cloth);
                    }

                    break;
                case RaidFigure.Runner:
                    layer.DrawRect(new Rect2(x - 1f + (dir * 1f), y - 9f, 2f, 6f), body);
                    layer.DrawRect(new Rect2(x + (dir * 2f), y - 11f, 3f, 3f), body);
                    layer.DrawRect(new Rect2(x - 2f + (stride * 3f), y - 3f, 2f, 3f), body);
                    layer.DrawRect(new Rect2(x + 1f - (stride * 3f), y - 3f, 2f, 3f), body);
                    break;
                case RaidFigure.Caller:
                    layer.DrawRect(new Rect2(x - 1f, y - 12f, 3f, 12f), body);
                    layer.DrawRect(new Rect2(x - 1f, y - 15f, 3f, 3f), body);
                    if (i % 3 == 0)
                    {
                        layer.DrawRect(new Rect2(x + 3f, y - 26f, 1f, 26f), body);
                        layer.DrawRect(new Rect2(x + 4f, y - 26f, 6f, 9f), cloth);
                        layer.DrawRect(new Rect2(x + 4f, y - 17f, 3f, 3f), cloth);
                    }

                    break;
                case RaidFigure.Spitter:
                    layer.DrawRect(new Rect2(x - 2f, y - 8f, 4f, 8f), body);
                    layer.DrawRect(new Rect2(x + (dir * 1f), y - 10f, 3f, 3f), body);
                    layer.DrawRect(new Rect2(x - 1f + (stride * 2f), y - 1f, 2f, 1f), body);
                    break;
                default:
                    layer.DrawRect(new Rect2(x - 1f, y - 9f, 3f, 9f), body);
                    layer.DrawRect(new Rect2(x - 1f, y - 12f, 3f, 3f), body);
                    layer.DrawRect(new Rect2(x - 1f + (stride * 2f), y - 1f, 1f, 1f), body);
                    break;
            }
        }
    }

    // Each figure carries a torch or lantern: a bright point with a soft halo that flickers a little, drawn additively so it also shows at night.
    private void PaintGlow(DrawLayer layer)
    {
        Color torch = RaidLook.TorchOf(type);
        RaidFigure figure = RaidLook.FigureOf(type);
        foreach ((float x, float y, int i, int dir) in Marchers())
        {
            if (figure == RaidFigure.Runner && i % 2 == 1 || figure == RaidFigure.Crawler && i % 3 != 0)
            {
                continue;
            }

            float flicker = 0.75f + (0.25f * MathF.Sin((age * 7f) + (i * 2.3f)));
            float height = figure switch
            {
                RaidFigure.Crawler => 6f,
                RaidFigure.Caller => 17f,
                RaidFigure.Shield => 15f,
                _ => 12f,
            };
            float tx = x + (dir * 3f);
            float ty = y - height;
            layer.DrawRect(new Rect2(tx - 5f, ty - 4f, 11f, 9f), new Color(torch, strength * 0.07f * flicker));
            layer.DrawRect(new Rect2(tx - 3f, ty - 2f, 7f, 5f), new Color(torch, strength * 0.13f * flicker));
            layer.DrawRect(new Rect2(tx - 1f, ty - 1f, 3f, 3f), new Color(torch, strength * 0.95f * flicker));
        }
    }
}
