namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    private static readonly Color undershirt = new(0.9f, 0.88f, 0.82f);

    private bool Dressed => !zombie;

    // Sleeve length of a top in the same units as the arm: 0 at the shoulder, 1 at the elbow, 2 at the wrist.
    private static float TopSleeve(int top)
        => top switch
        {
            1 => 0.65f,
            6 => -1f,
            _ => 2f,
        };

    private Color Contrast
        => shirt.R + shirt.G + shirt.B > 1.8f ? shirt.Shadowed(0.5f) : shirt.Mixed(undershirt, 0.75f);

    private Color TopTorso(float t, float w, float len)
    {
        float along = t * len;
        bool collar = t > 0.9f;
        switch (look.Top)
        {
            case 1:
                return collar ? shirt.Shadowed(0.35f) : shirt;
            case 2:
                if (collar)
                {
                    return shirt.Shadowed(0.28f);
                }

                if (t > 0.56f && t < 0.86f && w > 0.45f && w < 0.62f)
                {
                    return undershirt;
                }

                if (t > 0.18f && t < 0.46f && w > -0.15f)
                {
                    return t > 0.4f || w < 0f ? shirt.Shadowed(0.38f) : shirt.Shadowed(0.1f);
                }

                return t < 0.18f ? shirt.Shadowed(0.25f) : shirt;
            case 3:
                if (w > 0.4f)
                {
                    return t > 0.74f && w < 0.66f ? shirt.Lightened(0.22f) : undershirt;
                }

                return w > 0.22f ? shirt.Shadowed(0.35f) : collar ? shirt.Lightened(0.14f) : shirt;
            case 4:
                return collar ? shirt.Shadowed(0.35f) : (int)MathF.Floor(along / 2.2f) % 2 == 0 ? shirt : Contrast;
            case 5:
                return collar ? shirt.Lightened(0.15f) : Plaid(along, w * 5f);
            case 6:
                bool strap = w > -0.35f && w < 0.3f;
                return t > 0.8f && !strap ? skin : t > 0.76f && !strap ? shirt.Shadowed(0.3f) : shirt;
            case 7:
                if (t > 0.88f)
                {
                    return (int)MathF.Floor(w * 6f) % 2 == 0 ? shirt.Lightened(0.14f) : shirt.Shadowed(0.18f);
                }

                float zig = 0.6f + (((int)MathF.Floor((w + 1f) * 5f) & 1) == 0 ? 0.045f : -0.045f);
                if (MathF.Abs(t - zig) < 0.075f)
                {
                    return Contrast;
                }

                return t < 0.2f ? ((int)MathF.Floor(w * 7f) % 2 == 0 ? shirt.Shadowed(0.25f) : shirt.Shadowed(0.1f)) : shirt;
            case 8:
                return t > 0.74f - (w * 0.2f) ? Contrast : t < 0.2f ? shirt.Shadowed(0.2f) : shirt;
            default:
                if (w > 0.3f && w < 0.5f)
                {
                    return (int)MathF.Floor(along) % 4 == 0 ? new Color(0.86f, 0.72f, 0.3f) : shirt.Shadowed(0.42f);
                }

                return collar ? shirt.Lightened(0.18f) : t > 0.16f && t < 0.25f ? shirt.Shadowed(0.4f) : shirt;
        }
    }

    private Color Plaid(float along, float around)
    {
        bool across = (int)MathF.Floor(along / 1.5f) % 3 == 0;
        bool down = (int)MathF.Floor((around + 20f) / 1.5f) % 3 == 0;
        return across && down ? Contrast : across || down ? shirt.Shadowed(0.5f) : shirt.Lightened(0.06f);
    }

    private Color TopArm(float u, float w, float end)
    {
        if (u >= end)
        {
            return SkinShadow(0.02f);
        }

        bool edge = u > end - 0.18f;
        return look.Top switch
        {
            1 => edge ? shirt.Shadowed(0.3f) : shirt,
            2 => u > 1.78f ? shirt.Shadowed(0.32f) : shirt,
            4 => (int)MathF.Floor(u * 4f) % 2 == 0 ? shirt : Contrast,
            5 => Plaid(u * 6f, w * 3f),
            7 => u > 1.74f ? shirt.Lightened(0.14f) : MathF.Abs(u - 0.55f) < 0.14f ? Contrast : shirt,
            8 => u > 1.82f ? shirt : Contrast,
            _ => u > 1.74f ? shirt.Shadowed(0.28f) : shirt,
        };
    }

    // The leg, 0 at the hip, 1 at the knee and 2 at the ankle: footwear that climbs the shin first, then the cut of what covers the legs.
    private Color WardrobeLeg(float u, float w, Color plain)
    {
        float boot = look.Footwear switch
        {
            1 => 1.46f,
            3 => 1.05f,
            5 => 1.36f,
            _ => 9f,
        };
        if (u > boot)
        {
            if (u < boot + 0.14f)
            {
                return shoes.Lightened(0.25f);
            }

            return look.Footwear == 5 && w > 0.2f && (int)MathF.Floor(u * 9f) % 2 == 0 ? undershirt : w < -0.45f ? shoes.Shadowed(0.25f) : shoes;
        }

        switch (look.Legs)
        {
            case 1:
                if (u > 0.38f && u < 0.88f && w > -0.75f && w < 0.7f)
                {
                    return u < 0.5f ? pants.Lightened(0.35f) : u > 0.76f ? pants.Lightened(0.12f) : pants.Shadowed(0.45f);
                }

                return u > 1.78f ? pants.Shadowed(0.3f) : plain;
            case 2:
                return u > 1.02f ? SkinShadow(0.03f) : u > 0.82f ? pants.Lightened(0.18f) : plain;
            case 3:
                return u > 0.9f ? SkinShadow(0.03f) : plain;
            case 4:
                if (u > 0.82f && u < 1.26f && w > -0.5f)
                {
                    return u < 0.9f || u > 1.18f ? new Color(0.28f, 0.18f, 0.1f) : new Color(0.78f, 0.58f, 0.3f);
                }

                return u > 0.28f && u < 0.56f && w < 0.1f ? new Color(0.62f, 0.26f, 0.22f).Mixed(pants, 0.2f) : plain;
            case 5:
                return MathF.Abs(w + 0.1f) < 0.24f ? undershirt : u > 1.8f ? pants.Shadowed(0.3f) : plain;
            case 6:
                return u > 1.6f ? SkinShadow(0.03f) : u > 1.36f ? pants.Lightened(0.28f) : plain;
            case 7:
                float patch = FigureMath.Hash(17, (int)MathF.Floor(u * 3.2f) + 40, (int)MathF.Floor(w * 2.2f) + 40);
                return patch < 0.28f ? pants.Shadowed(0.4f) : patch > 0.72f ? pants.Mixed(new Color(0.62f, 0.6f, 0.36f), 0.55f) : plain;
            default:
                return plain;
        }
    }

    private Color FootColor(float t, float w)
    {
        switch (look.Footwear)
        {
            case 2:
                return w > 0.2f ? undershirt : t > 0.8f ? undershirt.Shadowed(0.08f) : shoes.Lightened(0.08f);
            case 4:
                return w > 0.45f ? shoes.Shadowed(0.3f) : (t > 0.55f && t < 0.75f) || t < 0.25f ? shoes.Lightened(0.15f) : SkinShadow(0.06f);
            case 5:
                return w > 0.3f ? new Color(0.09f, 0.07f, 0.07f) : shoes;
            default:
                return w > 0.45f ? shoes.Shadowed(0.4f) : t > 0.82f ? shoes.Lightened(0.14f) : shoes;
        }
    }

    // A hood lies behind the neck of a hoodie, outside the torso so it reads from the side.
    private void DrawTopBack(FigureBuffer b, FigureLayout l)
    {
        if (!Dressed || look.Top != 2 || IsGarment(look.Vest))
        {
            return;
        }

        Vector2 up = (l.ChestTop - l.Hip).Normalized();
        Vector2 back = new(up.Y, -up.X);
        b.Begin();
        b.Capsule(l.ChestTop + (back * (spec.ChestR - 0.2f)), l.ChestTop + (back * (spec.ChestR + 0.8f)) - (up * 2.6f), 2.6f, 1.8f, (t, w) => w < -0.2f ? shirt.Shadowed(0.35f) : shirt.Shadowed(0.1f));
        b.End(0.3f);
    }

    private void DrawSkirt(FigureBuffer b, FigureLayout l)
    {
        if (!Dressed || look.Legs != 3 || HasSkirt(look.Vest))
        {
            return;
        }

        Vector2 far = l.Hip.Lerp(l.KneeF, 1.02f);
        Vector2 near = l.Hip.Lerp(l.KneeN, 1.02f);
        Flare(b, l.Hip, far, near, spec.PelvisR, spec.ThighR + 1.4f, (along, side) => along < 0.14f ? belt : along > 0.84f ? pants.Lightened(0.22f) : side < -1.4f ? pants.Shadowed(0.16f) : pants.Lightened(0.05f));
    }

    private void DrawCoatTails(FigureBuffer b, FigureLayout l)
    {
        if (!Dressed || look.Top != 9 || HasSkirt(look.Vest))
        {
            return;
        }

        Vector2 up = (l.ChestTop - l.Hip).Normalized();
        Vector2 waist = l.Hip + (up * 2f);
        Flare(b, waist, l.Hip.Lerp(l.KneeF, 0.9f), l.Hip.Lerp(l.KneeN, 0.8f), spec.Waist - 0.2f, spec.ThighR - 0.2f, (along, side) => along > 0.88f ? shirt.Shadowed(0.42f) : side < -0.8f ? shirt.Shadowed(0.2f) : shirt);
    }

    // A flat hemmed cloth from a waist down over both legs; the paint gets how far down it is (0 to 1) and how far across.
    private static void Flare(FigureBuffer b, Vector2 waist, Vector2 first, Vector2 second, float top, float margin, Func<float, float, Color> paint)
    {
        Vector2 middle = (first + second) / 2f;
        float length = MathF.Max(1f, (middle - waist).Length());
        Vector2 axis = (middle - waist) / length;
        Vector2 across = new(axis.Y, -axis.X);
        float half = MathF.Abs((first - middle).Dot(across)) + margin;
        b.Begin();
        b.Polygon([waist - (across * top), waist + (across * top), middle + (across * half), middle - (across * half)], (x, y) =>
        {
            Vector2 offset = new Vector2(x + 0.5f, y + 0.5f) - waist;
            return paint(offset.Dot(axis) / length, offset.Dot(across));
        });
        b.End(0.3f);
    }

    private Color NeckColor
        => shirt.R > shirt.G + 0.2f && shirt.R > shirt.B + 0.15f ? new Color(0.88f, 0.68f, 0.18f) : new Color(0.78f, 0.18f, 0.18f);

    private void DrawNeckwear(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        if (!Dressed || look.Neck == 0 || look.Neck == SurvivorLook.FaceCloth || look.Helmet is 4 or 10 || ((look.Neck == 3 || look.Neck == 4) && look.Vest != 0))
        {
            return;
        }

        Vector2 up = (l.ChestTop - l.Hip).Normalized();
        Vector2 front = new(-up.Y, up.X);
        float r = spec.ChestR;
        Vector2 At(float forward, float down) => l.ChestTop + (front * forward) - (up * down);
        Color color = NeckColor;
        b.Begin();
        switch (look.Neck)
        {
            case 1:
                b.Capsule(At(-r * 0.7f, 0.6f), At(r * 0.7f, 1.4f), 1.7f, 1.7f, (t, w) => w < -0.2f ? color.Lightened(0.18f) : color);
                b.Capsule(At(-r * 0.7f, 1f), At(-r - 2.6f - (pose.HairSwing * 1.4f), 5.5f), 1.4f, 1.1f, (t, w) => t > 0.78f ? undershirt : color.Shadowed(0.15f));
                break;
            case 2:
                b.Capsule(At(-r * 0.5f, 0.8f), At(r * 0.8f, 1.2f), 1.1f, 1.1f, (t, w) => color);
                b.Capsule(At(r * 0.55f, 1.4f), At(r * 0.8f, 5f), 2.2f, 0.4f, (t, w) => t > 0.25f && (int)(t * 9f) % 3 == 0 && MathF.Abs(w) < 0.3f ? undershirt : color.Shadowed(0.08f));
                break;
            case 3:
                // The chain hangs at the front of the chest, clear of the near arm, with a shade under it to stand off the cloth, and is a darker gold on pale shirts.
                Color gold = shirt.Luminance > 0.6f ? new Color(0.72f, 0.48f, 0.06f) : new Color(1f, 0.86f, 0.3f);
                Color under = shirt.Darkened(0.6f);
                Vector2[] chain = [At(r * 0.35f, 0.8f), At(r * 0.55f, 1.7f), At(r * 0.7f, 2.6f), At(r * 0.85f, 3.5f), At(r * 1.05f, 3f), At(r * 1.15f, 2f)];
                foreach (Vector2 link in chain)
                {
                    b.Stamp(link + Vector2.Down, under);
                }

                foreach (Vector2 link in chain)
                {
                    b.Stamp(link, gold);
                }

                Vector2 pendant = At(r * 0.8f, 4.6f);
                b.Stamp(pendant, new Color(0.45f, 0.95f, 0.92f));
                b.Stamp(pendant + Vector2.Right, new Color(0.22f, 0.66f, 0.7f));
                b.Stamp(pendant + Vector2.Down, new Color(0.22f, 0.66f, 0.7f));
                b.Stamp(pendant + Vector2.One, new Color(0.12f, 0.42f, 0.5f));
                break;
            default:
                b.Capsule(At(r * 0.75f, 1.4f), At(r * 0.75f, 2.2f), 1.1f, 1.1f, (t, w) => color.Shadowed(0.2f));
                b.Capsule(At(r * 0.75f, 2.6f), At(r * 0.9f, 8.5f), 0.7f, 1.3f, (t, w) => color);
                break;
        }

        b.End(0.28f);
    }

    // A cloth over mouth and nose, its corner hanging at the chin and the knot behind the neck.
    private void DrawFaceCloth(FigureBuffer b, float tilt, Vector2 c, float hs)
    {
        if (!Dressed || look.Neck != SurvivorLook.FaceCloth || look.Helmet is 2 or 4 or 10 or 13 or 14)
        {
            return;
        }

        Vector2 W(float u, float v) => c + new Vector2(u * hs, v * hs).Rotated(tilt);
        Color color = NeckColor;
        for (float v = 1.6f; v <= 5.8f; v += 0.6f)
        {
            float from = v < 4f ? -0.6f : -0.6f + ((v - 4f) * 1.4f);
            float to = v < 4f ? 4.6f : 4.6f - ((v - 4f) * 0.7f);
            for (float u = from; u <= to; u += 0.6f)
            {
                b.Stamp(W(u, v), v < 2.2f ? color.Lightened(0.22f) : v > 3.8f ? color.Shadowed(0.18f) : color);
            }
        }

        for (float u = -4.4f; u <= -0.6f; u += 0.6f)
        {
            b.Stamp(W(u, 1.9f), color.Shadowed(0.2f));
        }

        b.Stamp(W(-4.6f, 2.8f), color);
        b.Stamp(W(-4.8f, 3.6f), color.Shadowed(0.15f));
    }

    // Eyewear is stamped over the face after the hair; masks and visors that cover the eyes hide it.
    private void DrawEyewear(FigureBuffer b, float tilt, Vector2 c, float hs)
    {
        if (!Dressed || look.Eyewear == 0 || look.Helmet is 2 or 4 or 10 or 13 or 14)
        {
            return;
        }

        Vector2 W(float u, float v) => c + new Vector2(u * hs, v * hs).Rotated(tilt);
        void Row(float v, float from, float to, Color color)
        {
            for (float u = from; u <= to; u += 0.7f)
            {
                b.Stamp(W(u, v), color);
            }
        }

        Color dark = new(0.09f, 0.08f, 0.1f);
        Color glass = new(0.78f, 0.9f, 0.94f);
        switch (look.Eyewear)
        {
            case 1:
                // Square frames round pale lenses with the eye still in them, silver on dark skin so they never sink into the face.
                bool deep = skin.Luminance < 0.4f;
                Color rim = deep ? new Color(0.86f, 0.88f, 0.92f) : new Color(0.24f, 0.18f, 0.2f);
                Color lens = deep ? new Color(0.5f, 0.68f, 0.8f) : glass;
                foreach (float v in new[] { -0.2f, 0.8f })
                {
                    Row(v, 1.2f, 3.8f, lens);
                    b.Stamp(W(0.7f, v), rim);
                    b.Stamp(W(4.4f, v), rim);
                }

                Row(-1.2f, 0.9f, 4.4f, rim);
                Row(1.8f, 1.4f, 3.8f, rim);
                Row(-0.3f, -1.4f, 0.2f, rim);
                b.Stamp(W(2.1f, -0.1f), dark);
                b.Stamp(W(2.1f, -0.1f) + new Vector2(0f, 1f), dark);
                break;
            case 2:
                Row(-0.7f, -1f, 4.4f, dark);
                Row(0.2f, 1.2f, 4.4f, dark);
                Row(0.9f, 2f, 3.6f, dark);
                b.Stamp(W(2f, -0.3f), new Color(0.6f, 0.7f, 0.86f));
                break;
            case 3:
                Color wire = new(0.96f, 0.78f, 0.26f);
                Row(-1.1f, 1.7f, 3.1f, wire);
                Row(1.4f, 1.7f, 3.1f, wire);
                b.Stamp(W(1f, -0.3f), wire);
                b.Stamp(W(1f, 0.6f), wire);
                b.Stamp(W(3.8f, -0.3f), wire);
                b.Stamp(W(3.8f, 0.6f), wire);
                b.Stamp(W(2.9f, 0.1f), glass);
                Row(-0.2f, -1.2f, 0.4f, wire);
                break;
            case 4:
                Row(-0.5f, 1.2f, 3.6f, dark);
                Row(0.4f, 1.2f, 3.6f, dark);
                Row(1.3f, 1.8f, 3f, dark);
                b.Stamp(W(1.6f, -0.4f), new Color(0.42f, 0.36f, 0.34f));
                Color cord = new(0.66f, 0.48f, 0.3f);
                b.Stamp(W(0.6f, -1.3f), cord);
                b.Stamp(W(-0.4f, -1.8f), cord);
                b.Stamp(W(-1.4f, -2.2f), cord);
                b.Stamp(W(-2.4f, -2.5f), cord);
                b.Stamp(W(-3.4f, -2.7f), cord);
                b.Stamp(W(3.8f, -1.2f), cord);
                break;
            default:
                Color strap = new(0.34f, 0.22f, 0.14f);
                Color brass = new(0.72f, 0.54f, 0.24f);
                Color amber = new(0.98f, 0.62f, 0.16f);
                Row(-0.4f, -4.6f, 0.4f, strap);
                Row(-1.3f, 0.8f, 4.4f, brass);
                Row(-0.4f, 0.8f, 4.4f, amber);
                Row(0.5f, 0.8f, 4.4f, amber.Shadowed(0.15f));
                Row(1.3f, 1.2f, 4f, brass.Shadowed(0.2f));
                b.Stamp(W(2f, -0.4f), Colors.White);
                break;
        }
    }
}
