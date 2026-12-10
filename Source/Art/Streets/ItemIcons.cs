namespace Markwardt.ZombieSurvival;

/// <summary>Outlined 24x24 icons for every item; weapons run diagonally from the grip at the lower left to the head at the upper right.</summary>
public static partial class ItemIcons
{
    /// <summary>Paints the icon of an item; unknown ids give a question mark crate.</summary>
    public static PixelCanvas Icon(string itemId)
    {
        PixelCanvas c = new(24, 24);
        switch (itemId)
        {
            case "bat":
                Bat(c);
                break;
            case "crowbar":
                Crowbar(c);
                break;
            case "knife":
                Knife(c);
                break;
            case "machete":
                Machete(c);
                break;
            case "axe":
                Axe(c);
                break;
            case "pipe":
                Pipe(c);
                break;
            case "pan":
                Pan(c);
                break;
            case "hockey":
                Hockey(c);
                break;
            case "cleaver":
                Cleaver(c);
                break;
            case "bandage":
                Bandage(c);
                break;
            case "medkit":
                Medkit(c);
                break;
            case "painkillers":
                Painkillers(c);
                break;
            case "beans":
                Beans(c);
                break;
            case "water":
                Water(c);
                break;
            case "bar":
                Bar(c);
                break;
            case "soda":
                Soda(c);
                break;
            case "planks":
                Planks(c);
                break;
            case "scrap":
                Scrap(c);
                break;
            case "nails":
                Nails(c);
                break;
            case "cloth":
                Cloth(c);
                break;
            case "battery":
                Battery(c);
                break;
            case "flashlight":
                Flashlight(c);
                break;
            default:
                if (!Extended(c, itemId) && !Heavy(c, itemId) && !DistrictItem(c, itemId) && !PaperItem(c, itemId) && !TradeItem(c, itemId) && !TrapItem(c, itemId) && !CombatItem(c, itemId) && !ForageItem(c, itemId) && !GardenItem(c, itemId) && !SignalItem(c, itemId) && !VarietyItem(c, itemId) && !FieldItem(c, itemId) && !FourthItem(c, itemId) && !FifthItem(c, itemId) && !SeventhItem(c, itemId) && !EighthItem(c, itemId) && !NinthItem(c, itemId) && !TenthItem(c, itemId) && !EleventhItem(c, itemId) && !TwelfthItem(c, itemId) && !ThirteenthItem(c, itemId))
                {
                    Unknown(c);
                }

                break;
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static void Bat(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa8794a);
        StreetRamp tape = StreetRamp.Hex(0x2e2a34);
        Beam(c, 0, 1.5f, -2, 2, -2, 2, tape);
        Beam(c, 1.5f, 7, -1, 1, -1, 1, tape);
        Beam(c, 7, 17, -1, 1, -3, 3, wood);
        Beam(c, 17, 19.5f, -3, 3, -2, 2, wood);
        c.Set(11, 11, wood.Deep);
        c.Set(12, 10, wood.Deep);
        c.Set(13, 9, wood.Deep);
        c.Set(10, 12, wood.Deep);
        c.Set(15, 5, wood.Dark);
        c.Set(16, 5, wood.Dark);
        c.Set(15, 8, wood.Glint);
        c.Set(14, 8, wood.Glint);
    }

    private static void Crowbar(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x5a6070);
        Beam(c, 0, 2.5f, -2, 2, -2, 2, steel);
        Beam(c, 2.5f, 17, -1, 1, -1, 1, steel);
        Beam(c, 17, 19, -1, 1, -1, 1, steel);
        c.Set(20, 3, steel.Mid);
        c.Set(21, 4, steel.Mid);
        c.Set(21, 5, steel.Dark);
        c.Set(20, 6, steel.Dark);
        c.Set(19, 6, steel.Deep);
        c.Set(21, 3, steel.Dark);
        c.Set(8, 15, steel.Glint);
        c.Set(12, 11, steel.Glint);
        c.Set(5, 18, StreetPalette.Rust.Mid);
        c.Set(14, 10, StreetPalette.Rust.Mid);
        c.Set(15, 9, StreetPalette.Rust.Dark);
    }

    private static void Knife(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0xa4acbc);
        StreetRamp grip = StreetRamp.Hex(0x4a3226);
        Beam(c, 0, 7, -1, 1, -1, 1, grip);
        Beam(c, 7, 8.5f, -3, 3, -3, 3, StreetRamp.Hex(0xb08a3a));
        Beam(c, 8.5f, 16, -2, 2, -2, 2, blade);
        Beam(c, 16, 19.5f, -2, 2, 0, 0, blade);
        c.Set(4, 18, Color.FromHtml("e0b858"));
        c.Set(6, 16, Color.FromHtml("e0b858"));
        c.Set(10, 11, Colors.White);
        c.Set(12, 9, Colors.White);
    }

    private static void Machete(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0x9aa2b2);
        StreetRamp grip = StreetRamp.Hex(0x2e2a30);
        Beam(c, 0, 5.5f, -1, 1, -1, 1, grip);
        Beam(c, 5.5f, 6.5f, -3, 3, -3, 3, StreetRamp.Hex(0x4a4a56));
        Beam(c, 6.5f, 15, -3, 2, -3, 3, blade);
        Beam(c, 15, 19.5f, -3, 3, 0, 1, blade);
        c.Set(4, 19, StreetPalette.Steel.Light);
        for (int i = 0; i < 6; i++)
        {
            c.Set(8 + i, 15 - i - 1, blade.Glint);
        }

        c.Set(12, 12, StreetPalette.Rust.Mid);
        c.Set(10, 14, StreetPalette.Rust.Dark);
    }

    private static void Axe(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa8794a);
        StreetRamp head = StreetRamp.Hex(0xa83a32);
        StreetRamp steel = StreetRamp.Hex(0xaab0c0);
        Beam(c, 0, 18, -1, 1, -1, 1, wood);
        Beam(c, 12.5f, 18, -4, 3, -5, 3, head);
        Beam(c, 12.5f, 18, -7, -5, -8, -5, steel);
        Beam(c, 13.5f, 17, 3, 5, 3, 4, StreetPalette.Iron);
        c.Set(14, 9, head.Glint);
        c.Set(15, 8, head.Glint);
        c.Set(3, 20, wood.Deep);
    }

    private static void Pipe(PixelCanvas c)
    {
        StreetRamp lead = StreetRamp.Hex(0x6e7482);
        Beam(c, 0.5f, 18.5f, -2, 2, -2, 2, lead);
        Beam(c, 0, 1.5f, -3, 3, -3, 3, StreetRamp.Of(lead.Dark));
        Beam(c, 17.5f, 19, -3, 3, -3, 3, StreetRamp.Of(lead.Dark));
        c.Set(9, 14, lead.Glint);
        c.Set(10, 13, lead.Glint);
        c.Set(14, 9, lead.Glint);
        c.Set(6, 15, StreetPalette.Rust.Mid);
        c.Set(12, 12, lead.Deep);
        c.Set(13, 12, lead.Deep);
    }

    private static void Pan(PixelCanvas c)
    {
        StreetRamp handle = StreetRamp.Hex(0x2e2a30);
        StreetRamp iron = StreetRamp.Hex(0x4c505e);
        Beam(c, 0, 9, -1, 1, -1, 1, handle);
        c.Ellipse(8, 1, 15, 15, iron.Dark);
        c.Ellipse(8, 1, 14, 14, iron.Mid);
        c.Ellipse(10, 3, 11, 11, iron.Deep);
        c.Ellipse(11, 4, 9, 9, StreetPalette.Hex(0x2a2c36));
        c.Ellipse(12, 5, 4, 3, StreetPalette.Hex(0x3e4252));
        c.Rect(10, 3, 3, 1, iron.Glint);
        c.Rect(9, 4, 1, 3, iron.Glint);
        c.Set(15, 8, iron.Mid);
    }

    private static void Hockey(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xb08a54);
        StreetRamp tape = StreetRamp.Hex(0xc8c4b8);
        Beam(c, 3, 19.5f, -1, 1, -1, 1, wood);
        Beam(c, 15, 19.5f, -1, 1, -1, 1, tape);
        StreetPaint.Slab(c, 1, 18, 9, 4, wood);
        c.Rect(2, 19, 6, 1, wood.Dark);
        c.Set(3, 20, tape.Light);
        c.Set(4, 20, tape.Light);
        c.Set(5, 20, tape.Mid);
        c.Rect(2, 21, 8, 1, wood.Deep);
        c.Set(17, 6, tape.Dark);
        c.Set(19, 4, tape.Dark);
    }

    private static void Cleaver(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0x9aa2b2);
        StreetRamp grip = StreetRamp.Hex(0x5a3a28);
        Beam(c, 0, 7.5f, -1, 1, -1, 1, grip);
        Beam(c, 7.5f, 18.5f, -4, 4, -4, 4, blade);
        Beam(c, 7.5f, 18.5f, -4, -3, -4, -3, StreetRamp.Of(blade.Dark));
        Beam(c, 7.5f, 18.5f, 3, 4, 3, 4, StreetRamp.Of(blade.Glint));
        c.Set(14, 11, StreetPalette.Soot);
        c.Set(13, 12, StreetPalette.Soot);
        c.Set(5, 18, Color.FromHtml("d0a24a"));
        c.Set(3, 20, Color.FromHtml("d0a24a"));
        c.Set(15, 6, StreetPalette.Rust.Mid);
    }

    private static void Bandage(PixelCanvas c)
    {
        StreetRamp gauze = StreetRamp.Hex(0xe0d8c0);
        c.Ellipse(3, 14, 18, 7, gauze.Dark);
        StreetPaint.Slab(c, 3, 8, 18, 10, gauze);
        c.Ellipse(3, 4, 18, 8, gauze.Light);
        c.Ellipse(3, 4, 17, 7, gauze.Mid);
        c.Ellipse(6, 6, 11, 4, gauze.Light);
        c.Ellipse(9, 7, 5, 2, StreetPalette.Hex(0x7a6a58));
        c.Ellipse(10, 7, 3, 2, StreetPalette.Hex(0x3a2e2a));
        for (int x = 4; x < 21; x += 3)
        {
            c.Rect(x, 11 + (x % 2), 2, 1, gauze.Dark);
        }

        c.Rect(3, 14, 18, 1, gauze.Dark);
        c.Rect(4, 17, 16, 1, gauze.Deep);
        StreetPaint.Slab(c, 14, 17, 9, 4, gauze);
        c.Rect(15, 18, 7, 1, gauze.Dark);
        c.Rect(7, 12, 2, 5, StreetPalette.RedLight);
        c.Rect(6, 14, 4, 1, StreetPalette.RedLight);
    }

    private static void Medkit(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xb02e30);
        StreetPaint.Slab(c, 8, 3, 8, 5, StreetPalette.Iron);
        c.Rect(10, 4, 4, 2, StreetPalette.Soot);
        StreetPaint.Slab(c, 2, 7, 20, 14, red);
        c.Rect(2, 12, 20, 1, red.Dark);
        c.Rect(2, 13, 20, 1, red.Light);
        StreetPaint.Slab(c, 9, 11, 6, 8, StreetRamp.Hex(0xe8e4dc));
        StreetPaint.Slab(c, 7, 13, 10, 4, StreetRamp.Hex(0xe8e4dc));
        c.Rect(9, 13, 6, 4, StreetRamp.Hex(0xe8e4dc).Mid);
        c.Rect(10, 12, 4, 6, StreetRamp.Hex(0xe8e4dc).Mid);
        c.Rect(7, 15, 10, 1, StreetRamp.Hex(0xe8e4dc).Dark);
        c.Rect(3, 9, 2, 2, StreetPalette.Steel.Mid);
        c.Rect(19, 9, 2, 2, StreetPalette.Steel.Mid);
        c.Set(3, 9, StreetPalette.Steel.Glint);
        c.Set(19, 9, StreetPalette.Steel.Glint);
    }

    private static void Painkillers(PixelCanvas c)
    {
        StreetRamp amber = StreetRamp.Hex(0xc8782a);
        StreetPaint.Cyl(c, 5, 8, 11, 13, amber);
        StreetPaint.Slab(c, 4, 3, 13, 5, StreetRamp.Hex(0xe4e0d4));
        c.Rect(5, 4, 11, 1, StreetPalette.Hex(0xf4f0e8));
        for (int x = 5; x < 16; x += 2)
        {
            c.Rect(x, 6, 1, 1, StreetPalette.Hex(0xb8b4a8));
        }

        StreetPaint.Cyl(c, 5, 11, 11, 7, StreetRamp.Hex(0xe4e0d4));
        c.Rect(6, 13, 9, 1, StreetPalette.RedLight);
        c.Rect(7, 15, 6, 1, StreetPalette.Hex(0x6a6a70));
        c.Rect(7, 16, 4, 1, StreetPalette.Hex(0x6a6a70));
        c.Rect(6, 12, 3, 1, StreetPalette.Hex(0x3a5a8a));
        c.Ellipse(17, 17, 5, 3, StreetPalette.Hex(0xe8e4dc));
        c.Rect(17, 18, 5, 1, StreetPalette.Hex(0xa8a4a0));
        c.Rect(19, 20, 3, 2, StreetPalette.Hex(0xe8e4dc));
        c.Rect(19, 21, 3, 1, StreetPalette.Hex(0xa8a4a0));
        c.Rect(5, 20, 11, 1, amber.Deep);
    }

    private static void Beans(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0x9aa0ae);
        StreetRamp label = StreetRamp.Hex(0xb03c30);
        c.Ellipse(4, 17, 15, 5, tin.Dark);
        StreetPaint.Cyl(c, 4, 6, 15, 14, tin);
        StreetPaint.Cyl(c, 4, 9, 15, 8, label);
        c.Ellipse(4, 3, 15, 6, tin.Light);
        c.Ellipse(5, 4, 13, 4, tin.Mid);
        c.Ellipse(7, 5, 8, 2, tin.Dark);
        c.Ellipse(7, 11, 8, 4, StreetPalette.Hex(0xd8c8a0));
        c.Ellipse(8, 12, 3, 2, StreetPalette.Hex(0xa8602a));
        c.Ellipse(11, 12, 3, 2, StreetPalette.Hex(0x8a4a22));
        c.Rect(7, 16, 9, 1, StreetPalette.Hex(0xe8dcc0));
        c.Rect(4, 9, 15, 1, label.Dark);
        c.Rect(4, 17, 15, 1, label.Dark);
        c.Rect(6, 6, 2, 1, tin.Glint);
        c.Set(14, 4, tin.Glint);
    }

    private static void Battery(PixelCanvas c)
    {
        StreetRamp shell = StreetRamp.Hex(0x3a3e4a);
        StreetRamp band = StreetRamp.Hex(0xd8a030);
        c.Rect(10, 3, 4, 2, StreetPalette.Hex(0xb0b4bc));
        StreetPaint.Cyl(c, 7, 5, 10, 16, shell);
        StreetPaint.Cyl(c, 7, 6, 10, 5, band);
        c.Rect(7, 11, 10, 1, StreetPalette.Hex(0x22242c));
        c.Rect(11, 7, 2, 3, StreetPalette.Hex(0x3a2a10));
        c.Rect(8, 14, 8, 1, shell.Light);
        c.Rect(8, 18, 8, 1, StreetPalette.Hex(0x22242c));
    }

    private static void Flashlight(PixelCanvas c)
    {
        StreetRamp body = StreetRamp.Hex(0x4a4e5c);
        StreetRamp head = StreetRamp.Hex(0x8a8e9c);
        c.Polygon([new Vector2I(15, 4), new Vector2I(21, 2), new Vector2I(22, 9), new Vector2I(16, 9)], head.Mid);
        c.Polygon([new Vector2I(17, 4), new Vector2I(20, 3), new Vector2I(20, 8), new Vector2I(17, 8)], StreetPalette.Hex(0xc8c8b8));
        c.Polygon([new Vector2I(8, 10), new Vector2I(15, 8), new Vector2I(18, 10), new Vector2I(11, 20), new Vector2I(5, 22), new Vector2I(4, 19)], body.Mid);
        c.Line(8, 12, 12, 17, body.Light);
        c.Line(6, 19, 10, 21, body.Dark);
        c.Rect(10, 13, 2, 2, StreetPalette.Hex(0xc03a34));
    }

    private static void Water(PixelCanvas c)
    {
        StreetRamp plastic = StreetRamp.Hex(0x6a9ac0);
        StreetPaint.Slab(c, 9, 1, 6, 3, StreetRamp.Hex(0x3a6a9a));
        StreetPaint.Cyl(c, 9, 4, 6, 3, plastic);
        c.Rect(7, 7, 10, 1, plastic.Light);
        StreetPaint.Cyl(c, 6, 8, 12, 14, plastic);
        c.Rect(7, 8, 10, 1, plastic.Light);
        StreetPaint.Cyl(c, 6, 12, 12, 6, StreetRamp.Hex(0xe4e4e0));
        c.Rect(6, 14, 12, 2, StreetPalette.Hex(0x3a6a9a));
        c.Rect(8, 15, 3, 1, StreetPalette.Hex(0x6a9ac0));
        c.Rect(13, 14, 3, 1, StreetPalette.Hex(0x6a9ac0));
        c.Rect(7, 9, 1, 3, plastic.Glint);
        c.Rect(7, 19, 10, 1, plastic.Dark);
        c.Rect(8, 21, 8, 1, plastic.Deep);
    }

    private static void Bar(PixelCanvas c)
    {
        StreetRamp wrap = StreetRamp.Hex(0xc8802a);
        StreetPaint.Slab(c, 3, 7, 18, 11, wrap);
        for (int y = 7; y < 18; y++)
        {
            c.Put(2, y, (y & 1) == 0 ? wrap.Dark : wrap.Mid);
            c.Put(21, y, (y & 1) == 0 ? wrap.Mid : wrap.Dark);
        }

        c.Rect(4, 10, 16, 4, StreetRamp.Hex(0x4a2e22).Mid);
        c.Rect(4, 10, 16, 1, StreetRamp.Hex(0x6a4a32).Mid);
        c.Rect(6, 11, 2, 2, StreetPalette.Hex(0xe8d8b0));
        c.Rect(9, 11, 2, 2, StreetPalette.Hex(0xe8d8b0));
        c.Rect(12, 11, 5, 1, StreetPalette.Hex(0xe8d8b0));
        c.Rect(12, 13, 3, 1, StreetPalette.Hex(0xe8d8b0));
        c.Rect(4, 15, 16, 1, StreetPalette.Hex(0x9a3a2c));
        c.Rect(4, 8, 6, 1, wrap.Glint);
        c.Rect(15, 16, 5, 1, wrap.Dark);
        c.Polygon([new(13, 7), new(21, 7), new(21, 12)], StreetPalette.Hex(0x4a2e22));
        c.Rect(15, 8, 4, 1, StreetPalette.Hex(0x6a4a32));
    }

    private static void Soda(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xb02e30);
        StreetRamp tin = StreetRamp.Hex(0xaab0be);
        c.Ellipse(7, 18, 10, 4, tin.Dark);
        StreetPaint.Cyl(c, 7, 5, 10, 15, red);
        c.Ellipse(7, 2, 10, 5, tin.Light);
        c.Ellipse(8, 3, 8, 3, tin.Mid);
        c.Rect(10, 3, 4, 1, tin.Dark);
        c.Rect(11, 2, 2, 1, tin.Glint);
        c.Polygon([new(7, 14), new(16, 9), new(16, 12), new(7, 17)], StreetRamp.Hex(0xeee8e0).Mid);
        c.Rect(7, 17, 10, 1, red.Dark);
        c.Rect(8, 7, 1, 8, red.Glint);
        c.Rect(7, 19, 10, 1, red.Deep);
        c.Set(15, 7, tin.Dark);
    }

    private static void Planks(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x8a6644);
        StreetRamp light = StreetRamp.Hex(0xa88458);
        StreetPaint.Slab(c, 1, 3, 19, 5, wood);
        StreetPaint.Slab(c, 4, 9, 19, 5, light);
        StreetPaint.Slab(c, 1, 15, 19, 5, wood);
        c.Rect(4, 5, 8, 1, wood.Dark);
        c.Rect(14, 4, 4, 1, wood.Dark);
        c.Rect(7, 11, 9, 1, light.Dark);
        c.Rect(18, 12, 3, 1, light.Dark);
        c.Rect(3, 17, 6, 1, wood.Dark);
        c.Rect(12, 18, 5, 1, wood.Dark);
        c.Set(15, 5, wood.Deep);
        c.Set(10, 17, wood.Deep);
        c.Set(3, 5, StreetPalette.Steel.Glint);
        c.Set(18, 5, StreetPalette.Steel.Mid);
        c.Set(6, 11, StreetPalette.Steel.Glint);
        c.Set(21, 11, StreetPalette.Steel.Mid);
        c.Set(3, 17, StreetPalette.Steel.Glint);
        c.Set(18, 17, StreetPalette.Steel.Mid);
        c.Rect(20, 20, 3, 1, light.Dark);
        c.Rect(2, 21, 15, 1, wood.Deep);
    }

    private static void Scrap(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x7a8090);
        c.Polygon([new(3, 15), new(11, 6), new(19, 9), new(21, 16), new(14, 21), new(5, 20)], steel.Mid);
        c.Polygon([new(3, 15), new(11, 6), new(13, 7), new(5, 16)], steel.Light);
        c.Polygon([new(14, 21), new(21, 16), new(20, 14), new(13, 19)], steel.Dark);
        c.Ellipse(11, 11, 5, 5, StreetPalette.Soot);
        c.Ellipse(11, 11, 4, 4, steel.Deep);
        c.Set(11, 11, steel.Glint);
        StreetPaint.Stroke(c, 2, 20, 9, 12, 2, StreetPalette.Rust);
        c.Rect(15, 17, 3, 2, StreetPalette.Rust.Mid);
        c.Rect(7, 18, 2, 2, StreetPalette.Rust.Dark);
        c.Rect(17, 10, 2, 1, StreetPalette.Rust.Mid);
        c.Set(8, 10, steel.Glint);
        c.Set(9, 9, steel.Glint);
        c.Set(18, 12, steel.Deep);
        c.Set(19, 7, steel.Dark);
        c.Set(20, 6, steel.Mid);
    }

    private static void Nails(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x8a8e9c);
        int[][] nails = [[4, 5, 3, 18], [9, 3, 9, 20], [14, 4, 12, 20], [19, 6, 17, 19], [7, 9, 4, 12]];
        foreach (int[] n in nails)
        {
            StreetPaint.Stroke(c, n[0], n[1] + 1, n[2], n[3], 1, iron);
            c.Rect(n[0] - 2, n[1], 5, 1, iron.Light);
            c.Rect(n[0] - 2, n[1] + 1, 5, 1, iron.Dark);
            c.Set(n[0] - 2, n[1], iron.Glint);
            c.Set(n[2], n[3], iron.Deep);
        }

        c.Set(9, 12, StreetPalette.Rust.Mid);
        c.Set(14, 14, StreetPalette.Rust.Mid);
        c.Set(4, 15, StreetPalette.Rust.Dark);
    }

    private static void Cloth(PixelCanvas c)
    {
        StreetRamp blue = StreetRamp.Hex(0x4a5a8a);
        StreetRamp tan = StreetRamp.Hex(0xb09a74);
        StreetRamp red = StreetRamp.Hex(0x9a4a40);
        StreetPaint.Slab(c, 2, 14, 20, 7, blue);
        StreetPaint.Slab(c, 3, 8, 18, 7, tan);
        StreetPaint.Slab(c, 5, 3, 14, 6, red);
        for (int x = 4; x < 21; x += 4)
        {
            c.Rect(x, 15, 1, 5, blue.Light);
            c.Rect(x, 9, 1, 5, tan.Dark);
        }

        for (int y = 16; y < 20; y += 2)
        {
            c.Rect(3, y, 18, 1, blue.Dark);
        }

        c.Rect(6, 5, 12, 1, red.Light);
        for (int x = 6; x < 18; x += 3)
        {
            c.Rect(x, 6, 2, 1, red.Dark);
        }

        for (int i = 0; i < 6; i++)
        {
            c.Set(2 + (i * 4), 21, i % 2 == 0 ? blue.Dark : tan.Mid);
        }

        c.Rect(1, 17, 1, 2, blue.Mid);
        c.Rect(22, 11, 1, 3, tan.Dark);
        c.Set(12, 2, red.Dark);
        c.Set(13, 1, red.Dark);
    }

    private static void Unknown(PixelCanvas c)
    {
        StreetPaint.Slab(c, 3, 3, 18, 18, StreetPalette.Wood);
        c.Rect(5, 5, 14, 14, StreetPalette.Wood.Dark);
        Color mark = StreetPalette.Hex(0xe0d8c0);
        c.Rect(9, 7, 6, 2, mark);
        c.Rect(13, 9, 2, 3, mark);
        c.Rect(11, 11, 2, 2, mark);
        c.Rect(11, 15, 2, 2, mark);
    }

    // The axis runs from the lower left grip (a = 0) to the upper right tip (a = 19); q is the perpendicular offset.
    private static void Beam(PixelCanvas c, float a0, float a1, float lo0, float hi0, float lo1, float hi1, StreetRamp ramp)
    {
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                float a = (x - y + 19) / 2f;
                int q = x + y - 23;
                if (a < a0 || a > a1)
                {
                    continue;
                }

                float t = a1 > a0 ? (a - a0) / (a1 - a0) : 0f;
                float lo = lo0 + ((lo1 - lo0) * t);
                float hi = hi0 + ((hi1 - hi0) * t);
                if (q < lo - 0.01f || q > hi + 0.01f)
                {
                    continue;
                }

                Color color = ramp.Mid;
                if (hi - lo >= 1.5f)
                {
                    if (q <= lo + 0.99f)
                    {
                        color = ramp.Light;
                    }
                    else if (q >= hi - 0.99f)
                    {
                        color = ramp.Dark;
                    }
                }

                c.Put(x, y, color);
            }
        }
    }
}
