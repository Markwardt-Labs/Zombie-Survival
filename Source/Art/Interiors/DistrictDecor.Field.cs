namespace Markwardt.ZombieSurvival;

internal static partial class DistrictDecor
{
    private static readonly InteriorMat olive = InteriorMat.Hex(0x5a6648);

    public static void WeaponRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = PickMat(r, 0x5f4030, 0x6d5a40, 0x76412f);
        c.Part(0, 0, 66, 56, wood);
        c.Part(2, 6, 62, 4, InteriorPalette.DarkSteel);
        c.Part(2, 36, 62, 4, InteriorPalette.DarkSteel);
        for (int i = 0; i < 6; i++)
        {
            int x = 6 + (i * 10);
            bool empty = r.Randf() < 0.18f;
            if (empty)
            {
                continue;
            }

            c.Rect(x, 6, 2, 40, InteriorPalette.DarkSteel.Dark);
            c.Rect(x, 6, 1, 40, InteriorPalette.Steel.Mid);
            c.Rect(x - 1, 30, 4, 18, InteriorPalette.WoodMat(r).Mid);
            c.Rect(x - 1, 30, 1, 18, wood.Hi);
            c.Rect(x, 22, 2, 2, InteriorPalette.Plastic.Mid);
        }

        c.Part(2, 48, 62, 6, InteriorPalette.DarkSteel);
        c.Rect(8, 50, 8, 2, InteriorPalette.Hex(0xe0b830));
        c.Dots(0, 0, 66, 56, Rust, 4, r);
        Weather(c, r);
    }

    public static void BarracksBunk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorPalette.DarkSteel;
        InteriorMat blanket = PickMat(r, 0x5a6648, 0x6a6a4a, 0x4a5a52);
        c.Part(0, 0, 4, 58, frame);
        c.Part(70, 0, 4, 58, frame);
        c.Part(3, 34, 68, 5, frame);
        c.Part(5, 28, 64, 7, InteriorPalette.Hex(0xcfc9b4));
        c.Part(20, 27, 48, 6, blanket);
        c.Part(6, 26, 12, 5, InteriorPalette.Hex(0xe0dccb));
        c.Part(3, 12, 68, 5, frame);
        c.Part(5, 6, 64, 7, InteriorPalette.Hex(0xcfc9b4));
        c.Part(20, 5, 48, 6, blanket);
        c.Part(6, 4, 12, 5, InteriorPalette.Hex(0xe0dccb));
        c.Rect(58, 12, 1, 22, InteriorPalette.Steel.Mid);
        for (int y = 16; y < 34; y += 5)
        {
            c.Rect(56, y, 5, 1, InteriorPalette.Steel.Light);
        }

        c.Rect(4, 40, 66, 1, frame.Deep);
        Weather(c, r);
    }

    public static void Footlocker(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 3, 36, 16, olive);
        c.Rect(1, 8, 34, 1, olive.Deep);
        c.Part(15, 7, 6, 4, InteriorPalette.Brass);
        c.Rect(17, 9, 2, 1, InteriorPalette.Steel.Deep);
        c.Rect(0, 12, 36, 1, olive.Dark);
        c.Rect(3, 14, 6, 2, InteriorPalette.Hex(0xd8d0b0));
        c.Rect(26, 14, 6, 2, InteriorPalette.Hex(0xd8d0b0));
        c.Rect(0, 5, 3, 4, InteriorPalette.DarkSteel.Mid);
        c.Rect(33, 5, 3, 4, InteriorPalette.DarkSteel.Mid);
        c.Dots(0, 3, 36, 16, Rust, 3, r);
        Weather(c, r);
    }

    public static void AmmoCrates(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 14, 24, 16, olive);
        c.Part(14, 0, 24, 16, PickMat(r, 0x5a6648, 0x6a6a4a));
        c.Part(2, 17, 20, 10, olive);
        c.Rect(4, 21, 12, 1, InteriorPalette.Hex(0xe0d070));
        c.Rect(4, 24, 8, 1, InteriorPalette.Hex(0xe0d070));
        c.Rect(18, 4, 14, 1, InteriorPalette.Hex(0xe0d070));
        c.Rect(18, 7, 9, 1, InteriorPalette.Hex(0xe0d070));
        c.Rect(18, 10, 6, 1, InteriorPalette.Hex(0xb8403a));
        c.Rect(1, 17, 2, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(21, 17, 2, 2, InteriorPalette.DarkSteel.Mid);
        c.Part(8, 12, 8, 3, InteriorPalette.Steel);
        Weather(c, r);
    }

    public static void MapTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 17, 5, 15, wood);
        c.Part(70, 17, 5, 15, wood);
        c.Part(0, 11, 78, 6, wood);
        c.Polygon([new(7, 1), new(71, 1), new(77, 11), new(1, 11)], Paper);
        c.Line(7, 1, 1, 11, Paper.Shadowed(0.3f));
        c.Line(71, 1, 77, 11, Paper.Shadowed(0.3f));
        c.Line(9, 8, 24, 4, InteriorPalette.Hex(0x4a78b0));
        c.Line(24, 4, 40, 7, InteriorPalette.Hex(0x4a78b0));
        c.Line(30, 2, 34, 10, InteriorPalette.Hex(0x6a4a2a));
        for (int i = 0; i < 6; i++)
        {
            c.Knob(10 + r.RandiRange(0, 56), 3 + r.RandiRange(0, 5), i % 2 == 0 ? InteriorPalette.Hex(0xb8403a) : InteriorPalette.Hex(0x3a6aa0));
        }

        c.Rect(8, 17, 62, 2, wood.Dark);
        Weather(c, r);
    }

    public static void GearLocker(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x5a6648, 0x5f6670, 0x6a6258);
        c.Part(0, 0, 42, 66, body);
        c.Rect(21, 2, 1, 62, body.Deep);
        for (int side = 0; side < 2; side++)
        {
            int x = 4 + (side * 21);
            for (int y = 6; y < 20; y += 3)
            {
                c.Rect(x, y, 13, 1, body.Deep);
            }

            c.Rect(x + (side == 0 ? 11 : 1), 34, 2, 6, InteriorPalette.Steel.Light);
            c.Rect(x + 3, 24, 7, 4, InteriorPalette.Hex(0xd8d0b0));
        }

        c.Part(17, 42, 4, 4, InteriorPalette.Brass);
        c.Rect(2, 66, 5, 2, body.Deep);
        c.Rect(35, 66, 5, 2, body.Deep);
        c.Dots(0, 0, 42, 66, Rust, 4, r);
        Weather(c, r);
    }

    public static void SandbagStack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat bag = PickMat(r, 0xa8946a, 0x9a8a60, 0xb0a078);
        for (int row = 0; row < 3; row++)
        {
            int count = 4 - row;
            int start = 1 + (row * 5);
            for (int i = 0; i < count; i++)
            {
                int x = start + (i * 11) + (row % 2);
                int y = 18 - (row * 8);
                c.Round(x, y, 12, 8, bag);
                c.Rect(x + 3, y + 3, 6, 1, bag.Deep);
            }
        }

        c.Dots(0, 0, 46, 26, InteriorPalette.Stain, 4, r);
        Weather(c, r);
    }

    public static void RifleRackWall(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat board = InteriorPalette.WoodMat(r);
        InteriorMat stock = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x9a6a3c), InteriorPalette.Hex(0x7a4a2c), InteriorPalette.Hex(0x5a6a42)]));
        InteriorMat gun = InteriorPalette.DarkSteel;
        c.Part(0, 0, 54, 24, board);
        c.Rect(2, 2, 50, 20, board.Dark);

        // Three pegged rifles, muzzle to the left: barrel, handguard, receiver with its magazine, grip and butt. A bare pair of pegs is one that has been taken.
        for (int i = 0; i < 3; i++)
        {
            int y = 4 + (i * 7);
            c.Rect(12, y + 2, 2, 2, InteriorPalette.Brass.Mid);
            c.Rect(40, y + 2, 2, 2, InteriorPalette.Brass.Mid);
            if (r.Randf() < 0.18f && i > 0)
            {
                c.Rect(12, y + 4, 2, 1, board.Deep);
                c.Rect(40, y + 4, 2, 1, board.Deep);
                continue;
            }

            c.Rect(3, y, 14, 1, InteriorPalette.Steel.Mid);
            c.Set(4, y - 1, InteriorPalette.Steel.Light);
            c.Rect(15, y, 11, 2, stock.Mid);
            c.Rect(15, y, 11, 1, stock.Light);
            c.Rect(25, y - 1, 13, 3, gun.Mid);
            c.Rect(25, y - 1, 13, 1, gun.Hi);
            c.Rect(29, y + 2, 3, 3, gun.Deep);
            c.Rect(36, y + 2, 2, 2, stock.Dark);
            c.Polygon([new(38, y - 1), new(50, y), new(50, y + 4), new(46, y + 4), new(38, y + 2)], stock.Mid);
            c.Rect(38, y - 1, 11, 1, stock.Hi);
            c.Rect(49, y, 1, 4, gun.Deep);
        }

        Weather(c, r);
    }

    public static void ConveyorBelt(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = PickMat(r, 0x4a6a8a, 0x6a6a72, 0xb89a30);
        for (int x = 4; x < 96; x += 24)
        {
            c.Part(x, 16, 4, 10, frame);
        }

        c.Part(0, 13, 100, 5, frame);
        c.Part(1, 9, 98, 5, InteriorPalette.Rubber);
        for (int x = 3; x < 98; x += 5)
        {
            c.Rect(x, 10, 1, 3, InteriorPalette.Rubber.Deep);
        }

        c.Rect(0, 8, 100, 1, InteriorPalette.Steel.Mid);
        c.Part(14, 0, 14, 10, InteriorPalette.Cardboard);
        c.Rect(18, 3, 6, 1, InteriorPalette.Cardboard.Deep);
        c.Part(54, 2, 11, 8, InteriorPalette.Cardboard);
        c.Part(74, 3, 14, 7, InteriorPalette.DarkSteel);
        c.Rect(2, 18, 96, 1, frame.Deep);
        Wheel(c, 2, 20, 5);
        Wheel(c, 93, 20, 5);
        c.Dots(0, 8, 100, 12, Rust, 6, r);
        Weather(c, r);
    }

    public static void HydraulicPress(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x4a6a8a, 0xb89a30, 0xa8403a);
        c.Part(2, 54, 54, 12, body);
        c.Part(6, 8, 9, 48, body);
        c.Part(43, 8, 9, 48, body);
        c.Part(4, 0, 50, 12, body);
        c.Part(21, 12, 16, 16, InteriorPalette.Steel);
        c.Rect(23, 14, 3, 12, InteriorPalette.Steel.Hi);
        c.Part(25, 28, 8, 14, InteriorPalette.Steel.Dark);
        c.Part(16, 40, 26, 6, InteriorPalette.DarkSteel);
        c.Part(14, 46, 30, 8, InteriorPalette.DarkSteel);
        for (int x = 6; x < 54; x += 6)
        {
            c.Rect(x, 58, 3, 6, InteriorPalette.Hex(0xe0b830));
        }

        c.Knob(8, 14, Led(r));
        c.Part(47, 14, 4, 6, InteriorPalette.Plastic);
        c.Dots(0, 0, 58, 66, InteriorPalette.Stain, 8, r);
        c.Dots(0, 0, 58, 66, Rust, 5, r);
        Weather(c, r);
    }

    public static void SteelStock(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 26, 72, 6, InteriorPalette.DarkSteel);
        c.Part(2, 20, 4, 8, InteriorPalette.DarkSteel);
        c.Part(66, 20, 4, 8, InteriorPalette.DarkSteel);
        for (int row = 0; row < 3; row++)
        {
            int y = 4 + (row * 7);
            c.Part(6, y, 60, 6, row == 1 ? InteriorPalette.Steel : InteriorMat.Hex(0x6a7280));
            c.Rect(8, y + 1, 56, 1, InteriorPalette.Steel.Hi);
            c.Part(1, y, 5, 6, InteriorMat.From(InteriorPalette.Hex(0xc07a38)));
            c.Part(66, y, 5, 6, InteriorMat.From(InteriorPalette.Hex(0xb8403a)));
        }

        c.Dots(0, 0, 72, 32, Rust, 8, r);
        Weather(c, r);
    }

    public static void PipeRack(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 5, 58, InteriorPalette.DarkSteel);
        c.Part(77, 0, 5, 58, InteriorPalette.DarkSteel);
        for (int level = 0; level < 3; level++)
        {
            int y = 16 + (level * 14);
            c.Part(3, y + 11, 76, 3, InteriorPalette.DarkSteel);
            int x = 7;
            while (x < 70)
            {
                int d = r.RandiRange(5, 9);
                InteriorMat pipe = PickMat(r, 0x7f8996, 0xa8603a, 0x4a6a8a, 0x8a8a6a);
                c.Part(x, y + 10 - d, 70 - x < 20 ? 70 - x : 24, d, pipe);
                x += 26;
            }

            c.Rect(6, y + 11, 70, 1, InteriorPalette.Steel.Dark);
        }

        c.Rect(5, 3, 72, 4, InteriorPalette.Hex(0xe0b830));
        c.Dots(0, 0, 82, 58, Rust, 8, r);
        Weather(c, r);
    }

    public static void Vat(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat tank = PickMat(r, 0x6a7280, 0x5a6a5e, 0x6a6258);
        c.Part(4, 56, 6, 4, InteriorPalette.DarkSteel);
        c.Part(36, 56, 6, 4, InteriorPalette.DarkSteel);
        c.Round(2, 12, 42, 46, tank);
        c.Ellipse(2, 4, 42, 14, tank.Dark);
        c.Ellipse(4, 6, 38, 10, tank.Mid);
        c.Ellipse(7, 8, 32, 6, InteriorPalette.Hex(0x7ab04a));
        c.Ellipse(9, 9, 12, 3, InteriorPalette.Hex(0xa8d868));
        for (int y = 20; y < 56; y += 12)
        {
            c.Rect(2, y, 42, 2, tank.Deep);
            for (int x = 6; x < 42; x += 8)
            {
                c.Set(x, y, tank.Hi);
            }
        }

        c.Part(40, 12, 3, 38, InteriorPalette.Steel);
        for (int y = 14; y < 48; y += 4)
        {
            c.Rect(38, y, 7, 1, InteriorPalette.Steel.Light);
        }

        c.Part(16, 40, 14, 10, InteriorPalette.Plastic);
        c.Knob(20, 43, Led(r));
        c.Rect(15, 52, 16, 2, InteriorPalette.Hex(0xe0b830));
        c.Dots(0, 0, 46, 60, InteriorPalette.Stain, 6, r);
        Weather(c, r);
    }

    public static void CncMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x56688a, 0x5a6a5e, 0xb8963c);
        c.Part(2, 58, 80, 6, InteriorPalette.DarkSteel);
        c.Part(0, 6, 84, 54, body);
        c.Part(6, 12, 50, 36, InteriorPalette.DarkSteel);
        c.Rect(8, 14, 46, 32, InteriorMat.Hex(0x9ac4d4).Dark);
        c.Rect(8, 14, 46, 6, InteriorMat.Hex(0x9ac4d4).Mid);
        c.Rect(10, 15, 3, 28, InteriorPalette.Hex(0xe0f8ff).WithAlpha(0.35f));
        c.Part(28, 20, 8, 12, InteriorPalette.Steel);
        c.Rect(31, 32, 2, 8, InteriorPalette.Steel.Hi);
        c.Part(20, 42, 24, 4, InteriorPalette.Steel.Dark);
        c.Part(60, 12, 20, 24, InteriorPalette.Plastic);
        Screen(c, 62, 14, 16, 9, InteriorPalette.Hex(0x4ae06a), r);
        for (int i = 0; i < 6; i++)
        {
            c.Rect(63 + ((i % 3) * 5), 26 + ((i / 3) * 4), 3, 2, InteriorPalette.Steel.Light);
        }

        c.Part(70, 0, 7, 8, InteriorPalette.Hex(0xb8403a));
        c.Part(66, 40, 14, 12, InteriorMat.From(body.Dark));
        c.Dots(0, 0, 84, 64, InteriorPalette.Stain, 8, r);
        Weather(c, r);
    }

    public static void ControlCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x6a7a70, 0x7a7e86, 0x5f6670);
        c.Part(0, 0, 36, 64, body);
        c.Part(4, 4, 28, 40, InteriorMat.From(body.Dark));
        Screen(c, 7, 8, 14, 9, InteriorPalette.Hex(0x4ae06a), r);
        for (int i = 0; i < 6; i++)
        {
            c.Knob(7 + ((i % 3) * 7), 22 + ((i / 3) * 7), Led(r));
        }

        c.Part(24, 8, 6, 14, InteriorPalette.Plastic);
        c.Rect(26, 12, 2, 1, InteriorPalette.Hex(0xe04a3a));
        for (int x = 4; x < 32; x += 6)
        {
            c.Rect(x, 48, 4, 4, InteriorPalette.Hex(0xe0b830));
            c.Rect(x + 2, 48, 2, 4, InteriorPalette.Plastic.Deep);
        }

        c.Rect(4, 56, 28, 3, body.Deep);
        c.Rect(2, 64, 5, 2, body.Deep);
        c.Rect(29, 64, 5, 2, body.Deep);
        c.Dots(0, 0, 36, 66, Rust, 3, r);
        Weather(c, r);
    }
}
