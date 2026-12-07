namespace Markwardt.ZombieSurvival;

/// <summary>Paints the held weapons as shaded strips and polygons around a grip point.</summary>
internal static partial class FigureWeaponArt
{
    private static readonly Color steel = new(0.66f, 0.69f, 0.74f);
    private static readonly Color darkSteel = new(0.38f, 0.41f, 0.46f);
    private static readonly Color wood = new(0.72f, 0.52f, 0.30f);
    private static readonly Color tape = new(0.17f, 0.16f, 0.19f);
    private static readonly Color leather = new(0.27f, 0.17f, 0.11f);

    /// <summary>Gets the tail and tip distance along the weapon axis from the grip.</summary>
    public static (float Tail, float Tip) Extent(FigureWeapon weapon)
        => weapon switch
        {
            FigureWeapon.Bat => (-3.5f, 21f),
            FigureWeapon.Crowbar => (-5f, 22f),
            FigureWeapon.Knife => (-3.5f, 12f),
            FigureWeapon.Machete => (-4f, 20f),
            FigureWeapon.FireAxe => (-5f, 23f),
            FigureWeapon.Pipe => (-5f, 21f),
            FigureWeapon.FryingPan => (-4f, 17f),
            FigureWeapon.HockeyStick => (-4f, 24f),
            FigureWeapon.Cleaver => (-3.5f, 14f),
            _ => RangedExtent(weapon),
        };

    public static bool TwoHanded(FigureWeapon weapon) => weapon is FigureWeapon.Bat or FigureWeapon.FireAxe or FigureWeapon.HockeyStick or FigureWeapon.Crowbar or FigureWeapon.Pipe;

    public static bool OnShoulder(FigureWeapon weapon) => weapon is FigureWeapon.Bat or FigureWeapon.FireAxe or FigureWeapon.HockeyStick or FigureWeapon.Crowbar;

    public static void Draw(FigureBuffer b, FigureWeapon weapon, Vector2 grip, float angle, float scale = 1f)
    {
        Vector2 axis = new(MathF.Cos(angle), MathF.Sin(angle));
        Vector2 perp = new(-axis.Y, axis.X);
        Vector2 P(float s, float p = 0f) => grip + (((axis * s) + (perp * p)) * scale);
        void Strip(float s0, float s1, float r0, float r1, Func<float, float, Color> paint, bool capEnd = false)
            => b.Capsule(P(s0), P(s1), r0 * scale, r1 * scale, paint, false, capEnd);
        void Blob(float s, float p, float r, Color color)
            => b.Capsule(P(s, p), P(s, p), r * scale, r * scale, (t, w) => color);
        void Poly(Func<float, float, Color> paint, params (float S, float P)[] pts)
            => b.LocalPolygon(grip, angle, scale, pts.Select(q => new Vector2(q.S, q.P)).ToArray(), paint);

        if (IsRanged(weapon))
        {
            DrawRanged(b, weapon, grip, angle, scale);
            return;
        }

        b.Begin();
        switch (weapon)
        {
            case FigureWeapon.Bat:
                Blob(-3.2f, 0f, 1.4f, tape.Lightened(0.08f));
                Strip(-3f, 5.5f, 0.95f, 1.05f, (t, w) => (int)(t * 9f) % 3 == 0 ? tape.Lightened(0.22f) : tape);
                Strip(5.5f, 21f, 1.1f, 2.35f, (t, w) => t > 0.55f && t < 0.6f ? wood.Darkened(0.3f) : t > 0.85f && w > 0.2f ? wood.Shadowed(0.12f) : wood, true);
                break;
            case FigureWeapon.Crowbar:
                Blob(-5f, 0f, 1.3f, darkSteel);
                Strip(-5f, 18f, 1.05f, 1f, (t, w) => t < 0.12 ? new Color(0.6f, 0.16f, 0.14f) : FigureMath.Hash(3, (int)(t * 40f)) > 0.88f ? new Color(0.55f, 0.34f, 0.2f) : darkSteel.Lightened(0.05f));
                Vector2 hookDir = (axis * MathF.Cos(1.15f)) + (perp * MathF.Sin(1.15f));
                b.Capsule(P(18f), P(18f) + (hookDir * 3.6f * scale), 1f * scale, 0.9f * scale, (t, w) => darkSteel.Lightened(0.05f), false, true);
                Vector2 clawEnd = P(18f) + (hookDir * 3.6f * scale);
                b.Capsule(clawEnd, clawEnd + (((axis * MathF.Cos(2.2f)) + (perp * MathF.Sin(2.2f))) * 2.6f * scale), 0.9f * scale, 0.5f * scale, (t, w) => steel, false, true);
                break;
            case FigureWeapon.Knife:
                Strip(-3.5f, 1f, 1.05f, 1.05f, (t, w) => (int)(t * 5f) % 2 == 0 ? leather : leather.Lightened(0.15f), true);
                b.Capsule(P(1.2f, -2.4f), P(1.2f, 2.4f), 0.75f * scale, 0.75f * scale, (t, w) => darkSteel, true, true);
                Poly((s, p) => p < -0.5f ? steel.Lightened(0.35f) : p > 0.55f ? steel.Darkened(0.12f) : steel, (1.6f, -1.3f), (9f, -1.3f), (12f, 0.9f), (1.6f, 1.4f));
                break;
            case FigureWeapon.Machete:
                Strip(-4f, 2f, 1.05f, 1.1f, (t, w) => (int)(t * 7f) % 3 == 0 ? tape.Lightened(0.2f) : tape, true);
                Poly((s, p) => p > 2.2f ? steel.Lightened(0.5f) : p < -0.4f ? darkSteel.Lightened(0.1f) : steel, (2f, -1.4f), (15.5f, -1.5f), (20.5f, 1.6f), (15f, 3.2f), (8f, 3f), (2f, 1.6f));
                break;
            case FigureWeapon.FireAxe:
                Strip(-5f, 22f, 1.05f, 1.05f, (t, w) => t < 0.3f && (int)(t * 40f) % 3 == 0 ? new Color(0.22f, 0.07f, 0.06f) : new Color(0.66f, 0.17f, 0.13f), true);
                Poly((s, p) => p > 6.2f ? steel.Lightened(0.3f) : p < -1.4f ? darkSteel.Darkened(0.1f) : darkSteel.Lightened(0.22f), (15.5f, -2.8f), (22f, -2.8f), (22f, 1.2f), (23f, 6.5f), (19f, 9.2f), (14.5f, 7f), (15.2f, 1.4f));
                break;
            case FigureWeapon.Pipe:
                Strip(-5f, 20f, 1.25f, 1.25f, (t, w) => FigureMath.Hash(7, (int)(t * 50f), w > 0 ? 1 : 0) > 0.82f ? new Color(0.5f, 0.3f, 0.2f) : new Color(0.46f, 0.49f, 0.54f));
                b.Capsule(P(19.2f), P(21f), 1.7f * scale, 1.7f * scale, (t, w) => darkSteel.Lightened(0.08f), true, true);
                break;
            case FigureWeapon.FryingPan:
                Strip(-4f, 7f, 0.95f, 1.1f, (t, w) => t < 0.35f ? leather.Darkened(0.3f) : tape, true);
                Poly((s, p) => new Vector2(s - 12.2f, p).Length() > 4.1f ? new Color(0.46f, 0.47f, 0.52f) : new Color(0.3f, 0.3f, 0.34f), (7f, -1f), (8.5f, -3.4f), (11f, -5.2f), (14.5f, -5.2f), (17.2f, -3.4f), (18f, 0f), (17.2f, 3.4f), (14.5f, 5.2f), (11f, 5.2f), (8.5f, 3.4f), (7f, 1f));
                break;
            case FigureWeapon.HockeyStick:
                Strip(-4f, 19.5f, 0.85f, 0.85f, (t, w) => t < 0.2f ? (int)(t * 25f) % 2 == 0 ? new Color(0.88f, 0.88f, 0.82f) : new Color(0.62f, 0.62f, 0.58f) : new Color(0.82f, 0.66f, 0.4f), true);
                Vector2 bladeDir = (axis * MathF.Cos(1.3f)) + (perp * MathF.Sin(1.3f));
                b.Capsule(P(19.5f), P(19.5f) + (bladeDir * 7.5f * scale), 1.5f * scale, 1.9f * scale, (t, w) => (int)(t * 8f) % 3 == 1 ? new Color(0.9f, 0.9f, 0.84f) : new Color(0.76f, 0.58f, 0.34f), true, true);
                break;
            case FigureWeapon.Cleaver:
                Strip(-3.5f, 3.2f, 1.1f, 1.15f, (t, w) => (int)(t * 6f) % 3 == 0 ? leather.Lightened(0.15f) : leather, true);
                Poly((s, p) => p > 4.6f ? steel.Lightened(0.55f) : (s > 10.2f && s < 11.6f && p > -0.3f && p < 1.3f) ? new Color(0.2f, 0.2f, 0.24f) : p < -0.6f ? darkSteel.Lightened(0.1f) : steel, (3f, -1.6f), (13.6f, -1.8f), (14.2f, 5.6f), (3.2f, 5.2f));
                break;
            default:
                break;
        }

        b.End(0.22f);
    }
}
