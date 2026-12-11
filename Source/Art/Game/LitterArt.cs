namespace Markwardt.ZombieSurvival;

/// <summary>What spills onto the floor when somebody goes through a container.</summary>
public enum LitterKind : byte
{
    /// <summary>Loose sheets and a folder.</summary>
    Papers,

    /// <summary>Clothes pulled out in a heap.</summary>
    Clothes,

    /// <summary>Empty tins and a torn carton.</summary>
    Tins,

    /// <summary>Torn packing: splinters, straw and a loose board.</summary>
    Packing,

    /// <summary>Unrolled bandage, a blister strip and a bottle.</summary>
    Dressings,

    /// <summary>Loose nuts, a spanner and an oily rag.</summary>
    Tools,

    /// <summary>Broken glass.</summary>
    Glass,

    /// <summary>The glass of a smashed vending machine with the cans and packets that tumbled out.</summary>
    Vending,
}

/// <summary>The small flat messes left on the floor in front of a searched container, painted on demand in a few variants each.</summary>
public static class LitterArt
{
    /// <summary>The variants of each kind.</summary>
    public static readonly int Variants = 3;

    private static readonly Dictionary<(LitterKind, int), Texture2D> cache = [];

    /// <summary>Returns what a kind of container spills.</summary>
    public static LitterKind Of(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Desk or ContainerKind.Register or ContainerKind.Bookcase or ContainerKind.Safe or ContainerKind.Mailbox or ContainerKind.Kiosk => LitterKind.Papers,
            ContainerKind.Wardrobe or ContainerKind.Drawers or ContainerKind.Luggage or ContainerKind.Trunk or ContainerKind.Locker or ContainerKind.StreetLocker => LitterKind.Clothes,
            ContainerKind.Fridge or ContainerKind.Cabinet or ContainerKind.Shelf or ContainerKind.Counter => LitterKind.Tins,
            ContainerKind.Medical or ContainerKind.CrashCart or ContainerKind.Lab => LitterKind.Dressings,
            ContainerKind.Tools or ContainerKind.Armory or ContainerKind.Vehicle or ContainerKind.Maintenance => LitterKind.Tools,
            ContainerKind.Vending => LitterKind.Vending,
            _ => LitterKind.Packing,
        };

    /// <summary>Returns what a piece of furniture spills: the files, cards and parts of the cabinets and racks that hold no clothes, otherwise what its kind of container does.</summary>
    public static LitterKind Of(ContainerKind kind, string propId)
        => propId switch
        {
            "filing_cabinet" or "card_catalog" or "evidence_locker" => LitterKind.Papers,
            "radio_rack" or "control_cabinet" or "siren_cabinet" or "gun_rack" => LitterKind.Tools,
            _ when VendingRules.IsMachine(propId) => LitterKind.Vending,
            _ => Of(kind),
        };

    /// <summary>Returns the picture of a mess.</summary>
    public static Texture2D Get(LitterKind kind, int seed)
    {
        (LitterKind, int) key = (kind, Math.Abs(seed % Variants));
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            texture = Paint(key.Item1, key.Item2).ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    /// <summary>Paints a mess of a kind: 30 by 12 pixels, lying flat.</summary>
    public static PixelCanvas Paint(LitterKind kind, int variant)
    {
        PixelCanvas c = new(30, 12);
        SeededRandom random = SeededRandom.From(((int)kind * 31) + variant, 9725);
        Color shadow = new(0f, 0f, 0f, 0.25f);
        switch (kind)
        {
            case LitterKind.Papers:
                for (int i = 0; i < 5; i++)
                {
                    int x = random.Int(0, 24);
                    int y = random.Int(0, 8);
                    Color sheet = i == 0 ? new Color(0.62f, 0.5f, 0.3f) : new Color(0.84f, 0.83f, 0.76f);
                    c.Rect(x + 1, y + 1, 6, 4, shadow);
                    c.Rect(x, y, 6, 4, sheet.Darkened(random.Float() * 0.15f));
                    c.Rect(x + 1, y + 1, 4, 1, sheet.Darkened(0.4f));
                }

                break;
            case LitterKind.Clothes:
                Color[] cloths = [new(0.45f, 0.22f, 0.24f), new(0.24f, 0.32f, 0.48f), new(0.4f, 0.42f, 0.28f), new(0.55f, 0.52f, 0.48f)];
                for (int i = 0; i < 3; i++)
                {
                    Color cloth = cloths[random.Int(0, cloths.Length)];
                    int x = random.Int(1, 18);
                    int y = random.Int(1, 6);
                    c.Ellipse(x, y + 1, 12, 6, shadow);
                    c.Ellipse(x, y, 11, 5, cloth);
                    c.Line(x + 2, y + 2, x + 8, y + 1, cloth.Lightened(0.2f));
                    c.Rect(x + 7, y + 4, 5, 2, cloth.Darkened(0.2f));
                }

                break;
            case LitterKind.Tins:
                for (int i = 0; i < 3; i++)
                {
                    int x = random.Int(0, 24);
                    int y = random.Int(1, 8);
                    Color label = i == 0 ? new Color(0.62f, 0.24f, 0.2f) : i == 1 ? new Color(0.3f, 0.48f, 0.3f) : new Color(0.65f, 0.55f, 0.22f);
                    c.Rect(x + 1, y + 1, 6, 3, shadow);
                    c.Rect(x, y, 6, 3, new Color(0.6f, 0.62f, 0.66f));
                    c.Rect(x + 1, y, 3, 3, label);
                    c.Rect(x + 5, y, 1, 3, new Color(0.25f, 0.25f, 0.28f));
                }

                Color card = new(0.55f, 0.42f, 0.26f);
                int cx = random.Int(2, 18);
                c.Rect(cx, 6, 9, 5, card);
                c.Rect(cx, 6, 9, 1, card.Lightened(0.2f));
                c.Line(cx + 9, 6, cx + 11, 9, card.Darkened(0.3f));
                break;
            case LitterKind.Packing:
                Color wood = new(0.5f, 0.36f, 0.22f);
                c.Line(2, 8, 19, 5, wood, 2);
                c.Line(2, 7, 19, 4, wood.Lightened(0.2f));
                for (int i = 0; i < 18; i++)
                {
                    int x = random.Int(0, 27);
                    int y = random.Int(1, 11);
                    c.Line(x, y, x + random.Int(1, 4), y - random.Int(0, 2), i % 3 == 0 ? wood : new Color(0.76f, 0.66f, 0.36f));
                }

                break;
            case LitterKind.Dressings:
                Color gauze = new(0.88f, 0.87f, 0.82f);
                c.Line(3, 8, 12, 5, gauze, 2);
                c.Line(12, 5, 20, 9, gauze, 2);
                c.Ellipse(19, 6, 6, 5, gauze);
                c.Set(21, 8, gauze.Darkened(0.4f));
                c.Rect(5, 1, 8, 4, new Color(0.62f, 0.66f, 0.72f));
                for (int i = 0; i < 3; i++)
                {
                    c.Rect(6 + (i * 2), 2, 1, 2, new Color(0.85f, 0.35f, 0.35f));
                }

                c.Rect(24, 2, 4, 3, new Color(0.55f, 0.32f, 0.16f));
                c.Rect(28, 2, 1, 3, gauze);
                break;
            case LitterKind.Tools:
                Color steel = new(0.58f, 0.6f, 0.66f);
                c.Line(4, 8, 16, 3, steel, 2);
                c.Ellipse(14, 0, 6, 5, steel);
                c.Rect(18, 1, 2, 2, shadow);
                for (int i = 0; i < 5; i++)
                {
                    c.Rect(random.Int(1, 27), random.Int(5, 10), 2, 2, steel.Darkened(0.2f + (random.Float() * 0.3f)));
                }

                c.Ellipse(19, 6, 9, 5, new Color(0.34f, 0.2f, 0.16f));
                break;
            case LitterKind.Vending:
                Color pane = new(0.72f, 0.88f, 0.93f, 0.9f);
                for (int i = 0; i < 11; i++)
                {
                    int x = random.Int(0, 27);
                    int y = random.Int(1, 10);
                    c.Line(x, y, x + random.Int(1, 4), y - random.Int(0, 2), pane);
                    c.Set(x + 1, y + 1, pane.Darkened(0.3f));
                }

                Color[] drinks = [new(0.78f, 0.27f, 0.22f), new(0.3f, 0.5f, 0.78f), new(0.34f, 0.64f, 0.38f), new(0.88f, 0.55f, 0.18f)];
                Color metal = new(0.82f, 0.84f, 0.88f);
                // Three cans rolled apart, one in each third so none lies on another.
                for (int i = 0; i < 3; i++)
                {
                    int x = (i * 10) + random.Int(0, 4);
                    int y = random.Int(1, 8);
                    Color drink = drinks[(variant + i) % drinks.Length];
                    c.Rect(x + 1, y + 1, 6, 3, shadow);
                    c.Rect(x, y, 6, 3, drink);
                    c.Rect(x, y, 6, 1, drink.Lightened(0.3f));
                    c.Rect(x, y, 1, 3, metal);
                    c.Rect(x + 5, y, 1, 3, metal.Darkened(0.35f));
                }

                // A snack packet.
                Color wrap = new(0.9f, 0.74f, 0.24f);
                int px = random.Int(6, 19);
                c.Rect(px, 7, 6, 4, wrap);
                c.Rect(px, 7, 1, 4, wrap.Darkened(0.3f));
                c.Rect(px + 5, 7, 1, 4, wrap.Darkened(0.3f));
                c.Rect(px + 2, 8, 2, 2, new Color(0.7f, 0.2f, 0.16f));
                break;
            default:
                for (int i = 0; i < 16; i++)
                {
                    int x = random.Int(0, 27);
                    int y = random.Int(1, 10);
                    Color shard = new(0.7f, 0.86f, 0.92f, 0.85f);
                    c.Line(x, y, x + 2, y - 1, shard);
                    c.Set(x + 1, y + 1, shard.Darkened(0.25f));
                }

                break;
        }

        return c;
    }
}
