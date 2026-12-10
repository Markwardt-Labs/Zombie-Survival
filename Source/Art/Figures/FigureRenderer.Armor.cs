namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    private static readonly Color gashDark = new(0.07f, 0.05f, 0.05f);

    private static readonly Color gashPadding = new(0.93f, 0.85f, 0.62f);

    // A cracked body piece: two ragged gashes with the pale padding showing, and a strap torn loose that swings at the hip.
    private void DrawBatteredVest(FigureBuffer b, FigureLayout l)
    {
        if (!Has(FigureKit.Battered) || look.Vest == 0 || Covered)
        {
            return;
        }

        Vector2 up = (l.ChestTop - l.Hip).Normalized();
        Vector2 front = new(-up.Y, up.X);
        Vector2 At(float t, float x) => l.Hip.Lerp(l.ChestTop, t) + (front * x);
        float chest = spec.ChestR;
        b.Begin();

        // Each gash is a dark rent with the padding bulging out of it, across the shoulder, the ribs and the hem.
        foreach ((float t, float from, float to) in new[] { (0.88f, -0.9f, 0.1f), (0.56f, -0.1f, 0.95f), (0.26f, -0.8f, 0.2f) })
        {
            Vector2 start = At(t + 0.07f, chest * from);
            Vector2 end = At(t - 0.07f, chest * to);
            b.Line(start, end, gashDark);
            b.Line(start + new Vector2(1f, 1f), end + new Vector2(-1f, 1f), gashPadding);
        }

        b.Line(At(0.14f, chest * 0.75f), At(-0.28f, chest * 1.15f), gashDark);
        b.Line(At(0.12f, chest * 0.95f), At(-0.26f, chest * 1.35f), gashPadding.Darkened(0.35f));
        b.End(0f);
    }

    // A split helmet: a dark crack from the crown down toward the ear with a bright edge where the paint is gone.
    private void DrawBatteredHelmet(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        if (!Has(FigureKit.Battered) || look.Helmet == 0 || riot)
        {
            return;
        }

        float tilt = HeadTiltOf(pose);
        Vector2 c = l.Head;
        float r = spec.HeadRy;
        Vector2 At(float x, float y) => c + new Vector2(x * r, y * r).Rotated(tilt);
        b.Begin();
        b.Line(At(0.1f, -1.15f), At(-0.2f, -0.75f), gashDark);
        b.Line(At(-0.2f, -0.75f), At(0.15f, -0.45f), gashDark);
        b.Line(At(0.25f, -1.15f), At(-0.05f, -0.8f), gashPadding);
        b.Line(At(-0.05f, -0.8f), At(0.3f, -0.5f), gashPadding);
        b.End(0f);
    }

    // Worn armor drawn cheaply: a vest or jacket as a shaded capsule over the torso and a helmet or mask as stamped rows over the head.
    private void DrawWornVest(FigureBuffer b, FigureLayout l)
    {
        if (look.Vest == 0 || (zombie && look.Outfit == 0))
        {
            return;
        }

        if (IsGarment(look.Vest))
        {
            DrawGarmentTorso(b, l);
            return;
        }

        (Color main, Color trim) = look.Vest switch
        {
            8 => (new Color(0.92f, 0.5f, 0.08f), new Color(0.82f, 0.84f, 0.68f)),
            9 => (new Color(0.1f, 0.13f, 0.18f), new Color(0.2f, 0.62f, 0.66f)),
            10 => (new Color(0.34f, 0.26f, 0.2f), new Color(0.74f, 0.7f, 0.58f)),
            11 => (new Color(0.2f, 0.2f, 0.26f), new Color(0.7f, 0.12f, 0.14f)),
            12 => (new Color(0.78f, 0.8f, 0.78f), new Color(0.22f, 0.62f, 0.64f)),
            1 => (new Color(0.44f, 0.27f, 0.15f), new Color(0.26f, 0.15f, 0.09f)),
            2 => (new Color(0.3f, 0.37f, 0.27f), new Color(0.18f, 0.22f, 0.16f)),
            3 => (new Color(0.17f, 0.17f, 0.21f), new Color(0.78f, 0.2f, 0.16f)),
            4 => (new Color(0.38f, 0.42f, 0.28f), new Color(0.22f, 0.25f, 0.17f)),
            5 => (new Color(0.16f, 0.2f, 0.29f), new Color(0.32f, 0.4f, 0.52f)),
            6 => (new Color(0.6f, 0.63f, 0.7f), new Color(0.36f, 0.39f, 0.45f)),
            _ => (new Color(0.52f, 0.46f, 0.31f), new Color(0.2f, 0.21f, 0.25f)),
        };
        Vector2 from = l.Hip.Lerp(l.ChestTop, 0.2f);
        Vector2 to = l.Hip.Lerp(l.ChestTop, 0.98f);
        int vest = look.Vest;
        if (zombie)
        {
            main = main.Mixed(dirt, 0.28f);
            trim = trim.Mixed(dirt, 0.2f);
        }

        b.Begin();
        b.Capsule(from, to, spec.Waist + 1.3f, spec.ChestR + 1.5f, (t, w) =>
        {
            if (vest == 8)
            {
                return t < 0.12f || t > 0.9f || (int)(t * 12f) % 4 == 1 ? trim : w > -0.12f && w < 0.12f && t > 0.12f ? trim : main;
            }

            if (vest == 9)
            {
                return w > 0.3f && w < 0.5f ? trim : t > 0.9f ? trim : main;
            }

            if (vest == 10)
            {
                return w > -0.1f && w < 0.1f && t > 0.15f ? trim : (int)(t * 18f) % 5 == 0 && t > 0.25f ? trim : main;
            }

            if (vest == 11)
            {
                if (w > -0.1f && w < 0.12f && t > 0.35f && t < 0.9f)
                {
                    return trim;
                }

                return w > -0.28f && w < 0.28f && t > 0.7f ? new Color(0.84f, 0.84f, 0.8f).Mixed(dirt, 0.25f) : main;
            }

            if (vest == 12)
            {
                return w > -0.18f && w < 0.18f ? trim : main;
            }

            if (vest == 1 || vest == 3)
            {
                // Jackets: a zipper down the front, a collar band and cuffs of trim at the hem and shoulders.
                if (w > 0.28f && w < 0.5f)
                {
                    return trim;
                }

                if (t < 0.12f || t > 0.9f)
                {
                    return vest == 3 ? trim : trim.Lightened(0.1f);
                }

                return vest == 3 && w < -0.1f && t > 0.4f && t < 0.55f ? trim : main;
            }

            if (vest == 7)
            {
                bool plate = w > -0.45f && w < 0.6f && t > 0.4f && t < 0.88f;
                return plate ? trim : t < 0.3f && (int)(t * 40f) % 4 == 0 ? trim : main;
            }

            if (vest == 5 || vest == 6)
            {
                return t > 0.3f && t < 0.8f && w > -0.5f && w < 0.7f ? trim : main;
            }

            return t < 0.45f && (int)(w * 5f) % 3 == 0 ? trim : main;
        });
        b.End(0.3f);
    }

    // Jackets have sleeves: the near arm is drawn again down to the wrist in the jacket's color.
    private void DrawWornSleeve(FigureBuffer b, FigureLayout l)
    {
        if (IsGarment(look.Vest) && !(zombie && look.Outfit == 0))
        {
            DrawGarmentSkirt(b, l);
            DrawGarmentSleeves(b, l);
            return;
        }

        if (look.Vest is not (1 or 3 or 11 or 12) || (zombie && look.Outfit == 0))
        {
            return;
        }

        Color main = look.Vest switch { 1 => new Color(0.44f, 0.27f, 0.15f), 11 => new Color(0.2f, 0.2f, 0.26f), 12 => new Color(0.78f, 0.8f, 0.78f), _ => new Color(0.17f, 0.17f, 0.21f) };
        main = zombie ? main.Mixed(dirt, 0.28f) : main;
        Vector2 wrist = l.ElbowN.Lerp(l.HandN, 0.78f);
        b.Begin();
        b.Capsule(l.Shoulder, l.ElbowN, spec.ArmR * 1.25f, spec.ArmR * 1.05f, (t, w) => w > 0.2f ? main.Lightened(0.08f) : main);
        b.Capsule(l.ElbowN, wrist, spec.ForeR * 1.2f, spec.ForeR * 0.95f, (t, w) => t > 0.82f ? main.Darkened(0.3f) : main, true, false);
        b.End(0.3f);
    }

    private void DrawWornHelmet(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        if (look.Helmet == 0 || (zombie && look.Outfit == 0))
        {
            return;
        }

        float tilt = HeadTiltOf(pose);
        Vector2 c = l.Head;
        float hs = spec.HeadRx / 4.5f;
        float cosT = MathF.Cos(tilt);
        float sinT = MathF.Sin(tilt);
        Vector2 lightLocal = FigureBuffer.Light.Rotated(-tilt);
        int rr = (int)MathF.Ceiling((spec.HeadRy + 9f) * hs);
        int style = look.Helmet;
        Color shell = style switch
        {
            1 => new Color(0.22f, 0.5f, 0.78f),
            2 => new Color(0.9f, 0.88f, 0.8f),
            4 => new Color(0.3f, 0.34f, 0.28f),
            5 => new Color(0.95f, 0.78f, 0.12f),
            6 => new Color(0.46f, 0.48f, 0.52f),
            7 => new Color(0.55f, 0.18f, 0.2f),
            8 => new Color(0.82f, 0.7f, 0.38f),
            9 => new Color(0.78f, 0.16f, 0.16f),
            10 => new Color(0.16f, 0.17f, 0.19f),
            11 => new Color(0.42f, 0.28f, 0.16f),
            12 => new Color(0.62f, 0.64f, 0.68f),
            13 => new Color(0.1f, 0.1f, 0.12f),
            14 => new Color(0.36f, 0.28f, 0.2f),
            15 => new Color(0.34f, 0.4f, 0.26f),
            16 => new Color(0.92f, 0.72f, 0.12f),
            17 => new Color(0.72f, 0.58f, 0.36f),
            _ => new Color(0.17f, 0.21f, 0.31f),
        };
        b.Begin();
        for (int y = (int)c.Y - rr; y <= (int)c.Y + rr; y++)
        {
            for (int x = (int)c.X - rr; x <= (int)c.X + rr; x++)
            {
                float px = x + 0.5f - c.X;
                float py = y + 0.5f - c.Y;
                float u = ((px * cosT) + (py * sinT)) / hs;
                float v = ((-px * sinT) + (py * cosT)) / hs;
                Color? pixel = style switch
                {
                    1 => BikeHelmetPixel(u, v, shell),
                    2 => HockeyMaskPixel(u, v, shell),
                    4 => GasMaskPixel(u, v, shell),
                    5 => HardHatPixel(u, v, shell),
                    6 => PotHelmPixel(u, v, shell),
                    7 => WoolCapPixel(u, v, shell),
                    8 => SunHatPixel(u, v, shell),
                    9 => BandanaPixel(u, v, shell),
                    10 => BalaclavaPixel(u, v, shell),
                    11 => LeatherHoodPixel(u, v, shell),
                    12 => SalletPixel(u, v, shell),
                    13 => MotoHelmetPixel(u, v, shell),
                    14 => WeldingMaskPixel(u, v, shell),
                    15 => ArmyHelmetPixel(u, v, shell),
                    16 => SouwesterPixel(u, v, shell),
                    17 => SackHoodPixel(u, v, shell),
                    _ => RiotHelmetPixel(u, v, shell),
                };
                if (pixel == null)
                {
                    continue;
                }

                Vector2 n = new((u + 0.5f) / 5.5f, (v + 0.9f) / 5.5f);
                float len = n.Length();
                float s = len < 0.01f ? 0.3f : n.Dot(lightLocal) / len * MathF.Min(1f, len * 1.4f);
                b.Put(x, y, FigureBuffer.Tone(pixel.Value, FigureBuffer.Level(s)));
            }
        }

        b.End(0.3f);
    }

    private static Color? BikeHelmetPixel(float u, float v, Color shell)
    {
        float dome = Sq((u + 0.4f) / 5.9f) + Sq((v + 0.8f) / 5.7f);
        bool visor = u > 2f && u < 8f && v > -2.2f + ((u - 2f) * 0.1f) && v < -0.7f + ((u - 2f) * 0.2f);
        if (visor)
        {
            return shell.Darkened(0.35f);
        }

        if (dome > 1f || v > (u > 0.5f ? -0.6f : 1.6f))
        {
            return null;
        }

        bool vent = v > -4.4f && v < -2.6f && (int)MathF.Floor((u + 6f) / 1.7f) % 2 == 0 && u > -3.4f && u < 3f;
        return vent ? shell.Darkened(0.55f) : v > -1.3f ? shell.Darkened(0.2f) : shell;
    }

    private static Color? HockeyMaskPixel(float u, float v, Color shell)
    {
        float face = Sq((u - 1.5f) / 3.9f) + Sq((v - 1.2f) / 4.9f);
        if (face > 1f || u < -2.1f)
        {
            return u is > -3.2f and < -2.1f && v > -1.2f && v < 3.8f ? shell.Darkened(0.25f) : null;
        }

        bool eye = v > -0.6f && v < 0.6f && ((u > 0.1f && u < 1.4f) || (u > 2.6f && u < 3.9f));
        if (eye)
        {
            return new Color(0.07f, 0.06f, 0.08f);
        }

        bool hole = v > 2.4f && v < 4.4f && (int)MathF.Floor((v - 2.4f) / 1f) % 2 == 0 && (int)MathF.Floor((u + 1f) / 1f) % 2 == 0 && u > -0.4f && u < 3.8f;
        if (hole)
        {
            return new Color(0.1f, 0.09f, 0.1f);
        }

        bool stripe = u > 2.7f && u < 3.4f && v > -3f && v < -1.2f;
        return stripe ? new Color(0.76f, 0.16f, 0.14f) : v < -1.4f ? shell.Shadowed(0.1f) : shell;
    }

    private static Color? GasMaskPixel(float u, float v, Color shell)
    {
        float face = Sq((u - 1.6f) / 3.8f) + Sq((v - 1f) / 4.6f);
        bool strap = u < -2f && u > -5.2f && v > -0.4f && v < 1.2f;
        if (strap)
        {
            return shell.Darkened(0.35f);
        }

        bool canister = u > 3.4f && u < 6.4f && v > 1.6f && v < 4.6f && Sq((u - 4.9f) / 1.6f) + Sq((v - 3.1f) / 1.7f) <= 1f;
        if (canister)
        {
            return (int)MathF.Floor((v - 1.6f) / 0.9f) % 2 == 0 ? new Color(0.2f, 0.22f, 0.2f) : new Color(0.42f, 0.44f, 0.38f);
        }

        if (face > 1f || u < -2.1f)
        {
            return null;
        }

        bool lens = Sq((u - 0.6f) / 1.3f) + Sq((v + 0.2f) / 1.3f) <= 1f || Sq((u - 3f) / 1.3f) + Sq((v + 0.2f) / 1.3f) <= 1f;
        if (lens)
        {
            return v < -0.5f ? new Color(0.78f, 0.9f, 0.8f) : new Color(0.16f, 0.24f, 0.2f);
        }

        return v > 3.2f ? shell.Darkened(0.3f) : v < -1.4f ? shell.Shadowed(0.1f) : shell;
    }

    private static Color? RiotHelmetPixel(float u, float v, Color shell)
    {
        float dome = Sq((u + 0.4f) / 6f) + Sq((v + 0.7f) / 6f);
        bool visor = u > 1.6f && u < 5.6f && v > -1.8f && v < 2f && Sq((u - 1.6f) / 4.2f) + Sq((v - 0.1f) / 2.2f) <= 1f;
        if (visor)
        {
            return v < -0.6f ? new Color(0.78f, 0.92f, 0.96f) : new Color(0.45f, 0.66f, 0.76f);
        }

        bool guard = u < -1.6f && u > -5.6f && v > 0.4f && v < 4.2f && Sq((u + 2.8f) / 3f) + Sq((v - 1.4f) / 3f) <= 1.2f;
        if (guard)
        {
            return shell.Darkened(0.15f);
        }

        if (dome > 1f || v > (u > 0f ? 1.8f : 1.2f))
        {
            return null;
        }

        return v < -3.8f ? shell.Lightened(0.15f) : v > 0.8f ? shell.Darkened(0.25f) : shell;
    }

    // A yellow dome with a ridge down the middle and a brim that juts out in front.
    private static Color? HardHatPixel(float u, float v, Color shell)
    {
        bool brim = v > -1.4f && v < -0.2f && u > -5.4f && u < 8f && Sq((u - 1.2f) / 7.2f) + Sq((v + 0.8f) / 0.9f) <= 1f;
        if (brim)
        {
            return shell.Darkened(0.22f);
        }

        float dome = Sq((u + 0.4f) / 5.5f) + Sq((v + 0.9f) / 5f);
        if (dome > 1f || v > -1.2f)
        {
            return null;
        }

        return u > -1.2f && u < 0.4f && v < -2.4f ? shell.Lightened(0.22f) : v > -2.3f ? shell.Darkened(0.1f) : shell;
    }

    // A round iron pot: a plain dome with a rim band and a rivet on the crown.
    private static Color? PotHelmPixel(float u, float v, Color shell)
    {
        float dome = Sq((u + 0.4f) / 5.3f) + Sq((v + 0.8f) / 4.9f);
        if (dome > 1f || v > -0.2f)
        {
            return null;
        }

        bool rivet = v < -4.2f && v > -4.8f && u > -1f && u < 0.2f;
        return rivet ? new Color(0.78f, 0.78f, 0.8f) : v > -1.6f ? shell.Darkened(0.35f) : v < -3.4f ? shell.Lightened(0.12f) : shell;
    }

    // A knit cap with a ribbed cuff and a pom on the crown.
    private static Color? WoolCapPixel(float u, float v, Color shell)
    {
        bool pom = Sq((u + 0.4f) / 1.5f) + Sq((v + 6.4f) / 1.4f) <= 1f;
        if (pom)
        {
            return shell.Lightened(0.35f);
        }

        float dome = Sq((u + 0.4f) / 5.6f) + Sq((v + 0.8f) / 5.4f);
        if (dome > 1f || v > -0.6f)
        {
            return null;
        }

        return v > -2f ? ((int)MathF.Floor(u * 1.4f) % 2 == 0 ? shell.Darkened(0.3f) : shell.Darkened(0.12f)) : ((int)MathF.Floor((u + v) * 1.2f) % 2 == 0 ? shell : shell.Darkened(0.1f));
    }

    // A straw hat: a wide flat brim with a low crown and a dark band.
    private static Color? SunHatPixel(float u, float v, Color shell)
    {
        bool brim = Sq((u - 0.4f) / 8.4f) + Sq((v + 1.5f) / 1.9f) <= 1f;
        bool crown = v < -1.4f && Sq((u + 0.2f) / 3.9f) + Sq((v + 3.2f) / 2.7f) <= 1f;
        if (crown)
        {
            return v > -2.4f ? new Color(0.45f, 0.3f, 0.16f) : shell.Lightened(0.12f);
        }

        return brim ? ((int)MathF.Floor(u * 1.3f) % 2 == 0 ? shell : shell.Darkened(0.14f)) : null;
    }

    // A red cloth tied round the head, a knot behind and a few white dots.
    private static Color? BandanaPixel(float u, float v, Color shell)
    {
        bool band = v > -3f && v < -0.9f && u > -5.4f && u < 5.5f && Sq((u + 0.4f) / 6f) + Sq((v + 0.8f) / 5.8f) <= 1.1f;
        bool knot = u < -4.6f && u > -7.4f && v > -2.6f && v < -0.2f && (u + 7.4f) * 0.6f > MathF.Abs(v + 1.4f) - 0.1f;
        if (knot)
        {
            return shell.Darkened(0.22f);
        }

        if (!band)
        {
            return null;
        }

        return (int)MathF.Floor(u * 1.2f) % 3 == 0 && (int)MathF.Floor(v) % 2 == 0 ? new Color(0.94f, 0.92f, 0.88f) : v > -1.5f ? shell.Darkened(0.22f) : shell;
    }

    // A knit mask over the whole head with only a slit for the eyes.
    private static Color? BalaclavaPixel(float u, float v, Color shell)
    {
        float head = Sq((u - 0.3f) / 6.1f) + Sq((v - 0.2f) / 6.4f);
        if (head > 1f || u < -5.4f)
        {
            return null;
        }

        bool slit = v > -0.9f && v < 0.5f && u > 0.4f && u < 5.2f;
        if (slit)
        {
            return null;
        }

        return (int)MathF.Floor((u + v) * 1.6f) % 2 == 0 ? shell : shell.Lightened(0.1f);
    }

    // A boiled leather hood that drapes down the back of the neck and leaves the face open.
    private static Color? LeatherHoodPixel(float u, float v, Color shell)
    {
        float dome = Sq((u + 0.2f) / 6.2f) + Sq((v + 0.4f) / 6.3f);
        bool drape = u < -1.6f && v > 0f && v < 5.2f && Sq((u + 3.2f) / 3.4f) + Sq((v - 1.8f) / 3.6f) <= 1f;
        bool face = u > 1.2f && Sq((u - 3.8f) / 3.2f) + Sq((v - 1.6f) / 3.8f) <= 1f;
        if ((dome > 1f && !drape) || face)
        {
            return null;
        }

        return v < -3.6f ? shell.Lightened(0.14f) : u > 0.3f && u < 1.6f && v > -3f ? shell.Darkened(0.4f) : drape ? shell.Darkened(0.16f) : shell;
    }

    // A steel sallet: a bowl with a short peak, a slit for the eyes and a tail that guards the neck.
    private static Color? SalletPixel(float u, float v, Color shell)
    {
        float dome = Sq((u + 0.4f) / 6f) + Sq((v + 0.8f) / 5.8f);
        bool tail = u < -2.2f && v > 0.2f && v < 4.6f && Sq((u + 4f) / 2.6f) + Sq((v - 1.6f) / 3.2f) <= 1.1f;
        if (tail)
        {
            return shell.Darkened(0.25f);
        }

        if (dome > 1f || v > (u > 0f ? 1.4f : 0.6f))
        {
            return null;
        }

        bool slit = u > 1.4f && v > -0.2f && v < 0.6f;
        return slit ? new Color(0.06f, 0.06f, 0.08f) : v > -1.4f && u > 1f ? shell.Darkened(0.28f) : v < -3.8f ? shell.Lightened(0.2f) : shell;
    }

    // A black motorcycle helmet: the bike shape with a tall visor and a chin bar.
    private static Color? MotoHelmetPixel(float u, float v, Color shell)
    {
        bool chin = u > 1.8f && u < 6.2f && v > 1.4f && v < 3.8f && Sq((u - 3.6f) / 2.8f) + Sq((v - 2f) / 2.2f) <= 1f;
        if (chin)
        {
            return shell.Lightened(0.08f);
        }

        Color? pixel = BikeHelmetPixel(u, v, shell);
        return pixel != null && u > 2f && v > -2.2f && v < -0.2f ? new Color(0.5f, 0.72f, 0.86f) : pixel;
    }

    // A rust brown welder's hood with a dark green lens held down over the eyes.
    private static Color? WeldingMaskPixel(float u, float v, Color shell)
    {
        float dome = Sq((u + 0.4f) / 6f) + Sq((v + 0.7f) / 6f);
        bool lens = u > 1.4f && u < 6f && v > -1.4f && v < 1.8f && Sq((u - 3.6f) / 2.6f) + Sq((v - 0.2f) / 1.9f) <= 1f;
        if (lens)
        {
            return v < -0.4f ? new Color(0.3f, 0.62f, 0.4f) : new Color(0.08f, 0.2f, 0.12f);
        }

        if (dome > 1f || v > (u > 0f ? 3.6f : 1.2f))
        {
            return null;
        }

        return v < -3.8f ? shell.Lightened(0.16f) : u > 0.6f && v > 1.8f ? shell.Darkened(0.2f) : shell;
    }

    // An olive army helmet: a plain bowl with a dark net band and no visor.
    private static Color? ArmyHelmetPixel(float u, float v, Color shell)
    {
        float dome = Sq((u + 0.4f) / 6f) + Sq((v + 0.7f) / 5.6f);
        if (dome > 1f || v > (u > 0f ? 0.2f : 1.4f))
        {
            return null;
        }

        return v > -2.1f && v < -1.2f ? ((int)MathF.Floor(u * 1.5f) % 2 == 0 ? shell.Darkened(0.45f) : shell.Darkened(0.2f)) : v < -3.8f ? shell.Lightened(0.14f) : shell;
    }
}
