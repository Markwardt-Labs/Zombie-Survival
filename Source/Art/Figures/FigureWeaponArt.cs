namespace Markwardt.ZombieSurvival;

/// <summary>Paints the held weapons as shaded strips and polygons around a grip point.</summary>
internal static partial class FigureWeaponArt
{
    private static readonly Color steel = new(0.66f, 0.69f, 0.74f);
    private static readonly Color darkSteel = new(0.38f, 0.41f, 0.46f);
    private static readonly Color wood = new(0.72f, 0.52f, 0.30f);
    private static readonly Color tape = new(0.17f, 0.16f, 0.19f);
    private static readonly Color leather = new(0.27f, 0.17f, 0.11f);
    private static readonly Color brass = new(0.84f, 0.67f, 0.24f);
    private static readonly Color cloth = new(0.9f, 0.88f, 0.8f);

    /// <summary>Gets the tail and tip distance along the weapon axis from the grip.</summary>
    public static (float Tail, float Tip) Extent(FigureWeapon weapon)
        => Extent(weapon, null);

    /// <summary>Gets the tail and tip distance along the weapon axis from the grip for the look of one weapon item.</summary>
    public static (float Tail, float Tip) Extent(FigureWeapon weapon, WeaponLook? look)
    {
        (float tail, float tip) = weapon switch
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

        if (look is null)
        {
            return (tail, tip);
        }

        float reach = tip * look.Length;
        if (look.Unique == "wardenhalberd")
        {
            reach += 5f;
        }

        if ((look.Parts & WeaponParts.Suppressor) != 0)
        {
            reach += 4.5f;
        }

        return (tail, reach);
    }

    public static bool TwoHanded(FigureWeapon weapon) => weapon is FigureWeapon.Bat or FigureWeapon.FireAxe or FigureWeapon.HockeyStick or FigureWeapon.Crowbar or FigureWeapon.Pipe;

    public static bool OnShoulder(FigureWeapon weapon) => weapon is FigureWeapon.Bat or FigureWeapon.FireAxe or FigureWeapon.HockeyStick or FigureWeapon.Crowbar;

    /// <summary>Paints a weapon at a grip; a look recolours and reshapes it for one weapon item, none paints the plain style.</summary>
    public static void Draw(FigureBuffer b, FigureWeapon weapon, Vector2 grip, float angle, float scale = 1f, WeaponLook? look = null)
    {
        Frame f = new(grip, angle, scale, look?.Length ?? 1f, look?.Girth ?? 1f);
        if (IsRanged(weapon))
        {
            DrawRanged(b, weapon, f, look);
            return;
        }

        Vector2 axis = f.Axis;
        Vector2 perp = f.Perp;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        float g = f.Girth;
        Color Head(Color fallback, float shade = 0f) => look?.Head is { } c ? (shade > 0f ? c.Lightened(shade) : c.Darkened(-shade)) : fallback;
        Color Handle(Color fallback, float shade = 0f) => look?.Handle is { } c ? (shade > 0f ? c.Lightened(shade) : c.Darkened(-shade)) : fallback;
        void Strip(float s0, float s1, float r0, float r1, Func<float, float, Color> paint, bool capEnd = false)
            => b.Capsule(P(s0), P(s1), r0 * scale * g, r1 * scale * g, paint, false, capEnd);
        void Blob(float s, float p, float r, Color color)
            => b.Capsule(P(s, p), P(s, p), r * scale * g, r * scale * g, (t, w) => color);
        void Poly(Func<float, float, Color> paint, params (float S, float P)[] pts)
            => f.Poly(b, paint, pts);

        b.Begin();
        if (look?.Shape is { } shape)
        {
            DrawShape(b, shape, f, look);
            Decorate(b, weapon, f, look);
            b.End(0.22f);
            return;
        }

        switch (weapon)
        {
            case FigureWeapon.Bat:
                {
                    Color body = Head(wood);
                    Color grap = Handle(tape);
                    Blob(-3.2f, 0f, 1.4f, grap.Lightened(0.08f));
                    Strip(-3f, 5.5f, 0.95f, 1.05f, (t, w) => (int)(t * 9f) % 3 == 0 ? grap.Lightened(0.22f) : grap);
                    Strip(5.5f, 21f, 1.1f, 2.35f, (t, w) => t > 0.55f && t < 0.6f ? body.Darkened(0.3f) : t > 0.85f && w > 0.2f ? body.Shadowed(0.12f) : body, true);
                    break;
                }

            case FigureWeapon.Crowbar when look is not null && (look.Parts & WeaponParts.ClawHead) != 0:
                {
                    Color haft = Handle(wood);
                    Color iron = Head(steel, 0f);
                    Strip(-5f, 15.5f, 1.05f, 1.05f, (t, w) => t < 0.3f ? haft.Darkened(0.35f) : w < -0.3f ? haft.Lightened(0.15f) : haft, true);
                    b.Capsule(P(17f, -2.1f), P(17f, 3.2f), 1.75f * scale * g, 1.75f * scale * g, (t, w) => t > 0.7f ? iron.Lightened(0.35f) : w < -0.3f ? iron.Lightened(0.18f) : iron.Darkened(0.12f), false, true);
                    Vector2 clawRoot = P(17f, -2.1f);
                    b.Capsule(clawRoot, clawRoot + (((axis * MathF.Cos(2.5f)) + (perp * -MathF.Sin(2.5f))) * 4.2f * scale), 1.1f * scale * g, 0.5f * scale * g, (t, w) => iron, false, true);
                    break;
                }

            case FigureWeapon.Crowbar:
                {
                    Color iron = Head(darkSteel.Lightened(0.05f), 0f);
                    Color dip = Handle(new Color(0.6f, 0.16f, 0.14f));
                    Blob(-5f, 0f, 1.3f, iron.Darkened(0.1f));
                    Strip(-5f, 18f, 1.05f, 1f, (t, w) => t < 0.12 ? dip : FigureMath.Hash(3, (int)(t * 40f)) > 0.88f ? new Color(0.55f, 0.34f, 0.2f) : iron);
                    Vector2 hookDir = (axis * MathF.Cos(1.15f)) + (perp * MathF.Sin(1.15f));
                    b.Capsule(P(18f), P(18f) + (hookDir * 3.6f * scale), 1f * scale * g, 0.9f * scale * g, (t, w) => iron, false, true);
                    Vector2 clawEnd = P(18f) + (hookDir * 3.6f * scale);
                    b.Capsule(clawEnd, clawEnd + (((axis * MathF.Cos(2.2f)) + (perp * MathF.Sin(2.2f))) * 2.6f * scale), 0.9f * scale * g, 0.5f * scale * g, (t, w) => Head(steel, 0.1f), false, true);
                    break;
                }

            case FigureWeapon.Knife:
                {
                    Color grap = Handle(leather);
                    Color blade = Head(steel);
                    Strip(-3.5f, 1f, 1.05f, 1.05f, (t, w) => (int)(t * 5f) % 2 == 0 ? grap : grap.Lightened(0.15f), true);
                    b.Capsule(P(1.2f, -2.4f), P(1.2f, 2.4f), 0.75f * scale * g, 0.75f * scale * g, (t, w) => Head(darkSteel, -0.3f), true, true);
                    Poly((s, p) => p < -0.5f ? blade.Lightened(0.35f) : p > 0.55f ? blade.Darkened(0.12f) : blade, (1.6f, -1.3f), (9f, -1.3f), (12f, 0.9f), (1.6f, 1.4f));
                    break;
                }

            case FigureWeapon.Machete:
                {
                    Color blade = Head(steel);
                    Color grap = Handle(tape);
                    Strip(-4f, 2f, 1.05f, 1.1f, (t, w) => (int)(t * 7f) % 3 == 0 ? grap.Lightened(0.2f) : grap, true);
                    Poly((s, p) => p > 2.2f ? blade.Lightened(0.5f) : p < -0.4f ? blade.Darkened(0.35f).Lightened(0.1f) : blade, (2f, -1.4f), (15.5f, -1.5f), (20.5f, 1.6f), (15f, 3.2f), (8f, 3f), (2f, 1.6f));
                    break;
                }

            case FigureWeapon.FireAxe:
                {
                    Color haft = Handle(new Color(0.66f, 0.17f, 0.13f));
                    Color metal = Head(darkSteel, 0f);
                    Strip(-5f, 22f, 1.05f, 1.05f, (t, w) => t < 0.3f && (int)(t * 40f) % 3 == 0 ? haft.Darkened(0.65f) : haft, true);
                    Poly((s, p) => p > 6.2f ? metal.Lightened(0.45f) : p < -1.4f ? metal.Darkened(0.35f) : metal.Lightened(0.15f), (15.5f, -2.8f), (22f, -2.8f), (22f, 1.2f), (23f, 6.5f), (19f, 9.2f), (14.5f, 7f), (15.2f, 1.4f));
                    break;
                }

            case FigureWeapon.Pipe:
                {
                    Color body = Head(new Color(0.46f, 0.49f, 0.54f));
                    Strip(-5f, 20f, 1.25f, 1.25f, (t, w) => FigureMath.Hash(7, (int)(t * 50f), w > 0 ? 1 : 0) > 0.82f ? new Color(0.5f, 0.3f, 0.2f) : body);
                    b.Capsule(P(19.2f), P(21f), 1.7f * scale * g, 1.7f * scale * g, (t, w) => body.Darkened(0.35f).Lightened(0.08f), true, true);
                    if (look?.Handle is not null)
                    {
                        Strip(-5f, -1f, 1.35f, 1.35f, (t, w) => (int)(t * 6f) % 2 == 0 ? Handle(tape) : Handle(tape, 0.12f));
                    }

                    break;
                }

            case FigureWeapon.FryingPan:
                {
                    Color pan = Head(new Color(0.46f, 0.47f, 0.52f));
                    Color grap = Handle(tape);
                    Strip(-4f, 7f, 0.95f, 1.1f, (t, w) => t < 0.35f ? grap.Darkened(0.3f) : grap, true);
                    Poly((s, p) => new Vector2(s - 12.2f, p).Length() > 4.1f ? pan : pan.Darkened(0.35f), (7f, -1f), (8.5f, -3.4f), (11f, -5.2f), (14.5f, -5.2f), (17.2f, -3.4f), (18f, 0f), (17.2f, 3.4f), (14.5f, 5.2f), (11f, 5.2f), (8.5f, 3.4f), (7f, 1f));
                    break;
                }

            case FigureWeapon.HockeyStick:
                {
                    Color shaft = Handle(new Color(0.82f, 0.66f, 0.4f));
                    Color blade = Head(new Color(0.76f, 0.58f, 0.34f));
                    Strip(-4f, 19.5f, 0.85f, 0.85f, (t, w) => t < 0.2f ? (int)(t * 25f) % 2 == 0 ? shaft.Lightened(0.7f) : shaft.Darkened(0.25f).Lightened(0.2f) : shaft, true);
                    Vector2 bladeDir = (axis * MathF.Cos(1.3f)) + (perp * MathF.Sin(1.3f));
                    b.Capsule(P(19.5f), P(19.5f) + (bladeDir * 7.5f * scale), 1.5f * scale * g, 1.9f * scale * g, (t, w) => (int)(t * 8f) % 3 == 1 ? blade.Lightened(0.45f) : blade, true, true);
                    break;
                }

            case FigureWeapon.Cleaver:
                {
                    Color grap = Handle(leather);
                    Color blade = Head(steel);
                    Strip(-3.5f, 3.2f, 1.1f, 1.15f, (t, w) => (int)(t * 6f) % 3 == 0 ? grap.Lightened(0.15f) : grap, true);
                    Poly((s, p) => p > 4.6f ? blade.Lightened(0.55f) : (s > 10.2f && s < 11.6f && p > -0.3f && p < 1.3f) ? new Color(0.2f, 0.2f, 0.24f) : p < -0.6f ? blade.Darkened(0.35f).Lightened(0.1f) : blade, (3f, -1.6f), (13.6f, -1.8f), (14.2f, 5.6f), (3.2f, 5.2f));
                    break;
                }

            default:
                break;
        }

        if (look is not null)
        {
            Decorate(b, weapon, f, look);
        }

        b.End(0.22f);
    }

    /// <summary>Paints the extra pieces and the details of a named weapon over the plain shape.</summary>
    private static void Decorate(FigureBuffer b, FigureWeapon weapon, Frame f, WeaponLook look)
    {
        float scale = f.Scale;
        float g = f.Girth;
        float bare = Extent(weapon, null).Tip;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        void Band(float s0, float s1, float r, Color color)
            => b.Capsule(P(s0), P(s1), r * scale * g, r * scale * g, (t, w) => w > 0.35f ? color.Darkened(0.2f) : color, false, false);
        void Dot(float s, float p, float r, Color color)
            => b.Capsule(P(s, p), P(s, p), r * scale, r * scale, (t, w) => color);
        float grip = weapon switch { FigureWeapon.Pipe => 1.3f, FigureWeapon.Bat => 1.05f, FigureWeapon.FryingPan => 1f, FigureWeapon.HockeyStick => 0.9f, _ => 1.15f };
        WeaponParts parts = look.Parts;
        if ((parts & WeaponParts.Tape) != 0 && weapon != FigureWeapon.FryingPan)
        {
            Band(-1.2f, -0.4f, grip + 0.25f, look.Accent);
            Band(-2.9f, -2.1f, grip + 0.25f, look.Accent);
            Band(-4.4f, -3.8f, grip + 0.2f, look.Accent.Darkened(0.15f));
        }

        if ((parts & WeaponParts.Wire) != 0)
        {
            Color copper = new(0.74f, 0.5f, 0.28f);
            for (int i = 0; i < 5; i++)
            {
                float s = -4.4f + (i * 1.05f);
                b.Capsule(P(s, -grip), P(s + 0.7f, grip), 0.3f * scale, 0.3f * scale, (t, w) => i % 2 == 0 ? copper : copper.Darkened(0.25f), true, true);
            }
        }

        if ((parts & WeaponParts.Bandage) != 0)
        {
            Band(-3.8f, -0.2f, grip + 0.35f, cloth);
            Band(-2.7f, -2.2f, grip + 0.4f, cloth.Darkened(0.28f));
            Dot(-4.3f, grip + 0.5f, 0.5f, cloth);
        }

        if ((parts & WeaponParts.Brass) != 0)
        {
            b.Capsule(P(1.1f, -2.7f), P(1.1f, 2.7f), 0.7f * scale * g, 0.7f * scale * g, (t, w) => w < -0.2f ? brass.Lightened(0.3f) : brass, true, true);
            Dot(-3.8f, 0f, 1.25f, brass);
        }

        if ((parts & WeaponParts.Spikes) != 0)
        {
            float radius = weapon switch { FigureWeapon.Bat => 2.2f, FigureWeapon.Pipe => 1.5f, _ => 1.1f };
            for (int i = 0; i < 4; i++)
            {
                float s = bare - 2f - (i * 3.4f);
                float side = i % 2 == 0 ? -1f : 1f;
                Vector2 root = P(s, side * radius * g);
                Vector2 nail = P(s + 0.4f, side * (radius + 2.1f) * g);
                b.Capsule(root, nail, 0.55f * scale, 0.3f * scale, (t, w) => t > 0.6f ? steel.Lightened(0.3f) : darkSteel, false, true);
            }
        }

        DecorateCondition(b, f, parts, bare);
        DecorateMods(b, f, parts, bare, grip);
        if (look.Unique is { } named)
        {
            DecorateNamed(b, weapon, f, look, named);
        }
    }

    /// <summary>Paints the condition of a melee weapon on its head: rust nicks when worn, a crack and a gouge when battered, and a dark red smear with drips when it has just struck the dead.</summary>
    private static void DecorateCondition(FigureBuffer b, Frame f, WeaponParts parts, float bare)
    {
        if ((parts & (WeaponParts.Worn | WeaponParts.Battered | WeaponParts.Bloodied)) == 0)
        {
            return;
        }

        float scale = f.Scale;
        float g = f.Girth;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        void Dot(float s, float p, float r, Color color)
            => b.Capsule(P(s, p), P(s, p), r * scale, r * scale, (t, w) => color);
        Color rust = new(0.42f, 0.24f, 0.14f);
        if ((parts & WeaponParts.Worn) != 0)
        {
            Dot(bare - 1.3f, 1.5f * g, 0.9f, rust);
            Dot(bare - 3.6f, -1.5f * g, 0.85f, rust.Darkened(0.2f));
            Dot(bare - 6f, 1.3f * g, 0.75f, rust);
        }

        if ((parts & WeaponParts.Battered) != 0)
        {
            // A jagged crack with a pale split edge beside it, and a bite out of the head.
            Color dark = new(0.07f, 0.05f, 0.04f);
            Color split = new(0.95f, 0.9f, 0.78f);
            b.Capsule(P(bare - 8f, -1.1f * g), P(bare - 5f, 0.9f * g), 0.6f * scale, 0.6f * scale, (t, w) => dark);
            b.Capsule(P(bare - 5f, 0.9f * g), P(bare - 1.8f, -0.4f * g), 0.6f * scale, 0.5f * scale, (t, w) => dark);
            b.Capsule(P(bare - 7.2f, -0.1f * g), P(bare - 5.2f, 1.9f * g), 0.35f * scale, 0.35f * scale, (t, w) => split);
            Dot(bare - 0.6f, -1.5f * g, 1.3f, dark);
        }

        if ((parts & WeaponParts.Bloodied) != 0)
        {
            Color blood = new(0.5f, 0.05f, 0.05f);
            b.Capsule(P(bare - 6f), P(bare - 0.4f), 1f * scale * g, 0.8f * scale * g, (t, w) => w > 0.3f ? blood.Darkened(0.25f) : blood);
            Dot(bare - 7.3f, 1f * g, 0.5f, blood);
            Dot(bare - 8.4f, -0.9f * g, 0.4f, blood.Darkened(0.2f));
        }
    }

    /// <summary>Paints what the bench mods add to a melee weapon: a whetted edge, a lead weight, riveted straps and studs through the grip.</summary>
    private static void DecorateMods(FigureBuffer b, Frame f, WeaponParts parts, float bare, float grip)
    {
        float scale = f.Scale;
        float g = f.Girth;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        Color strap = new(0.78f, 0.8f, 0.84f);
        if ((parts & WeaponParts.Sharpened) != 0)
        {
            b.Capsule(P(bare * 0.42f, 0.1f), P(bare - 0.8f, 0.1f), 0.38f * scale, 0.3f * scale, (t, w) => new Color(0.96f, 0.98f, 1f), false, true);
            b.Capsule(P(bare * 0.42f, -0.6f), P(bare * 0.5f, -0.6f), 0.25f * scale, 0.25f * scale, (t, w) => new Color(0.4f, 0.42f, 0.48f), true, true);
        }

        if ((parts & WeaponParts.Weighted) != 0)
        {
            b.Capsule(P(bare - 6.4f), P(bare - 3.2f), 2.1f * scale * g, 2.1f * scale * g, (t, w) => w < -0.3f ? new Color(0.5f, 0.52f, 0.58f) : w > 0.35f ? new Color(0.16f, 0.17f, 0.2f) : new Color(0.3f, 0.32f, 0.36f), true, false);
            b.Capsule(P(bare - 6.6f), P(bare - 6.6f), 2.3f * scale * g, 2.3f * scale * g, (t, w) => new Color(0.18f, 0.16f, 0.15f), false, false);
        }

        if ((parts & WeaponParts.Reinforced) != 0)
        {
            foreach (float s in new[] { -1.6f, bare * 0.5f, bare - 1.4f })
            {
                b.Capsule(P(s - 0.5f), P(s + 0.5f), (grip + 0.5f) * scale * g, (grip + 0.5f) * scale * g, (t, w) => w > 0.3f ? strap.Darkened(0.28f) : strap, true, false);
                b.Capsule(P(s, -grip - 0.4f), P(s, -grip - 0.4f), 0.32f * scale, 0.32f * scale, (t, w) => new Color(0.2f, 0.2f, 0.24f));
            }
        }

        if ((parts & WeaponParts.GripStuds) != 0)
        {
            for (int i = 0; i < 3; i++)
            {
                float s = -3.6f + (i * 1.5f);
                float side = i % 2 == 0 ? -1f : 1f;
                b.Capsule(P(s, side * grip), P(s + 0.3f, side * (grip + 1.9f)), 0.5f * scale, 0.28f * scale, (t, w) => t > 0.55f ? steel.Lightened(0.4f) : darkSteel, false, true);
            }
        }
    }

    private static void DecorateNamed(FigureBuffer b, FigureWeapon weapon, Frame f, WeaponLook look, string id)
    {
        float scale = f.Scale;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        float baseTip = Extent(weapon, null).Tip;
        float tip = baseTip * look.Length;
        switch (id)
        {
            case "stationaxe":
                b.Capsule(P(0.2f), P(4.4f), 1.35f * scale, 1.35f * scale, (t, w) => (int)(t * 6f) % 2 == 1 ? new Color(0.3f, 0.24f, 0.08f) : new Color(0.92f, 0.78f, 0.22f), false, false);
                break;
            case "nailbat":
                for (int i = 0; i < 5; i++)
                {
                    float s = -2.2f + (i * 1.1f);
                    b.Capsule(P(s, -0.4f), P(s + 0.3f, 0.4f), 0.2f * scale, 0.2f * scale, (t, w) => new Color(0.1f, 0.05f, 0.03f), true, true);
                }

                break;
            case "odessacleaver":
                b.Capsule(P(-4.2f), P(-4.2f), 1.1f * scale, 1.1f * scale, (t, w) => w > 0.3f ? new Color(0.5f, 0.5f, 0.55f) : new Color(0.24f, 0.2f, 0.18f));
                b.Capsule(P(6f, 3.7f), P(11f, 3.7f), 0.35f * scale, 0.35f * scale, (t, w) => new Color(0.97f, 0.97f, 1f), true, true);
                break;
            case "ferrymanhook":
                b.Capsule(P(baseTip), P(baseTip + 1.8f, 1.8f), 0.9f * scale, 0.9f * scale, (t, w) => brass, false, true);
                b.Capsule(P(baseTip + 1.8f, 1.8f), P(baseTip - 0.8f, 3.6f), 0.9f * scale, 0.6f * scale, (t, w) => brass.Lightened(0.15f), false, true);
                break;
            case "governorsabre":
                b.Capsule(P(0.6f, -0.9f), P(-2.4f, -3.8f), 0.3f * scale, 0.3f * scale, (t, w) => new Color(0.78f, 0.14f, 0.14f), true, true);
                b.Capsule(P(-2.8f, -4.1f), P(-3.3f, -5.2f), 0.7f * scale, 0.45f * scale, (t, w) => brass, true, true);
                break;
            case "bullsledge":
                b.Capsule(P(-4f), P(-0.6f), 1.5f * scale, 1.5f * scale, (t, w) => (int)(t * 6f) % 2 == 0 ? new Color(0.2f, 0.12f, 0.08f) : new Color(0.32f, 0.2f, 0.12f), false, false);
                b.Capsule(P(-2.2f), P(-1.4f), 1.7f * scale, 1.7f * scale, (t, w) => brass, false, false);
                break;
            case "sergeantknife":
                b.Capsule(P(0.8f, 2.6f), P(-3.2f, 3.9f), 0.7f * scale, 0.7f * scale, (t, w) => darkSteel.Lightened(0.1f), true, true);
                b.Capsule(P(-3.2f, 3.9f), P(-3.5f, 1.1f), 0.7f * scale, 0.7f * scale, (t, w) => darkSteel, true, true);
                break;
            case "wardenhalberd":
                b.LocalPolygon(f.Grip, f.Angle, scale, [new Vector2(tip - 1f, -1.4f), new Vector2(tip + 5f, 0f), new Vector2(tip - 1f, 1.4f)], (s, p) => p < -0.2f ? steel.Lightened(0.4f) : steel);
                b.Capsule(P(baseTip - 6f, -4f), P(baseTip - 6f, 4f), 0.5f * scale, 0.5f * scale, (t, w) => darkSteel, true, true);
                break;
            case "revenantblade":
                for (int i = 0; i < 3; i++)
                {
                    float s = 6f + (i * 3.8f);
                    b.Capsule(P(s, 3f), P(s + 0.4f, 2.1f), 0.35f * scale, 0.35f * scale, (t, w) => new Color(0.12f, 0.13f, 0.16f), true, true);
                }

                break;
            default:
                break;
        }
    }

    /// <summary>The frame of one painted weapon: the grip, the direction it points and how it is stretched.</summary>
    private readonly record struct Frame(Vector2 Grip, float Angle, float Scale, float Length, float Girth)
    {
        public Vector2 Axis => new(MathF.Cos(Angle), MathF.Sin(Angle));

        public Vector2 Perp => new(-MathF.Sin(Angle), MathF.Cos(Angle));

        /// <summary>Stretches only the part of the weapon beyond the grip, so the handle keeps its size.</summary>
        public float Stretch(float s) => s > 0f ? s * Length : s;

        public Vector2 P(float s, float p = 0f) => Grip + (((Axis * Stretch(s)) + (Perp * (p * Girth))) * Scale);

        public void Poly(FigureBuffer b, Func<float, float, Color> paint, params (float S, float P)[] pts)
        {
            float length = Length;
            float girth = Girth;
            b.LocalPolygon(Grip, Angle, Scale, pts.Select(q => new Vector2(q.S > 0f ? q.S * length : q.S, q.P * girth)).ToArray(), (s, p) => paint(s > 0f ? s / length : s, p / girth));
        }
    }
}
