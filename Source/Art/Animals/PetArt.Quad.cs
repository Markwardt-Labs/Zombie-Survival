namespace Markwardt.ZombieSurvival;

public static partial class PetArt
{
    private enum EarShape
    {
        None,
        Point,
        Round,
        Long,
    }

    private enum TailShape
    {
        None,
        Long,
        Puff,
        Stub,
    }

    private enum Marks
    {
        None,
        Stripes,
        Patches,
        Mask,
        Socks,
        Belly,
        Quills,
    }

    private sealed record QuadLook(int BodyW, int BodyH, int Leg, int HeadW, int HeadH, int HeadRise, int Ear, EarShape Ears, int TailLen, TailShape Tail, Color Fur, Color Belly, Color Inner, Color Eye, Marks Marks, Color Accent);

    private static Color Hex(int rgb)
        => StreetPalette.Hex(rgb);

    // The four legged animals: kitten, rabbit, hamster, guinea pig and ferret. A look is a size table and a palette; the poses (stand, walk, sit or groom, curl up to sleep) are the same for all of them.
    private static QuadLook QuadLookOf(PetSpecies species, int v)
    {
        Color pink = Hex(0xe0a0a0);
        Color dark = Hex(0x14121a);
        return species switch
        {
            PetSpecies.Hedgehog => v switch
            {
                1 => new QuadLook(8, 5, 1, 4, 3, 0, 1, EarShape.Round, 0, TailShape.None, Hex(0xeee4d0), Hex(0xfaf4e6), pink, Hex(0xb03a48), Marks.Quills, Hex(0xc8bca4)),
                2 => new QuadLook(8, 5, 1, 4, 3, 0, 1, EarShape.Round, 0, TailShape.None, Hex(0x5a5048), Hex(0x8a7c6c), pink, dark, Marks.Quills, Hex(0x2a2622)),
                _ => new QuadLook(8, 5, 1, 4, 3, 0, 1, EarShape.Round, 0, TailShape.None, Hex(0xb8956a), Hex(0xe8d8b8), pink, dark, Marks.Quills, Hex(0x5a4430)),
            },
            PetSpecies.Mouse => v switch
            {
                1 => new QuadLook(6, 3, 1, 3, 3, 0, 1, EarShape.Round, 5, TailShape.Long, Hex(0xf4f0ea), Hex(0xffffff), pink, Hex(0xd04a58), Marks.None, pink),
                2 => new QuadLook(6, 3, 1, 3, 3, 0, 1, EarShape.Round, 5, TailShape.Long, Hex(0x7a5a3e), Hex(0xc8a888), pink, dark, Marks.Belly, Hex(0xe8d8c0)),
                _ => new QuadLook(6, 3, 1, 3, 3, 0, 1, EarShape.Round, 5, TailShape.Long, Hex(0x9a9aa4), Hex(0xd8d4d0), pink, dark, Marks.None, Hex(0x6a6a74)),
            },
            PetSpecies.Kitten => v switch
            {
                4 => new QuadLook(8, 5, 2, 5, 5, 1, 2, EarShape.Point, 5, TailShape.Long, Hex(0xd88a3a), Hex(0xf0c890), pink, Hex(0x78c898), Marks.Stripes, Hex(0xa8602a)),
                5 => new QuadLook(8, 5, 2, 5, 5, 1, 2, EarShape.Point, 5, TailShape.Long, Hex(0x2e2a30), Hex(0x4a3a30), pink, Hex(0xe0c030), Marks.Patches, Hex(0xd07a30)),
                1 => new QuadLook(8, 5, 2, 5, 5, 1, 2, EarShape.Point, 5, TailShape.Long, Hex(0x2a2830), Hex(0x3a3842), pink, Hex(0xd8e060), Marks.None, Hex(0xe0dcd4)),
                2 => new QuadLook(8, 5, 2, 5, 5, 1, 2, EarShape.Point, 5, TailShape.Long, Hex(0xf0e6d6), Hex(0xfaf4ea), pink, Hex(0x78b0d8), Marks.Patches, Hex(0xd88a3a)),
                3 => new QuadLook(8, 5, 2, 5, 5, 1, 2, EarShape.Point, 5, TailShape.Long, Hex(0x7a808c), Hex(0x9aa0aa), pink, Hex(0xd8e060), Marks.Socks, Hex(0xe0dcd4)),
                _ => new QuadLook(8, 5, 2, 5, 5, 1, 2, EarShape.Point, 5, TailShape.Long, Hex(0x9a7a52), Hex(0xc4a47a), pink, Hex(0xd8e060), Marks.Stripes, Hex(0x5a4430)),
            },
            PetSpecies.Rabbit => v switch
            {
                4 => new QuadLook(9, 6, 2, 5, 4, 2, 5, EarShape.Long, 2, TailShape.Puff, Hex(0x26242a), Hex(0x3e3c44), pink, Hex(0xd8c040), Marks.Socks, Hex(0xf0eee8)),
                5 => new QuadLook(9, 6, 2, 5, 4, 2, 5, EarShape.Long, 2, TailShape.Puff, Hex(0xc89a62), Hex(0xf0dcb8), pink, dark, Marks.Mask, Hex(0x7a5a3a)),
                1 => new QuadLook(9, 6, 2, 5, 4, 2, 5, EarShape.Long, 2, TailShape.Puff, Hex(0xf0eee8), Hex(0xffffff), pink, Hex(0xd04a58), Marks.None, Hex(0xffffff)),
                2 => new QuadLook(9, 6, 2, 5, 4, 2, 5, EarShape.Long, 2, TailShape.Puff, Hex(0x8a8c92), Hex(0xb4b6bc), pink, dark, Marks.None, Hex(0xe8e8ec)),
                3 => new QuadLook(9, 6, 2, 5, 4, 2, 5, EarShape.Long, 2, TailShape.Puff, Hex(0xeeeae2), Hex(0xffffff), pink, dark, Marks.Patches, Hex(0x2a2830)),
                _ => new QuadLook(9, 6, 2, 5, 4, 2, 5, EarShape.Long, 2, TailShape.Puff, Hex(0x9a7a5a), Hex(0xd4bc9a), pink, dark, Marks.None, Hex(0xf0e8d8)),
            },
            PetSpecies.Hamster => v switch
            {
                1 => new QuadLook(7, 5, 1, 4, 4, 0, 1, EarShape.Round, 1, TailShape.Stub, Hex(0xe8e4dc), Hex(0xfaf8f2), pink, dark, Marks.Patches, Hex(0x8a8a92)),
                2 => new QuadLook(7, 5, 1, 4, 4, 0, 1, EarShape.Round, 1, TailShape.Stub, Hex(0x6a6a72), Hex(0xd8d4cc), pink, dark, Marks.Belly, Hex(0xd8d4cc)),
                _ => new QuadLook(7, 5, 1, 4, 4, 0, 1, EarShape.Round, 1, TailShape.Stub, Hex(0xd8a050), Hex(0xf8ecd0), pink, dark, Marks.Belly, Hex(0xf8ecd0)),
            },
            PetSpecies.GuineaPig => v switch
            {
                1 => new QuadLook(9, 5, 1, 4, 4, 0, 1, EarShape.Round, 0, TailShape.None, Hex(0x7a5236), Hex(0x9a7250), pink, dark, Marks.None, Hex(0xe8dcc8)),
                2 => new QuadLook(9, 5, 1, 4, 4, 0, 1, EarShape.Round, 0, TailShape.None, Hex(0xf0ece4), Hex(0xffffff), pink, dark, Marks.Patches, Hex(0x2a2830)),
                _ => new QuadLook(9, 5, 1, 4, 4, 0, 1, EarShape.Round, 0, TailShape.None, Hex(0xe8e0d4), Hex(0xfaf6ee), pink, dark, Marks.Patches, Hex(0xd88a3a)),
            },
            _ => v switch
            {
                1 => new QuadLook(10, 3, 2, 4, 3, 0, 1, EarShape.Round, 4, TailShape.Long, Hex(0xf2eadc), Hex(0xfff8ee), pink, Hex(0xd04a58), Marks.None, pink),
                2 => new QuadLook(10, 3, 2, 4, 3, 0, 1, EarShape.Round, 4, TailShape.Long, Hex(0xa8a8b0), Hex(0xc4c4cc), pink, dark, Marks.Mask, Hex(0x3a3640)),
                _ => new QuadLook(10, 3, 2, 4, 3, 0, 1, EarShape.Round, 4, TailShape.Long, Hex(0x7a5a3a), Hex(0xb08a5a), pink, dark, Marks.Mask, Hex(0x2e2218)),
            },
        };
    }

    private static PixelCanvas Quad(QuadLook look, PetClip clip, int frame)
    {
        int tailRoom = look.Tail == TailShape.None ? 0 : look.Tail == TailShape.Long ? look.TailLen - 1 : look.TailLen;
        int bodyX = 1 + tailRoom;
        int top = 1 + look.Ear;
        int width = bodyX + look.BodyW + (look.HeadW / 2) + 2;
        int height = top + look.HeadRise + look.BodyH + look.Leg + 1;
        PixelCanvas c = new(width, height);
        bool sitting = clip == PetClip.Rest;
        bool sleeping = clip == PetClip.Nap;
        int leg = sitting || sleeping ? 0 : look.Leg;
        int bodyH = sleeping ? Math.Max(3, look.BodyH + look.Leg - 1 + frame) : sitting ? look.BodyH + look.Leg : look.BodyH;
        int bodyTop = height - 1 - leg - bodyH;
        int headX = bodyX + look.BodyW - (look.HeadW / 2) - (sleeping ? 1 : 0);
        int headY = sleeping ? bodyTop + 1 : sitting ? bodyTop - look.HeadRise - (frame == 1 ? -2 : 0) : top + (clip == PetClip.Idle && frame == 1 ? 1 : 0);
        if (sitting && frame == 1)
        {
            headX -= 1;
        }

        headY = Math.Max(top, headY);
        Color fur = look.Fur;
        Color far = fur.Shadowed(0.2f);
        if (leg > 0)
        {
            int swing = clip == PetClip.Walk ? new[] { 1, 0, -1, 0 }[frame] : 0;
            LegAt(c, bodyX + 2 - swing, bodyTop + bodyH - 1, leg + 1, far, true);
            LegAt(c, bodyX + look.BodyW - 3 + swing, bodyTop + bodyH - 1, leg + 1, far, true);
        }

        Tail(c, look, bodyX, bodyTop, bodyH, clip, frame);
        c.Ellipse(bodyX, bodyTop, look.BodyW, bodyH, fur);
        if (bodyH >= 3)
        {
            c.Ellipse(bodyX + 1, bodyTop + (bodyH / 2), look.BodyW - 2, Math.Max(1, (bodyH + 1) / 2), look.Belly);
        }

        c.Ellipse(headX, headY, look.HeadW, look.HeadH, fur);
        Ears(c, look, headX, headY, sleeping);
        if (leg > 0)
        {
            int swing = clip == PetClip.Walk ? new[] { 1, 0, -1, 0 }[frame] : 0;
            // The legs stand in a hind pair and a front pair with the belly clear between them, so they never read as a comb.
            LegAt(c, bodyX + 1 + swing, bodyTop + bodyH - 1, leg + 1, fur, false);
            LegAt(c, bodyX + look.BodyW - 2 - swing, bodyTop + bodyH - 1, leg + 1, fur, false);
            if (look.Ears == EarShape.Long)
            {
                // A rabbit rests on a long hind foot.
                c.Rect(bodyX + 2 + swing, bodyTop + bodyH - 1 + leg, 2, 1, fur.Shadowed(0.1f));
            }
        }
        else if (!sleeping)
        {
            c.Ellipse(headX + 1, bodyTop + bodyH - 2, Math.Max(2, look.HeadW - 1), 2, fur.Highlighted(0.1f));
        }

        // The face: an eye, closed asleep, and a nose at the tip.
        int eyeY = headY + Math.Max(0, (look.HeadH / 2) - 1);
        if (sleeping)
        {
            c.Set(headX + look.HeadW - 2, eyeY + 1, Hex(0x2a2220));
        }
        else
        {
            c.Set(headX + look.HeadW - 2, eyeY, look.Eye);
        }

        c.Set(headX + look.HeadW, headY + (look.HeadH / 2), look.Inner);
        Mark(c, look, bodyX, bodyTop, bodyH, headX, headY);
        return c;
    }

    private static void LegAt(PixelCanvas c, int x, int y, int length, Color color, bool far)
    {
        for (int i = 0; i < length; i++)
        {
            c.Set(x, y + i, i == length - 1 && !far ? color.Shadowed(0.1f) : color);
        }
    }

    private static void Tail(PixelCanvas c, QuadLook look, int bodyX, int bodyTop, int bodyH, PetClip clip, int frame)
    {
        int lift = clip == PetClip.Idle && frame == 1 ? 1 : 0;
        switch (look.Tail)
        {
            case TailShape.Long:
                int baseY = clip == PetClip.Nap ? bodyTop + bodyH - 2 : bodyTop + 1;
                int tipY = clip == PetClip.Nap ? baseY : Math.Max(1, baseY - (look.TailLen / 2) - lift);
                c.Line(bodyX + 1, baseY, Math.Max(1, bodyX - look.TailLen + 1), tipY, look.Fur.Shadowed(0.1f), 1);
                break;
            case TailShape.Puff:
                c.Ellipse(Math.Max(0, bodyX - look.TailLen + 1), bodyTop + 1, look.TailLen + 1, look.TailLen + 1, look.Belly);
                break;
            case TailShape.Stub:
                c.Set(Math.Max(0, bodyX), bodyTop + 1, look.Fur.Shadowed(0.2f));
                break;
        }
    }

    private static void Ears(PixelCanvas c, QuadLook look, int headX, int headY, bool flat)
    {
        if (look.Ears == EarShape.None)
        {
            return;
        }

        int lengths = flat ? Math.Max(1, look.Ear - 2) : look.Ear;
        foreach ((int dx, float shade) in new[] { (0, 0.18f), (2, 0f) })
        {
            int ex = headX + dx;
            switch (look.Ears)
            {
                case EarShape.Long:
                    c.Rect(ex, headY - lengths + 1, 2, lengths, look.Fur.Shadowed(shade));
                    c.Set(ex + (dx == 0 ? 0 : 1), headY - lengths + 2, look.Inner);
                    c.Set(ex + (dx == 0 ? 0 : 1), headY - lengths + 3, look.Inner);
                    break;
                case EarShape.Point:
                    c.Polygon([new Vector2I(ex, headY + 1), new Vector2I(ex + 1, headY - lengths + 1), new Vector2I(ex + 3, headY + 1)], look.Fur.Shadowed(shade));
                    c.Set(ex + 1, headY, look.Inner);
                    break;
                default:
                    c.Set(ex, headY, look.Fur.Shadowed(shade + 0.1f));
                    break;
            }
        }
    }

    // Coat markings painted over the shape: tabby stripes, patches of a second color, a dark mask, white socks and a pale belly.
    private static void Mark(PixelCanvas c, QuadLook look, int bodyX, int bodyTop, int bodyH, int headX, int headY)
    {
        if (look.Marks == Marks.None)
        {
            return;
        }

        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                Color pixel = c.Get(x, y);
                if (pixel.A < 0.5f || pixel == look.Eye || pixel == look.Inner || pixel == Hex(0x14121a))
                {
                    continue;
                }

                switch (look.Marks)
                {
                    case Marks.Stripes when (x + (y * 2)) % 4 == 0:
                        c.Put(x, y, look.Accent);
                        break;
                    case Marks.Patches when (((x / 3) * 7) + ((y / 3) * 5)) % 4 == 0:
                        c.Put(x, y, look.Accent);
                        break;
                    case Marks.Mask when x >= headX + 2 && y >= headY && y < headY + look.HeadH - 1:
                        c.Put(x, y, look.Accent);
                        break;
                    case Marks.Quills when y < bodyTop + bodyH - 1 && x < headX && (x + y) % 2 == 0:
                        c.Put(x, y, look.Accent);
                        break;
                    case Marks.Socks when y >= c.Height - 3:
                        c.Put(x, y, look.Accent);
                        break;
                    case Marks.Belly when y >= bodyTop + bodyH - 2 && x > bodyX && x < bodyX + look.BodyW - 1:
                        c.Put(x, y, look.Accent);
                        break;
                }
            }
        }
    }
}
