namespace Markwardt.ZombieSurvival;

/// <summary>Painters for workshop, garage, storage and utility equipment.</summary>
internal static class IndustrialDecor
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["lathe"] = Lathe,
        ["drill_press"] = DrillPress,
        ["tool_pegboard"] = ToolPegboard,
        ["air_compressor"] = AirCompressor,
        ["engine_hoist"] = EngineHoist,
        ["car_lift"] = CarLift,
        ["sawhorse"] = Sawhorse,
        ["welding_cart"] = WeldingCart,
        ["tire_rack"] = TireRack,
        ["parts_cabinet"] = PartsCabinet,
        ["hand_truck"] = HandTruck,
        ["forklift"] = Forklift,
        ["drum_stack"] = DrumStack,
        ["water_heater"] = WaterHeater,
        ["boiler"] = Boiler,
        ["fuse_box"] = FuseBox,
        ["mop_bucket"] = MopBucket,
        ["tarp_pile"] = TarpPile,
        ["cardboard_stack"] = CardboardStack,
        ["pallet_stack"] = PalletStack,
        ["ladder"] = Ladder,
    };

    private static Color Paper => InteriorPalette.Hex(0xd4cdb4);

    private static Color Rust => InteriorPalette.Hex(0x7a4a2a);

    public static void Lathe(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x4a6a60, 0x56688a, 0x6a6a4a, 0x7a5a42);
        c.Part(3, 32, 10, 14, InteriorPalette.DarkSteel);
        c.Part(49, 32, 10, 14, InteriorPalette.DarkSteel);
        c.Part(0, 26, 62, 7, InteriorPalette.Steel);
        c.Rect(14, 30, 34, 1, InteriorPalette.Brass.Mid);
        c.Ellipse(52, 4, 8, 8, InteriorPalette.Steel.Dark);
        c.Ellipse(54, 6, 4, 4, InteriorPalette.Steel.Light);
        c.Part(1, 6, 21, 21, body);
        c.Part(3, 9, 10, 6, InteriorPalette.Plastic);
        c.Knob(15, 10, InteriorPalette.Hex(0xb8403a));
        c.Rect(4, 18, 14, 1, body.Deep);
        c.Part(22, 12, 6, 12, InteriorPalette.Steel);
        c.Rect(28, 17, 17, 3, InteriorPalette.Steel.Light);
        c.Rect(28, 19, 17, 1, InteriorPalette.Steel.Dark);
        c.Part(30, 21, 10, 6, body);
        c.Part(34, 15, 4, 6, InteriorPalette.DarkSteel);
        c.Part(46, 12, 14, 15, body);
        c.Rect(43, 17, 4, 3, InteriorPalette.Steel.Mid);
        c.Dots(22, 26, 30, 7, InteriorPalette.Steel.Hi, 8, r);
        c.Dots(0, 6, 62, 40, Rust, 6, r);
        Weather(c, r);
    }

    public static void DrillPress(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x4a6a60, 0x56688a, 0x6a6a4a, 0x7a5a42);
        c.Part(2, 56, 24, 6, InteriorPalette.DarkSteel);
        c.Part(12, 14, 4, 44, InteriorPalette.Steel);
        c.Part(4, 42, 20, 4, InteriorPalette.Steel);
        c.Part(11, 46, 6, 4, InteriorPalette.DarkSteel);
        c.Part(5, 6, 18, 14, body);
        c.Part(8, 0, 12, 7, body);
        c.Rect(7, 12, 14, 1, body.Deep);
        c.Part(12, 20, 4, 6, InteriorPalette.Steel);
        c.Part(12, 26, 4, 5, InteriorPalette.DarkSteel);
        c.Rect(13, 31, 2, 10, InteriorPalette.Steel.Light);
        c.Line(22, 12, 26, 20, InteriorPalette.Steel.Dark, 1);
        c.Knob(25, 19, InteriorPalette.Hex(0xb8403a));
        c.Dots(5, 42, 18, 3, InteriorPalette.Steel.Hi, 4, r);
        c.Dots(0, 0, 28, 62, Rust, 5, r);
        Weather(c, r);
    }

    public static void ToolPegboard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat peg = PickMat(r, 0x6a5a44, 0x5a6a5e, 0x6a6258);
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat grip = PickMat(r, 0xb8403a, 0xc09a30, 0x3a5a8a);
        c.Part(0, 0, 74, 36, peg);
        for (int y = 4; y < 33; y += 4)
        {
            for (int x = 3; x < 72; x += 4)
            {
                c.Set(x, y, peg.Deep);
            }
        }

        c.Rect(9, 8, 2, 16, wood.Mid);
        c.Rect(9, 8, 1, 16, wood.Light);
        c.Part(5, 5, 10, 4, InteriorPalette.Steel);
        c.Rect(21, 10, 2, 16, InteriorPalette.Steel.Light);
        c.Ellipse(19, 6, 6, 6, InteriorPalette.Steel.Light);
        c.Rect(21, 6, 2, 3, peg.Deep);
        c.Part(28, 6, 7, 8, grip);
        c.Polygon([new(35, 6), new(54, 6), new(54, 11), new(35, 18)], InteriorPalette.Steel.Light);
        c.Rect(35, 7, 19, 1, InteriorPalette.Steel.Hi);
        c.Line(35, 18, 54, 11, InteriorPalette.Steel.Dark);
        c.Part(58, 6, 6, 7, InteriorPalette.Steel);
        c.Part(57, 13, 3, 11, grip);
        c.Part(62, 13, 3, 11, grip);
        c.Rect(68, 7, 1, 9, InteriorPalette.Steel.Light);
        c.Part(67, 16, 3, 8, InteriorMat.Hex(0xc07a38));
        c.Part(2, 28, 70, 3, wood);
        c.Part(30, 23, 9, 5, InteriorPalette.Cardboard);
        c.Ellipse(42, 23, 5, 5, InteriorPalette.Brass.Light);
        c.Rect(44, 25, 1, 1, peg.Dark);
        c.Bottle(49, 22, 6, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        c.Dots(0, 0, 74, 36, Rust, 4, r);
        Weather(c, r);
    }

    public static void AirCompressor(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat tank = PickMat(r, 0xa8403a, 0xb8963c, 0x4a7a5a, 0x3a5a8a);
        c.Part(14, 0, 10, 6, InteriorPalette.Steel);
        c.Part(8, 4, 16, 7, InteriorPalette.DarkSteel);
        c.Part(22, 26, 8, 10, InteriorPalette.DarkSteel);
        c.Round(2, 10, 26, 17, tank);
        c.Rect(4, 12, 22, 1, tank.Hi);
        c.Rect(14, 11, 1, 15, tank.Dark);
        c.Ellipse(5, 14, 6, 6, InteriorPalette.Enamel.Light);
        c.Rect(8, 16, 1, 3, InteriorPalette.Hex(0xb8403a));
        c.Part(26, 13, 4, 4, InteriorPalette.Brass);
        c.Line(28, 6, 30, 18, InteriorPalette.Steel.Dark, 1);
        Wheel(c, 3, 28, 8, InteriorPalette.Rubber);
        c.Dots(0, 10, 32, 17, Rust, 6, r);
        Weather(c, r);
    }

    public static void EngineHoist(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0xa8403a, 0xb8603a, 0x3a5a8a, 0xb8963c);
        c.Part(30, 6, 5, 48, body);
        c.Part(2, 2, 32, 5, body);
        c.Line(32, 34, 12, 8, body.Dark, 2);
        c.Part(0, 54, 44, 4, body);
        Wheel(c, 2, 58, 6, InteriorPalette.Rubber);
        Wheel(c, 37, 58, 6, InteriorPalette.Rubber);
        for (int y = 7; y < 26; y += 2)
        {
            c.Set(8, y, InteriorPalette.Steel.Mid);
            c.Set(9, y + 1, InteriorPalette.Steel.Dark);
        }

        c.Part(6, 24, 5, 3, InteriorPalette.Brass);
        c.Part(1, 28, 15, 15, InteriorPalette.DarkSteel);
        c.Part(3, 25, 11, 4, InteriorPalette.Steel);
        c.Rect(3, 33, 11, 1, InteriorPalette.Steel.Light);
        c.Ellipse(5, 36, 6, 6, InteriorPalette.Steel.Mid);
        c.Part(36, 32, 3, 22, InteriorPalette.Steel);
        c.Line(38, 32, 42, 20, body.Dark, 1);
        c.Knob(41, 19, InteriorPalette.Plastic.Mid);
        c.Dots(0, 0, 44, 64, Rust, 5, r);
        Weather(c, r);
    }

    public static void CarLift(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = PickMat(r, 0xb89a30, 0xb8603a, 0x4a6a8a);
        c.Part(2, 26, 84, 4, InteriorPalette.DarkSteel);
        c.Line(12, 25, 62, 11, InteriorPalette.Steel.Dark, 3);
        c.Line(12, 11, 62, 25, InteriorPalette.Steel.Mid, 3);
        c.Line(12, 10, 62, 24, InteriorPalette.Steel.Light);
        c.Knob(37, 17, InteriorPalette.Brass.Mid);
        c.Knob(10, 23, InteriorPalette.Brass.Mid);
        c.Knob(61, 23, InteriorPalette.Brass.Mid);
        c.Part(70, 12, 16, 14, InteriorPalette.DarkSteel);
        c.Part(73, 15, 10, 5, InteriorPalette.Plastic);
        c.Knob(75, 21, InteriorPalette.Hex(0xb8403a));
        c.Line(70, 22, 64, 25, InteriorPalette.Rubber.Mid);
        c.Part(8, 0, 12, 5, InteriorPalette.Rubber);
        c.Part(60, 0, 12, 5, InteriorPalette.Rubber);
        c.Part(0, 4, 88, 6, frame);
        c.Rect(2, 5, 84, 1, frame.Hi);
        for (int x = 4; x < 84; x += 6)
        {
            c.Rect(x, 7, 2, 1, frame.Dark);
        }

        c.Dots(0, 26, 88, 4, InteriorPalette.Stain, 8, r);
        c.Dots(0, 0, 88, 30, Rust, 6, r);
        Weather(c, r);
    }

    public static void Sawhorse(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat leg = InteriorMat.From(wood.Dark);
        c.Line(6, 6, 2, 20, leg.Mid, 3);
        c.Line(8, 6, 12, 20, leg.Dark, 3);
        c.Line(30, 6, 26, 20, leg.Dark, 3);
        c.Line(32, 6, 36, 20, leg.Mid, 3);
        c.Line(5, 6, 1, 20, leg.Light);
        c.Line(29, 6, 25, 20, leg.Light);
        c.Rect(4, 13, 7, 2, wood.Dark);
        c.Rect(27, 13, 7, 2, wood.Dark);
        c.Part(0, 0, 38, 6, wood);
        c.Rect(1, 1, 36, 1, wood.Hi);
        c.Dots(0, 0, 38, 22, InteriorPalette.Hex(r.Randf() < 0.5f ? 0xb89a48 : 0x8a3434), 5, r);
        Weather(c, r);
    }

    public static void WeldingCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat tall = PickMat(r, 0xa8403a, 0x4a6a8a, 0x4a7a5a);
        InteriorMat shorter = PickMat(r, 0x3a5a8a, 0x6a6a72, 0xb8963c);
        c.Round(5, 5, 9, 28, tall);
        c.Round(15, 9, 8, 24, shorter);
        c.Part(7, 0, 4, 6, InteriorPalette.Brass);
        c.Part(17, 4, 4, 6, InteriorPalette.Brass);
        c.Ellipse(14, 2, 5, 5, InteriorPalette.Enamel.Light);
        c.Rect(15, 4, 2, 1, InteriorPalette.Hex(0xb8403a));
        c.Line(4, 16, 24, 16, InteriorPalette.Steel.Dark);
        c.Line(24, 6, 27, 24, InteriorPalette.Steel.Dark);
        c.Ellipse(8, 20, 6, 6, InteriorPalette.Rubber.Light);
        c.Ellipse(10, 22, 2, 2, InteriorPalette.Rubber.Deep);
        c.Part(2, 31, 24, 4, InteriorPalette.DarkSteel);
        Wheel(c, 3, 33, 7, InteriorPalette.Rubber);
        Wheel(c, 18, 33, 7, InteriorPalette.Rubber);
        c.Dots(0, 0, 28, 40, Rust, 5, r);
        Weather(c, r);
    }

    public static void TireRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat rubber = InteriorPalette.Rubber;
        InteriorMat frame = PickMat(r, 0x4a6a8a, 0xa8603a, 0x6a6a72);
        for (int i = 0; i < 3; i++)
        {
            if (r.Randf() < 0.85f)
            {
                Wheel(c, 5 + (i * 17), 3, 14, rubber);
            }

            Wheel(c, 6 + (i * 16), 37, 10, rubber);
        }

        foreach ((int x, int y, int w) in new[] { (5, 22, 22), (5, 28, 22), (32, 22, 20), (32, 28, 20) })
        {
            c.Round(x, y, w, 5, rubber);
            c.Rect(x + 2, y + 1, w - 4, 1, rubber.Light);
        }

        c.Part(0, 17, 56, 3, frame);
        c.Part(0, 33, 56, 3, frame);
        c.Part(0, 47, 56, 3, frame);
        c.Part(0, 0, 3, 50, frame);
        c.Part(53, 0, 3, 50, frame);
        c.Dots(0, 0, 56, 50, Rust, 6, r);
        Weather(c, r);
    }

    public static void PartsCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x5a6a60, 0x6a6a72, 0x7a6a4a);
        c.Part(0, 0, 40, 56, body);
        c.Rect(0, 52, 40, 4, body.Deep);
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                int x = 3 + (col * 12);
                int y = 3 + (row * 10);
                InteriorMat drawer = r.Randf() < 0.3f ? InteriorPalette.DarkSteel : body;
                c.Part(x, y, 10, 9, drawer);
                c.Rect(x + 3, y + 2, 4, 2, Paper);
                c.Rect(x + 3, y + 6, 4, 1, InteriorPalette.DarkSteel.Dark);
                if (r.Randf() < 0.12f)
                {
                    c.Rect(x + 1, y + 1, 8, 4, InteriorPalette.Hex(0x1c1a20));
                    c.Dots(x + 2, y + 3, 6, 2, InteriorPalette.Brass.Light, 3, r);
                }
            }
        }

        c.Dots(0, 0, 40, 56, Rust, 6, r);
        Weather(c, r);
    }

    public static void HandTruck(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0xa8403a, 0x3a5a8a, 0x6a6a72);
        c.Part(4, 0, 12, 3, body);
        c.Part(4, 0, 3, 40, body);
        c.Part(13, 0, 3, 40, body);
        for (int y = 10; y < 32; y += 10)
        {
            c.Part(7, y, 6, 2, InteriorPalette.Steel);
        }

        c.Part(4, 38, 12, 4, InteriorPalette.DarkSteel);
        Wheel(c, 0, 33, 7, InteriorPalette.Rubber);
        Wheel(c, 13, 33, 7, InteriorPalette.Rubber);
        c.Rect(2, 43, 16, 1, InteriorPalette.DarkSteel.Deep);
        c.Dots(0, 0, 20, 44, Rust, 4, r);
        Weather(c, r);
    }

    public static void Forklift(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0xc09a30, 0xb8603a, 0x9a9a40);
        c.Part(6, 0, 4, 40, InteriorPalette.DarkSteel);
        c.Part(10, 4, 3, 34, InteriorPalette.Steel);
        c.Part(4, 26, 8, 9, InteriorPalette.Steel);
        c.Part(0, 35, 16, 3, InteriorPalette.Steel);
        c.Part(24, 0, 26, 4, InteriorPalette.DarkSteel);
        c.Part(24, 3, 3, 19, InteriorPalette.DarkSteel);
        c.Part(46, 3, 3, 16, InteriorPalette.DarkSteel);
        c.Part(33, 13, 9, 9, InteriorPalette.Plastic);
        c.Part(41, 8, 4, 12, InteriorPalette.Plastic);
        c.Line(28, 14, 31, 10, InteriorPalette.Steel.Dark);
        c.Part(14, 20, 38, 14, body);
        c.Part(40, 16, 12, 22, InteriorMat.From(body.Dark));
        c.Rect(16, 22, 22, 1, body.Hi);
        c.Rect(16, 28, 22, 1, body.Deep);
        c.Part(28, 5, 4, 3, InteriorMat.Hex(0xb8403a));
        Wheel(c, 12, 32, 14, InteriorPalette.Rubber);
        Wheel(c, 36, 34, 12, InteriorPalette.Rubber);
        c.Dots(0, 0, 52, 46, Rust, 6, r);
        Weather(c, r);
    }

    public static void DrumStack(PixelCanvas c, RandomNumberGenerator r)
    {
        int[] colors = [0x3a5a8a, 0xa8403a, 0x4a6a4a, 0x8a4a2a, 0xb8963c, 0x5a5a62];
        Drum(c, 1, 18, 18, 18, InteriorMat.Hex(InteriorPalette.Pick(r, colors)));
        Drum(c, 21, 18, 18, 18, InteriorMat.Hex(InteriorPalette.Pick(r, colors)));
        Drum(c, 11, 0, 18, 18, InteriorMat.Hex(InteriorPalette.Pick(r, colors)));
        c.Rect(4, 26, 12, 3, InteriorPalette.Hex(0xc09a30));
        c.Rect(6, 27, 8, 1, InteriorPalette.Hex(0x2a2a30));
        c.Rect(14, 8, 12, 3, Paper);
        c.Rect(16, 9, 8, 1, InteriorPalette.Hex(0x8a2a2a));
        c.Dots(0, 0, 40, 36, Rust, 8, r);
        Weather(c, r);
    }

    public static void WaterHeater(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat copper = InteriorMat.Hex(0xb06a3a);
        c.Part(6, 0, 3, 9, copper);
        c.Part(15, 0, 3, 9, InteriorPalette.Steel);
        c.Round(2, 6, 20, 50, InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc4c6c0), InteriorPalette.Hex(0xb4b8bc), InteriorPalette.Hex(0xa8a89a)])));
        c.Part(3, 54, 18, 6, InteriorPalette.DarkSteel);
        c.Part(7, 12, 10, 10, InteriorMat.From(Paper));
        c.Rect(8, 14, 8, 1, InteriorPalette.Hex(0x6a6070));
        c.Rect(8, 17, 6, 1, InteriorPalette.Hex(0x6a6070));
        c.Rect(8, 19, 3, 2, InteriorPalette.Hex(0xb8403a));
        c.Part(6, 38, 12, 9, InteriorPalette.Plastic);
        c.Knob(8, 41, InteriorPalette.Hex(0xb8403a));
        c.Rect(13, 41, 3, 1, InteriorPalette.Plastic.Light);
        c.Part(17, 28, 6, 3, copper);
        c.Dots(0, 20, 24, 36, InteriorPalette.Stain, 6, r);
        c.Dots(0, 40, 24, 20, Rust, 6, r);
        Weather(c, r);
    }

    public static void Boiler(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat shell = PickMat(r, 0x5a6a7a, 0x6a5a4a, 0x4c525e);
        c.Part(0, 22, 5, 40, InteriorPalette.Steel);
        c.Part(39, 30, 5, 32, InteriorPalette.Steel);
        c.Part(30, 0, 8, 12, InteriorPalette.DarkSteel);
        c.Part(4, 50, 36, 12, InteriorPalette.Concrete);
        c.Round(10, 6, 24, 9, shell);
        c.Round(5, 12, 34, 40, shell);
        c.Rect(7, 24, 30, 1, shell.Dark);
        c.Rect(7, 44, 30, 1, shell.Dark);
        c.Ellipse(13, 17, 9, 9, InteriorPalette.Enamel.Light);
        c.Rect(17, 18, 1, 4, InteriorPalette.Hex(0xb8403a));
        c.Part(10, 36, 16, 12, InteriorPalette.DarkSteel);
        c.Knob(21, 40, InteriorPalette.Brass.Mid);
        c.Knob(28, 18, InteriorPalette.Hex(0xb8403a));
        c.Rect(0, 26, 5, 1, InteriorPalette.Steel.Deep);
        c.Rect(39, 34, 5, 1, InteriorPalette.Steel.Deep);
        c.Dots(0, 0, 44, 62, Rust, 10, r);
        Weather(c, r);
    }

    public static void FuseBox(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x6a7078, 0x7a7a70, 0x5a6a60);
        c.Part(0, 0, 22, 30, body);
        if (r.Randf() < 0.4f)
        {
            c.Rect(2, 2, 18, 26, InteriorPalette.Hex(0x1c1a20));
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 2; col++)
                {
                    int x = 4 + (col * 8);
                    int y = 4 + (row * 6);
                    c.Part(x, y, 6, 4, InteriorPalette.Plastic);
                    c.Rect(x + 2, y + r.RandiRange(1, 2), 2, 1, InteriorPalette.Plastic.Hi);
                }
            }

            c.Line(10, 5, 11, 26, InteriorPalette.Hex(0xb8403a));
        }
        else
        {
            c.Part(2, 2, 18, 26, InteriorMat.From(body.Light));
            c.Rect(4, 3, 14, 2, InteriorPalette.Hex(0xb8963c));
            c.Polygon([new(10, 7), new(5, 16), new(8, 16), new(6, 24), new(13, 13), new(10, 13), new(12, 7)], InteriorPalette.Hex(0xc0a030));
            c.Part(16, 12, 3, 7, InteriorMat.Hex(0xb8403a));
        }

        c.Dots(0, 0, 22, 30, Rust, 3, r);
        Weather(c, r);
    }

    public static void MopBucket(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat bucket = PickMat(r, 0xc0a030, 0x3a5a8a, 0xa8403a);
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Line(9, 10, 4, 1, wood.Mid, 2);
        c.Rect(7, 9, 5, 4, Paper.Shadowed(0.2f));
        c.Dots(7, 9, 5, 4, Paper.Shadowed(0.5f), 4, r);
        c.Polygon([new(1, 12), new(17, 12), new(15, 23), new(3, 23)], bucket.Mid);
        c.Rect(2, 13, 1, 9, bucket.Light);
        c.Rect(15, 13, 1, 9, bucket.Dark);
        c.Rect(3, 22, 12, 1, bucket.Deep);
        c.Part(0, 10, 18, 3, bucket);
        c.Part(14, 4, 6, 8, InteriorPalette.DarkSteel);
        c.Rect(15, 6, 4, 1, InteriorPalette.Steel.Mid);
        Wheel(c, 3, 22, 4, InteriorPalette.Rubber);
        Wheel(c, 13, 22, 4, InteriorPalette.Rubber);
        c.Dots(2, 13, 14, 10, InteriorPalette.Stain, 3, r);
        Weather(c, r);
    }

    public static void TarpPile(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat tarp = PickMat(r, 0x3a6a8a, 0x4f7140, 0x77777e, 0x7a6a4a);

        // A sheet thrown over boxes: its peaks and corners show through, it falls in folds and it is roped down.
        c.Polygon([new(1, 16), new(3, 9), new(5, 4), new(13, 3), new(16, 7), new(21, 1), new(28, 2), new(31, 8), new(35, 16)], tarp.Mid);
        c.Polygon([new(5, 4), new(13, 3), new(10, 7), new(4, 8)], tarp.Light);
        c.Polygon([new(21, 1), new(28, 2), new(25, 5), new(19, 5)], tarp.Light);
        c.Line(5, 4, 13, 3, tarp.Hi);
        c.Line(21, 1, 28, 2, tarp.Hi);
        c.Polygon([new(13, 3), new(16, 7), new(14, 15), new(10, 15), new(11, 8)], tarp.Dark);
        c.Polygon([new(28, 2), new(31, 8), new(34, 15), new(27, 15), new(26, 6)], tarp.Dark);
        c.Line(5, 8, 3, 15, tarp.Dark);
        c.Line(19, 6, 18, 15, tarp.Dark);
        c.Line(23, 5, 23, 14, tarp.Light);
        c.Line(2, 11, 33, 9, InteriorPalette.Hex(0xb89a6a));
        c.Line(2, 12, 33, 10, InteriorPalette.Hex(0x6a5236));
        c.Rect(0, 15, 36, 1, tarp.Deep);
        c.Set(3, 14, InteriorPalette.Steel.Light);
        c.Set(18, 14, InteriorPalette.Steel.Light);
        c.Set(32, 14, InteriorPalette.Steel.Light);
        c.Part(29, 12, 6, 4, InteriorPalette.WoodMat(r));
        c.Dots(0, 0, 36, 16, InteriorPalette.Stain, 5, r);
        Weather(c, r);
    }

    public static void CardboardStack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat box = InteriorPalette.Cardboard;
        int midX = r.RandiRange(1, 3);
        int topX = r.RandiRange(4, 9);
        Crate(c, 0, 29, 34, 15, box, r);
        Crate(c, midX, 15, 29, 14, InteriorMat.From(box.Mid.Shadowed(0.08f)), r);
        Crate(c, topX, 3, 20, 12, InteriorMat.From(box.Mid.Highlighted(0.05f)), r);
        c.Rect(topX + 3, 1, 6, 2, box.Dark);
        c.Dots(0, 0, 34, 44, InteriorPalette.Stain, 5, r);
        Weather(c, r);
    }

    public static void PalletStack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        for (int i = 0; i < 3; i++)
        {
            int x = r.RandiRange(0, 1);
            int y = 2 + (i * 8);
            InteriorMat board = InteriorMat.From(InteriorPalette.Vary(wood.Mid, r, 0.06f));
            c.Part(x, y, 55, 3, board);
            for (int g = 9; g < 52; g += 11)
            {
                c.Rect(x + g, y + 1, 1, 2, board.Deep);
            }

            c.Part(x + 2, y + 3, 6, 3, InteriorMat.From(board.Dark));
            c.Part(x + 24, y + 3, 7, 3, InteriorMat.From(board.Dark));
            c.Part(x + 47, y + 3, 6, 3, InteriorMat.From(board.Dark));
            c.Part(x, y + 6, 55, 2, board);
        }

        c.Dots(0, 0, 56, 26, InteriorPalette.Hex(0xb5ab98), 6, r);
        Weather(c, r);
    }

    public static void Ladder(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat rail = r.RandiRange(0, 2) switch
        {
            0 => InteriorPalette.WoodMat(r),
            1 => InteriorPalette.Steel,
            _ => InteriorMat.Hex(0xc07a38),
        };
        for (int y = 4; y < 60; y += 8)
        {
            c.Part(3, y, 10, 3, InteriorMat.From(rail.Dark));
        }

        c.Part(1, 0, 3, 62, rail);
        c.Part(12, 0, 3, 62, rail);
        c.Rect(1, 60, 3, 2, InteriorPalette.Rubber.Mid);
        c.Rect(12, 60, 3, 2, InteriorPalette.Rubber.Mid);
        c.Dots(0, 0, 16, 62, InteriorPalette.Hex(r.Randf() < 0.5f ? 0xb8963c : 0xa8403a), 6, r);
        Weather(c, r);
    }

    private static InteriorMat PickMat(RandomNumberGenerator r, params int[] colors)
        => InteriorMat.Hex(InteriorPalette.Pick(r, colors));

    private static void Weather(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Grime(0, 0, c.Width, c.Height, r, 0.08f, 0.06f);
        c.Dust(0, 0, c.Width, c.Height, r, 0.3f);
    }

    private static void Wheel(PixelCanvas c, int x, int y, int d, InteriorMat rubber)
    {
        c.Ellipse(x, y, d, d, rubber.Deep);
        c.Ellipse(x + 1, y + 1, d - 2, d - 2, rubber.Mid);
        if (d < 6)
        {
            return;
        }

        int rim = Math.Max(2, d / 2);
        int o = (d - rim) / 2;
        c.Ellipse(x + o, y + o, rim, rim, InteriorPalette.Steel.Mid);
        c.Set(x + o + 1, y + o, InteriorPalette.Steel.Hi);
        c.Rect((x + (d / 2)) - 1, (y + (d / 2)) - 1, 2, 2, InteriorPalette.DarkSteel.Dark);
    }

    private static void Drum(PixelCanvas c, int x, int y, int w, int h, InteriorMat m)
    {
        c.Round(x, y, w, h, m);
        c.Rect(x + 1, y + 3, w - 2, 1, m.Deep);
        c.Rect(x + 1, y + h - 4, w - 2, 1, m.Deep);
        c.Rect(x + 1, y + (h / 2), w - 2, 1, m.Dark);
        c.Rect(x + 3, y + 1, w - 6, 1, m.Hi);
        c.Rect(x + 2, y + 2, 1, h - 4, m.Hi);
    }

    private static void Crate(PixelCanvas c, int x, int y, int w, int h, InteriorMat m, RandomNumberGenerator r)
    {
        c.Part(x, y, w, h, m);
        c.Rect(x + (w / 2) - 2, y + 1, 4, h - 2, m.Light);
        c.Rect(x + 3, y + 3, 5, 1, m.Deep);
        if (r.Randf() < 0.6f)
        {
            c.Rect(x + w - 10, y + h - 6, 6, 4, Paper);
            c.Rect(x + w - 9, y + h - 5, 4, 1, InteriorPalette.Hex(0x6a6070));
        }
    }
}
