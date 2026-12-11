namespace Markwardt.ZombieSurvival;

/// <summary>The clothes, gear and bodies of the zombies of the later districts: stalker, soldier, drowned, hive mother, swimmer, grinder, revenant and warden.</summary>
internal sealed partial class FigureRenderer
{
    private static readonly Color olive = new(0.3f, 0.35f, 0.2f);
    private static readonly Color steel = new(0.46f, 0.5f, 0.56f);
    private static readonly Color iron = new(0.26f, 0.26f, 0.3f);
    private static readonly Color gold = new(0.86f, 0.68f, 0.26f);
    private static readonly Color rust = new(0.52f, 0.3f, 0.18f);

    private bool Added => look.Kind >= FigureKind.Stalker;

    private static (float SleeveN, float SleeveF, float LegN, float LegF, float Hem, bool Barefoot) DistrictCut(FigureKind kind)
        => kind switch
        {
            FigureKind.Stalker => (0.1f, 0.3f, 1.2f, 1.0f, 0.1f, true),
            FigureKind.Soldier => (2.2f, 2.2f, 2.4f, 2.4f, 0.1f, false),
            FigureKind.Drowned => (0.5f, 0.3f, 1.2f, 1.4f, 0.5f, true),
            FigureKind.HiveMother => (0f, 0f, 0.4f, 0.4f, 0.1f, true),
            FigureKind.Swimmer => (0f, 0f, 1.1f, 1.0f, 0.1f, true),
            FigureKind.Grinder => (0.3f, 0.2f, 1.7f, 1.7f, 0.1f, false),
            FigureKind.Revenant => (1.6f, 1.6f, 2.4f, 2.4f, 0.1f, false),
            _ => (2.4f, 2.4f, 2.4f, 2.4f, 0.1f, false),
        };

    private static Color DistrictEye(FigureKind kind, Color rolled)
        => kind switch
        {
            FigureKind.Stalker => new Color(0.97f, 0.97f, 0.72f),
            FigureKind.Soldier => new Color(1f, 0.28f, 0.18f),
            FigureKind.Drowned => new Color(0.82f, 0.95f, 1f),
            FigureKind.HiveMother => new Color(0.95f, 0.95f, 0.3f),
            FigureKind.Swimmer => new Color(1f, 0.85f, 0.15f),
            FigureKind.Grinder => new Color(1f, 0.55f, 0.1f),
            FigureKind.Revenant => new Color(0.5f, 0.85f, 1f),
            FigureKind.Warden => new Color(1f, 0.6f, 0.15f),
            _ => rolled,
        };

    private static Color DistrictShoes(FigureKind kind, Color rolled)
        => kind switch
        {
            FigureKind.Soldier => new Color(0.1f, 0.1f, 0.08f),
            FigureKind.Grinder => new Color(0.2f, 0.17f, 0.15f),
            FigureKind.Revenant => new Color(0.3f, 0.33f, 0.38f),
            FigureKind.Warden => new Color(0.15f, 0.14f, 0.17f),
            _ => rolled,
        };

    private float Noise(int salt, float a, float b)
        => FigureMath.Hash(seed + salt, (int)MathF.Floor(a) + 40, (int)MathF.Floor(b) + 40);

    private Color DistrictTorso(float t, float w, float len)
    {
        float rad = t < 0.42f ? FigureMath.Lerp(spec.PelvisR, spec.Waist, t / 0.42f) : FigureMath.Lerp(spec.Waist, spec.ChestR, (t - 0.42f) / 0.58f);
        Color result = look.Kind switch
        {
            FigureKind.Stalker => StalkerTorso(t, w, len),
            FigureKind.Soldier => SoldierTorso(t, w, len),
            FigureKind.Drowned => DrownedTorso(t, w, len),
            FigureKind.HiveMother => HiveTorso(t, w, len),
            FigureKind.Swimmer => SwimmerTorso(t, w, len),
            FigureKind.Grinder => GrinderTorso(t, w, len),
            FigureKind.Revenant => RevenantTorso(t, w, len),
            _ => WardenTorso(t, w, len),
        };
        if (look.Kind is FigureKind.Drowned or FigureKind.HiveMother)
        {
            result = Decals(result, torsoBlobs, seed + 1, t, w, len, rad, skin);
        }

        return result;
    }

    private Color StalkerTorso(float t, float w, float len)
    {
        if (t < 0.13f)
        {
            return pants;
        }

        bool rag = t < 0.4f + (Noise(3, w * 5f, 2f) * 0.2f);
        if (rag)
        {
            return t < 0.2f ? belt.Shadowed(0.3f) : shirt;
        }

        bool rib = w > -0.3f && (int)MathF.Floor(t * len * 0.75f) % 3 == 0 && t < 0.88f;
        return rib ? new Color(0.5f, 0.52f, 0.62f) : skin;
    }

    private Color SoldierTorso(float t, float w, float len)
    {
        if (t < 0.13f)
        {
            return pants;
        }

        if (t < 0.2f)
        {
            bool buckle = w > 0.5f && w < 0.9f;
            return buckle ? new Color(0.7f, 0.6f, 0.3f) : new Color(0.18f, 0.15f, 0.1f);
        }

        if (t > 0.92f)
        {
            return shirt.Shadowed(0.2f);
        }

        float blotch = Noise(4, t * len * 0.45f, w * 4f);
        Color camo = blotch > 0.66f ? new Color(0.22f, 0.25f, 0.14f) : blotch < 0.3f ? new Color(0.42f, 0.38f, 0.24f) : shirt;
        bool pouch = t < 0.5f && w > 0.08f && (int)MathF.Floor(w * 5f) % 2 == 0;
        bool plate = t > 0.5f && t < 0.88f && w > 0.05f && w < 0.98f;
        bool strap = w < 0.05f && w > -0.2f;
        if (plate)
        {
            bool rivet = ((int)MathF.Floor(t * len) % 4 == 0) && ((int)MathF.Floor(w * 6f) % 3 == 0);
            return rivet ? new Color(0.62f, 0.58f, 0.4f) : t > 0.8f ? new Color(0.46f, 0.43f, 0.3f) : new Color(0.38f, 0.37f, 0.26f);
        }

        if (pouch)
        {
            return (int)MathF.Floor(t * len) % 3 == 0 ? new Color(0.14f, 0.16f, 0.1f) : new Color(0.26f, 0.28f, 0.18f);
        }

        return strap ? camo.Shadowed(0.3f) : camo;
    }

    private Color DrownedTorso(float t, float w, float len)
    {
        if (t < 0.13f)
        {
            return pants;
        }

        float ragged = (Noise(5, w * 5f, 3f) - 0.3f) * 0.14f;
        if (t < 0.58f + ragged)
        {
            bool vein = w > -0.2f && (((int)MathF.Floor(t * len * 0.8f) + (int)MathF.Floor(w * 6f)) % 5 == 0);
            bool barnacle = Noise(6, t * len * 0.8f, w * 6f) > 0.9f;
            if (barnacle)
            {
                return new Color(0.88f, 0.9f, 0.8f);
            }

            if (vein)
            {
                return new Color(0.36f, 0.5f, 0.66f);
            }

            return w > 0.1f ? skin.Lightened(0.08f) : skin;
        }

        bool strand = (int)MathF.Floor(w * 7f) % 3 == 0;
        return strand ? shirt.Shadowed(0.25f) : shirt;
    }

    private Color HiveTorso(float t, float w, float len)
    {
        if (t < 0.1f)
        {
            return pants;
        }

        float vein = Noise(7, t * len * 0.6f, w * 5f);
        Color flesh = vein > 0.8f ? new Color(0.42f, 0.18f, 0.34f) : vein < 0.2f ? skin.Lightened(0.1f) : skin;
        bool stripe = (int)MathF.Floor((t * len) + (w * 3f)) % 6 == 0;
        return stripe ? flesh.Shadowed(0.18f) : flesh;
    }

    private Color SwimmerTorso(float t, float w, float len)
    {
        if (t < 0.13f)
        {
            return pants;
        }

        bool gill = t > 0.62f && t < 0.9f && w > 0.1f && w < 0.7f && (int)MathF.Floor(t * len * 0.9f) % 2 == 0;
        if (gill)
        {
            return skin.Shadowed(0.5f);
        }

        bool scale = ((int)MathF.Floor(t * len * 0.8f) + (int)MathF.Floor(w * 5f)) % 2 == 0;
        Color belly = w > 0.35f ? new Color(0.62f, 0.78f, 0.62f) : w < -0.35f ? skin.Shadowed(0.25f) : skin;
        return scale ? belly : belly.Shadowed(0.1f);
    }

    private Color GrinderTorso(float t, float w, float len)
    {
        if (t < 0.13f)
        {
            return pants;
        }

        if (t < 0.22f)
        {
            bool cog = w > 0.3f && w < 0.8f;
            return cog ? gold.Shadowed(0.2f) : new Color(0.14f, 0.12f, 0.11f);
        }

        bool plate = t > 0.28f && t < 0.74f && w > 0.05f && w < 1.0f;
        if (plate)
        {
            bool rivet = ((int)MathF.Floor(t * len) % 5 == 0) && ((int)MathF.Floor(w * 6f) % 3 == 0);
            bool seam = (int)MathF.Floor(t * len) % 6 == 0;
            return rivet ? rust.Lightened(0.35f) : seam ? new Color(0.22f, 0.2f, 0.2f) : t > 0.6f ? new Color(0.46f, 0.43f, 0.42f) : new Color(0.36f, 0.34f, 0.34f);
        }

        bool chain = Math.Abs((t * len * 0.7f) - (w * 6f) - 6f) < 0.9f && t > 0.4f;
        if (chain)
        {
            return new Color(0.62f, 0.64f, 0.66f);
        }

        bool scar = Noise(8, t * len * 0.6f, w * 4f) > 0.88f;
        return scar ? SkinShadow(0.3f) : t > 0.8f && w < 0.3f ? shirt : skin;
    }

    private Color RevenantTorso(float t, float w, float len)
    {
        if (t < 0.13f)
        {
            return pants;
        }

        if (t < 0.2f)
        {
            return new Color(0.2f, 0.22f, 0.28f);
        }

        bool plate = t > 0.52f && t < 0.9f && w > -0.05f && w < 1.0f;
        if (plate)
        {
            bool dent = Noise(9, t * len * 0.7f, w * 5f) > 0.86f;
            bool edge = t > 0.86f || w > 0.9f;
            return dent ? steel.Shadowed(0.35f) : edge ? steel.Lightened(0.18f) : t > 0.74f ? steel.Lightened(0.05f) : steel;
        }

        bool rib = t > 0.2f && (int)MathF.Floor(t * len * 0.8f) % 3 == 0;
        bool spine = w < -0.7f && (int)MathF.Floor(t * len) % 2 == 0;
        if (rib || spine)
        {
            return new Color(0.2f, 0.18f, 0.2f);
        }

        return skin;
    }

    private Color WardenTorso(float t, float w, float len)
    {
        if (t < 0.13f)
        {
            return pants;
        }

        if (t < 0.22f)
        {
            return w > 0.35f && w < 0.75f ? gold : new Color(0.12f, 0.11f, 0.13f);
        }

        bool tabard = t < 0.82f && w > 0.18f && w < 0.66f;
        if (tabard)
        {
            bool emblem = t > 0.46f && t < 0.62f && w > 0.32f && w < 0.52f;
            return emblem ? gold : shirt;
        }

        bool trim = t > 0.9f || (int)MathF.Floor(t * len) % 7 == 0 && t > 0.24f;
        bool rivet = ((int)MathF.Floor(t * len) % 4 == 0) && ((int)MathF.Floor(w * 6f) % 3 == 0);
        Color plate = t > 0.7f ? iron.Lightened(0.1f) : iron;
        return trim ? gold.Shadowed(0.2f) : rivet ? plate.Lightened(0.3f) : plate;
    }

    /// <summary>Paints things worn on the back or hung behind the body: packs, cloaks, fins, sacs and saws.</summary>
    private void DrawBackGear(FigureBuffer b, FigureLayout l)
    {
        Vector2 up = (l.ChestTop - l.Hip).Normalized();
        Vector2 front = new(-up.Y, up.X);
        Vector2 back = -front;
        Vector2 At(float t, float off) => l.Hip.Lerp(l.ChestTop, t) + (back * off);
        b.Begin();
        switch (look.Kind)
        {
            case FigureKind.Survivor when look.Pack >= 3:
                DrawSpecialPack(b, l, At);
                break;
            case FigureKind.Walker or FigureKind.Runner or FigureKind.Brute or FigureKind.Crawler when look.Pack > 0 && look.Outfit != 0:
                Color zpack = look.Pants.Mixed(new Color(0.45f, 0.38f, 0.26f), 0.5f).Mixed(dirt, 0.25f);
                b.Capsule(At(0.25f, spec.PelvisR + 1.2f), At(0.88f, spec.ChestR + 1.4f), 3.6f, 3.3f, (t, w) => w > 0.55f ? zpack.Lightened(0.12f) : t > 0.78f ? zpack.Shadowed(0.25f) : zpack);
                b.Capsule(At(0.95f, spec.ChestR + 1.2f), At(0.55f, spec.ChestR + 0.4f), 0.9f, 0.9f, (t, w) => zpack.Shadowed(0.4f));
                break;
            case FigureKind.Survivor when look.Pack > 0:
                Color pack = look.Pack == 1 ? look.Pants.Mixed(new Color(0.45f, 0.38f, 0.26f), 0.5f) : new Color(0.5f, 0.38f, 0.24f);
                bool bag = look.Pack == 1;
                b.Capsule(At(bag ? 0.25f : 0.4f, spec.PelvisR + 1.2f), At(bag ? 0.88f : 0.8f, spec.ChestR + 1.4f), bag ? 3.6f : 2.6f, bag ? 3.3f : 2.6f, (t, w) => w > 0.55f ? pack.Lightened(0.12f) : t > 0.78f ? pack.Shadowed(0.25f) : pack);
                b.Capsule(At(0.95f, spec.ChestR + 1.2f), At(0.55f, spec.ChestR + 0.4f), 0.9f, 0.9f, (t, w) => pack.Shadowed(0.4f));
                break;
            case FigureKind.Soldier:
                b.Capsule(At(0.3f, spec.PelvisR + 1.4f), At(0.85f, spec.ChestR + 1.6f), 3.4f, 3.2f, (t, w) => w > 0.55f ? olive.Lightened(0.1f) : t > 0.82f ? new Color(0.5f, 0.42f, 0.28f) : olive.Shadowed(0.15f));
                b.Capsule(At(0.95f, spec.ChestR + 1.6f), At(0.95f, spec.ChestR + 5.6f), 1.5f, 1.5f, (t, w) => new Color(0.5f, 0.44f, 0.3f));
                break;
            case FigureKind.HiveMother:
                for (int i = 0; i < 5; i++)
                {
                    float t = 0.15f + (i * 0.18f);
                    float r = 3.4f + ((i * 7 % 3) * 0.9f);
                    Vector2 c = At(t, spec.WaistR + 1.2f - (i % 2 * 2f));
                    b.Ellipse(c.X, c.Y, r, r * 1.1f, (u, v) => u * u + v * v < 0.12f ? new Color(0.95f, 0.95f, 0.4f) : v < -0.2f ? new Color(0.82f, 0.55f, 0.65f) : new Color(0.62f, 0.34f, 0.5f));
                }

                break;
            case FigureKind.Swimmer:
                Vector2[] fin = [At(0.25f, spec.PelvisR), At(0.95f, spec.ChestR + 5.2f), At(0.72f, spec.ChestR + 0.8f), At(0.5f, spec.Waist + 3.4f), At(0.45f, spec.Waist)];
                b.Polygon(fin, (x, y) => ((x + y) & 1) == 0 ? new Color(0.14f, 0.36f, 0.4f) : new Color(0.3f, 0.66f, 0.58f));
                break;
            case FigureKind.Grinder:
                Vector2 hub = At(0.62f, spec.ChestR + 3.6f);
                b.Ellipse(hub.X, hub.Y, 8f, 8f, (u, v) =>
                {
                    float d = MathF.Sqrt((u * u) + (v * v));
                    float a = MathF.Atan2(v, u);
                    if (d < 0.22f)
                    {
                        return new Color(0.2f, 0.18f, 0.18f);
                    }

                    if (d > 0.82f && MathF.Sin(a * 9f) > 0.1f)
                    {
                        return new Color(0.3f, 0.28f, 0.28f);
                    }

                    return d > 0.82f ? new Color(0.78f, 0.8f, 0.82f) : MathF.Abs(MathF.Sin(a * 3f)) > 0.88f ? new Color(0.3f, 0.3f, 0.32f) : new Color(0.55f, 0.57f, 0.6f);
                });
                break;
            case FigureKind.Revenant:
                DrawCape(b, l, new Color(0.16f, 0.14f, 0.22f), new Color(0.3f, 0.26f, 0.38f), 0.5f);
                break;
            case FigureKind.Warden:
                DrawCape(b, l, new Color(0.38f, 0.07f, 0.1f), gold.Shadowed(0.3f), 0.45f);
                break;
        }

        b.End(0.3f);
    }

    private void DrawCape(FigureBuffer b, FigureLayout l, Color cloth, Color edge, float drop)
    {
        Vector2 up = (l.ChestTop - l.Hip).Normalized();
        Vector2 back = new(up.Y, -up.X);
        Vector2 top = l.Shoulder + (back * 1.5f);
        Vector2 hem = l.Hip + (back * (spec.PelvisR + 3.5f)) + (new Vector2(0f, 1f) * spec.Leg * drop);
        Vector2[] shape = [top + (up * 1.5f), top + (back * 2.5f) - (up * 2.5f), hem + (back * 2.5f), hem - (back * 2.8f) + new Vector2(2f, 0f), l.Hip - (up * 1f)];
        b.Polygon(shape, (x, y) =>
        {
            float ragged = FigureMath.Hash(seed + 31, x, 3);
            float hemY = hem.Y + (ragged * 3f);
            if (y > hemY)
            {
                return default;
            }

            bool trim = y > hemY - 2f;
            bool fold = (x + (y / 4)) % 4 == 0;
            return trim ? edge : fold ? cloth.Shadowed(0.2f) : cloth;
        });
    }

    /// <summary>Paints armor on the shoulders and extras that grow from them.</summary>
    private void DistrictShoulders(FigureBuffer b, FigureLayout l)
    {
        Vector2 s = l.Shoulder;
        switch (look.Kind)
        {
            case FigureKind.Soldier:
                b.Capsule(s, s + new Vector2(0.5f, 0.5f), 3.3f, 3.3f, (t, w) => w < -0.3f ? olive.Shadowed(0.3f) : w > 0.4f ? olive.Lightened(0.14f) : olive);
                break;
            case FigureKind.Revenant:
                b.Capsule(s, s + new Vector2(0.5f, 0.5f), 3.4f, 3.4f, (t, w) => w < -0.3f ? steel.Shadowed(0.35f) : w > 0.4f ? steel.Lightened(0.22f) : steel);
                b.Stamp(s + new Vector2(2f, -3f), steel.Lightened(0.3f));
                break;
            case FigureKind.Warden:
                b.Capsule(s, s + new Vector2(0.5f, 0.5f), 5.6f, 5.6f, (t, w) => w < -0.5f ? iron.Shadowed(0.3f) : w > 0.6f ? gold : w > 0.1f ? iron.Lightened(0.14f) : iron);
                b.Polygon([s + new Vector2(-1f, -5f), s + new Vector2(1.5f, -9f), s + new Vector2(3.5f, -4f)], (x, y) => iron.Lightened(0.25f));
                break;
            case FigureKind.Grinder:
                b.Capsule(s, s + new Vector2(0.5f, 0.5f), 5.0f, 5.0f, (t, w) => w < -0.4f ? rust.Shadowed(0.4f) : w > 0.5f ? rust.Lightened(0.3f) : rust);
                b.Polygon([s + new Vector2(0f, -4f), s + new Vector2(1f, -8.5f), s + new Vector2(3f, -3.5f)], (x, y) => new Color(0.7f, 0.72f, 0.74f));
                b.Polygon([s + new Vector2(-3f, -3f), s + new Vector2(-4.5f, -7f), s + new Vector2(-1f, -3.5f)], (x, y) => new Color(0.6f, 0.62f, 0.64f));
                break;
            case FigureKind.HiveMother:
                b.Ellipse(s.X + 1f, s.Y - 2f, 4.4f, 4f, (u, v) => u * u + v * v < 0.2f ? boilPus : boilGreen);
                break;
            case FigureKind.Drowned:
                for (int i = 0; i < 4; i++)
                {
                    b.Line(s + new Vector2(-3f + i, -1f), s + new Vector2(-4f + (i * 1.5f), 7f + i), i % 2 == 0 ? new Color(0.1f, 0.28f, 0.18f) : new Color(0.18f, 0.4f, 0.26f));
                }

                break;
        }
    }

    /// <summary>Paints the greaves and knee pads of the armored kinds.</summary>
    private void DistrictLeg(FigureBuffer b, bool near, Vector2 knee, Vector2 ankle)
    {
        switch (look.Kind)
        {
            case FigureKind.Soldier:
                b.Capsule(knee, knee.Lerp(ankle, 0.3f), spec.ShinR * 1.35f, spec.ShinR * 1.25f, (t, w) => Dim(near, new Color(0.46f, 0.42f, 0.3f)));
                break;
            case FigureKind.Revenant:
                b.Capsule(knee, knee.Lerp(ankle, 0.6f), spec.ShinR * 1.3f, spec.ShinR * 1.1f, (t, w) => Dim(near, w > 0.4f ? steel.Shadowed(0.25f) : t < 0.2f ? steel.Lightened(0.2f) : steel));
                break;
            case FigureKind.Warden:
                b.Capsule(knee, knee.Lerp(ankle, 0.7f), spec.ShinR * 1.35f, spec.ShinR * 1.2f, (t, w) => Dim(near, t < 0.14f ? gold : w > 0.4f ? iron.Shadowed(0.25f) : iron));
                break;
            case FigureKind.Grinder:
                b.Capsule(knee, knee.Lerp(ankle, 0.35f), spec.ShinR * 1.3f, spec.ShinR * 1.2f, (t, w) => Dim(near, w > 0.4f ? rust.Shadowed(0.3f) : rust));
                break;
        }
    }

    /// <summary>Paints the things worn or held in front: a lantern, tendrils, drips and webbed fingers.</summary>
    private void DrawHeld(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        switch (look.Kind)
        {
            case FigureKind.Warden:
                DrawLantern(b, l.HandN);
                break;
            case FigureKind.HiveMother:
                b.Begin();
                for (int i = 0; i < 3; i++)
                {
                    float sway = MathF.Sin((pose.Breath * 2f) + i) * 1.2f;
                    Vector2 root = l.Shoulder + new Vector2(-2f + i, 1f);
                    Vector2 tip = root + new Vector2(5f + (i * 3f), -8f - (i * 2f) + sway);
                    b.Capsule(root, tip, 1.6f, 0.6f, (t, w) => skin.Lightened(0.1f).Mixed(boilPus, t * 0.3f));
                    b.Stamp(tip, boilPus);
                }

                b.End(0.25f);
                break;
            case FigureKind.Drowned:
                foreach (Vector2 hand in new[] { l.HandN, l.HandF })
                {
                    for (int i = 0; i < 2; i++)
                    {
                        b.Stamp(Grounded(hand + new Vector2(i - 0.5f, 3f + (i * 3f)), 1f), new Color(0.65f, 0.85f, 1f));
                    }
                }

                break;
            case FigureKind.Swimmer:
                foreach ((Vector2 hand, Vector2 elbow) in new[] { (l.HandN, l.ElbowN), (l.HandF, l.ElbowF) })
                {
                    Vector2 dir = (hand - elbow).Normalized();
                    b.Polygon([hand, hand + (dir.Rotated(-0.7f) * 4.4f), hand + (dir.Rotated(0f) * 5.2f), hand + (dir.Rotated(0.7f) * 4.4f)], (x, y) => new Color(0.4f, 0.76f, 0.66f));
                }

                break;
        }
    }

    private void DrawLantern(FigureBuffer b, Vector2 hand)
    {
        // A lantern whose carrier is down rests on the ground rather than hanging through it.
        Vector2 top = Grounded(hand + new Vector2(0.5f, 3f), 8f);
        b.Begin();
        b.Line(hand, top, new Color(0.5f, 0.5f, 0.52f));
        Vector2 box = top + new Vector2(0f, 1f);
        b.Polygon([box + new Vector2(-2.6f, 0f), box + new Vector2(2.6f, 0f), box + new Vector2(3f, 6.4f), box + new Vector2(-3f, 6.4f)], (x, y) =>
        {
            bool frame = x <= (int)MathF.Floor(box.X - 2.6f) || x >= (int)MathF.Floor(box.X + 2.4f) || y >= (int)MathF.Floor(box.Y + 5.4f) || y <= (int)MathF.Floor(box.Y + 0.4f);
            return frame ? new Color(0.14f, 0.13f, 0.12f) : y > (int)MathF.Floor(box.Y + 3f) ? new Color(1f, 0.95f, 0.55f) : new Color(1f, 0.78f, 0.3f);
        });
        b.End(0.1f);
        for (int dy = -2; dy <= 2; dy++)
        {
            for (int dx = -3; dx <= 3; dx++)
            {
                if ((dx * dx) + (dy * dy) > 7 || (dx + dy) % 2 != 0 || b.Solid((int)box.X + dx, (int)box.Y + 3 + dy))
                {
                    continue;
                }

                b.Put((int)box.X + dx, (int)box.Y + 3 + dy, new Color(1f, 0.82f, 0.4f, 1f));
            }
        }
    }

    /// <summary>Paints what sits on the head: an army helmet, a skull, a horned helm, seaweed and spines.</summary>
    private void DrawDistrictHead(FigureBuffer b, float tilt, Vector2 c, float hs)
    {
        float cosT = MathF.Cos(tilt);
        float sinT = MathF.Sin(tilt);
        Vector2 lightLocal = FigureBuffer.Light.Rotated(-tilt);
        int rr = (int)MathF.Ceiling((spec.HeadRy + 10f) * hs);
        Vector2 W(float u, float v) => c + new Vector2(u * hs, v * hs).Rotated(tilt);
        void Layer(float contour, Func<float, float, Color?> paint)
        {
            b.Begin();
            for (int y = (int)c.Y - rr; y <= (int)c.Y + rr; y++)
            {
                for (int x = (int)c.X - rr; x <= (int)c.X + rr; x++)
                {
                    float px = x + 0.5f - c.X;
                    float py = y + 0.5f - c.Y;
                    float u = ((px * cosT) + (py * sinT)) / hs;
                    float v = ((-px * sinT) + (py * cosT)) / hs;
                    if (paint(u, v) is not Color color)
                    {
                        continue;
                    }

                    Vector2 n = new((u + 0.3f) / 6f, (v + 0.7f) / 6f);
                    float len = n.Length();
                    float s = len < 0.01f ? 0.3f : n.Dot(lightLocal) / len * MathF.Min(1f, len * 1.4f);
                    b.Put(x, y, FigureBuffer.Tone(color, FigureBuffer.Level(s)));
                }
            }

            b.End(contour);
        }

        switch (look.Kind)
        {
            case FigureKind.Soldier:
                Layer(0.3f, (u, v) =>
                {
                    bool shell = Sq((u + 0.3f) / 6.1f) + Sq((v + 0.7f) / 5.9f) <= 1f && v < (u > 0.5f ? -1.7f : 2.4f);
                    bool brim = u > 0.5f && u < 6.8f && v > -2.9f && v < -1.5f;
                    if (!shell && !brim)
                    {
                        return null;
                    }

                    if (brim)
                    {
                        return olive.Shadowed(0.3f);
                    }

                    bool band = v > -3.2f && v < -2.2f;
                    bool net = Noise(12, u * 1.1f, v * 1.1f) > 0.78f;
                    return band ? new Color(0.45f, 0.4f, 0.26f) : net ? olive.Shadowed(0.35f) : olive.Lightened(v < -3.6f ? 0.1f : 0f);
                });
                Layer(0f, (u, v) => v > 2.3f && v < 5.8f && Math.Abs(u - (0.3f + ((v - 2.3f) * 0.55f))) < 0.45f ? new Color(0.46f, 0.38f, 0.26f) : null);
                break;
            case FigureKind.Revenant:
                Layer(0.3f, (u, v) =>
                {
                    bool socketL = Sq((u - 2.0f) / 1.7f) + Sq((v + 0.1f) / 1.9f) <= 1f;
                    bool socketB = Sq((u + 0.4f) / 0.9f) + Sq((v - 0.1f) / 1.6f) <= 1f && u < -0.2f;
                    bool nose = Sq((u - 4.2f) / 1.0f) + Sq((v - 1.4f) / 1.2f) <= 1f;
                    bool teeth = u > 0.6f && u < 4.4f && v > 2.4f && v < 3.5f;
                    bool helm = Sq((u + 0.4f) / 5.4f) + Sq((v + 0.9f) / 5.3f) <= 1f && v < -1.6f;
                    if (helm)
                    {
                        return Math.Abs(u - 0.6f) < 0.5f ? steel.Lightened(0.28f) : v > -2.6f ? steel.Shadowed(0.2f) : steel;
                    }

                    if (socketL || socketB)
                    {
                        return new Color(0.05f, 0.05f, 0.09f);
                    }

                    if (nose)
                    {
                        return new Color(0.15f, 0.12f, 0.14f);
                    }

                    if (teeth)
                    {
                        return ((int)MathF.Floor(u * 1.4f) % 2 == 0) ? new Color(0.92f, 0.9f, 0.82f) : new Color(0.3f, 0.26f, 0.26f);
                    }

                    return null;
                });
                b.Stamp(W(2.0f, -0.1f), eyeGlint);
                b.Stamp(W(2.9f, -0.1f), eyeGlint.Shadowed(0.2f));
                break;
            case FigureKind.Warden:
                Layer(0.35f, (u, v) =>
                {
                    bool shell = Sq((u + 0.2f) / 6.3f) + Sq((v + 0.3f) / 6.3f) <= 1f && v < (u > 0.4f ? 2.6f : 4.4f);
                    if (!shell)
                    {
                        bool horn = (u > -3.2f && u < -1.4f && v < -5.6f && v > -8.6f && Math.Abs(u + 2.4f + ((v + 5.6f) * 0.28f)) < 0.9f) || (u > 1.6f && u < 3.8f && v < -5.6f && v > -8.4f && Math.Abs(u - 2.7f + ((v + 5.6f) * 0.26f)) < 0.9f);
                        return horn ? new Color(0.88f, 0.84f, 0.7f) : null;
                    }

                    bool slit = u > 0.9f && u < 5.4f && v > -0.8f && v < 0.6f;
                    bool band = v > -3.4f && v < -2.4f;
                    bool chin = v > 1.9f && u > 0.2f;
                    if (slit)
                    {
                        return new Color(1f, 0.62f, 0.12f);
                    }

                    if (band)
                    {
                        return gold;
                    }

                    return chin ? iron.Shadowed(0.2f) : u > 4.4f ? iron.Lightened(0.14f) : iron;
                });
                break;
            case FigureKind.Grinder:
                Layer(0.3f, (u, v) =>
                {
                    bool plate = u > -0.4f && v > 1.5f && v < 5.8f && Sq((u - 1.6f) / 4.1f) + Sq((v - 2.6f) / 3.9f) <= 1f;
                    if (!plate)
                    {
                        return null;
                    }

                    bool rivet = ((int)MathF.Floor(u) + (int)MathF.Floor(v)) % 3 == 0;
                    return rivet ? new Color(0.78f, 0.74f, 0.7f) : new Color(0.44f, 0.42f, 0.42f);
                });
                break;
            case FigureKind.Drowned:
                Layer(0.1f, (u, v) =>
                {
                    bool strand = u < 1.5f && v < 2f && (((int)MathF.Floor((u + 6f) * 0.9f)) % 3 == 0) && Sq((u + 0.8f) / 6f) + Sq((v + 0.4f) / 6f) <= 1f;
                    bool lank = u < -3.6f && v > 2f && v < 8.5f && u > -5.8f && (int)MathF.Floor(u + (v * 0.4f)) % 2 == 0;
                    return strand || lank ? new Color(0.1f, 0.26f, 0.18f).Lightened(Noise(13, u, v) * 0.15f) : null;
                });
                break;
            case FigureKind.HiveMother:
                Layer(0.2f, (u, v) =>
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float ex = -2.8f + (i * 2.4f);
                        float ey = -5.2f - ((i % 2) * 1.4f);
                        if (Sq(u - ex) + Sq(v - ey) <= 1.9f)
                        {
                            return Sq(u - ex) + Sq(v - ey) < 0.5f ? boilPus : new Color(0.7f, 0.36f, 0.52f);
                        }
                    }

                    return null;
                });
                b.Stamp(W(0.2f, 1.2f), eyeGlint);
                b.Stamp(W(-1.4f, 0.1f), eyeGlint.Shadowed(0.1f));
                b.Stamp(W(3.6f, -2.2f), eyeGlint.Shadowed(0.1f));
                break;
            case FigureKind.Swimmer:
                Layer(0.25f, (u, v) =>
                {
                    float phase = ((u + 4.4f) / 2.2f) % 1f;
                    float spike = 3.8f * (1f - MathF.Abs((phase * 2f) - 1f));
                    bool crest = u > -4.4f && u < 1.8f && v >= -4.9f - spike && v <= -3.2f;
                    return crest ? (v < -6.5f ? new Color(0.4f, 0.78f, 0.66f) : new Color(0.16f, 0.4f, 0.42f)) : null;
                });
                b.Stamp(W(2.1f, -0.1f), eyeGlint);
                b.Stamp(W(3.0f, -0.1f), eyeGlint);
                b.Stamp(W(2.1f, 0.9f), eyeGlint.Shadowed(0.1f));
                b.Stamp(W(3.0f, 0.9f), new Color(0.05f, 0.05f, 0.05f));
                break;
            case FigureKind.Stalker:
                b.Stamp(W(2.1f, -0.1f), eyeGlint);
                b.Stamp(W(2.9f, -0.1f), eyeGlint);
                b.Stamp(W(1.2f, 0.1f), eyeGlint.Shadowed(0.15f));
                b.Stamp(W(2.5f, 0.9f), new Color(0.04f, 0.04f, 0.06f));
                break;
        }
    }
}
