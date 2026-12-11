namespace Markwardt.ZombieSurvival;

/// <summary>The clothes, skin and gear of the later zombie kinds: riot armor, bloated flesh and charred skin.</summary>
internal sealed partial class FigureRenderer
{
    private static readonly Color riotPlate = new(0.3f, 0.35f, 0.44f);
    private static readonly Color riotCloth = new(0.2f, 0.27f, 0.42f);

    private static Color ZombieSkin(FigureLook look)
        => look.Outfit >= ZombieOutfits.Count && look.Kind is FigureKind.Walker or FigureKind.Runner or FigureKind.Crawler or FigureKind.Brute && ZombieOutfits.DecaySkin(look.Outfit) is Color decay ? decay : look.Kind switch
        {
            FigureKind.Riot => new Color(0.6f, 0.62f, 0.54f),
            FigureKind.Screamer => new Color(0.83f, 0.85f, 0.87f),
            FigureKind.Bloater => new Color(0.68f, 0.74f, 0.42f),
            FigureKind.Burned => new Color(0.21f, 0.155f, 0.13f),
            FigureKind.Crawler => look.Skin.Mixed(new Color(0.5f, 0.52f, 0.5f), 0.35f).Darkened(0.05f),
            FigureKind.Stalker => new Color(0.2f, 0.21f, 0.28f),
            FigureKind.Soldier => new Color(0.58f, 0.6f, 0.5f),
            FigureKind.Drowned => new Color(0.55f, 0.72f, 0.83f),
            FigureKind.HiveMother => new Color(0.68f, 0.4f, 0.52f),
            FigureKind.Swimmer => new Color(0.22f, 0.54f, 0.48f),
            FigureKind.Grinder => new Color(0.56f, 0.5f, 0.46f),
            FigureKind.Revenant => new Color(0.86f, 0.85f, 0.76f),
            FigureKind.Warden => new Color(0.52f, 0.5f, 0.52f),
            _ => look.Skin.Mixed(new Color(0.56f, 0.62f, 0.5f), 0.22f).Darkened(0.03f),
        };

    private static Color ZombieShirt(FigureLook look)
        => look.Kind switch
        {
            FigureKind.Riot => riotCloth,
            FigureKind.Screamer => new Color(0.6f, 0.62f, 0.72f),
            FigureKind.Bloater => new Color(0.56f, 0.5f, 0.36f),
            FigureKind.Burned => new Color(0.17f, 0.145f, 0.13f),
            FigureKind.Stalker => new Color(0.09f, 0.09f, 0.12f),
            FigureKind.Soldier => new Color(0.3f, 0.34f, 0.2f),
            FigureKind.Drowned => new Color(0.24f, 0.4f, 0.37f),
            FigureKind.HiveMother => new Color(0.5f, 0.28f, 0.4f),
            FigureKind.Swimmer => new Color(0.17f, 0.42f, 0.4f),
            FigureKind.Grinder => new Color(0.42f, 0.28f, 0.2f),
            FigureKind.Revenant => new Color(0.3f, 0.34f, 0.42f),
            FigureKind.Warden => new Color(0.46f, 0.1f, 0.12f),
            _ => look.Shirt.Mixed(new Color(0.32f, 0.27f, 0.2f), 0.22f).Darkened(0.06f),
        };

    private static Color ZombiePants(FigureLook look)
        => look.Kind switch
        {
            FigureKind.Riot => new Color(0.16f, 0.2f, 0.32f),
            FigureKind.Screamer => new Color(0.6f, 0.62f, 0.72f),
            FigureKind.Bloater => new Color(0.32f, 0.3f, 0.23f),
            FigureKind.Burned => new Color(0.13f, 0.115f, 0.105f),
            FigureKind.Stalker => new Color(0.07f, 0.07f, 0.1f),
            FigureKind.Soldier => new Color(0.28f, 0.31f, 0.19f),
            FigureKind.Drowned => new Color(0.18f, 0.28f, 0.3f),
            FigureKind.HiveMother => new Color(0.42f, 0.22f, 0.34f),
            FigureKind.Swimmer => new Color(0.12f, 0.2f, 0.24f),
            FigureKind.Grinder => new Color(0.26f, 0.24f, 0.24f),
            FigureKind.Revenant => new Color(0.2f, 0.22f, 0.28f),
            FigureKind.Warden => new Color(0.2f, 0.18f, 0.2f),
            _ => look.Pants.Mixed(new Color(0.32f, 0.27f, 0.2f), 0.22f).Darkened(0.06f),
        };

    /// <summary>Returns skin with glowing cracks and dark soot scattered over it, for charred flesh.</summary>
    private Color Embers(Color c, float a, float b)
    {
        float h = FigureMath.Hash(seed + 11, (int)MathF.Floor(a) + 40, (int)MathF.Floor(b) + 40);
        if (h > 0.93f)
        {
            return new Color(1f, 0.62f, 0.15f);
        }

        if (h > 0.86f)
        {
            return new Color(0.78f, 0.25f, 0.08f);
        }

        return h < 0.12f ? new Color(0.09f, 0.07f, 0.065f) : c;
    }

    private static FigureBlob[] Boils(RandomNumberGenerator r)
    {
        List<FigureBlob> list = [];
        for (int i = 0; i < 9; i++)
        {
            list.Add(new FigureBlob(r.RandfRange(0.16f, 0.64f), r.RandfRange(-0.3f, 1.0f), r.RandfRange(1.4f, 2.7f), 3));
        }

        list.Add(new FigureBlob(r.RandfRange(0.7f, 0.9f), r.RandfRange(-0.5f, 0.2f), 2f, 0));
        return [.. list];
    }

    private Color KindTorso(float t, float w, float len)
    {
        float rad = t < 0.42f ? FigureMath.Lerp(spec.PelvisR, spec.Waist, t / 0.42f) : FigureMath.Lerp(spec.Waist, spec.ChestR, (t - 0.42f) / 0.58f);
        Color result = riot ? RiotTorso(t, w, len) : bloater ? BloaterTorso(t, w, len, rad) : BurnedTorso(t, w, len);
        if (burned && result == skin)
        {
            result = Embers(result, t * len, w * rad);
        }

        return Decals(result, torsoBlobs, seed + 1, t, w, len, rad, skin);
    }

    private Color RiotTorso(float t, float w, float len)
    {
        if (t < 0.13f)
        {
            return pants;
        }

        if (t < 0.2f)
        {
            return new Color(0.12f, 0.12f, 0.15f);
        }

        if (t > 0.9f)
        {
            return shirt;
        }

        Color vest = riotPlate;
        bool pouch = t < 0.46f && w > 0.05f && (int)MathF.Floor(w * 5f) % 2 == 0;
        bool pouchEdge = pouch && ((int)MathF.Floor(t * len) % 3 == 0);
        bool plate = t > 0.5f && t < 0.86f && w > 0.1f && w < 0.98f;
        bool glint = plate && t > 0.78f && t < 0.84f;
        bool badge = t > 0.66f && t < 0.74f && w > 0.55f && w < 0.75f;
        bool strap = w < 0.05f && w > -0.2f;
        if (badge)
        {
            return new Color(0.82f, 0.78f, 0.45f);
        }

        if (glint)
        {
            return vest.Lightened(0.22f);
        }

        if (plate)
        {
            return vest.Lightened(0.06f);
        }

        if (pouchEdge)
        {
            return vest.Shadowed(0.35f);
        }

        if (pouch)
        {
            return vest.Lightened(0.1f);
        }

        return strap ? vest.Shadowed(0.2f) : vest;
    }

    private Color BloaterTorso(float t, float w, float len, float rad)
    {
        if (t < 0.13f)
        {
            return pants;
        }

        float ragged = (FigureMath.Hash(seed, (int)MathF.Floor(w * rad * 0.9f) + 30, 3) - 0.3f) * 0.12f;
        if (t < hemT + ragged)
        {
            Color belly = w > 0.1f ? skin.Lightened(0.07f) : skin;
            bool vein = w > -0.1f && (((int)MathF.Floor(t * len * 0.8f) + (int)MathF.Floor(w * rad * 0.9f)) % 5 == 0);
            bool crease = t is > 0.22f and < 0.26f && w > -0.5f;
            if (crease)
            {
                return SkinShadow(0.28f);
            }

            return vein ? new Color(0.42f, 0.54f, 0.36f) : belly;
        }

        bool tear = FigureMath.Hash(seed + 3, (int)MathF.Floor(t * len * 0.7f), (int)MathF.Floor(w * rad * 0.7f) + 20) > 0.84f;
        return tear ? SkinShadow(0.1f) : shirt;
    }

    private Color BurnedTorso(float t, float w, float len)
    {
        if (t < 0.13f)
        {
            return pants;
        }

        bool scrap = FigureMath.Hash(seed + 7, (int)MathF.Floor(t * len * 0.6f), (int)MathF.Floor(w * 4f) + 20) > 0.62f;
        if (t < 0.3f && scrap)
        {
            return shirt;
        }

        bool rib = t > 0.45f && t < 0.86f && w > -0.4f && (int)MathF.Floor(t * len * 0.75f) % 3 == 0;
        if (rib)
        {
            return skin.Shadowed(0.35f);
        }

        return t > 0.84f && w < 0.3f && scrap ? shirt : skin;
    }

    private void DrawShield(FigureBuffer b, FigureLayout l)
    {
        Vector2 hand = l.HandN;
        int x0 = (int)MathF.Floor(hand.X) + 1;
        int top = (int)MathF.Floor(hand.Y) - 14;
        int height = 24;
        int width = 4;
        // A shield held by a body that is down lies on the ground with it instead of standing on its edge.
        Vector2 spine = l.ChestTop - l.Hip;
        bool flat = MathF.Abs(spine.X) > MathF.Abs(spine.Y) * 2.2f;
        int flatLeft = Math.Clamp((int)MathF.Floor(hand.X) - (height / 2), 0, 64 - height);
        b.Begin();
        for (int dy = 0; dy < height; dy++)
        {
            for (int dx = 0; dx < width; dx++)
            {
                bool corner = (dy == 0 || dy == height - 1) && (dx == 0 || dx == width - 1);
                if (corner)
                {
                    continue;
                }

                Color c;
                if (dy == 0 || dy == height - 1 || dx == width - 1)
                {
                    c = new Color(0.16f, 0.18f, 0.22f);
                }
                else if (dx == 0)
                {
                    c = new Color(0.86f, 0.93f, 0.97f);
                }
                else if (dy is > 9 and < 12)
                {
                    c = new Color(0.9f, 0.92f, 0.95f);
                }
                else
                {
                    c = new Color(0.44f, 0.62f, 0.74f).Mixed(new Color(0.2f, 0.3f, 0.4f), dy / (float)height * 0.6f);
                    if (FigureMath.Hash(seed + 21, dx, dy) > 0.9f)
                    {
                        c = c.Shadowed(0.3f);
                    }
                }

                if (flat)
                {
                    b.Put(flatLeft + dy, (int)MathF.Floor(hand.Y) - 1 + dx, c);
                }
                else
                {
                    b.Put(x0 + dx, top + dy, c);
                }
            }
        }

        b.End(0.3f);
    }

    private void DrawHelmet(FigureBuffer b, FigurePose pose, float tilt, Vector2 c, float hs)
    {
        float cosT = MathF.Cos(tilt);
        float sinT = MathF.Sin(tilt);
        Vector2 lightLocal = FigureBuffer.Light.Rotated(-tilt);
        int rr = (int)MathF.Ceiling((spec.HeadRy + 9f) * hs);
        Color shell = new(0.22f, 0.28f, 0.42f);
        b.Begin();
        for (int y = (int)c.Y - rr; y <= (int)c.Y + rr; y++)
        {
            for (int x = (int)c.X - rr; x <= (int)c.X + rr; x++)
            {
                float px = x + 0.5f - c.X;
                float py = y + 0.5f - c.Y;
                float u = ((px * cosT) + (py * sinT)) / hs;
                float v = ((-px * sinT) + (py * cosT)) / hs;
                float dome = Sq((u + 0.3f) / 6f) + Sq((v + 0.7f) / 5.9f);
                bool inShell = dome <= 1f && v < (u > 0.3f ? -2.1f : 2.8f);
                bool brim = u > 0.3f && u < 6.4f && v > -3.4f + ((u - 0.3f) * 0.05f) && v < -1.9f;
                float visorDist = Sq((u - 1.5f) / 4.3f) + Sq((v - 0.8f) / 3.6f);
                bool visor = visorDist <= 1f && v >= -2f && u > 0.2f;
                if (!inShell && !brim && !visor)
                {
                    continue;
                }

                Vector2 n = new((u + 0.3f) / 5.8f, (v + 0.7f) / 5.8f);
                float len = n.Length();
                float s = len < 0.01f ? 0.3f : n.Dot(lightLocal) / len * MathF.Min(1f, len * 1.4f);
                Color pixel = shell;
                if (visor)
                {
                    pixel = new Color(0.36f, 0.52f, 0.62f).Mixed(new Color(0.12f, 0.2f, 0.3f), Math.Clamp((v + 2f) / 6f, 0f, 1f));
                    if (Math.Abs((u * 1.3f) - v - 1.2f) < 0.6f)
                    {
                        pixel = new Color(0.82f, 0.92f, 0.97f);
                    }

                    s = 0f;
                }
                else if (brim)
                {
                    pixel = shell.Shadowed(0.25f);
                    s = v < -2.6f ? 0.5f : 0f;
                }
                else if (v > 0.6f)
                {
                    pixel = shell.Lightened(0.05f);
                }

                b.Put(x, y, FigureBuffer.Tone(pixel, FigureBuffer.Level(s)));
            }
        }

        b.End(0.3f);
        Vector2 eye = c + new Vector2(2.5f * hs, 0.3f * hs).Rotated(tilt);
        b.Stamp(eye, eyeGlint);
        b.Stamp(eye + new Vector2(1f, 0f), eyeGlint.Shadowed(0.2f));
    }
}
