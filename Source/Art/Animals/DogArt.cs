namespace Markwardt.ZombieSurvival;

/// <summary>Paints the dogs: a side view body, painted in code from a pose and a breed palette, with four walk frames, an idle, a sit with a wagging tail, a bark, a bite and a lying down frame.</summary>
public static class DogArt
{
    /// <summary>The width of a frame.</summary>
    public static readonly int Width = 44;

    /// <summary>The height of a frame.</summary>
    public static readonly int Height = 32;

    /// <summary>The x of the point that stands on the ground.</summary>
    public static readonly int FeetX = 22;

    /// <summary>The y of the point that stands on the ground.</summary>
    public static readonly int FeetY = 30;

    private static readonly Dictionary<(DogBreed, int, int), DogFrames> cache = [];

    /// <summary>The number of builds (ears, tail, snout and body, see <see cref="DogPalette.Of(DogBreed, int, int)"/>) on top of the breed and coat; build 0 is the plain breed.</summary>
    public static readonly int Traits = 12;

    /// <summary>The number of coat colourings a breed comes in, from <see cref="DogPalette.Of(DogBreed, int)"/>.</summary>
    public static readonly int Coats = 9;

    /// <summary>Returns the frames of a breed, painted the first time.</summary>
    public static DogFrames Frames(DogBreed breed, int coat = 0, int trait = 0)
    {
        if (!cache.TryGetValue((breed, coat, trait), out DogFrames? frames))
        {
            frames = Build(breed, coat, trait);
            cache[(breed, coat, trait)] = frames;
        }

        return frames;
    }

    /// <summary>Paints one frame.</summary>
    public static PixelCanvas Paint(DogBreed breed, DogPose pose, int coat = 0, int trait = 0)
    {
        PixelCanvas c = new(Width, Height);
        DogPalette p = DogPalette.Of(breed, coat, trait);
        if (pose.Lie)
        {
            Lying(c, p, pose);
        }
        else if (pose.Sit)
        {
            Sitting(c, p, pose);
        }
        else
        {
            Standing(c, p, pose);
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static DogFrames Build(DogBreed breed, int coat, int trait)
    {
        Texture2D Make(DogPose pose)
            => Paint(breed, pose, coat, trait).ToTexture();

        return new DogFrames
        {
            Idle = [Make(new DogPose { Bob = 0 }), Make(new DogPose { Bob = 1 })],
            Walk = [Make(new DogPose { Walk = 0f, Bob = 0 }), Make(new DogPose { Walk = 0.25f, Bob = 1 }), Make(new DogPose { Walk = 0.5f, Bob = 0 }), Make(new DogPose { Walk = 0.75f, Bob = 1 })],
            Sit = [Make(new DogPose { Sit = true, Tail = 0 }), Make(new DogPose { Sit = true, Tail = 2 })],
            Bark = [Make(new DogPose { HeadUp = 3, Mouth = true, Tail = 2 }), Make(new DogPose { HeadUp = 2, Mouth = false, Tail = 2 })],
            Bite = [Make(new DogPose { Lunge = 3, Mouth = true, Walk = 0.25f }), Make(new DogPose { Lunge = 5, Mouth = false, Walk = 0.5f })],
            Down =
            [
                Make(new DogPose { Lie = true }), Make(new DogPose { Lie = true, Bob = 1 }),
                Make(new DogPose { Lie = true, Rest = 1 }), Make(new DogPose { Lie = true, Rest = 1, Bob = 1 }),
                Make(new DogPose { Lie = true, Rest = 2, Tail = 0 }), Make(new DogPose { Lie = true, Rest = 2, Tail = 2, Mouth = true }),
            ],
        };
    }

    private static void Standing(PixelCanvas c, DogPalette p, DogPose pose)
    {
        int lean = pose.Lunge;
        int bob = pose.Bob;
        int up = pose.HeadUp;
        int bodyY = 13 + bob + (lean > 0 ? 1 : 0);
        float walk = pose.Walk;
        Tail(c, p, 9, bodyY + 1, pose.Tail, walk >= 0f);

        Legs(c, p, walk, lean, bodyY, true, pose.Run);
        for (int x = 11; pose.Bristle > 0 && x <= 27; x += 2)
        {
            int tall = pose.Bristle + ((x / 2) % 2) - 1;
            c.Rect(x, bodyY - tall + (x < 14 ? 1 : 0), 1, tall + 2, p.Dark);
        }

        c.Ellipse(9, bodyY, 21, p.Stocky ? 12 : 10, p.Coat);
        c.Ellipse(11, bodyY, 17, 4, p.Light);
        c.Ellipse(11, bodyY + 4, 13, 6, p.Patch);
        c.Ellipse(12, bodyY + (p.Stocky ? 7 : 6), p.Stocky ? 21 : 19, 4, p.Belly);
        c.Rect(15, bodyY + (p.Stocky ? 10 : 9), 10, 1, p.Dark);
        for (int x = 18; pose.Gaunt && x <= 21; x += 3)
        {
            c.Line(x + 1, bodyY + 4, x, bodyY + 6, p.Coat.Darkened(0.22f), 1);
        }

        Legs(c, p, walk, lean, bodyY, false, pose.Run);

        int headX = 27 + lean;
        int headY = 6 + bob - up + (lean > 2 ? 3 : 0);
        c.Ellipse(24 + lean, headY + 4, 7, 9, p.Coat);
        Head(c, p, headX, headY, pose.Mouth, up > 0);
    }

    private static void Legs(PixelCanvas c, DogPalette p, float walk, int lean, int bodyY, bool far, bool run)
    {
        int top = bodyY + 7;
        int bottom = 29;
        Color color = far ? p.Dark : p.Coat;
        Color paw = far ? p.Dark.Darkened(0.1f) : p.Belly;
        int rear = far ? 15 : 10;
        int front = far ? 28 : 23;
        float phase = walk < 0f ? 0f : walk;
        float swing = walk < 0f ? 0f : MathF.Sin(phase * MathF.Tau);
        float swingFar = walk < 0f ? 0f : MathF.Sin((phase + 0.5f) * MathF.Tau);
        int rearOffset = (int)MathF.Round((far ? swingFar : swing) * 3f);
        int frontOffset = (int)MathF.Round((far ? swing : swingFar) * 3f);
        if (lean > 0)
        {
            rearOffset = -2 - (far ? 0 : 1);
            frontOffset = 3 + (far ? 0 : 1) + (lean / 3);
        }

        int rearLift = walk >= 0f && rearOffset > 1 ? 1 : 0;
        int frontLift = walk >= 0f && frontOffset > 1 ? 1 : 0;
        if (run && walk >= 0f)
        {
            // A gallop throws both pairs apart and then gathers them under the body, clear of the ground.
            float reach = MathF.Cos((phase + (far ? 0.08f : 0f)) * MathF.Tau);
            rearOffset = (int)MathF.Round(reach * -5f);
            frontOffset = (int)MathF.Round(reach * 5f);
            rearLift = reach < -0.5f ? 3 : reach > 0.5f ? 1 : 0;
            frontLift = reach < -0.5f ? 3 : reach > 0.5f ? 1 : 0;
        }
        Color? rim = far ? null : Rim(p);
        Leg(c, rear + rearOffset, top, bottom - rearLift, color, paw, rim);
        Leg(c, front + frontOffset, top, bottom - frontLift, color, paw, rim);
    }

    // The line that keeps one limb apart from the limb or flank behind it.
    private static Color Rim(DogPalette p)
        => p.Coat.Darkened(0.5f);

    private static void Leg(PixelCanvas c, int x, int top, int bottom, Color color, Color paw, Color? rim)
    {
        if (rim is { } line)
        {
            c.Rect(x - 1, top + 2, 1, bottom - top - 2, line);
            c.Rect(x + 3, top + 2, 1, bottom - top - 4, line);
        }

        c.Rect(x, top, 3, bottom - top, color);
        c.Rect(x, bottom - 2, 4, 2, paw);
    }

    private static void Head(PixelCanvas c, DogPalette p, int x, int y, bool mouth, bool raised)
    {
        c.Ellipse(x, y, 10, 9, p.Coat);
        c.Rect(x + 1, y + 1, 7, 2, p.Light);
        if (p.Mask)
        {
            c.Ellipse(x + 3, y + 3, 7, 6, p.Muzzle);
            c.Rect(x + 4, y + 1, 2, 3, p.Dark);
        }

        int snoutY = y + 4;
        int snout = p.Snout switch { 1 => -2, 2 => 2, _ => 0 };
        c.Rect(x + 8, snoutY, 5 + snout, 4, p.Muzzle);
        c.Rect(x + 12 + snout, snoutY, 2, 2, StreetPalette.Outline);
        if (mouth)
        {
            c.Rect(x + 8, snoutY + 3, 5, 1, StreetPalette.Hex(0x7a1c22));
            c.Rect(x + 8, snoutY + 4, 4, 2, p.Muzzle.Darkened(0.15f));
            c.Set(x + 9, snoutY + 3, StreetPalette.Hex(0xf2f2ee));
            c.Set(x + 11, snoutY + 3, StreetPalette.Hex(0xf2f2ee));
        }
        else
        {
            c.Rect(x + 8, snoutY + 3, 4, 1, p.Muzzle.Darkened(0.2f));
        }

        c.Rect(x + 6, y + 3, 1, 2, StreetPalette.Outline);
        c.Set(x + 6, y + 3, StreetPalette.Hex(0xf6f0e0));
        int ears = p.EarShape == 0 ? (p.Floppy ? 2 : 4) : p.EarShape;
        if (ears == 2)
        {
            c.Polygon([new(x + 1, y + 2), new(x + 6, y + 2), new(x + 5, y + 11), new(x, y + 9)], p.Ear);
            c.Rect(x + 1, y + 3, 1, 5, p.Ear.Lightened(0.12f));
        }
        else if (ears == 1)
        {
            c.Polygon([new(x, y + 2), new(x + 2, y - 7), new(x + 6, y + 2)], p.Ear);
            c.Polygon([new(x + 5, y + 2), new(x + 8, y - 6), new(x + 10, y + 3)], p.Ear.Darkened(0.15f));
            c.Set(x + 2, y - 3, p.Ear.Lightened(0.3f));
        }
        else if (ears == 3)
        {
            c.Polygon([new(x + 1, y + 2), new(x + 3, y - 3), new(x + 6, y + 2)], p.Ear);
            c.Polygon([new(x + 2, y - 3), new(x + 7, y - 1), new(x + 6, y + 2)], p.Ear.Darkened(0.12f));
            c.Set(x + 3, y - 1, p.Ear.Lightened(0.25f));
        }
        else
        {
            c.Polygon([new(x + 1, y + 2), new(x + 3, y - 4), new(x + 6, y + 2)], p.Ear);
            c.Polygon([new(x + 5, y + 2), new(x + 7, y - 3), new(x + 9, y + 3)], p.Ear.Darkened(0.15f));
            c.Set(x + 3, y - 1, p.Ear.Lightened(0.25f));
        }
    }

    private static void Tail(PixelCanvas c, DogPalette p, int x, int y, int tail, bool moving)
    {
        int lift = tail switch { 0 => -2, 1 => 2, _ => 7 };
        if (moving)
        {
            lift = 5;
        }

        if (p.TailShape == 2)
        {
            c.Rect(x - 3, y - 1, 5, 3, p.Coat);
            c.Rect(x - 4, y - 1, 1, 2, p.TailTip);
            return;
        }

        if (p.TailShape == 1)
        {
            c.Polygon([new(x + 2, y), new(x - 3, y - lift - 1), new(x - 7, y - lift - 3), new(x - 8, y - lift + 1), new(x - 4, y + 5), new(x + 2, y + 5)], p.Coat);
            c.Rect(x - 8, y - lift - 2, 3, 3, p.TailTip);
            c.Rect(x - 5, y - lift, 3, 1, p.Light);
            return;
        }

        if (p.TailShape == 3)
        {
            c.Polygon([new(x + 2, y + 1), new(x - 5, y - lift - 2), new(x - 6, y - lift - 3), new(x - 6, y - lift - 1), new(x + 2, y + 3)], p.Coat);
            c.Set(x - 6, y - lift - 3, p.TailTip);
            return;
        }

        if (p.Curled)
        {
            c.Ellipse(x - 5, y - lift - 1, 7, 7, p.Coat);
            c.Ellipse(x - 3, y - lift + 1, 3, 3, p.Dark);
            c.Set(x - 4, y - lift - 1, p.TailTip);
            return;
        }

        c.Polygon([new(x + 2, y), new(x - 3, y - lift), new(x - 5, y - lift - 1), new(x - 4, y - lift + 2), new(x + 2, y + 4)], p.Coat);
        c.Rect(x - 5, y - lift - 1, 2, 2, p.TailTip);
    }

    private static void Sitting(PixelCanvas c, DogPalette p, DogPose pose)
    {
        int wag = pose.Tail;
        if (p.Curled)
        {
            c.Ellipse(1, 22 - (wag == 2 ? 3 : 0), 8, 7, p.Coat);
            c.Set(3, 23 - (wag == 2 ? 3 : 0), p.TailTip);
        }
        else
        {
            c.Polygon([new(10, 28), new(3, wag == 2 ? 22 : 27), new(1, wag == 2 ? 21 : 26), new(2, wag == 2 ? 24 : 29), new(10, 30)], p.Coat);
            c.Rect(1, wag == 2 ? 21 : 26, 2, 2, p.TailTip);
        }

        c.Ellipse(8, 17, 15, 13, p.Coat);
        c.Polygon([new(13, 14), new(24, 7), new(28, 12), new(25, 27), new(14, 27)], p.Coat);
        c.Polygon([new(13, 14), new(22, 8), new(24, 11), new(15, 18)], p.Patch);
        c.Ellipse(20, 15, 8, 14, p.Belly);
        // The far foreleg stands clear of the near one, and the folded haunch has its own edge with the hind paw lying out in front of it.
        Color rim = Rim(p);
        c.Rect(28, 17, 2, 12, p.Dark);
        c.Rect(28, 27, 3, 2, p.Belly.Darkened(0.2f));
        c.Ellipse(8, 18, 15, 12, rim);
        c.Ellipse(9, 19, 13, 11, p.Coat);
        c.Rect(12, 20, 6, 1, p.Light);
        c.Rect(13, 27, 9, 1, rim);
        c.Rect(15, 28, 7, 2, p.Belly);
        c.Rect(22, 18, 1, 11, rim);
        c.Rect(23, 18, 3, 11, p.Coat);
        c.Rect(23, 27, 4, 2, p.Belly);
        c.Rect(26, 20, 1, 7, rim);
        c.Ellipse(23, 6, 7, 9, p.Coat);
        Head(c, p, 24, 2, false, false);
    }

    private static void Lying(PixelCanvas c, DogPalette p, DogPose pose)
    {
        // The chest rises by a pixel with each breath; the tail beats once the dog holds itself up.
        int breath = pose.Rest == 1 ? 0 : pose.Bob;
        int tip = pose.Rest == 2 && pose.Tail > 1 ? 22 : 27;
        c.Rect(5, 25, 6, 3, p.Dark);
        c.Polygon([new(10, 26), new(3, tip), new(1, tip - 1), new(2, tip + 2), new(10, 29)], p.Coat);
        c.Ellipse(8, 19 - breath, 22, 11 + breath, p.Coat);
        c.Ellipse(10, 19 - breath, 18, 4, p.Light);
        c.Ellipse(11, 25, 18, 5, p.Belly);
        c.Ellipse(13, 21, 9, 6, p.Patch);
        c.Rect(26, 26, 7, 3, p.Dark);
        c.Rect(27, 28, 5, 1, p.Belly);
        c.Rect(15, 27, 5, 2, p.Dark);
        switch (pose.Rest)
        {
            case 1:
                Licking(c, p, pose.Bob);
                break;
            case 2:
                Propped(c, p, pose.Mouth);
                break;
            default:
                c.Ellipse(29, 18, 11, 10, p.Coat);
                c.Rect(36, 23, 6, 4, p.Muzzle);
                c.Rect(40, 23, 2, 2, StreetPalette.Outline);
                c.Rect(34, 21, 3, 1, StreetPalette.Outline);
                if (p.Floppy)
                {
                    c.Polygon([new(30, 19), new(35, 19), new(34, 28), new(29, 26)], p.Ear);
                }
                else
                {
                    c.Polygon([new(30, 19), new(31, 13), new(35, 19)], p.Ear);
                }

                break;
        }
    }

    // The neck curls back over the body and the tongue goes to the flank, bobbing as it licks.
    private static void Licking(PixelCanvas c, DogPalette p, int dip)
    {
        c.Ellipse(24, 15, 9, 10, p.Coat);
        c.Ellipse(18, 12 + dip, 10, 9, p.Coat);
        c.Rect(13, 18 + dip, 7, 4, p.Muzzle);
        c.Rect(13, 18 + dip, 2, 2, StreetPalette.Outline);
        c.Rect(21, 15 + dip, 2, 1, StreetPalette.Outline);
        c.Rect(14, 22 + dip, 3, 2, new Color(0.86f, 0.4f, 0.42f));
        if (p.Floppy)
        {
            c.Polygon([new(23, 13 + dip), new(27, 14 + dip), new(26, 22 + dip), new(22, 20 + dip)], p.Ear);
        }
        else
        {
            c.Polygon([new(23, 13 + dip), new(27, 8 + dip), new(28, 15 + dip)], p.Ear);
        }
    }

    // Up on the forelegs, chest and head raised, nearly ready to stand.
    private static void Propped(PixelCanvas c, DogPalette p, bool mouth)
    {
        c.Ellipse(21, 14, 11, 13, p.Coat);
        c.Rect(27, 22, 3, 6, p.Coat);
        c.Rect(27, 26, 9, 3, p.Coat);
        c.Rect(33, 27, 4, 2, p.Belly);
        Head(c, p, 27, 7, mouth, false);
    }
}
