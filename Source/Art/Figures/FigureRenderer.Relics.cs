namespace Markwardt.ZombieSurvival;

/// <summary>What is stuck in, hanging from or missing from a zombie (see <see cref="ZombieRelic"/>). Everything is placed from the joints of the pose, so it stays with the body as it walks and falls.</summary>
internal sealed partial class FigureRenderer
{
    private static readonly Color haft = new(0.56f, 0.36f, 0.18f);
    private static readonly Color bladeSteel = new(0.8f, 0.83f, 0.88f);
    private static readonly Color rebarRust = new(0.66f, 0.34f, 0.16f);
    private static readonly Color rope = new(0.76f, 0.62f, 0.38f);
    private static readonly Color paper = new(0.9f, 0.88f, 0.8f);
    private static readonly Color bearFur = new(0.68f, 0.46f, 0.24f);
    private static readonly Color netCord = new(0.44f, 0.62f, 0.52f);
    private static readonly Color pondWeed = new(0.24f, 0.52f, 0.24f);
    private static readonly Color[] bagColors = [new(0.86f, 0.74f, 0.52f), new(0.82f, 0.24f, 0.28f), new(0.24f, 0.62f, 0.66f), new(0.92f, 0.9f, 0.86f)];

    private bool NearArmGone => look.Relic == ZombieRelic.NoNearArm;

    private bool FarArmGone => look.Relic == ZombieRelic.NoFarArm;

    // A point of the torso: t from the hips (0) to the top of the chest (1), w across it in pixels, toward the way the figure faces.
    private static Vector2 OnTorso(FigureLayout l, float t, float w)
    {
        Vector2 up = l.ChestTop - l.Hip;
        Vector2 across = up.Normalized();
        return l.Hip + (up * t) + (new Vector2(-across.Y, across.X) * w);
    }

    private void Stroke(FigureBuffer b, Vector2 from, Vector2 to, float radius, Color color, float contour = 0.4f)
    {
        b.Begin();
        b.Capsule(from, to, radius, radius, (t, w) => color);
        b.End(contour);
    }

    private static void Box(FigureBuffer b, Vector2 topLeft, int width, int height, Color color, Color edge)
    {
        b.Begin();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool rim = y == height - 1 || x == width - 1;
                b.Stamp(topLeft + new Vector2(x, y), rim ? edge : y == 0 ? color.Lightened(0.18f) : color);
            }
        }

        b.End(0.45f);
    }

    // Hanging things stop at the ground, so they never lift the whole figure off it when it kneels or lies.
    private static Vector2 Grounded(Vector2 point, float height = 0f)
        => new(point.X, Math.Min(point.Y, 62f - height));

    private void DrawRelicBack(FigureBuffer b, FigureLayout l)
    {
        float r = spec.ChestR;
        switch (look.Relic)
        {
            case ZombieRelic.Knife:
                Stroke(b, OnTorso(l, 0.74f, -r * 0.4f), OnTorso(l, 0.82f, -r - 2f), 0.9f, bladeSteel);
                Stroke(b, OnTorso(l, 0.82f, -r - 1.6f), OnTorso(l, 0.87f, -r - 5.2f), 1.1f, new Color(0.2f, 0.15f, 0.12f));
                break;
            case ZombieRelic.Arrows:
                Arrow(b, OnTorso(l, 0.6f, 0f), OnTorso(l, 0.98f, -r - 7f));
                Arrow(b, OnTorso(l, 0.42f, 0f), OnTorso(l, 0.5f, -r - 8f));
                break;
            case ZombieRelic.Rebar:
                Stroke(b, OnTorso(l, 0.56f, 0f), OnTorso(l, 0.4f, -r - 5f), 1.0f, rebarRust);
                Stroke(b, OnTorso(l, 0.4f, -r - 5f), OnTorso(l, 0.52f, -r - 7f), 1.0f, rebarRust.Darkened(0.15f));
                break;
            case ZombieRelic.Fork:
                Stroke(b, OnTorso(l, 0.55f, -r * 0.5f), OnTorso(l, 0.92f, -r - 7f), 0.8f, haft);
                Stroke(b, OnTorso(l, 1.0f, -r - 5.5f), OnTorso(l, 0.84f, -r - 8.5f), 0.8f, haft.Darkened(0.2f));
                break;
            case ZombieRelic.Harpoon:
                Stroke(b, OnTorso(l, 0.62f, 0f), OnTorso(l, 0.86f, -r - 8f), 0.8f, new Color(0.46f, 0.5f, 0.56f));
                b.Line(OnTorso(l, 0.86f, -r - 8f), Grounded(OnTorso(l, 0.2f, -r - 9f), 1f), rope.Darkened(0.2f));
                break;
        }
    }

    private void Arrow(FigureBuffer b, Vector2 from, Vector2 to)
    {
        Vector2 dir = (to - from).Normalized();
        Vector2 side = new(-dir.Y, dir.X);
        b.Begin();
        b.Line(from, to, haft.Lightened(0.15f));
        b.Stamp(to, paper);
        b.Stamp(to - dir + side, new Color(0.82f, 0.2f, 0.18f));
        b.Stamp(to - dir - side, new Color(0.82f, 0.2f, 0.18f));
        b.Stamp(to - (dir * 2f) + side, paper);
        b.Stamp(to - (dir * 2f) - side, paper);
        b.End(0.35f);
    }

    private void DrawRelicBody(FigureBuffer b, FigureLayout l)
    {
        float r = spec.ChestR;
        switch (look.Relic)
        {
            case ZombieRelic.Knife:
                Wound(b, OnTorso(l, 0.74f, -r * 0.55f));
                break;
            case ZombieRelic.Arrows:
                Wound(b, OnTorso(l, 0.6f, r * 0.2f));
                Arrow(b, OnTorso(l, 0.6f, r * 0.2f), OnTorso(l, 0.72f, r + 6f));
                break;
            case ZombieRelic.Rebar:
                Wound(b, OnTorso(l, 0.56f, r * 0.15f));
                Stroke(b, OnTorso(l, 0.56f, r * 0.15f), OnTorso(l, 0.72f, r + 5f), 1.0f, rebarRust);
                break;
            case ZombieRelic.Harpoon:
                Wound(b, OnTorso(l, 0.6f, r * 0.2f));
                Stroke(b, OnTorso(l, 0.6f, r * 0.2f), OnTorso(l, 0.48f, r + 5f), 0.8f, new Color(0.46f, 0.5f, 0.56f));
                Stroke(b, OnTorso(l, 0.48f, r + 5f), OnTorso(l, 0.62f, r + 3.5f), 0.6f, bladeSteel);
                break;
            case ZombieRelic.Glass:
                Wound(b, OnTorso(l, 0.86f, -1f));
                break;
            case ZombieRelic.Cleaver:
                Wound(b, OnTorso(l, 0.94f, -1.5f));
                break;
            case ZombieRelic.Fork:
                Wound(b, OnTorso(l, 0.58f, -r * 0.6f));
                break;
            case ZombieRelic.Ribs:
                {
                    b.Begin();
                    for (int i = 0; i < 4; i++)
                    {
                        float t = 0.36f + (i * 0.085f);
                        b.Line(OnTorso(l, t, -1.4f), OnTorso(l, t, r * 0.7f), bloodDark);
                        b.Line(OnTorso(l, t + 0.043f, -1f), OnTorso(l, t + 0.03f, r * 0.62f), new Color(0.9f, 0.86f, 0.72f));
                    }

                    b.End(0.3f);
                    break;
                }

            case ZombieRelic.Net:
                b.Begin();
                for (int i = 0; i < 4; i++)
                {
                    float t = 0.5f + (i * 0.17f);
                    b.Line(OnTorso(l, t, -r - 1f), OnTorso(l, t - 0.26f, r * 0.8f), netCord);
                    b.Line(OnTorso(l, t - 0.26f, -r - 1f), OnTorso(l, t, r * 0.8f), netCord.Darkened(0.2f));
                }

                b.Line(OnTorso(l, 0.24f, -r), Grounded(OnTorso(l, 0.24f, -r) + new Vector2(-2f, 9f), 1f), netCord);
                b.Stamp(Grounded(OnTorso(l, 0.24f, -r) + new Vector2(-2f, 9f), 1f), new Color(0.86f, 0.56f, 0.2f));
                b.End(0.2f);
                break;
            case ZombieRelic.Weed:
                b.Begin();
                foreach ((float t, float w, float drop) in new[] { (1.02f, -r * 0.7f, 10f), (0.9f, r * 0.35f, 8f), (0.5f, -r * 0.8f, 7f) })
                {
                    Vector2 from = OnTorso(l, t, w);
                    for (int i = 0; i <= (int)drop; i++)
                    {
                        Vector2 at = Grounded(from + new Vector2(MathF.Round(MathF.Sin((i * 1.1f) + w) * 0.8f), i), 1f);
                        b.Stamp(at, i % 3 == 2 ? pondWeed.Lightened(0.18f) : pondWeed);
                        b.Stamp(at + new Vector2(1f, 0f), pondWeed.Darkened(0.2f));
                    }
                }

                b.End(0.25f);
                break;
            case ZombieRelic.Noose:
                {
                    Vector2 throat = OnTorso(l, 0.98f, r * 0.55f);
                    Vector2 end = Grounded(OnTorso(l, 0.4f, r + 1.5f), 2f);
                    Stroke(b, throat, end, 0.55f, rope);
                    Stroke(b, end, end + new Vector2(0f, 1.5f), 1.1f, rope.Darkened(0.2f));
                    break;
                }
        }
    }

    private void Wound(FigureBuffer b, Vector2 at)
    {
        b.Begin();
        b.Capsule(at, at + new Vector2(0f, 1.5f), 1.7f, 1.1f, (t, w) => t < 0.4f ? bloodDark : blood);
        b.End(0.1f);
    }

    private void DrawRelicHead(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        float tilt = HeadTiltOf(pose);
        float rx = spec.HeadRx;
        float ry = spec.HeadRy;
        Vector2 W(float u, float v) => l.Head + new Vector2(u, v).Rotated(tilt);
        switch (look.Relic)
        {
            case ZombieRelic.Glass:
                {
                    Color glass = new(0.7f, 0.94f, 0.98f);
                    b.Begin();
                    b.Polygon([OnTorso(l, 0.8f, -3.5f), OnTorso(l, 1.42f, -6.5f), OnTorso(l, 0.92f, 0.5f)], (x, y) => glass);
                    b.Line(OnTorso(l, 0.9f, -2f), OnTorso(l, 1.34f, -5.8f), Colors.White);
                    b.End(0.45f);
                    break;
                }

            case ZombieRelic.Cleaver:
                Stroke(b, OnTorso(l, 0.98f, -3f), OnTorso(l, 1.28f, -5.5f), 2.4f, bladeSteel, 0.5f);
                Stroke(b, OnTorso(l, 1.3f, -5.8f), OnTorso(l, 1.66f, -8.5f), 1.0f, haft, 0.5f);
                break;
            case ZombieRelic.Noose:
                Stroke(b, W(-rx * 0.7f, ry * 0.85f), W(rx * 0.55f, ry * 1.05f), 0.9f, rope);
                break;
            case ZombieRelic.Headphones:
                Stroke(b, W(-rx * 0.75f, ry * 0.9f), W(rx * 0.4f, ry * 1.12f), 0.6f, new Color(0.18f, 0.18f, 0.22f), 0.3f);
                Stroke(b, W(rx * 0.35f, ry * 0.95f), W(rx * 0.35f, ry * 1.35f), 1.5f, new Color(0.9f, 0.3f, 0.2f));
                Stroke(b, W(-rx * 0.8f, ry * 0.75f), W(-rx * 0.8f, ry * 1.05f), 1.3f, new Color(0.9f, 0.3f, 0.2f).Darkened(0.3f));
                break;
            case ZombieRelic.Bandage:
                Stroke(b, W(-rx * 0.95f, -ry * 0.28f), W(rx * 0.88f, -ry * 0.52f), 1.3f, paper);
                Stroke(b, W(-rx * 0.95f, -ry * 0.1f), W(-rx * 1.35f, ry * 0.6f), 0.55f, paper.Darkened(0.2f), 0.2f);
                b.Stamp(W(rx * 0.1f, -ry * 0.45f), blood);
                b.Stamp(W(rx * 0.3f, -ry * 0.45f), blood);
                b.Stamp(W(rx * 0.1f, -ry * 0.62f), bloodDark);
                break;
        }
    }

    private void DrawRelicLeg(FigureBuffer b, FigureLayout l)
    {
        if (look.Relic != ZombieRelic.Splint)
        {
            return;
        }

        Vector2 knee = l.KneeN;
        Vector2 ankle = l.AnkleN;
        Vector2 along = (ankle - knee).Normalized();
        Vector2 across = new(-along.Y, along.X);
        float r = spec.ShinR + 0.5f;
        foreach (float side in new[] { -r, r })
        {
            Stroke(b, knee - (along * 3f) + (across * side), ankle - (along * 1f) + (across * side), 0.7f, haft.Lightened(0.2f));
        }

        foreach (float t in new[] { 0.15f, 0.72f })
        {
            Vector2 at = knee.Lerp(ankle, t);
            Stroke(b, at - (across * (r + 0.4f)), at + (across * (r + 0.4f)), 0.7f, paper.Darkened(0.12f), 0.2f);
        }
    }

    private void DrawStump(FigureBuffer b, FigureLayout l, bool near)
    {
        Vector2 end = l.Shoulder.Lerp(near ? l.ElbowN : l.ElbowF, 0.55f);
        Vector2 along = (end - l.Shoulder).Normalized();
        b.Begin();
        b.Capsule(l.Shoulder, end, spec.ArmR * 1.25f, spec.ArmR * 1.1f, (t, w) => Dim(near, t > 0.72f ? (w > 0f ? blood : bloodDark) : shirt.Shadowed(0.12f)));
        b.Line(end, end + (along * 2.4f), Dim(near, new Color(0.9f, 0.86f, 0.72f)));
        b.End(0.34f);
    }

    private void DrawRelicHeld(FigureBuffer b, FigureLayout l)
    {
        switch (look.Relic)
        {
            case ZombieRelic.ShoppingBag:
                {
                    Vector2 loop = l.ElbowN.Lerp(l.HandN, 0.55f);
                    Vector2 corner = Grounded(loop + new Vector2(-3f, 4f), 7f);
                    Color bag = bagColors[(seed & 0x7FFFFFFF) % bagColors.Length];
                    b.Line(loop, corner + new Vector2(1f, 0f), bag.Darkened(0.35f));
                    b.Line(loop, corner + new Vector2(5f, 0f), bag.Darkened(0.35f));
                    Box(b, corner, 7, 7, bag, bag.Darkened(0.3f));
                    b.Stamp(corner + new Vector2(3f, 3f), bag.Darkened(0.4f));
                    break;
                }

            case ZombieRelic.Briefcase:
                {
                    Color leather = new(0.46f, 0.26f, 0.14f);
                    Vector2 corner = Grounded(l.HandN + new Vector2(-4f, 2f), 7f);
                    b.Line(corner + new Vector2(3f, -1f), corner + new Vector2(5f, -1f), leather.Darkened(0.4f));
                    Box(b, corner, 9, 6, leather, leather.Darkened(0.3f));
                    b.Stamp(corner + new Vector2(4f, 1f), gold);
                    break;
                }

            case ZombieRelic.Teddy:
                {
                    Vector2 paw = l.HandN;
                    Vector2 head = Grounded(paw + new Vector2(0f, 7f), 3f);
                    Vector2 body = Grounded(paw + new Vector2(0f, 3.4f), 5f);
                    Stroke(b, paw, body, 0.8f, bearFur.Darkened(0.2f), 0.3f);
                    Stroke(b, body, body.Lerp(head, 0.4f), 2.0f, bearFur);
                    Stroke(b, head, head + new Vector2(0.4f, 0f), 2.1f, bearFur.Lightened(0.1f));
                    b.Stamp(head + new Vector2(-2f, 1.6f), bearFur.Darkened(0.2f));
                    b.Stamp(head + new Vector2(2f, 1.6f), bearFur.Darkened(0.2f));
                    b.Stamp(head + new Vector2(1f, -0.4f), new Color(0.1f, 0.08f, 0.08f));
                    break;
                }

            case ZombieRelic.IvLine:
                {
                    Color tube = new(0.74f, 0.9f, 0.96f);
                    Vector2 arm = l.ElbowN.Lerp(l.HandN, 0.3f);
                    Vector2 sag = Grounded(new Vector2(l.Hip.X - 3f, arm.Y + 12f), 2f);
                    Vector2 bag = Grounded(new Vector2(l.Hip.X - 11f, 62f), 6f);
                    b.Line(arm, sag, tube);
                    b.Line(sag, bag + new Vector2(2f, 0f), tube);
                    b.Stamp(arm, paper);
                    Box(b, bag, 5, 6, tube.Darkened(0.08f), tube.Darkened(0.35f));
                    b.Stamp(bag + new Vector2(2f, 3f), blood);
                    break;
                }

            case ZombieRelic.Cuffs:
                {
                    Color metal = new(0.76f, 0.78f, 0.84f);
                    Vector2 wrist = l.ElbowN.Lerp(l.HandN, 0.82f);
                    Stroke(b, wrist + new Vector2(0f, -1.4f), wrist + new Vector2(0f, 1.4f), 0.9f, metal, 0.45f);
                    for (int i = 1; i <= 5; i++)
                    {
                        b.Stamp(Grounded(wrist + new Vector2(i % 2 == 0 ? 1f : 0f, i + 1.5f), 1f), i % 2 == 0 ? metal.Darkened(0.35f) : metal);
                    }

                    Vector2 ring = Grounded(wrist + new Vector2(0f, 8.5f), 2f);
                    Stroke(b, ring, ring + new Vector2(0.5f, 0f), 1.6f, metal, 0.5f);
                    break;
                }
        }
    }
}
