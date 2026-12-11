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
        => Muzzle(weapon, null);

    /// <summary>Gets the muzzle of the ranged weapon of one item, which a longer barrel or a suppressor moves forward.</summary>
    public static Vector2 Muzzle(FigureWeapon weapon, WeaponLook? look)
    {
        (float _, float tip) = Extent(weapon, look);
        // The two numbers are the grip of the aiming pose in front of and above the feet.
        return new Vector2(9f + tip, 31f);
    }

    private static void DrawRanged(FigureBuffer b, FigureWeapon weapon, Frame f, WeaponLook? look)
    {
        float scale = f.Scale;
        float g = f.Girth;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        Color Head(Color fallback, float shade = 0f) => look?.Head is { } c ? (shade > 0f ? c.Lightened(shade) : c.Darkened(-shade)) : fallback;
        Color Handle(Color fallback, float shade = 0f) => look?.Handle is { } c ? (shade > 0f ? c.Lightened(shade) : c.Darkened(-shade)) : fallback;
        void Strip(float s0, float s1, float r0, float r1, Func<float, float, Color> paint, bool capEnd = false)
            => b.Capsule(P(s0), P(s1), r0 * scale * g, r1 * scale * g, paint, false, capEnd);
        void Poly(Func<float, float, Color> paint, params (float S, float P)[] pts)
            => f.Poly(b, paint, pts);
        WeaponParts parts = look?.Parts ?? WeaponParts.None;
        bool plain = look is null;

        b.Begin();
        switch (weapon)
        {
            case FigureWeapon.Pistol when look?.Shape == "nailgun":
                {
                    Color body = Head(new Color(0.85f, 0.63f, 0.16f));
                    Color black = new(0.18f, 0.16f, 0.2f);
                    Poly((s, p) => p < -3f ? body.Lightened(0.3f) : p > 0.2f ? body.Darkened(0.25f) : body, (-3f, -4.4f), (7.4f, -4.4f), (7.4f, 1.2f), (-3f, 1.2f));
                    Poly((s, p) => black.Lightened(0.35f), (7.4f, -3f), (10f, -3f), (10f, -0.4f), (7.4f, -0.4f));
                    Poly((s, p) => s > 1f ? black.Lightened(0.1f) : black, (-2f, 1.2f), (1.6f, 1.2f), (0.6f, 6.2f), (-2.8f, 6.2f));
                    b.Capsule(P(2f, 1.6f), P(8.4f, 5f), 0.9f * scale, 0.9f * scale, (t, w) => (int)(t * 8f) % 2 == 0 ? new Color(0.84f, 0.87f, 0.93f) : black.Lightened(0.2f));
                    break;
                }

            case FigureWeapon.Pistol:
                {
                    Color slide = Head(gunmetal);
                    Color grap = Handle(polymer);
                    Poly((s, p) => p < -1.6f ? slide.Lightened(0.3f) : p > -0.3f ? slide.Darkened(0.25f) : slide, (-2.2f, -2.6f), (10f, -2.6f), (10f, 0.2f), (-2.2f, 0.2f));
                    Poly((s, p) => s > 2f ? grap.Lightened(0.08f) : grap, (-1.6f, 0.2f), (2.4f, 0.2f), (1.6f, 4.6f), (-2f, 4.6f));
                    Strip(2.8f, 5.2f, 0.4f, 0.4f, (t, w) => grap.Lightened(0.15f));
                    b.Capsule(P(9.6f, -3f), P(9.6f, -3f), 0.45f * scale, 0.45f * scale, (t, w) => slide.Darkened(0.5f));
                    if ((parts & WeaponParts.Cylinder) != 0)
                    {
                        b.Capsule(P(3f, -1.3f), P(5.2f, -1.3f), 1.5f * scale, 1.5f * scale, (t, w) => w < -0.3f ? slide.Lightened(0.35f) : slide.Darkened(0.1f), true, true);
                    }

                    if ((parts & WeaponParts.LongMagazine) != 0)
                    {
                        Poly((s, p) => grap.Darkened(0.1f), (-1.7f, 4.4f), (1.5f, 4.4f), (1.9f, 9.2f), (-1.5f, 9.2f));
                    }

                    break;
                }

            case FigureWeapon.Rifle:
                {
                    Color metal = Head(gunmetal);
                    Color stock = Handle(walnut);
                    Poly((s, p) => p < -1.4f ? stock.Lightened(0.25f) : p > 1.6f ? stock.Darkened(0.25f) : stock, (-8f, -1.4f), (-1f, -2.4f), (1f, 2.8f), (-6f, 3.4f), (-8f, 1.6f));
                    Strip(0f, 6f, 1.5f, 1.4f, (t, w) => w < -0.3f ? metal.Lightened(0.2f) : metal.Darkened(0.1f), true);
                    Strip(5f, 17f, 0.75f, 0.65f, (t, w) => w < -0.2f ? metal.Lightened(0.25f) : metal.Darkened(0.15f), true);
                    Poly((s, p) => stock.Darkened(0.05f), (6f, 0.4f), (11f, 0.6f), (11f, 2.2f), (6f, 2.2f));
                    if (plain || (parts & WeaponParts.Scope) != 0)
                    {
                        Poly((s, p) => p < -3.9f ? new Color(0.45f, 0.5f, 0.56f) : polymer, (1.5f, -4.4f), (9f, -4.4f), (9f, -2.2f), (1.5f, -2.2f));
                        b.Capsule(P(9.4f, -3.3f), P(9.4f, -3.3f), 0.9f * scale, 0.9f * scale, (t, w) => new Color(0.5f, 0.74f, 0.82f));
                    }
                    else
                    {
                        b.Capsule(P(16f, -1.2f), P(16f, -1.2f), 0.45f * scale, 0.45f * scale, (t, w) => metal.Darkened(0.4f));
                        Poly((s, p) => metal.Darkened(0.3f), (0.4f, -2.8f), (2.4f, -2.8f), (2.4f, -2.2f), (0.4f, -2.2f));
                    }

                    if ((parts & WeaponParts.LongMagazine) != 0)
                    {
                        Poly((s, p) => p > 6f ? polymer.Lightened(0.1f) : polymer, (2.2f, 2.2f), (5.4f, 2.2f), (6.6f, 8.6f), (3.2f, 8.8f));
                    }

                    break;
                }

            case FigureWeapon.Shotgun:
                {
                    Color metal = Head(gunmetal);
                    Color stock = Handle(walnut);
                    Poly((s, p) => p < -1.2f ? stock.Lightened(0.22f) : p > 1.8f ? stock.Darkened(0.25f) : stock, (-8f, -1.2f), (-1f, -2.2f), (1f, 2.6f), (-6f, 3.6f), (-8f, 1.8f));
                    Strip(0f, 5.5f, 1.55f, 1.5f, (t, w) => w < -0.3f ? metal.Lightened(0.15f) : metal.Darkened(0.15f), true);
                    Strip(5f, 17f, 0.85f, 0.85f, (t, w) => w < -0.2f ? metal.Lightened(0.3f) : metal.Darkened(0.1f), true);
                    Strip(5f, 16f, 0.6f, 0.6f, (t, w) => metal.Darkened(0.55f));
                    Poly((s, p) => (int)(s * 1.4f) % 2 == 0 ? stock.Lightened(0.1f) : stock.Darkened(0.12f), (7f, 0.6f), (12.5f, 0.6f), (12.5f, 3f), (7f, 3f));
                    b.Capsule(P(16.8f, -0.9f), P(16.8f, -0.9f), 0.5f * scale, 0.5f * scale, (t, w) => metal.Darkened(0.5f));
                    break;
                }

            case FigureWeapon.Crossbow when look?.Shape is "bow" or "compoundbow":
                DrawBow(b, f, look, look.Shape == "compoundbow");
                break;

            case FigureWeapon.Crossbow when look?.Shape == "slingshot":
                DrawSling(b, f);
                break;

            case FigureWeapon.Crossbow:
                {
                    Color stock = Handle(walnut);
                    Color limb = Head(new Color(0.3f, 0.2f, 0.12f));
                    Poly((s, p) => p < -0.2f ? stock.Lightened(0.25f) : stock.Darkened(0.1f), (-6f, -1.1f), (13f, -1.3f), (13f, 1.6f), (1f, 2f), (-1f, 3.6f), (-3f, 3.6f), (-6f, 1.6f));
                    Strip(1f, 14f, 0.35f, 0.35f, (t, w) => new Color(0.84f, 0.86f, 0.9f));
                    Poly((s, p) => gunmetal.Lightened(0.1f), (14f, -0.5f), (16f, 0f), (14f, 0.5f));
                    Vector2 tipUp = P(10.5f, -6.8f);
                    Vector2 tipDown = P(10.5f, 6.8f);
                    b.Capsule(P(12f, 0f), tipUp, 0.85f * scale, 0.5f * scale, (t, w) => limb.Lightened(t * 0.1f), false, true);
                    b.Capsule(P(12f, 0f), tipDown, 0.85f * scale, 0.5f * scale, (t, w) => limb.Darkened(t * 0.1f), false, true);
                    b.Line(tipUp, P(2f, 0f), new Color(0.9f, 0.88f, 0.78f));
                    b.Line(tipDown, P(2f, 0f), new Color(0.9f, 0.88f, 0.78f));
                    break;
                }

            default:
                break;
        }

        if (look is not null)
        {
            DecorateRanged(b, weapon, f, look);
        }

        b.End(0.22f);
    }

    private static void DecorateRanged(FigureBuffer b, FigureWeapon weapon, Frame f, WeaponLook look)
    {
        float scale = f.Scale;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        WeaponParts parts = look.Parts;
        float tip = Extent(weapon, null).Tip;
        if (look.Shape is "bow" or "compoundbow" or "slingshot")
        {
            DecorateBow(b, f, parts);
            return;
        }

        if ((parts & WeaponParts.Scope) != 0 && weapon is FigureWeapon.Pistol or FigureWeapon.Shotgun or FigureWeapon.Crossbow)
        {
            float high = weapon == FigureWeapon.Crossbow ? -2.6f : -3.8f;
            b.Capsule(P(2f, high), P(8f, high), 0.8f * scale, 0.9f * scale, (t, w) => w < -0.3f ? new Color(0.45f, 0.5f, 0.56f) : polymer, true, true);
            b.Capsule(P(8.4f, high), P(8.4f, high), 0.8f * scale, 0.8f * scale, (t, w) => new Color(0.5f, 0.74f, 0.82f));
        }

        if ((parts & WeaponParts.Suppressor) != 0 && weapon != FigureWeapon.Crossbow)
        {
            float y = weapon == FigureWeapon.Pistol ? -1.2f : 0f;
            b.Capsule(P(tip - 1f, y), P(tip + 4.5f, y), 1.1f * scale, 1.1f * scale, (t, w) => (int)(t * 4f) % 2 == 0 ? polymer.Lightened(0.12f) : polymer.Darkened(0.15f), false, true);
        }

        if ((parts & WeaponParts.Sling) != 0 && weapon is FigureWeapon.Rifle or FigureWeapon.Shotgun)
        {
            Color strap = new(0.3f, 0.2f, 0.12f);
            b.Line(P(-7.5f, 2.2f), P(-1f, 6.4f), strap);
            b.Line(P(-1f, 6.4f), P(10f, 3.4f), strap);
        }

        if ((parts & WeaponParts.Tape) != 0 && weapon is FigureWeapon.Pistol or FigureWeapon.Rifle or FigureWeapon.Shotgun)
        {
            b.Capsule(P(6.5f, 0.2f), P(7.4f, 0.2f), 1.1f * scale, 1.1f * scale, (t, w) => look.Accent, false, false);
            b.Capsule(P(9.5f, 0.2f), P(10.4f, 0.2f), 1.1f * scale, 1.1f * scale, (t, w) => look.Accent.Darkened(0.15f), false, false);
        }

        if ((parts & WeaponParts.Brass) != 0)
        {
            b.Capsule(P(-1.4f, 4.2f), P(1.1f, 4.2f), 0.55f * scale, 0.55f * scale, (t, w) => brass, true, true);
            b.Capsule(P(3.6f, -2.9f), P(5f, -2.9f), 0.5f * scale, 0.5f * scale, (t, w) => brass.Lightened(0.2f), true, true);
        }

        if ((parts & WeaponParts.LongMagazine) != 0 && weapon is FigureWeapon.Shotgun)
        {
            b.Capsule(P(4f, 1.9f), P(15f, 1.9f), 0.8f * scale, 0.8f * scale, (t, w) => w < -0.2f ? polymer.Lightened(0.3f) : polymer, true, true);
        }

        if ((parts & WeaponParts.LongMagazine) != 0 && weapon is FigureWeapon.Crossbow)
        {
            b.Capsule(P(0f, -3.2f), P(11f, -3.2f), 0.7f * scale, 0.7f * scale, (t, w) => new Color(0.84f, 0.86f, 0.9f), true, true);
            b.Capsule(P(2f, 2.4f), P(2f, -3.2f), 0.4f * scale, 0.4f * scale, (t, w) => polymer.Lightened(0.15f), true, true);
        }

        if ((parts & WeaponParts.Reinforced) != 0)
        {
            Color strap = new(0.78f, 0.8f, 0.84f);
            b.Capsule(P(-3.2f, -0.2f), P(-3.2f, 2.8f), 0.55f * scale, 0.55f * scale, (t, w) => strap, true, true);
            b.Capsule(P(tip - 3.4f, -1.2f), P(tip - 3.4f, 1.2f), 0.55f * scale, 0.55f * scale, (t, w) => strap, true, true);
        }

        if ((parts & WeaponParts.Fitted) != 0)
        {
            // The brass of the bench: collars on the scope and the can, a band on the magazine.
            float scopeY = weapon == FigureWeapon.Crossbow ? -2.6f : weapon == FigureWeapon.Rifle ? -3.3f : -3.8f;
            if ((parts & WeaponParts.Scope) != 0)
            {
                b.Capsule(P(2.4f, scopeY), P(2.4f, scopeY), 1f * scale, 1f * scale, (t, w) => brass);
                b.Capsule(P(6.8f, scopeY), P(6.8f, scopeY), 1f * scale, 1f * scale, (t, w) => brass);
            }

            if ((parts & WeaponParts.Suppressor) != 0 && weapon != FigureWeapon.Crossbow)
            {
                float y = weapon == FigureWeapon.Pistol ? -1.2f : 0f;
                b.Capsule(P(tip + 1.6f, y - 1.2f), P(tip + 1.6f, y + 1.2f), 0.55f * scale, 0.55f * scale, (t, w) => brass, true, true);
            }

            if ((parts & WeaponParts.LongMagazine) != 0 && weapon is FigureWeapon.Pistol)
            {
                b.Capsule(P(-1.6f, 7.3f), P(1.7f, 7.3f), 0.5f * scale, 0.5f * scale, (t, w) => brass, true, true);
            }
        }

        if (look.Unique == "callowayrifle")
        {
            b.Capsule(P(2.4f, -3.3f), P(2.4f, -3.3f), 1.05f * scale, 1.05f * scale, (t, w) => brass);
            b.Capsule(P(8.2f, -3.3f), P(8.2f, -3.3f), 1.05f * scale, 1.05f * scale, (t, w) => brass);
        }
    }
}
