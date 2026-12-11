namespace Markwardt.ZombieSurvival;

/// <summary>A window in a room wall: a frame, glass that shows the sky outside, and a light that pours the daylight into the room.</summary>
public sealed partial class RoomWindow : Node2D
{
    private static readonly Color[] stains =
    [
        new(0.85f, 0.2f, 0.18f), new(0.2f, 0.35f, 0.85f), new(0.95f, 0.75f, 0.2f), new(0.25f, 0.7f, 0.35f), new(0.6f, 0.25f, 0.7f),
    ];

    private static readonly Color[] skyColors =
    [
        new(0.07f, 0.09f, 0.2f),
        new(0.95f, 0.7f, 0.62f),
        new(0.66f, 0.82f, 0.98f),
        new(0.95f, 0.5f, 0.38f),
    ];

    // How far apart two windows still light the same stretch of wall, and how much each near neighbour takes off.
    private static readonly float shareReach = 130f;

    private static readonly float crowdWeight = 0.6f;

    private readonly WindowInfo info;

    private readonly ZoneInfo zone;

    private readonly Rect2 opening;

    private readonly DrawLayer pane;

    private readonly PointLight2D light = new();

    private readonly float reach;

    private readonly Polygon2D? shaft;

    private Color glass = Colors.Black;

    private float daylight = -1f;

    private readonly WindowDressing dressing;

    private readonly WindowSill sill;

    public RoomWindow(ZoneInfo zone, WindowInfo info, BuildingType building = BuildingType.Manor, int ruin = 0)
    {
        this.zone = zone;
        this.info = info;
        RoomSection? section = zone.Sections.FirstOrDefault(s => s.Row == 0 && info.Position >= s.X0 && info.Position <= s.X1);
        (dressing, sill) = WindowDressingRules.Choose(building, section?.Type ?? zone.RoomType, zone.District, ruin, info);
        opening = Opening(zone, info);

        // Windows are part of the wall: behind every prop and person, in front of the wall and floor paint.
        ZIndex = -1;
        AddChild(new DrawLayer(PaintFrame, 0));
        pane = new DrawLayer(PaintGlass, 0) { LightMask = 2 };
        AddChild(pane);
        AddChild(new DrawLayer(PaintOverlay, 0));
        float radius = info.Side switch
        {
            GateSide.North => 96f + (info.Width * 1.2f),
            GateSide.South => 84f + (info.Width * 0.8f),
            _ => 100f,
        };
        light.Texture = LightTextures.Radial;
        reach = radius;
        light.TextureScale = radius / 64f;
        light.Position = LightPosition();
        light.Energy = 0f;
        AddChild(light);
        if (info.Side == GateSide.North && info.Kind != WindowKind.Slit)
        {
            shaft = new Polygon2D { Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add }, Color = new Color(1, 1, 1, 0f), ZIndex = -1 };
            AddChild(shaft);
        }
    }

    /// <summary>Returns the part of its own light a window pours when others stand close by on the same wall: their lights add up on the wall between them, which would wash its paint out to white.</summary>
    public static float Share(IReadOnlyList<WindowInfo> windows, WindowInfo window)
    {
        if (window.Side != GateSide.North)
        {
            return 1f;
        }

        float crowd = windows.Where(w => w != window && w.Side == GateSide.North).Sum(w => Math.Max(0f, 1f - (Math.Abs(w.Position - window.Position) / shareReach)));
        return 1f / (1f + (crowdWeight * crowd));
    }

    /// <summary>Gets or sets the part of its own light this window pours (see <see cref="Share"/>).</summary>
    public float Portion { get; set; } = 1f;

    /// <summary>Gets the glass area in room coordinates.</summary>
    public Rect2 Glass => opening;

    /// <summary>Gets what hangs in or across the window.</summary>
    public WindowDressing Dressing => dressing;

    /// <summary>Returns where the glass of a window is in the room.</summary>
    public static Rect2 Opening(ZoneInfo zone, WindowInfo info)
        => info.Side switch
        {
            GateSide.North => new Rect2(info.Position - (info.Width / 2f), ZoneInfo.FloorTop - info.Sill - info.Height, info.Width, info.Height),
            GateSide.South => new Rect2(info.Position - (info.Width / 2f), zone.Height - 12f, info.Width, 8f),
            GateSide.West => new Rect2(2f, info.Position - info.Sill - (info.Height * 0.9f), 10f, info.Height * 0.9f),
            _ => new Rect2(zone.Width - 12f, info.Position - info.Sill - (info.Height * 0.9f), 10f, info.Height * 0.9f),
        };

    /// <summary>Updates the glass and the light for the time of day.</summary>
    public void Apply(LightRig rig)
    {
        DayCycle cycle = rig.Cycle;
        (SkyPhase from, SkyPhase to, float blend) = cycle.Sky;
        Color sky = skyColors[(int)from].Lerp(skyColors[(int)to], blend);
        if (info.Stained)
        {
            sky = sky.Lerp(Colors.White, 0.1f);
        }

        Color target = sky;
        if (Math.Abs(target.R - glass.R) + Math.Abs(target.G - glass.G) + Math.Abs(target.B - glass.B) > 0.01f || Math.Abs(cycle.Daylight - daylight) > 0.01f)
        {
            glass = target;
            daylight = cycle.Daylight;
            pane.QueueRedraw();
        }

        Color ambient = rig.Ambient;
        pane.Modulate = new Color(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B));
        Color tint = cycle.WindowLight;
        if (info.Stained)
        {
            tint = tint.Lerp(stains[info.Seed % stains.Length], 0.45f);
        }

        light.Color = tint;
        light.Energy = info.Strength * cycle.OutsideLevel * 1.05f * Portion;
        // Daylight reaches farther into the room than the glow of a night sky.
        light.TextureScale = reach * (1f + (0.5f * cycle.Daylight)) / 64f;

        // A window with nothing to pour in is switched off, so it does not use up one of the few lights a surface can take.
        light.Visible = light.Energy > 0.01f;
        if (shaft != null)
        {
            float sun = Math.Clamp((cycle.Daylight - 0.25f) / 0.75f, 0f, 1f);
            shaft.Visible = sun > 0.01f && light.Enabled;
            if (shaft.Visible)
            {
                float lean = Math.Clamp((12f - cycle.Hour) / 6f, -1f, 1f) * 46f;
                float halfWidth = opening.Size.X / 2f;
                float x = info.Position;
                float top = opening.End.Y;
                float floorY = ZoneInfo.FloorTop + 72f;
                shaft.Polygon = [new Vector2(x - halfWidth, top), new Vector2(x + halfWidth, top), new Vector2(x + halfWidth + lean + (halfWidth * 0.6f), floorY), new Vector2(x - halfWidth + lean, floorY)];
                Color beam = tint with { A = 0.2f * sun * Math.Min(1f, info.Strength) };
                shaft.VertexColors = [beam, beam, beam with { A = 0f }, beam with { A = 0f }];
            }
        }
    }

    private Vector2 LightPosition()
        => info.Side switch
        {
            GateSide.North => new Vector2(info.Position, opening.Position.Y + (opening.Size.Y / 2f) + 8f),
            GateSide.South => new Vector2(info.Position, zone.Height - 26f),
            GateSide.West => new Vector2(14f, opening.Position.Y + (opening.Size.Y / 2f) + 14f),
            _ => new Vector2(zone.Width - 14f, opening.Position.Y + (opening.Size.Y / 2f) + 14f),
        };

    private void PaintFrame(DrawLayer layer)
    {
        SeededRandom random = SeededRandom.From(info.Seed, 3);
        Color[] frames = [new Color(0.77f, 0.74f, 0.66f), new Color(0.48f, 0.35f, 0.23f), new Color(0.6f, 0.62f, 0.62f)];
        Color frame = info.Kind == WindowKind.Shopfront ? new Color(0.28f, 0.26f, 0.3f) : frames[random.Int(0, frames.Length)];
        Rect2 o = opening;
        if (info.Side != GateSide.North)
        {
            // The front and side walls are seen edge on: the window is a narrow strip of glass in a wooden frame.
            layer.DrawRect(o.Grow(2f), new Color(0.1f, 0.08f, 0.11f));
            layer.DrawRect(o.Grow(1f), frame);
            return;
        }

        layer.DrawRect(o.Grow(3f), frame.Darkened(0.45f));
        layer.DrawRect(o.Grow(2f), frame);
        layer.DrawRect(new Rect2(o.Position.X - 3f, o.End.Y + 1f, o.Size.X + 6f, 3f), frame.Lightened(0.1f));
        layer.DrawRect(new Rect2(o.Position.X - 3f, o.End.Y + 3f, o.Size.X + 6f, 1f), frame.Darkened(0.35f));
    }

    private void PaintGlass(DrawLayer layer)
    {
        Rect2 o = opening;
        if (info.Stained)
        {
            int rows = Math.Max(2, (int)(o.Size.Y / 10f));
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < 2; column++)
                {
                    Color stain = stains[(info.Seed + (row * 3) + column) % stains.Length];
                    float level = 0.12f + (0.88f * Math.Max(0f, daylight));
                    Color color = stain.Lerp(glass, 0.25f) * level;
                    color.A = 1f;
                    layer.DrawRect(new Rect2(o.Position.X + (column * o.Size.X / 2f), o.Position.Y + (row * o.Size.Y / rows), o.Size.X / 2f, (o.Size.Y / rows) + 0.5f), color);
                }
            }

            return;
        }

        layer.DrawRect(o, (glass * 0.9f) with { A = 1f });
        if (info.Side != GateSide.North)
        {
            return;
        }

        layer.DrawRect(new Rect2(o.Position.X, o.Position.Y + (o.Size.Y * 0.55f), o.Size.X, o.Size.Y * 0.45f), glass.Lightened(0.12f));
        if (o.Size.X > 6f)
        {
            layer.DrawLine(new Vector2(o.Position.X + (o.Size.X * 0.2f), o.End.Y - 1f), new Vector2(o.Position.X + (o.Size.X * 0.55f), o.Position.Y + 1f), new Color(1, 1, 1, 0.2f), 1.5f);
        }
    }

    private void PaintOverlay(DrawLayer layer)
    {
        Rect2 o = opening;
        bool vertical = info.Side is GateSide.West or GateSide.East;
        Color frame = new(0.3f, 0.26f, 0.22f);
        if (info.Side != GateSide.North)
        {
            // The glazing bars: without them the bright strip reads as a hole in the picture rather than a window.
            if (vertical)
            {
                for (int pane = 1; pane < 3; pane++)
                {
                    layer.DrawRect(new Rect2(o.Position.X, MathF.Round(o.Position.Y + (o.Size.Y * pane / 3f)), o.Size.X, 1f), frame);
                }

                layer.DrawRect(new Rect2(o.Position.X + (o.Size.X / 2f) - 0.5f, o.Position.Y, 1f, o.Size.Y), frame);
            }
            else
            {
                int panes = Math.Max(2, (int)(o.Size.X / 10f));
                for (int pane = 1; pane < panes; pane++)
                {
                    layer.DrawRect(new Rect2(MathF.Round(o.Position.X + (o.Size.X * pane / panes)), o.Position.Y, 1f, o.Size.Y), frame);
                }
            }

            if (info.Barred)
            {
                for (float x = o.Position.X + 2f; x < o.End.X - 1f; x += 4f)
                {
                    layer.DrawRect(new Rect2(x, o.Position.Y, 1f, o.Size.Y), new Color(0.12f, 0.12f, 0.14f));
                }
            }

            return;
        }

        if (!vertical && !info.Stained && info.Kind != WindowKind.Slit)
        {
            layer.DrawRect(new Rect2(o.Position.X + (o.Size.X / 2f) - 0.5f, o.Position.Y, 1f, o.Size.Y), frame);
            if (o.Size.Y > 24f)
            {
                layer.DrawRect(new Rect2(o.Position.X, o.Position.Y + (o.Size.Y / 2f) - 0.5f, o.Size.X, 1f), frame);
            }
        }

        if (info.Barred)
        {
            for (float x = o.Position.X + 3f; x < o.End.X; x += 5f)
            {
                layer.DrawRect(new Rect2(x, o.Position.Y, 1.5f, o.Size.Y), new Color(0.12f, 0.12f, 0.14f));
            }
        }

        // Bars already close a window, so nothing hangs across them.
        if (!info.Barred)
        {
            SeededRandom hung = SeededRandom.From(info.Seed, 9804);
            PaintDressing(layer, hung);
            PaintSill(layer, hung);
        }
    }
}
