namespace Markwardt.ZombieSurvival;

internal static partial class FigureWeaponArt
{
    private static readonly Color polymer = new(0.2f, 0.2f, 0.24f);
    private static readonly Color gunmetal = new(0.42f, 0.45f, 0.5f);
    private static readonly Color walnut = new(0.5f, 0.3f, 0.16f);

    /// <summary>Returns whether a weapon is a firearm or bow, held up and aimed rather than swung.</summary>
    public static bool IsRanged(FigureWeapon weapon)
        => weapon is FigureWeapon.Pistol or FigureWeapon.Rifle or FigureWeapon.Shotgun or FigureWeapon.Crossbow;

    /// <summary>Gets the tail and tip distance along the barrel from the grip of a ranged weapon.</summary>
    private static (float Tail, float Tip) RangedExtent(FigureWeapon weapon)
        => weapon switch
        {
            FigureWeapon.Pistol => (-2.5f, 10f),
            FigureWeapon.Rifle => (-8f, 17f),
            FigureWeapon.Shotgun => (-8f, 17f),
            FigureWeapon.Crossbow => (-6f, 15f),
            _ => (0f, 0f),
        };

    /// <summary>Gets how far along the barrel from the grip the off hand holds a ranged weapon.</summary>
    public static float SupportReach(FigureWeapon weapon)
        => weapon switch
        {
            FigureWeapon.Pistol => 1.6f,
            FigureWeapon.Rifle => 9f,
            FigureWeapon.Shotgun => 8f,
            FigureWeapon.Crossbow => 7f,
            _ => 4.2f,
        };

    /// <summary>Gets where the muzzle of a ranged weapon is while it is aimed, as pixels forward of the feet and up from them.</summary>
    public static Vector2 Muzzle(FigureWeapon weapon)
    {
        (float _, float tip) = RangedExtent(weapon);
        return new Vector2(13f + tip, 27f);
    }

    private static void DrawRanged(FigureBuffer b, FigureWeapon weapon, Vector2 grip, float angle, float scale)
    {
        Vector2 axis = new(MathF.Cos(angle), MathF.Sin(angle));
        Vector2 perp = new(-axis.Y, axis.X);
        Vector2 P(float s, float p = 0f) => grip + (((axis * s) + (perp * p)) * scale);
        void Strip(float s0, float s1, float r0, float r1, Func<float, float, Color> paint, bool capEnd = false)
            => b.Capsule(P(s0), P(s1), r0 * scale, r1 * scale, paint, false, capEnd);
        void Poly(Func<float, float, Color> paint, params (float S, float P)[] pts)
            => b.LocalPolygon(grip, angle, scale, pts.Select(q => new Vector2(q.S, q.P)).ToArray(), paint);

        b.Begin();
        switch (weapon)
        {
            case FigureWeapon.Pistol:
                Poly((s, p) => p < -1.6f ? gunmetal.Lightened(0.3f) : p > -0.3f ? gunmetal.Darkened(0.25f) : gunmetal, (-2.2f, -2.6f), (10f, -2.6f), (10f, 0.2f), (-2.2f, 0.2f));
                Poly((s, p) => s > 2f ? polymer.Lightened(0.08f) : polymer, (-1.6f, 0.2f), (2.4f, 0.2f), (1.6f, 4.6f), (-2f, 4.6f));
                Strip(2.8f, 5.2f, 0.4f, 0.4f, (t, w) => polymer.Lightened(0.15f));
                b.Capsule(P(9.6f, -3f), P(9.6f, -3f), 0.45f * scale, 0.45f * scale, (t, w) => gunmetal.Darkened(0.3f));
                break;
            case FigureWeapon.Rifle:
                Poly((s, p) => p < -1.4f ? walnut.Lightened(0.25f) : p > 1.6f ? walnut.Darkened(0.25f) : walnut, (-8f, -1.4f), (-1f, -2.4f), (1f, 2.8f), (-6f, 3.4f), (-8f, 1.6f));
                Strip(0f, 6f, 1.5f, 1.4f, (t, w) => w < -0.3f ? gunmetal.Lightened(0.2f) : gunmetal.Darkened(0.1f), true);
                Strip(5f, 17f, 0.75f, 0.65f, (t, w) => w < -0.2f ? gunmetal.Lightened(0.25f) : gunmetal.Darkened(0.15f), true);
                Poly((s, p) => walnut.Darkened(0.05f), (6f, 0.4f), (11f, 0.6f), (11f, 2.2f), (6f, 2.2f));
                Poly((s, p) => p < -3.9f ? new Color(0.45f, 0.5f, 0.56f) : polymer, (1.5f, -4.4f), (9f, -4.4f), (9f, -2.2f), (1.5f, -2.2f));
                b.Capsule(P(9.4f, -3.3f), P(9.4f, -3.3f), 0.9f * scale, 0.9f * scale, (t, w) => new Color(0.5f, 0.74f, 0.82f));
                break;
            case FigureWeapon.Shotgun:
                Poly((s, p) => p < -1.2f ? walnut.Lightened(0.22f) : p > 1.8f ? walnut.Darkened(0.25f) : walnut, (-8f, -1.2f), (-1f, -2.2f), (1f, 2.6f), (-6f, 3.6f), (-8f, 1.8f));
                Strip(0f, 5.5f, 1.55f, 1.5f, (t, w) => w < -0.3f ? gunmetal.Lightened(0.15f) : gunmetal.Darkened(0.15f), true);
                Strip(5f, 17f, 0.85f, 0.85f, (t, w) => w < -0.2f ? gunmetal.Lightened(0.3f) : gunmetal.Darkened(0.1f), true);
                Strip(5f, 16f, 0.6f, 0.6f, (t, w) => gunmetal.Darkened(0.35f));
                Poly((s, p) => (int)(s * 1.4f) % 2 == 0 ? walnut.Lightened(0.1f) : walnut.Darkened(0.12f), (7f, 0.6f), (12.5f, 0.6f), (12.5f, 3f), (7f, 3f));
                b.Capsule(P(16.8f, -0.9f), P(16.8f, -0.9f), 0.5f * scale, 0.5f * scale, (t, w) => gunmetal.Darkened(0.4f));
                break;
            case FigureWeapon.Crossbow:
                Poly((s, p) => p < -0.2f ? walnut.Lightened(0.25f) : walnut.Darkened(0.1f), (-6f, -1.1f), (13f, -1.3f), (13f, 1.6f), (1f, 2f), (-1f, 3.6f), (-3f, 3.6f), (-6f, 1.6f));
                Strip(1f, 14f, 0.35f, 0.35f, (t, w) => new Color(0.84f, 0.86f, 0.9f));
                Poly((s, p) => gunmetal.Lightened(0.1f), (14f, -0.5f), (16f, 0f), (14f, 0.5f));
                Vector2 tipUp = P(10.5f, -6.8f);
                Vector2 tipDown = P(10.5f, 6.8f);
                Strip(0f, 0f, 0f, 0f, (t, w) => gunmetal);
                b.Capsule(P(12f, 0f), tipUp, 0.85f * scale, 0.5f * scale, (t, w) => new Color(0.3f, 0.2f, 0.12f).Lightened(t * 0.1f), false, true);
                b.Capsule(P(12f, 0f), tipDown, 0.85f * scale, 0.5f * scale, (t, w) => new Color(0.3f, 0.2f, 0.12f).Darkened(t * 0.1f), false, true);
                b.Line(tipUp, P(2f, 0f), new Color(0.9f, 0.88f, 0.78f));
                b.Line(tipDown, P(2f, 0f), new Color(0.9f, 0.88f, 0.78f));
                break;
            default:
                break;
        }

        b.End(0.22f);
    }
}
