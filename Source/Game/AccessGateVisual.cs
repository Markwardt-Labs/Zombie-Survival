namespace Markwardt.ZombieSurvival;

/// <summary>Where an access gate stands and so how it is drawn.</summary>
public enum AccessPlacement
{
    /// <summary>On the pavement at the building line of a street.</summary>
    StreetNorth,

    /// <summary>On the front pavement of a street, at the fence.</summary>
    StreetSouth,

    /// <summary>Set into the back wall of a tunnel.</summary>
    TunnelBack,

    /// <summary>At the front edge of a tunnel, leading off the bottom of the view.</summary>
    TunnelFront,
}

/// <summary>Draws a stairwell, manhole, hatch or crypt stair that leads between a street and a tunnel. One node draws either the flat part on the ground or the upright part (rails, signs, posts) that actors walk behind.</summary>
public sealed partial class AccessGateVisual : Node2D
{
    private static readonly Color rim = new(0.46f, 0.47f, 0.5f);

    private static readonly Color rimDark = new(0.2f, 0.2f, 0.23f);

    private static readonly Color voidColor = new(0.025f, 0.028f, 0.04f);

    private static readonly Color metal = new(0.5f, 0.52f, 0.56f);

    private static readonly Color metalDark = new(0.22f, 0.23f, 0.27f);

    private static readonly Color hazard = new(0.78f, 0.64f, 0.16f);

    /// <summary>Gets what the sign of a stairwell on the pavement at the building line covers, from the x of its gate and the y of its stairwell (see <see cref="AccessPlacement.StreetNorth"/>): the board and the post under it.</summary>
    public static IReadOnlyList<Rect2> StairSign { get; } = [new Rect2(-53, -49, 36, 15), new Rect2(-37, -35, 3, 48)];

    private readonly GateKind kind;

    private readonly AccessPlacement placement;

    private readonly bool upright;

    /// <summary>Gets or sets whether the near edge of the street here is open water, so the way down is built into a stone slab of the quay.</summary>
    public bool OnQuay { get; init; }

    /// <summary>Creates the visual of a gate; the upright one is the part that stands up, the other lies on the ground.</summary>
    public AccessGateVisual(GateKind kind, AccessPlacement placement, bool upright)
    {
        this.kind = kind;
        this.placement = placement;
        this.upright = upright;
        TextureFilter = TextureFilterEnum.Nearest;
        if (!upright)
        {
            ZIndex = -1;
        }
    }

    public override void _Draw()
    {
        switch (placement)
        {
            case AccessPlacement.StreetNorth or AccessPlacement.StreetSouth:
                DrawStreet();
                break;
            case AccessPlacement.TunnelBack:
                DrawBack();
                break;
            default:
                DrawFront();
                break;
        }
    }

    private void DrawStreet()
    {
        Rect2 pit = kind == GateKind.LargeSewer ? new Rect2(-34, -10, 68, 26) : new Rect2(-30, -9, 60, 22);
        bool stone = kind == GateKind.Catacomb;
        if (upright)
        {
            switch (kind)
            {
                case GateKind.SubwayEntrance or GateKind.StationStairs:
                    Rails(pit, metal);
                    DrawSign(new Vector2(pit.Position.X - 6, pit.Position.Y + pit.Size.Y), new Color(0.12f, 0.36f, 0.3f));
                    break;
                case GateKind.LargeSewer:
                    for (int i = 0; i < 2; i++)
                    {
                        float x = pit.Position.X + (i * pit.Size.X);
                        DrawRect(new Rect2(x - 2, pit.End.Y - 20, 5, 22), hazard);
                        DrawRect(new Rect2(x - 2, pit.End.Y - 14, 5, 3), rimDark);
                        DrawRect(new Rect2(x - 2, pit.End.Y - 6, 5, 3), rimDark);
                    }

                    break;
                case GateKind.Catacomb:
                    foreach (float x in new[] { pit.Position.X - 4, pit.End.X + 4 })
                    {
                        DrawRect(new Rect2(x - 4, pit.End.Y - 30, 8, 32), new Color(0.38f, 0.34f, 0.3f));
                        DrawRect(new Rect2(x - 4, pit.End.Y - 30, 8, 3), new Color(0.58f, 0.54f, 0.46f));
                        DrawRect(new Rect2(x - 5, pit.End.Y - 32, 10, 3), new Color(0.5f, 0.46f, 0.4f));
                    }

                    break;
                case GateKind.Manhole:
                    DrawRect(new Rect2(pit.End.X + 6, pit.End.Y - 14, 2, 15), metalDark);
                    DrawRect(new Rect2(pit.End.X + 3, pit.End.Y - 16, 8, 4), hazard);
                    break;
            }

            return;
        }

        if (OnQuay && placement == AccessPlacement.StreetSouth)
        {
            DrawQuaySlab(pit);
        }

        if (kind == GateKind.Manhole)
        {
            DrawManhole();
            return;
        }

        DrawRect(new Rect2(pit.Position - new Vector2(3, 3), pit.Size + new Vector2(6, 6)), stone ? new Color(0.3f, 0.27f, 0.23f) : rimDark);
        DrawRect(new Rect2(pit.Position - new Vector2(2, 2), pit.Size + new Vector2(4, 4)), stone ? new Color(0.5f, 0.46f, 0.4f) : rim);
        DrawRect(pit, voidColor);
        if (kind == GateKind.LargeSewer)
        {
            DrawRect(pit.Grow(-2), new Color(0.05f, 0.1f, 0.14f));
            for (float x = pit.Position.X + 6; x < pit.End.X - 4; x += 8)
            {
                DrawRect(new Rect2(x, pit.Position.Y + 2, 2, pit.Size.Y - 4), metalDark);
            }

            DrawRect(new Rect2(pit.Position.X + 3, pit.Position.Y + (pit.Size.Y / 2f) - 1, pit.Size.X - 6, 3), metalDark);
            for (float x = pit.Position.X - 3; x < pit.End.X + 3; x += 10)
            {
                DrawRect(new Rect2(x, pit.End.Y + 2, 5, 3), hazard);
            }

            return;
        }

        int steps = 6;
        float step = pit.Size.Y / steps;
        for (int i = 0; i < steps; i++)
        {
            float t = i / (float)(steps - 1);
            float y = pit.End.Y - ((i + 1) * step);
            Color tread = stone ? new Color(0.46f, 0.42f, 0.36f).Lerp(new Color(0.12f, 0.1f, 0.09f), t) : new Color(0.42f, 0.46f, 0.46f).Lerp(new Color(0.06f, 0.08f, 0.09f), t);
            DrawRect(new Rect2(pit.Position.X + 2, y, pit.Size.X - 4, step - 1), tread);
            DrawRect(new Rect2(pit.Position.X + 2, y + step - 1, pit.Size.X - 4, 1), tread.Darkened(0.5f));
        }

        if (!stone)
        {
            DrawRect(new Rect2(pit.Position.X + 2, pit.End.Y - 3, pit.Size.X - 4, 2), hazard);
        }
    }

    private void DrawQuaySlab(Rect2 pit)
    {
        Rect2 slab = pit.GrowIndividual(14, 7, 14, 9);
        Color stoneTop = new(0.4f, 0.4f, 0.42f);
        DrawRect(slab.Grow(1), rimDark);
        DrawRect(slab, stoneTop);
        DrawRect(new Rect2(slab.Position, new Vector2(slab.Size.X, 2)), stoneTop.Lightened(0.2f));
        DrawRect(new Rect2(slab.Position.X, slab.End.Y - 5, slab.Size.X, 5), stoneTop.Darkened(0.4f));
        for (float x = slab.Position.X + 17; x < slab.End.X - 4; x += 19)
        {
            DrawRect(new Rect2(x, slab.Position.Y + 2, 1, slab.Size.Y - 2), stoneTop.Darkened(0.28f));
        }
    }

    private void DrawManhole()
    {
        Rect2 oval = new(-22, -8, 44, 18);
        DrawEllipse(oval.Grow(3), rimDark);
        DrawEllipse(oval.Grow(1.5f), new Color(0.34f, 0.34f, 0.38f));
        DrawEllipse(oval, voidColor);
        for (int i = 0; i < 3; i++)
        {
            float y = oval.Position.Y + 4 + (i * 4);
            DrawRect(new Rect2(-5, y, 10, 1), metal.Darkened(0.2f * i));
        }

        DrawRect(new Rect2(-5, oval.Position.Y + 2, 1, 12), metalDark);
        DrawRect(new Rect2(4, oval.Position.Y + 2, 1, 12), metalDark);
        Rect2 cover = new(oval.End.X + 2, oval.Position.Y + 8, 22, 9);
        DrawEllipse(cover, rimDark);
        DrawEllipse(cover.Grow(-1.5f), new Color(0.3f, 0.3f, 0.34f));
        DrawRect(new Rect2(cover.Position.X + 5, cover.Position.Y + 3, 12, 1), metalDark);
    }

    private void DrawEllipse(Rect2 area, Color color)
    {
        Vector2 center = area.GetCenter();
        Vector2[] points = new Vector2[20];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = i / (float)points.Length * MathF.Tau;
            points[i] = center + new Vector2(MathF.Cos(angle) * area.Size.X / 2f, MathF.Sin(angle) * area.Size.Y / 2f);
        }

        DrawColoredPolygon(points, color);
    }

    private void Rails(Rect2 pit, Color color)
    {
        foreach (float x in new[] { pit.Position.X - 2, pit.End.X + 2 })
        {
            DrawRect(new Rect2(x - 1, pit.Position.Y - 4, 3, pit.Size.Y + 6), color);
            DrawRect(new Rect2(x - 1, pit.Position.Y - 4, 1, pit.Size.Y + 6), color.Lightened(0.3f));
        }

        DrawRect(new Rect2(pit.Position.X - 3, pit.Position.Y - 4, pit.Size.X + 6, 2), color);
    }

    private void DrawSign(Vector2 foot, Color board)
    {
        DrawRect(new Rect2(foot.X - 1, foot.Y - 48, 3, 48), metalDark);
        DrawRect(new Rect2(foot.X - 17, foot.Y - 62, 36, 15), new Color(0.06f, 0.08f, 0.08f));
        DrawRect(new Rect2(foot.X - 16, foot.Y - 61, 34, 13), board);
        for (int i = 0; i < 5; i++)
        {
            DrawRect(new Rect2(foot.X - 12 + (i * 6), foot.Y - 57, 4, 5), new Color(0.8f, 0.82f, 0.72f));
        }
    }

    private void DrawBack()
    {
        bool ladder = kind is GateKind.Manhole or GateKind.LargeSewer;
        bool stone = kind == GateKind.Catacomb;
        if (upright)
        {
            return;
        }

        if (ladder)
        {
            DrawRect(new Rect2(-17, -92, 34, 94), rimDark);
            DrawRect(new Rect2(-14, -90, 28, 90), voidColor);
            DrawRect(new Rect2(-8, -90, 16, 10), new Color(0.3f, 0.34f, 0.4f));
            DrawRect(new Rect2(-6, -90, 12, 4), new Color(0.5f, 0.54f, 0.6f));
            DrawRect(new Rect2(-7, -88, 2, 88), metal);
            DrawRect(new Rect2(5, -88, 2, 88), metal);
            for (float y = -4; y > -86; y -= 8)
            {
                DrawRect(new Rect2(-7, y, 14, 2), metal.Darkened(0.2f));
            }

            return;
        }

        Color frame = stone ? new Color(0.4f, 0.36f, 0.3f) : new Color(0.5f, 0.52f, 0.5f);
        DrawRect(new Rect2(-34, -86, 68, 88), frame);
        DrawRect(new Rect2(-34, -86, 68, 3), frame.Lightened(0.25f));
        DrawRect(new Rect2(-29, -80, 58, 80), voidColor);
        int steps = 8;
        for (int i = 0; i < steps; i++)
        {
            float t = i / (float)(steps - 1);
            float y = -(i * 9f) - 8;
            Color tread = stone ? new Color(0.5f, 0.46f, 0.4f).Lerp(new Color(0.18f, 0.16f, 0.14f), t) : new Color(0.46f, 0.5f, 0.5f).Lerp(new Color(0.12f, 0.14f, 0.15f), t);
            DrawRect(new Rect2(-28 + (i * 2f), y, 56 - (i * 4f), 8), tread);
            DrawRect(new Rect2(-28 + (i * 2f), y + 7, 56 - (i * 4f), 1), tread.Darkened(0.5f));
        }

        if (!stone)
        {
            DrawRect(new Rect2(-14, -98, 28, 9), new Color(0.06f, 0.08f, 0.08f));
            DrawRect(new Rect2(-13, -97, 26, 7), new Color(0.12f, 0.34f, 0.26f));
            DrawRect(new Rect2(-4, -95, 8, 3), new Color(0.78f, 0.82f, 0.72f));
        }
    }

    private void DrawFront()
    {
        if (upright)
        {
            return;
        }

        bool ladder = kind is GateKind.Manhole or GateKind.LargeSewer;
        bool stone = kind == GateKind.Catacomb;
        DrawRect(new Rect2(-40, -6, 80, 36), rimDark);
        DrawRect(new Rect2(-36, -3, 72, 33), voidColor);
        if (ladder)
        {
            DrawRect(new Rect2(-8, -3, 2, 33), metal);
            DrawRect(new Rect2(6, -3, 2, 33), metal);
            for (float y = -1; y < 28; y += 6)
            {
                DrawRect(new Rect2(-8, y, 16, 2), metal.Darkened(0.2f));
            }

            return;
        }

        int steps = 5;
        for (int i = 0; i < steps; i++)
        {
            float t = i / (float)(steps - 1);
            float y = -2 + (i * 7f);
            Color tread = stone ? new Color(0.22f, 0.2f, 0.17f).Lerp(new Color(0.55f, 0.5f, 0.44f), t) : new Color(0.2f, 0.24f, 0.24f).Lerp(new Color(0.5f, 0.54f, 0.54f), t);
            DrawRect(new Rect2(-34 + (i * -1.5f), y, 68 + (i * 3f), 6), tread);
            DrawRect(new Rect2(-34 + (i * -1.5f), y + 6, 68 + (i * 3f), 1), tread.Darkened(0.5f));
        }
    }
}
