namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of an item that only the planned districts hold; returns false for ids it does not know.
    private static bool DistrictItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "ivbag" => IvBag,
            "antibiotics" => Antibiotics,
            "syringekit" => SyringeKit,
            "labsample" => LabSample,
            "scalpel" => Scalpel,
            "bonesaw" => BoneSaw,
            "rationpack" => RationPack,
            "combatknife" => CombatKnife,
            "entrenching" => Entrenching,
            "halligan" => Halligan,
            "fieldradio" => FieldRadio,
            "flakvest" => FlakVest,
            "flashbang" => Flashbang,
            "tacflashlight" => TacFlashlight,
            "steelpipe" => SteelPipe,
            "impacthammer" => ImpactHammer,
            "weldingtorch" => WeldingTorch,
            "ballbearings" => BallBearings,
            "hydraulicfluid" => HydraulicFluid,
            "circuitboard" => CircuitBoard,
            "waders" => Waders,
            "waterfilter" => WaterFilter,
            "dockrope" => DockRope,
            "boathook" => BoatHook,
            "harpoon" => Harpoon,
            "relic" => RelicCoin,
            "oldkey" => OldKey,
            "parchmentmap" => ParchmentMap,
            "oillantern" => OilLantern,
            "ornatedagger" => OrnateDagger,
            "sabre" => Sabre,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void IvBag(PixelCanvas c)
    {
        StreetRamp fluid = StreetRamp.Hex(0xb8d0e0);
        StreetRamp plastic = StreetRamp.Hex(0xe8f0f4);
        c.Rect(10, 1, 4, 3, StreetPalette.Hex(0x5a8ab0));
        StreetPaint.Slab(c, 5, 4, 14, 14, plastic);
        c.Rect(6, 9, 12, 8, fluid.Mid);
        c.Rect(6, 9, 12, 1, fluid.Light);
        c.Rect(7, 11, 1, 5, fluid.Glint);
        c.Rect(8, 6, 8, 1, StreetPalette.Hex(0xc03a34));
        c.Rect(11, 18, 2, 4, plastic.Dark);
        c.Rect(12, 21, 1, 2, StreetPalette.Hex(0x5a8ab0));
        c.Set(8, 7, StreetPalette.Hex(0x22222a));
        c.Set(10, 7, StreetPalette.Hex(0x22222a));
    }

    private static void Antibiotics(PixelCanvas c)
    {
        StreetRamp amber = StreetRamp.Hex(0xd8a030);
        StreetPaint.Cyl(c, 6, 8, 12, 13, amber);
        StreetPaint.Slab(c, 5, 3, 14, 5, StreetRamp.Hex(0xf0f0e8));
        c.Rect(7, 11, 10, 7, StreetPalette.Hex(0xf0f0e8));
        c.Rect(11, 12, 2, 5, StreetPalette.Hex(0x3a8a4a));
        c.Rect(9, 14, 6, 1, StreetPalette.Hex(0x3a8a4a));
        c.Rect(7, 18, 10, 1, StreetPalette.Hex(0xb8b4a8));
        c.Set(7, 9, amber.Glint);
    }

    private static void SyringeKit(PixelCanvas c)
    {
        StreetRamp case1 = StreetRamp.Hex(0x4a6a8a);
        StreetPaint.Slab(c, 2, 8, 20, 13, case1);
        c.Rect(2, 13, 20, 1, case1.Dark);
        c.Rect(10, 6, 4, 3, StreetPalette.Iron.Mid);
        StreetRamp glass = StreetRamp.Hex(0xe0eaf0);
        StreetPaint.HCyl(c, 5, 15, 12, 4, glass);
        c.Rect(17, 16, 5, 1, StreetPalette.Steel.Light);
        c.Rect(3, 16, 2, 2, StreetPalette.Hex(0xc03a34));
        c.Rect(8, 16, 4, 2, StreetPalette.Hex(0x7ac0e0));
        c.Set(4, 10, case1.Glint);
    }

    private static void LabSample(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0xd8e8ee);
        StreetRamp fluid = StreetRamp.Hex(0x7a4ac0);
        StreetPaint.Cyl(c, 8, 5, 8, 16, glass);
        c.Ellipse(8, 18, 8, 5, glass.Dark);
        c.Rect(9, 12, 6, 8, fluid.Mid);
        c.Ellipse(9, 19, 6, 3, fluid.Dark);
        c.Rect(9, 12, 6, 1, fluid.Glint);
        StreetPaint.Slab(c, 7, 2, 10, 4, StreetRamp.Hex(0x2a6a9a));
        c.Rect(10, 15, 1, 3, fluid.Glint);
        c.Rect(15, 8, 4, 3, StreetPalette.Hex(0xf0e8c8));
        c.Set(16, 9, StreetPalette.Hex(0x22222a));
    }

    private static void Scalpel(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0xc4ccdc);
        StreetRamp grip = StreetRamp.Hex(0x7a8090);
        Beam(c, 0, 9, -1, 1, -1, 1, grip);
        Beam(c, 9, 10, -2, 2, -2, 2, StreetPalette.Steel);
        Beam(c, 10, 17, -2, 1, -2, 1, blade);
        Beam(c, 17, 19.5f, -1, 0, 0, 0, blade);
        c.Set(12, 10, Colors.White);
        c.Set(14, 8, Colors.White);
        c.Set(3, 17, grip.Glint);
    }

    private static void BoneSaw(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0xb4bccc);
        StreetRamp grip = StreetRamp.Hex(0x2e2a30);
        Beam(c, 0, 5, -1, 1, -1, 1, grip);
        Beam(c, 5, 6, -4, 3, -4, 3, StreetPalette.Steel);
        Beam(c, 6, 19, -5, -1, -5, -1, blade);

        // Coarse teeth along the cutting edge.
        for (int a = 8; a <= 17; a += 3)
        {
            c.Set(a + 2, 21 - a, blade.Mid);
            c.Set(a + 2, 22 - a, blade.Mid);
            c.Set(a + 3, 22 - a, blade.Dark);
        }

        c.Set(11, 10, blade.Glint);
        c.Set(13, 8, blade.Glint);
        c.Set(5, 19, StreetPalette.Steel.Light);
    }

    private static void RationPack(PixelCanvas c)
    {
        StreetRamp olive = StreetRamp.Hex(0x6a7a4a);
        StreetPaint.Slab(c, 3, 6, 18, 15, olive);
        c.Rect(3, 10, 18, 1, olive.Dark);
        c.Rect(5, 12, 14, 6, StreetPalette.Hex(0xd8c890));
        c.Rect(5, 12, 14, 1, StreetPalette.Hex(0xece0b0));
        c.Rect(7, 14, 6, 1, StreetPalette.Hex(0x4a3a2a));
        c.Rect(7, 16, 9, 1, StreetPalette.Hex(0x4a3a2a));
        c.Rect(15, 7, 4, 2, StreetPalette.Hex(0xb8403a));
        c.Set(4, 7, olive.Glint);
    }

    private static void CombatKnife(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0x2e3238);
        StreetRamp grip = StreetRamp.Hex(0x4a5a3a);
        Beam(c, 0, 6.5f, -1, 1, -2, 1, grip);
        Beam(c, 6.5f, 8, -3, 3, -3, 3, StreetRamp.Hex(0x1e2024));
        Beam(c, 8, 16, -2, 2, -2, 2, blade);
        Beam(c, 16, 19.5f, -2, 2, 0, 0, blade);
        for (int i = 0; i < 5; i++)
        {
            c.Set(10 + i, 13 - i - 1, StreetPalette.Hex(0x8a92a0));
        }

        c.Set(2, 20, grip.Glint);
        c.Set(4, 18, grip.Glint);
    }

    private static void Entrenching(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x5a6252);
        StreetRamp handle = StreetRamp.Hex(0x6a4a30);
        Beam(c, 0, 12, -1, 1, -1, 1, handle);
        Beam(c, 12, 12.8f, -3, 2, -3, 2, StreetPalette.Iron);
        Beam(c, 12.8f, 19.5f, -5, 4, -3, 3, steel);
        c.Set(15, 8, steel.Glint);
        c.Set(16, 7, steel.Glint);
        c.Set(18, 5, steel.Light);
        c.Set(17, 10, steel.Deep);
        c.Set(14, 12, steel.Deep);
    }

    private static void Halligan(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x7a828e);
        Beam(c, 0, 17, -1, 1, -1, 1, steel);
        Beam(c, 15, 19.5f, -5, -3, -5, -2, steel);
        Beam(c, 16, 19.5f, 2, 4, 2, 3, steel);
        c.Set(19, 3, StreetPalette.Steel.Light);
        c.Set(21, 5, steel.Dark);
        c.Set(3, 18, steel.Glint);
        c.Set(8, 13, steel.Glint);
        c.Rect(2, 19, 2, 2, StreetPalette.Hex(0xc03a34));
    }

    private static void FieldRadio(PixelCanvas c)
    {
        StreetRamp olive = StreetRamp.Hex(0x5a6a42);
        StreetPaint.Slab(c, 3, 7, 16, 15, olive);
        c.Rect(19, 2, 1, 6, StreetPalette.Iron.Light);
        c.Rect(18, 1, 3, 1, StreetPalette.Iron.Mid);
        c.Rect(5, 9, 8, 4, StreetPalette.Hex(0x2a3a2a));
        c.Rect(6, 10, 6, 1, StreetPalette.Hex(0x7ae04a));
        c.Ellipse(14, 9, 4, 4, StreetPalette.Iron.Dark);
        c.Ellipse(5, 15, 5, 5, StreetPalette.Iron.Mid);
        c.Ellipse(12, 15, 5, 5, StreetPalette.Iron.Mid);
        c.Set(6, 16, StreetPalette.Steel.Glint);
        c.Set(13, 16, StreetPalette.Steel.Glint);
        c.Rect(4, 20, 14, 1, olive.Deep);
    }

    private static void FlakVest(PixelCanvas c)
    {
        StreetRamp vest = StreetRamp.Hex(0x5a6648);
        c.Polygon([new(6, 3), new(10, 6), new(14, 6), new(18, 3), new(21, 8), new(18, 11), new(18, 21), new(6, 21), new(6, 11), new(3, 8)], vest.Mid);
        c.Rect(7, 12, 4, 4, vest.Dark);
        c.Rect(13, 12, 4, 4, vest.Dark);
        c.Rect(7, 12, 4, 1, vest.Light);
        c.Rect(13, 12, 4, 1, vest.Light);
        c.Rect(7, 17, 10, 3, vest.Light);
        c.Rect(11, 7, 2, 14, vest.Deep);
        c.Rect(6, 16, 12, 1, vest.Deep);
        c.Set(5, 8, vest.Glint);
    }

    private static void Flashbang(PixelCanvas c)
    {
        StreetRamp body = StreetRamp.Hex(0x2e323c);
        StreetPaint.Cyl(c, 8, 7, 8, 14, body);
        c.Rect(8, 10, 8, 2, StreetPalette.Hex(0xd8b030));
        c.Rect(8, 17, 8, 1, StreetPalette.Hex(0xd8b030));
        StreetPaint.Slab(c, 9, 4, 6, 4, StreetRamp.Hex(0x7a828e));
        c.Rect(15, 2, 4, 1, StreetPalette.Steel.Light);
        c.Rect(18, 2, 1, 5, StreetPalette.Steel.Light);
        c.Rect(15, 6, 4, 1, StreetPalette.Steel.Mid);
        c.Set(5, 12, StreetPalette.Hex(0xf8e870));
        c.Set(19, 13, StreetPalette.Hex(0xf8e870));
        c.Set(4, 15, Colors.White);
    }

    private static void TacFlashlight(PixelCanvas c)
    {
        StreetRamp body = StreetRamp.Hex(0x2c3038);
        Beam(c, 0, 12, -2, 2, -2, 2, body);
        Beam(c, 12, 18, -3, 3, -4, 4, body);
        Beam(c, 18, 19.5f, -4, 4, -4, 4, StreetPalette.Steel);
        for (int i = 3; i < 11; i += 3)
        {
            c.Set(3 + i - 2, 20 - i, body.Glint);
        }

        c.Set(21, 2, StreetPalette.Hex(0xf8f0b0));
        c.Set(22, 3, StreetPalette.Hex(0xf8f0b0));
        c.Set(20, 1, StreetPalette.Hex(0xf8f0b0));
    }

    private static void SteelPipe(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x7c8590);
        Beam(c, 0, 19.5f, -2, 2, -2, 2, steel);
        Beam(c, 18, 19.5f, -3, 3, -3, 3, StreetPalette.Iron);
        Beam(c, 0, 1.5f, -3, 3, -3, 3, StreetPalette.Iron);
        c.Set(5, 16, steel.Glint);
        c.Set(9, 12, steel.Glint);
        c.Set(13, 8, steel.Glint);
        c.Set(11, 11, StreetPalette.Rust.Mid);
        c.Set(7, 15, StreetPalette.Rust.Dark);
    }

    private static void ImpactHammer(PixelCanvas c)
    {
        StreetRamp handle = StreetRamp.Hex(0x6a4a30);
        StreetRamp head = StreetRamp.Hex(0x585e6a);
        Beam(c, 0, 19, -1, 1, -1, 1, handle);
        Beam(c, 13.5f, 19.5f, -6, 5, -6, 5, head);
        Beam(c, 13.5f, 19.5f, 5, 6, 5, 6, StreetPalette.Iron);
        c.Set(15, 7, head.Glint);
        c.Set(16, 6, head.Glint);
        c.Set(18, 4, head.Light);
        c.Set(19, 8, StreetPalette.Rust.Mid);
        c.Set(14, 12, StreetPalette.RedLight);
    }

    private static void WeldingTorch(PixelCanvas c)
    {
        StreetRamp brass = StreetRamp.Hex(0xb89040);
        StreetPaint.HCyl(c, 3, 11, 12, 4, brass);
        StreetPaint.Slab(c, 14, 10, 4, 6, StreetPalette.Iron);
        c.Rect(18, 12, 4, 2, StreetPalette.Steel.Light);
        c.Rect(2, 8, 5, 3, StreetPalette.Hex(0x3a8a4a));
        c.Rect(2, 15, 5, 3, StreetPalette.Hex(0xb8403a));
        c.Rect(0, 9, 3, 1, StreetPalette.Soot);
        c.Rect(0, 16, 3, 1, StreetPalette.Soot);
        c.Polygon([new(22, 11), new(24, 12), new(22, 14), new(21, 12)], StreetPalette.Hex(0x6ab0f0));
        c.Set(22, 12, Colors.White);
        c.Set(9, 12, brass.Glint);
    }

    private static void BallBearings(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xb0b8c8);
        StreetPaint.Slab(c, 3, 13, 18, 8, StreetRamp.Hex(0x4a4c5a));
        foreach ((int x, int y) in new[] { (5, 6), (11, 5), (16, 7), (8, 10), (14, 11), (3, 11), (18, 12) })
        {
            c.Ellipse(x, y, 4, 4, steel.Dark);
            c.Ellipse(x, y, 3, 3, steel.Mid);
            c.Set(x + 1, y + 1, steel.Glint);
        }

        c.Rect(4, 17, 16, 1, StreetPalette.Hex(0xd8b030));
    }

    private static void HydraulicFluid(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0xc0a830);
        StreetPaint.Cyl(c, 5, 7, 14, 15, tin);
        c.Ellipse(5, 4, 14, 6, tin.Light);
        c.Ellipse(6, 5, 12, 4, tin.Dark);
        c.Rect(15, 2, 4, 3, StreetPalette.Iron.Light);
        c.Rect(7, 12, 10, 5, StreetPalette.Hex(0x2a2a30));
        c.Rect(8, 13, 8, 1, StreetPalette.Hex(0xe8e4dc));
        c.Rect(8, 15, 5, 1, StreetPalette.Hex(0xe8e4dc));
        c.Set(6, 9, tin.Glint);
    }

    private static void CircuitBoard(PixelCanvas c)
    {
        StreetRamp pcb = StreetRamp.Hex(0x2a7a4a);
        StreetPaint.Slab(c, 2, 4, 20, 16, pcb);
        c.Rect(6, 8, 7, 6, StreetPalette.Hex(0x22242a));
        c.Rect(7, 9, 5, 1, StreetPalette.Hex(0x5a6070));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(5, 8 + (i * 2), 1, 1, StreetPalette.Steel.Light);
            c.Rect(13, 8 + (i * 2), 1, 1, StreetPalette.Steel.Light);
        }

        c.Rect(16, 7, 4, 3, StreetPalette.Hex(0xb89040));
        c.Rect(16, 13, 4, 4, StreetPalette.Hex(0x3a5a9a));
        c.Line(8, 16, 14, 16, StreetPalette.Hex(0xc8b060));
        c.Line(14, 16, 14, 12, StreetPalette.Hex(0xc8b060));
        c.Set(4, 6, StreetPalette.Hex(0xc03a34));
    }

    private static void Waders(PixelCanvas c)
    {
        StreetRamp rubber = StreetRamp.Hex(0x4a6a44);
        StreetPaint.Slab(c, 5, 2, 14, 5, rubber);
        StreetPaint.Slab(c, 5, 7, 6, 13, rubber);
        StreetPaint.Slab(c, 13, 7, 6, 13, rubber);
        c.Rect(3, 19, 8, 3, StreetPalette.Rubber.Mid);
        c.Rect(13, 19, 9, 3, StreetPalette.Rubber.Mid);
        c.Rect(7, 2, 2, 5, rubber.Deep);
        c.Rect(15, 2, 2, 5, rubber.Deep);
        c.Rect(6, 10, 1, 6, rubber.Glint);
        c.Rect(14, 10, 1, 6, rubber.Glint);
    }

    private static void WaterFilter(PixelCanvas c)
    {
        StreetRamp ceramic = StreetRamp.Hex(0xe0dcd0);
        StreetPaint.Cyl(c, 7, 5, 10, 16, ceramic);
        c.Rect(7, 8, 10, 1, ceramic.Dark);
        c.Rect(7, 14, 10, 1, ceramic.Dark);
        StreetPaint.Slab(c, 6, 3, 12, 3, StreetRamp.Hex(0x3a6a9a));
        StreetPaint.Slab(c, 6, 20, 12, 3, StreetRamp.Hex(0x3a6a9a));
        c.Rect(9, 0, 6, 3, StreetPalette.Iron.Mid);
        c.Set(9, 10, ceramic.Glint);
        c.Rect(10, 16, 4, 1, StreetPalette.Hex(0x7ac0e0));
    }

    private static void DockRope(PixelCanvas c)
    {
        StreetRamp rope = StreetRamp.Hex(0xb09a6a);
        c.Ellipse(3, 6, 18, 14, rope.Dark);
        c.Ellipse(5, 8, 14, 10, rope.Mid);
        c.Ellipse(8, 11, 8, 4, StreetPalette.Soot);
        for (int i = 0; i < 9; i++)
        {
            c.Set(4 + (i * 2), 8 + ((i % 3) * 3), rope.Light);
            c.Set(5 + (i * 2), 17 - ((i % 3) * 2), rope.Deep);
        }

        c.Line(17, 8, 22, 3, rope.Mid, 2);
        c.Set(22, 2, rope.Light);
    }

    private static void BoatHook(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x9a7a4a);
        StreetRamp steel = StreetRamp.Hex(0x8a929e);
        Beam(c, 0, 17, -1, 1, -1, 1, wood);
        Beam(c, 16, 17.5f, -2, 2, -2, 2, steel);
        Beam(c, 17.5f, 19.5f, -1, 1, -1, 1, steel);
        c.Set(21, 5, steel.Mid);
        c.Set(21, 6, steel.Dark);
        c.Set(20, 7, steel.Dark);
        c.Set(19, 7, steel.Deep);
        c.Set(5, 17, wood.Glint);
        c.Set(10, 12, wood.Glint);
    }

    private static void Harpoon(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x8a6a44);
        StreetRamp steel = StreetRamp.Hex(0xaab2c0);
        StreetRamp rope = StreetRamp.Hex(0xb89a68);
        Beam(c, 0, 16, -1, 1, -1, 1, wood);
        Beam(c, 14, 16, -2, 2, -2, 2, StreetPalette.Iron);

        // A long head with a barb swept back on each side, and the line coiled at the butt.
        c.Polygon([new(23, 0), new(13, 4), new(13, 6), new(17, 6)], steel.Mid);
        c.Polygon([new(23, 0), new(18, 7), new(18, 11), new(20, 11)], steel.Dark);
        c.Line(22, 1, 17, 6, steel.Light, 1);
        c.Line(2, 18, 2, 14, rope.Mid, 1);
        c.Line(2, 14, 5, 12, rope.Mid, 1);
        c.Line(5, 12, 8, 14, rope.Light, 1);
        c.Line(8, 14, 6, 17, rope.Mid, 1);
        c.Set(9, 13, wood.Glint);
        c.Set(21, 2, Colors.White);
    }

    private static void RelicCoin(PixelCanvas c)
    {
        StreetRamp gold = StreetRamp.Hex(0xd0a838);
        c.Ellipse(3, 3, 18, 18, gold.Deep);
        c.Ellipse(3, 3, 17, 17, gold.Mid);
        c.Ellipse(5, 5, 13, 13, gold.Dark);
        c.Ellipse(6, 6, 11, 11, gold.Mid);
        c.Rect(11, 8, 2, 8, gold.Dark);
        c.Rect(9, 10, 6, 2, gold.Dark);
        c.Rect(10, 14, 4, 1, gold.Light);
        c.Set(6, 6, gold.Glint);
        c.Set(7, 5, gold.Glint);
        c.Set(5, 8, gold.Light);
    }

    private static void OldKey(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x5a5860);
        c.Ellipse(2, 3, 9, 9, iron.Dark);
        c.Ellipse(3, 4, 7, 7, iron.Mid);
        c.Ellipse(5, 6, 3, 3, StreetPalette.Soot);
        c.Line(9, 10, 20, 20, iron.Mid, 3);
        c.Line(8, 9, 19, 19, iron.Light);
        c.Rect(17, 21, 4, 2, iron.Mid);
        c.Rect(14, 18, 3, 2, iron.Dark);
        c.Set(4, 4, iron.Glint);
        c.Set(5, 4, iron.Glint);
    }

    private static void ParchmentMap(PixelCanvas c)
    {
        StreetRamp paper = StreetRamp.Hex(0xd8c490);
        StreetPaint.Slab(c, 3, 4, 18, 16, paper);
        c.Rect(3, 4, 2, 16, paper.Dark);
        c.Rect(19, 4, 2, 16, paper.Dark);
        c.Line(7, 14, 11, 9, StreetPalette.Hex(0x6a4a2a));
        c.Line(11, 9, 15, 13, StreetPalette.Hex(0x6a4a2a));
        c.Line(15, 13, 17, 8, StreetPalette.Hex(0x6a4a2a));
        c.Rect(8, 16, 7, 1, StreetPalette.Hex(0x8a6a4a));
        c.Set(17, 15, StreetPalette.RedLight);
        c.Set(16, 16, StreetPalette.RedLight);
        c.Set(18, 16, StreetPalette.RedLight);
        c.Set(17, 17, StreetPalette.RedLight);
    }

    private static void OilLantern(PixelCanvas c)
    {
        StreetRamp brass = StreetRamp.Hex(0x9a7a38);
        c.Rect(11, 1, 2, 3, brass.Dark);
        c.Rect(7, 4, 10, 2, brass.Mid);
        c.Rect(6, 6, 12, 1, brass.Dark);
        c.Rect(7, 7, 10, 11, StreetPalette.Hex(0x9ab0b0));
        c.Rect(8, 8, 8, 9, StreetPalette.Hex(0xf0d890));
        c.Rect(11, 10, 2, 5, StreetPalette.Hex(0xf8f0c0));
        c.Rect(6, 7, 1, 11, brass.Mid);
        c.Rect(17, 7, 1, 11, brass.Mid);
        c.Rect(6, 18, 12, 3, brass.Mid);
        c.Rect(6, 20, 12, 1, brass.Deep);
        c.Set(8, 8, Colors.White);
    }

    private static void OrnateDagger(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0xc8d0e0);
        StreetRamp gold = StreetRamp.Hex(0xd0a838);
        Beam(c, 0, 6.5f, -1, 1, -1, 1, StreetRamp.Hex(0x5a2a3a));
        c.Set(2, 21, gold.Mid);
        c.Set(1, 22, gold.Light);
        Beam(c, 6.5f, 8, -4, 4, -4, 4, gold);
        Beam(c, 8, 16, -2, 2, -2, 2, blade);
        Beam(c, 16, 19.5f, -2, 2, 0, 0, blade);
        c.Set(8, 15, StreetPalette.RedLight);
        c.Set(9, 14, StreetPalette.Hex(0xe86a6a));
        c.Set(12, 10, Colors.White);
        c.Set(14, 8, Colors.White);
    }

    private static void Sabre(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0xc4ccdc);
        StreetRamp gold = StreetRamp.Hex(0xd0a838);
        Beam(c, 0, 5, -1, 1, -1, 1, StreetRamp.Hex(0x2a3a6a));
        Beam(c, 5, 6.5f, -5, 3, -5, 3, gold);
        Beam(c, 6.5f, 14, -2, 1, -2, 1, blade);
        Beam(c, 14, 19.5f, -2, 1, -1, 2, blade);
        c.Set(1, 22, gold.Mid);
        c.Set(10, 12, Colors.White);
        c.Set(12, 10, Colors.White);
        c.Set(15, 5, Colors.White);
        c.Set(5, 12, gold.Light);
    }
}
