namespace Markwardt.ZombieSurvival;

public static partial class PetArt
{
    private sealed record BirdLook(int BodyW, int BodyH, int HeadS, int Tail, int Leg, int Crest, int BeakLen, bool Flat, Color Body, Color Head, Color Belly, Color Wing, Color Beak, Color Legs, Color Comb, bool Speckled);

    private static BirdLook BirdLookOf(PetSpecies species, int v)
    {
        Color beak = Hex(0xd8a850);
        Color leg = Hex(0xc08a68);
        return species switch
        {
            PetSpecies.Sparrow => v switch
            {
                1 => new BirdLook(7, 5, 4, 3, 2, 0, 1, false, Hex(0x9a8a78), Hex(0x8a5a3a), Hex(0xd0c4b0), Hex(0x6a5a48), Hex(0x4a4038), leg, Hex(0xf0e8d8), false),
                2 => new BirdLook(7, 5, 4, 3, 2, 0, 1, false, Hex(0x8a8a90), Hex(0x6a6a74), Hex(0xcacace), Hex(0x5a5a62), Hex(0x4a4038), leg, Hex(0xf0e8d8), false),
                _ => new BirdLook(7, 5, 4, 3, 2, 0, 1, false, Hex(0x9a6a40), Hex(0x7a5a3a), Hex(0xcaba98), Hex(0x5a4028), Hex(0x4a4038), leg, Hex(0xf0e8d8), true),
            },
            PetSpecies.Canary => v switch
            {
                1 => new BirdLook(7, 5, 4, 3, 2, 0, 1, false, Hex(0xe89a30), Hex(0xf0b040), Hex(0xf8d078), Hex(0xc87820), Hex(0xe0a070), leg, Hex(0xf0e8d8), false),
                2 => new BirdLook(7, 5, 4, 3, 2, 0, 1, false, Hex(0xf0f0e8), Hex(0xfafaf4), Hex(0xffffff), Hex(0xd0d0c8), Hex(0xe0a070), leg, Hex(0xf0e8d8), false),
                _ => new BirdLook(7, 5, 4, 3, 2, 0, 1, false, Hex(0xf0d040), Hex(0xf8e060), Hex(0xfcee98), Hex(0xd0aa20), Hex(0xe0a070), leg, Hex(0xf0e8d8), false),
            },
            PetSpecies.Parrot => v switch
            {
                1 => new BirdLook(7, 7, 5, 6, 2, 0, 2, false, Hex(0xd83a2a), Hex(0xe84a38), Hex(0xe85a48), Hex(0x2a5ad0), Hex(0xf0e8d0), Hex(0x6a6a72), Hex(0xf0e8d8), false),
                2 => new BirdLook(7, 7, 5, 6, 2, 0, 2, false, Hex(0x3a6ad0), Hex(0x4a7ae0), Hex(0xe8d048), Hex(0x2a4aa0), Hex(0x2a2a30), Hex(0x6a6a72), Hex(0xf0e8d8), false),
                3 => new BirdLook(7, 7, 5, 6, 2, 0, 2, false, Hex(0x8a8e9a), Hex(0x9a9ea8), Hex(0xa8acb6), Hex(0x6a6e7a), Hex(0x2a2a30), Hex(0x6a6a72), Hex(0xd83a2a), false),
                _ => new BirdLook(7, 7, 5, 6, 2, 0, 2, false, Hex(0x4aa84a), Hex(0x5ab85a), Hex(0x7ac86a), Hex(0x2a7a3a), Hex(0xe8c040), Hex(0x6a6a72), Hex(0xd83a2a), false),
            },
            PetSpecies.Crow => v switch
            {
                1 => new BirdLook(9, 6, 5, 4, 2, 0, 2, false, Hex(0x8a8e94), Hex(0x22222a), Hex(0x9ea2a8), Hex(0x2a2a32), Hex(0x4a4a52), Hex(0x4a4a52), Hex(0xf0e8d8), false),
                2 => new BirdLook(9, 6, 5, 4, 2, 0, 2, false, Hex(0x2e2e38), Hex(0x8a8e9c), Hex(0x3e3e4a), Hex(0x1e1e26), Hex(0x3a3a42), Hex(0x3a3a42), Hex(0xf0e8d8), false),
                _ => new BirdLook(9, 6, 5, 4, 2, 0, 2, false, Hex(0x2a2a34), Hex(0x34343e), Hex(0x3e3e4a), Hex(0x1e1e26), Hex(0x6a6a72), Hex(0x4a4a52), Hex(0xf0e8d8), false),
            },
            PetSpecies.Chicken => v switch
            {
                1 => new BirdLook(9, 6, 5, 4, 2, 2, 1, false, Hex(0xa8602e), Hex(0xb8702e), Hex(0xc88a4a), Hex(0x8a4a22), Hex(0xe8b030), Hex(0xd8a850), Hex(0xd83a2a), false),
                2 => new BirdLook(9, 6, 5, 4, 2, 2, 1, false, Hex(0x7a6a58), Hex(0x6a5a48), Hex(0x9a8a76), Hex(0x5a4a3a), Hex(0xe8b030), Hex(0xd8a850), Hex(0xd83a2a), true),
                _ => new BirdLook(9, 6, 5, 4, 2, 2, 1, false, Hex(0xf0eee6), Hex(0xfaf8f2), Hex(0xffffff), Hex(0xd8d4c8), Hex(0xe8b030), Hex(0xd8a850), Hex(0xd83a2a), false),
            },
            _ => v switch
            {
                1 => new BirdLook(6, 4, 4, 1, 1, 0, 2, true, Hex(0x8a6a42), Hex(0x9a7a50), Hex(0xe8d8a8), Hex(0x6a4a2a), Hex(0xe89a30), Hex(0xe89a30), Hex(0xf0e8d8), false),
                2 => new BirdLook(6, 4, 4, 1, 1, 0, 2, true, Hex(0x2a2a2e), Hex(0x34343a), Hex(0xf0d850), Hex(0x1e1e22), Hex(0xe89a30), Hex(0xe89a30), Hex(0xf0e8d8), false),
                _ => new BirdLook(6, 4, 4, 1, 1, 0, 2, true, Hex(0xf0d850), Hex(0xf8e468), Hex(0xfcf0a0), Hex(0xd0b030), Hex(0xe89a30), Hex(0xe89a30), Hex(0xf0e8d8), false),
            },
        };
    }

    // Birds, standing on their bottom row. Frames of walking swing the legs and bob the head; resting shows the beak open then the head turned back to preen; asleep the head is tucked into a puffed body; fluttering beats the wings up and down with the feet trailing.
    private static PixelCanvas Bird(BirdLook look, PetClip clip, int frame)
    {
        int headY = 1 + look.Crest;
        int bodyTop = headY + (look.HeadS / 2);
        int width = 1 + look.Tail + look.BodyW + (look.HeadS / 2) + look.BeakLen + 2;
        int height = bodyTop + look.BodyH + look.Leg + 1;
        PixelCanvas c = new(width, height);
        bool sleeping = clip == PetClip.Nap;
        bool preening = clip == PetClip.Rest && frame == 1;
        int bodyX = 1 + look.Tail;
        int bodyH = sleeping ? look.BodyH + 1 + frame : look.BodyH;
        int top = sleeping ? height - 1 - look.Leg - bodyH + (look.Leg > 1 ? 1 : 0) : bodyTop;
        int bob = clip == PetClip.Walk ? new[] { 1, 0, 0, 1 }[frame] : 0;
        int headX = bodyX + look.BodyW - (look.HeadS / 2) + bob;
        int hy = sleeping ? top : preening ? headY + 2 : headY + (clip == PetClip.Idle && frame == 1 ? 1 : 0);
        if (preening)
        {
            headX -= 2;
        }

        // The tail first, behind the body.
        int tailTip = clip == PetClip.Flutter ? top : top + look.BodyH - 1;
        c.Polygon([new Vector2I(bodyX + 2, top + 1), new Vector2I(1, tailTip + (look.Tail > 3 ? 2 : 0)), new Vector2I(1, tailTip - 1), new Vector2I(bodyX + 2, top + (look.BodyH / 2) + 1)], look.Wing);
        if (look.Flat)
        {
            c.Set(1, top + (look.BodyH / 2), look.Wing);
        }

        // The wing that beats, behind the body when it is up.
        if (clip == PetClip.Flutter)
        {
            int span = look.BodyW - 1;
            if (frame == 0)
            {
                c.Polygon([new Vector2I(bodyX + 2, top + 1), new Vector2I(bodyX, Math.Max(0, top - 2)), new Vector2I(bodyX + span, Math.Max(0, top - 2)), new Vector2I(bodyX + span - 1, top + 2)], look.Wing.Highlighted(0.1f));
            }
            else
            {
                c.Polygon([new Vector2I(bodyX + 1, top + (look.BodyH / 2)), new Vector2I(bodyX, top + look.BodyH + 1), new Vector2I(bodyX + span - 1, top + look.BodyH + 1), new Vector2I(bodyX + span - 1, top + (look.BodyH / 2))], look.Wing.Highlighted(0.1f));
            }
        }

        c.Ellipse(bodyX, top, look.BodyW, bodyH, look.Body);
        c.Ellipse(bodyX + 1, top + (bodyH / 2), look.BodyW - 2, Math.Max(1, (bodyH + 1) / 2), look.Belly);
        if (clip != PetClip.Flutter)
        {
            c.Line(bodyX + 1, top + 1, bodyX + look.BodyW - 3, top + 2, look.Wing);
            c.Set(bodyX + 2, top + 2, look.Wing);
        }

        // Legs: scissoring when walking, tucked up when fluttering, hidden asleep.
        if (!sleeping)
        {
            int swing = clip == PetClip.Walk ? new[] { 1, 0, -1, 0 }[frame] : 0;
            int legX1 = bodyX + (look.BodyW / 2) - 2 + swing;
            int legX2 = bodyX + (look.BodyW / 2) + 1 - swing;
            int legTop = top + bodyH - 1;
            for (int y = legTop; y <= height - 2; y++)
            {
                c.Set(legX1, y, look.Legs.Shadowed(0.15f));
                c.Set(legX2, y, look.Legs);
            }

            if (look.Flat)
            {
                c.Set(legX1 + 1, height - 2, look.Legs);
                c.Set(legX2 + 1, height - 2, look.Legs);
            }
        }
        else
        {
            c.Rect(bodyX + 2, height - 2, look.BodyW - 3, 1, look.Legs);
        }

        c.Ellipse(headX, hy, look.HeadS, look.HeadS, look.Head);
        if (look.Crest > 0)
        {
            c.Rect(headX + 1, hy - look.Crest + 1, 2, look.Crest, look.Comb);
            c.Set(headX + 3, hy + (look.HeadS / 2) + 1, look.Comb);
        }

        // Eye and beak: open for a chirp, tucked away asleep.
        int eyeX = headX + look.HeadS - 2;
        int eyeY = hy + (look.HeadS / 2) - 1;
        c.Set(eyeX, eyeY, sleeping ? look.Head.Shadowed(0.35f) : Hex(0x14121a));
        if (!sleeping)
        {
            int beakX = headX + look.HeadS;
            int beakY = hy + (look.HeadS / 2);
            for (int i = 0; i < look.BeakLen; i++)
            {
                c.Set(beakX + i, beakY, look.Beak);
            }

            if (clip == PetClip.Rest && frame == 0)
            {
                for (int i = 0; i < Math.Max(1, look.BeakLen - 1); i++)
                {
                    c.Set(beakX + i, beakY + 1, look.Beak.Shadowed(0.15f));
                }
            }
            else if (look.BeakLen > 1 && !look.Flat)
            {
                c.Set(beakX + look.BeakLen - 1, beakY + 1, look.Beak.Shadowed(0.25f));
            }
        }

        if (look.Speckled)
        {
            for (int y = top; y < top + bodyH; y++)
            {
                for (int x = bodyX; x < bodyX + look.BodyW; x++)
                {
                    if (c.Get(x, y).A > 0.5f && ((x * 5) + (y * 3)) % 5 == 0)
                    {
                        c.Put(x, y, look.Wing.Highlighted(0.25f));
                    }
                }
            }
        }

        return c;
    }

    // The turtle: a domed shell with a pattern, a head on a short neck and four stubby legs. It pulls its head in to rest and asleep.
    private static PixelCanvas Turtle(int v, PetClip clip, int frame)
    {
        (Color shell, Color skin, Color pattern, Color cheek) = v switch
        {
            1 => (Hex(0x8a6a3a), Hex(0x9a8a58), Hex(0x6a4e28), Hex(0x9a8a58)),
            2 => (Hex(0x4a8a4a), Hex(0x6a9a4a), Hex(0x2e6a34), Hex(0xd83a2a)),
            _ => (Hex(0x4a7a44), Hex(0x8aa85a), Hex(0x335a30), Hex(0x8aa85a)),
        };
        PixelCanvas c = new(14, 9);
        bool tucked = clip is PetClip.Nap || (clip == PetClip.Rest && frame == 1);
        int swing = clip == PetClip.Walk ? new[] { 1, 0, -1, 0 }[frame] : 0;
        c.Rect(3 - swing, 6, 2, 2, skin.Shadowed(0.2f));
        c.Rect(9 + swing, 6, 2, 2, skin.Shadowed(0.2f));
        c.Ellipse(2, 1, 10, 7, shell);
        for (int y = 2; y < 7; y++)
        {
            for (int x = 3; x < 11; x++)
            {
                if (c.Get(x, y).A > 0.5f && (((x + (y * 2)) % 4 == 0) || y == 4))
                {
                    c.Put(x, y, pattern);
                }
            }
        }

        c.Rect(2, 7, 10, 1, shell.Shadowed(0.2f));
        c.Rect(4 + swing, 6, 2, 2, skin);
        c.Rect(8 - swing, 6, 2, 2, skin);
        if (!tucked)
        {
            int headY = (clip == PetClip.Idle && frame == 1) || (clip == PetClip.Walk && frame % 2 == 1) ? 3 : 4;
            c.Rect(10, headY + 1, 2, 2, skin);
            c.Ellipse(11, headY, 3, 3, skin);
            c.Set(12, headY + 1, Hex(0x14121a));
            c.Set(11, headY + 2, cheek);
            c.Set(12, headY + 2, cheek);
        }
        else
        {
            c.Set(11, 5, skin);
            c.Set(11, 6, skin);
        }

        return c;
    }
}
