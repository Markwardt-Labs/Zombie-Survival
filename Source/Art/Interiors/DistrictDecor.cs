namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the interior props of the planned districts: control rooms, laboratories, armories, factory floors, pumping stations and the civil defense center.</summary>
internal static partial class DistrictDecor
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["server_rack"] = ServerRack,
        ["control_console"] = ControlConsole,
        ["generator_unit"] = GeneratorUnit,
        ["breaker_panel"] = BreakerPanel,
        ["monitor_wall"] = MonitorWall,
        ["mixing_desk"] = MixingDesk,
        ["radio_rack"] = RadioRack,
        ["antenna_mast"] = AntennaMast,
        ["pharmacy_fridge"] = PharmacyFridge,
        ["lab_bench"] = LabBench,
        ["microscope_desk"] = MicroscopeDesk,
        ["centrifuge"] = Centrifuge,
        ["specimen_fridge"] = SpecimenFridge,
        ["xray_machine"] = XrayMachine,
        ["ward_bed"] = WardBed,
        ["cryo_tank"] = CryoTank,
        ["defib_cart"] = DefibCart,
        ["weapon_rack"] = WeaponRack,
        ["barracks_bunk"] = BarracksBunk,
        ["footlocker"] = Footlocker,
        ["ammo_crates"] = AmmoCrates,
        ["map_table"] = MapTable,
        ["gear_locker"] = GearLocker,
        ["sandbag_stack"] = SandbagStack,
        ["rifle_rack_wall"] = RifleRackWall,
        ["conveyor_belt"] = ConveyorBelt,
        ["hydraulic_press"] = HydraulicPress,
        ["steel_stock"] = SteelStock,
        ["pipe_rack"] = PipeRack,
        ["vat"] = Vat,
        ["cnc_machine"] = CncMachine,
        ["control_cabinet"] = ControlCabinet,
        ["pump_unit"] = PumpUnit,
        ["transformer"] = Transformer,
        ["valve_wheel"] = ValveWheel,
        ["breaker_cabinet"] = BreakerCabinet,
        ["life_ring_rack"] = LifeRingRack,
        ["pipe_manifold"] = PipeManifold,
        ["siren_cabinet"] = SirenCabinet,
        ["archive_shelf"] = ArchiveShelf,
        ["civil_map_table"] = CivilMapTable,
        ["stone_pillar"] = StonePillar,
        ["stone_bust"] = StoneBust,
        ["ornate_chest"] = OrnateChest,
        ["heraldic_banner"] = HeraldicBanner,
    };

    private static Color Hollow => InteriorPalette.Hex(0x1c1620);

    private static Color Paper => InteriorPalette.Hex(0xd4cdb4);

    private static Color Rust => InteriorPalette.Hex(0x7a4a2a);

    private static InteriorMat PickMat(RandomNumberGenerator r, params int[] colors)
        => InteriorMat.Hex(InteriorPalette.Pick(r, colors));

    private static Color Led(RandomNumberGenerator r)
        => InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4ae06a), InteriorPalette.Hex(0xe0a83a), InteriorPalette.Hex(0xe04a3a), InteriorPalette.Hex(0x4ab0e0)]);

    private static void Weather(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Grime(0, 0, c.Width, c.Height, r, 0.08f, 0.06f);
        c.Dust(0, 0, c.Width, c.Height, r, 0.3f);
    }

    // A dark display with a glowing trace, so a console looks half alive.
    private static void Screen(PixelCanvas c, int x, int y, int w, int h, Color glow, RandomNumberGenerator r)
    {
        c.Rect(x, y, w, h, Hollow);
        for (int py = y + 1; py < y + h - 1; py += 2)
        {
            c.Rect(x + 1, py, w - 2, 1, glow.Shadowed(0.62f));
        }

        int level = y + (h / 2);
        for (int px = x + 1; px < x + w - 1; px++)
        {
            level = Math.Clamp(level + r.RandiRange(-1, 1), y + 1, y + h - 2);
            c.Set(px, level, glow);
        }

        c.Set(x + 1, y + 1, glow.Highlighted(0.5f));
    }

    private static void Wheel(PixelCanvas c, int x, int y, int d)
    {
        c.Ellipse(x, y, d, d, InteriorPalette.Rubber.Deep);
        c.Ellipse(x + 1, y + 1, d - 2, d - 2, InteriorPalette.Rubber.Mid);
    }

    public static void ServerRack(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 30, 68, InteriorPalette.DarkSteel);
        c.Part(3, 3, 24, 62, InteriorMat.Hex(0x2a2e38));
        for (int i = 0; i < 8; i++)
        {
            int y = 5 + (i * 7);
            c.Part(4, y, 22, 6, InteriorPalette.Plastic);
            c.Set(6, y + 2, Led(r));
            c.Set(8, y + 2, Led(r));
            c.Rect(11, y + 2, 11, 1, InteriorPalette.Steel.Dark);
            c.Rect(11, y + 4, 8, 1, InteriorPalette.Steel.Deep);
        }

        c.Rect(2, 68, 5, 2, InteriorPalette.DarkSteel.Deep);
        c.Rect(23, 68, 5, 2, InteriorPalette.DarkSteel.Deep);
        c.Dots(0, 0, 30, 70, Rust, 3, r);
        Weather(c, r);
    }

    public static void ControlConsole(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x56688a, 0x5a6a5e, 0x6a6258);
        c.Part(4, 28, 58, 14, InteriorPalette.DarkSteel);
        c.Part(0, 19, 66, 11, body);
        for (int k = 0; k < 3; k++)
        {
            int x = 4 + (k * 21);
            c.Part(x, 1, 18, 16, InteriorPalette.Plastic);
            Screen(c, x + 2, 3, 14, 11, Led(r), r);
            c.Part(x + 7, 17, 4, 3, InteriorPalette.DarkSteel);
        }

        c.Part(5, 22, 24, 5, InteriorPalette.Plastic);
        for (int x = 7; x < 28; x += 3)
        {
            c.Rect(x, 24, 2, 1, InteriorPalette.Steel.Light);
        }

        for (int i = 0; i < 6; i++)
        {
            c.Knob(35 + (i * 5), 22, Led(r));
        }

        c.Rect(2, 30, 62, 1, body.Deep);
        c.Dots(0, 0, 66, 42, Rust, 3, r);
        Weather(c, r);
    }

    public static void GeneratorUnit(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0xb8603a, 0xb8963c, 0x4a6a60, 0x56688a);
        c.Part(8, 0, 6, 12, InteriorPalette.DarkSteel);
        c.Part(2, 36, 52, 4, InteriorPalette.DarkSteel);
        c.Part(0, 10, 56, 27, body);
        for (int x = 4; x < 32; x += 3)
        {
            c.Rect(x, 14, 2, 18, body.Deep);
        }

        c.Part(36, 13, 16, 15, InteriorPalette.Plastic);
        c.Ellipse(38, 15, 6, 6, InteriorPalette.Enamel.Light);
        c.Rect(41, 17, 1, 3, InteriorPalette.Hex(0xb8403a));
        c.Knob(46, 16, Led(r));
        c.Knob(46, 22, Led(r));
        c.Rect(38, 24, 12, 2, InteriorPalette.Steel.Dark);
        c.Part(33, 29, 4, 7, InteriorPalette.Steel);
        c.Rect(0, 10, 56, 1, body.Hi);
        c.Dots(0, 0, 56, 40, InteriorPalette.Stain, 6, r);
        c.Dots(0, 10, 56, 28, Rust, 5, r);
        Weather(c, r);
    }

    public static void BreakerPanel(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 30, 40, InteriorMat.Hex(0x7a7e86));
        c.Part(3, 3, 24, 34, InteriorPalette.DarkSteel);
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int x = 5 + (col * 5);
                int y = 5 + (row * 6);
                bool up = r.Randf() < 0.6f;
                c.Rect(x, y, 3, 5, InteriorPalette.Plastic.Deep);
                c.Rect(x, up ? y : y + 3, 3, 2, up ? InteriorPalette.Hex(0x4ae06a) : InteriorPalette.Hex(0xe04a3a));
            }
        }

        c.Rect(5, 35, 20, 1, InteriorPalette.Hex(0xe0b830));
        c.Dots(0, 0, 30, 40, Rust, 2, r);
        Weather(c, r);
    }

    public static void MonitorWall(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 58, 30, InteriorPalette.Plastic);
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                int x = 2 + (i * 19);
                int y = 2 + (j * 14);
                bool dead = r.Randf() < 0.2f;
                if (dead)
                {
                    c.Rect(x, y, 17, 12, Hollow);
                    c.Line(x + 1, y + 1, x + 12, y + 7, InteriorPalette.Steel.Dark);
                }
                else
                {
                    Screen(c, x, y, 17, 12, Led(r), r);
                }
            }
        }

        c.Rect(0, 29, 58, 1, InteriorPalette.Plastic.Deep);
        Weather(c, r);
    }

    public static void MixingDesk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 20, 68, 14, wood);
        c.Rect(4, 22, 64, 1, wood.Hi);
        c.Part(0, 8, 72, 14, InteriorPalette.Plastic);
        for (int x = 5; x < 46; x += 5)
        {
            c.Rect(x, 11, 1, 8, InteriorPalette.Steel.Dark);
            c.Rect(x - 1, 12 + r.RandiRange(0, 4), 3, 2, InteriorPalette.Steel.Light);
        }

        for (int i = 0; i < 4; i++)
        {
            c.Knob(49 + (i * 4), 10, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        }

        c.Part(48, 2, 20, 8, InteriorPalette.DarkSteel);
        Screen(c, 50, 3, 16, 6, InteriorPalette.Hex(0x4ae06a), r);
        c.Line(6, 8, 14, 2, InteriorPalette.Steel.Mid, 1);
        c.Ellipse(12, 0, 5, 4, InteriorPalette.Rubber.Mid);
        c.Rect(12, 1, 5, 1, InteriorPalette.Steel.Light);
        Weather(c, r);
    }

    public static void RadioRack(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 30, 64, InteriorPalette.DarkSteel);
        c.Part(3, 3, 24, 58, InteriorMat.Hex(0x2a2e38));
        for (int i = 0; i < 5; i++)
        {
            int y = 5 + (i * 11);
            c.Part(4, y, 22, 10, InteriorPalette.Plastic);
            if (i % 2 == 0)
            {
                Screen(c, 6, y + 2, 10, 4, InteriorPalette.Hex(0x4ae06a), r);
                c.Knob(19, y + 3, InteriorPalette.Steel.Light);
                c.Knob(19, y + 6, Led(r));
            }
            else
            {
                for (int x = 6; x < 24; x += 3)
                {
                    c.Rect(x, y + 2, 1, 6, InteriorPalette.Steel.Deep);
                }
            }
        }

        c.Rect(2, 64, 5, 2, InteriorPalette.DarkSteel.Deep);
        c.Rect(23, 64, 5, 2, InteriorPalette.DarkSteel.Deep);
        Weather(c, r);
    }

    public static void AntennaMast(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 74, 12, 6, InteriorPalette.DarkSteel);
        c.Rect(7, 6, 2, 70, InteriorPalette.Steel.Mid);
        c.Rect(7, 6, 1, 70, InteriorPalette.Steel.Light);
        for (int y = 12; y < 72; y += 8)
        {
            c.Line(4, y, 11, y + 4, InteriorPalette.Steel.Dark);
            c.Line(11, y, 4, y + 4, InteriorPalette.Steel.Dark);
        }

        c.Ellipse(1, 12, 14, 6, InteriorPalette.Enamel.Mid);
        c.Ellipse(2, 13, 12, 3, InteriorPalette.Enamel.Dark);
        c.Rect(3, 30, 10, 1, InteriorPalette.Steel.Light);
        c.Rect(5, 40, 6, 1, InteriorPalette.Steel.Light);
        c.Set(7, 1, InteriorPalette.Hex(0xe04a3a));
        c.Set(8, 1, InteriorPalette.Hex(0xe04a3a));
        c.Rect(7, 2, 2, 4, InteriorPalette.Steel.Dark);
        Weather(c, r);
    }

    public static void PharmacyFridge(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 36, 62, InteriorPalette.Enamel);
        c.Rect(3, 3, 30, 52, InteriorPalette.Hex(0xb8d8e8));
        for (int y = 15; y < 55; y += 12)
        {
            c.Rect(3, y, 30, 1, InteriorPalette.Steel.Mid);
            c.Goods(4, y - 9, 28, 9, r);
        }

        c.Rect(3, 3, 3, 52, InteriorPalette.Hex(0xe0f0f8).WithAlpha(0.35f));
        c.Rect(30, 20, 2, 12, InteriorPalette.Steel.Light);
        c.Rect(3, 56, 30, 3, InteriorPalette.DarkSteel.Mid);
        c.Rect(5, 57, 5, 1, InteriorPalette.Hex(0x4ab0e0));
        c.Rect(3, 62, 4, 2, InteriorPalette.DarkSteel.Deep);
        c.Rect(29, 62, 4, 2, InteriorPalette.DarkSteel.Deep);
        Weather(c, r);
    }

    public static void LabBench(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 24, 76, 16, InteriorPalette.Enamel);
        for (int x = 25; x < 76; x += 25)
        {
            c.Rect(x, 26, 1, 12, InteriorPalette.Enamel.Deep);
        }

        for (int x = 0; x < 75; x += 25)
        {
            c.Rect(x + 10, 31, 6, 1, InteriorPalette.Steel.Light);
        }

        c.Part(0, 19, 76, 6, InteriorPalette.DarkSteel);
        c.Bottle(6, 6, 13, InteriorPalette.Hex(0x4ab0e0));
        c.Bottle(12, 8, 11, InteriorPalette.Hex(0xe0a83a));
        c.Bottle(20, 7, 12, InteriorPalette.Hex(0x7ac05a));
        c.Part(34, 12, 18, 7, InteriorPalette.WoodMat(r));
        for (int x = 36; x < 50; x += 3)
        {
            c.Rect(x, 6, 2, 7, InteriorPalette.Hex(0xd8e8ee));
            c.Rect(x, 9, 2, 4, Led(r).Shadowed(0.1f));
        }

        c.Part(58, 10, 10, 9, InteriorPalette.Plastic);
        Screen(c, 60, 12, 6, 4, InteriorPalette.Hex(0x4ae06a), r);
        c.Line(54, 19, 56, 12, InteriorPalette.Steel.Light);
        c.Dots(0, 19, 76, 21, InteriorPalette.Stain, 4, r);
        Weather(c, r);
    }

    public static void MicroscopeDesk(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 14, 40, 5, InteriorPalette.Steel);
        c.Part(2, 19, 4, 11, InteriorPalette.DarkSteel);
        c.Part(34, 19, 4, 11, InteriorPalette.DarkSteel);
        c.Part(6, 24, 28, 3, InteriorPalette.DarkSteel);
        c.Part(12, 11, 14, 3, InteriorPalette.Plastic);
        c.Part(16, 3, 3, 9, InteriorPalette.Plastic);
        c.Part(14, 1, 8, 4, InteriorPalette.Plastic);
        c.Part(22, 5, 4, 7, InteriorPalette.Steel);
        c.Rect(17, 5, 1, 1, InteriorPalette.Steel.Hi);
        c.Rect(28, 9, 8, 5, InteriorPalette.Hex(0xd8e8ee));
        c.Rect(3, 10, 6, 4, InteriorPalette.Hex(0xe0d8c0));
        Weather(c, r);
    }

    public static void Centrifuge(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Round(1, 10, 26, 18, InteriorPalette.Enamel);
        c.Ellipse(3, 3, 22, 12, InteriorPalette.Enamel.Dark);
        c.Ellipse(4, 4, 20, 9, InteriorPalette.Glass.Mid);
        c.Ellipse(5, 5, 18, 5, InteriorPalette.Glass.Light);
        c.Rect(13, 6, 2, 5, InteriorPalette.Steel.Mid);
        c.Part(4, 17, 12, 7, InteriorPalette.Plastic);
        Screen(c, 5, 18, 10, 5, InteriorPalette.Hex(0x4ae06a), r);
        c.Knob(19, 18, InteriorPalette.Hex(0xe04a3a));
        c.Knob(19, 22, InteriorPalette.Steel.Light);
        c.Rect(3, 28, 4, 2, InteriorPalette.Rubber.Deep);
        c.Rect(21, 28, 4, 2, InteriorPalette.Rubber.Deep);
        Weather(c, r);
    }

    public static void SpecimenFridge(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 36, 64, InteriorPalette.Steel);
        c.Part(3, 4, 30, 46, InteriorMat.Hex(0x9ac4d4));
        for (int y = 14; y < 48; y += 11)
        {
            c.Rect(3, y, 30, 1, InteriorPalette.Steel.Dark);
            for (int x = 6; x < 30; x += 6)
            {
                c.Rect(x, y - 8, 4, 8, InteriorPalette.Hex(0xd8e8ee));
                c.Rect(x, y - 5, 4, 5, Led(r).Shadowed(0.15f));
                c.Rect(x, y - 8, 4, 1, InteriorPalette.Steel.Dark);
            }
        }

        c.Rect(3, 52, 30, 8, InteriorPalette.DarkSteel.Mid);
        c.Rect(5, 54, 8, 4, Hollow);
        c.Rect(6, 55, 6, 2, InteriorPalette.Hex(0x4ab0e0));
        c.Rect(26, 54, 4, 4, InteriorPalette.Hex(0xe0b830));
        c.Rect(2, 64, 5, 2, InteriorPalette.DarkSteel.Deep);
        c.Rect(29, 64, 5, 2, InteriorPalette.DarkSteel.Deep);
        Weather(c, r);
    }

    public static void XrayMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 54, 40, 6, InteriorPalette.DarkSteel);
        c.Part(6, 8, 8, 48, InteriorPalette.Enamel);
        c.Part(6, 6, 38, 6, InteriorPalette.Enamel);
        c.Part(32, 10, 14, 16, InteriorPalette.DarkSteel);
        c.Part(34, 24, 10, 4, InteriorPalette.Steel);
        c.Rect(36, 28, 6, 12, InteriorPalette.Hex(0xd8d0b0).WithAlpha(0.35f));
        c.Part(24, 42, 22, 5, InteriorPalette.Plastic);
        c.Part(14, 46, 32, 6, InteriorPalette.Enamel.Dark);
        c.Part(8, 22, 6, 8, InteriorPalette.Plastic);
        c.Knob(9, 24, Led(r));
        c.Part(34, 12, 4, 3, InteriorPalette.Hex(0xe0b830));
        Weather(c, r);
    }

    public static void WardBed(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat blanket = PickMat(r, 0x4f7a98, 0x5a8a78, 0x6a7aa0);
        c.Part(0, 4, 5, 28, InteriorPalette.Steel);
        c.Part(2, 12, 64, 6, InteriorPalette.Steel);
        c.Part(4, 8, 60, 8, InteriorPalette.Hex(0xe4e4dc));
        c.Part(24, 7, 40, 9, blanket);
        c.Rect(26, 9, 36, 1, blanket.Hi);
        c.Part(6, 5, 14, 5, InteriorPalette.Hex(0xf0f0ea));
        c.Rect(4, 16, 60, 2, InteriorPalette.Steel.Mid);
        c.Rect(7, 16, 4, 15, InteriorPalette.Steel.Dark);
        c.Rect(55, 16, 4, 15, InteriorPalette.Steel.Dark);
        c.Part(63, 10, 4, 18, InteriorPalette.Steel);
        Wheel(c, 6, 30, 7);
        Wheel(c, 54, 30, 7);
        c.Dots(0, 4, 68, 30, InteriorPalette.Stain, 5, r);
        Weather(c, r);
    }

    public static void CryoTank(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 52, 28, 14, InteriorPalette.DarkSteel);
        c.Round(4, 8, 24, 46, InteriorPalette.Steel);
        c.Part(12, 0, 8, 10, InteriorPalette.DarkSteel);
        c.Part(8, 16, 16, 24, InteriorMat.Hex(0x9ad4e4));
        c.Rect(9, 17, 3, 22, InteriorPalette.Hex(0xe0f8ff).WithAlpha(0.5f));
        c.Dots(8, 16, 16, 24, InteriorPalette.Hex(0xf0fcff), 14, r);
        c.Ellipse(11, 43, 9, 8, InteriorPalette.Enamel.Light);
        c.Rect(15, 45, 1, 3, InteriorPalette.Hex(0xb8403a));
        c.Knob(22, 44, Led(r));
        c.Rect(26, 12, 4, 2, InteriorPalette.Steel.Dark);
        c.Rect(1, 14, 3, 2, InteriorPalette.Steel.Dark);
        Weather(c, r);
    }

    public static void DefibCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat red = InteriorMat.Hex(0xb8403a);
        c.Part(2, 14, 22, 20, red);
        c.Rect(4, 22, 18, 1, red.Deep);
        c.Rect(4, 28, 18, 1, red.Deep);
        c.Rect(10, 19, 6, 1, InteriorPalette.Steel.Light);
        c.Rect(10, 25, 6, 1, InteriorPalette.Steel.Light);
        c.Part(5, 3, 16, 12, InteriorPalette.Plastic);
        Screen(c, 7, 5, 12, 6, InteriorPalette.Hex(0x4ae06a), r);
        c.Rect(4, 8, 1, 7, InteriorPalette.Rubber.Deep);
        c.Rect(22, 8, 1, 7, InteriorPalette.Rubber.Deep);
        Wheel(c, 3, 34, 6);
        Wheel(c, 17, 34, 6);
        Weather(c, r);
    }
}

/// <summary>Brush overloads for painting a part straight from a single color.</summary>
internal static class DistrictBrush
{
    extension(PixelCanvas c)
    {
        /// <summary>A shaded part built from one base color.</summary>
        public void Part(int x, int y, int w, int h, Color color)
            => c.Part(x, y, w, h, InteriorMat.From(color));
    }
}
