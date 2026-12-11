namespace Markwardt.ZombieSurvival;

/// <summary>Works out the in-hand look of every weapon item: colours sampled from its item icon so the two agree, a length and thickness spread over the weapons of its style, and a few pieces such as tape, spikes or a scope.</summary>
public static class WeaponLooks
{
    private static readonly string[] unique =
    [
        "marshalrevolver", "stationaxe", "nailbat", "callowayrifle", "odessacleaver", "ferrymanhook", "governorsabre", "bullsledge", "sergeantknife", "wardenhalberd", "revenantblade",
    ];

    // Farm, dock and butcher tools whose heads would not read as the plain shape of their style.
    private static readonly string[] shaped =
    [
        "pitchfork", "sickle", "scythe", "billhook", "meathook", "gaffhook", "harpoon", "pickaxe", "shovel", "bicyclechain", "nailgun",
        "spear", "boarspear", "quarterstaff", "walkingstick", "cane", "tentpole", "entrenching", "golfclub", "boathook", "boltcutters", "lugwrench", "wrench", "warpick", "halligan",
        "riotshield", "chainsaw", "sledge", "bullsledge", "maul", "warhammer", "impacthammer", "hedgeshears", "bonesaw", "hatchet", "tomahawk", "mallet", "rollingpin", "cricketbat",
        "tonfa", "ironmace", "pikepole", "stunprod", "policebaton", "screwdriver", "sap", "bow", "compoundbow", "slingshot",
    ];

    private static readonly Dictionary<string, WeaponParts> parts = new()
    {
        ["bat"] = WeaponParts.Tape,
        ["cudgel"] = WeaponParts.Wire,
        ["ironmace"] = WeaponParts.None,
        ["nailbat"] = WeaponParts.Spikes | WeaponParts.Tape,
        ["pickhandle"] = WeaponParts.Bandage,
        ["riotshield"] = WeaponParts.None,
        ["screwdriver"] = WeaponParts.None,
        ["spikedbat"] = WeaponParts.Spikes,
        ["tonfa"] = WeaponParts.Tape,
        ["hatchet"] = WeaponParts.Tape,
        ["meathook"] = WeaponParts.Wire,
        ["tomahawk"] = WeaponParts.Wire,
        ["bonesaw"] = WeaponParts.Bandage,
        ["hammer"] = WeaponParts.Tape | WeaponParts.ClawHead,
        ["tireiron"] = WeaponParts.Tape,
        ["boathook"] = WeaponParts.Wire,
        ["warpick"] = WeaponParts.Bandage,
        ["pickaxe"] = WeaponParts.Wire,
        ["impacthammer"] = WeaponParts.Tape,
        ["maul"] = WeaponParts.Wire,
        ["sledge"] = WeaponParts.Tape,
        ["warhammer"] = WeaponParts.Wire,
        ["stationaxe"] = WeaponParts.Tape,
        ["bullsledge"] = WeaponParts.Tape,
        ["boarspear"] = WeaponParts.Wire,
        ["golfclub"] = WeaponParts.Tape,
        ["harpoon"] = WeaponParts.Wire,
        ["hockey"] = WeaponParts.Tape,
        ["quarterstaff"] = WeaponParts.Wire,
        ["shovel"] = WeaponParts.Tape,
        ["spear"] = WeaponParts.Bandage,
        ["combatknife"] = WeaponParts.Tape,
        ["ornatedagger"] = WeaponParts.Brass,
        ["bushknife"] = WeaponParts.Tape,
        ["katana"] = WeaponParts.Wire,
        ["sabre"] = WeaponParts.Brass,
        ["bicyclechain"] = WeaponParts.Wire,
        ["ferrymanhook"] = WeaponParts.Brass,
        ["pipe"] = WeaponParts.Tape,
        ["rebarclub"] = WeaponParts.Tape,
        ["stunprod"] = WeaponParts.Wire,
        ["crossbow"] = WeaponParts.Scope,
        ["bow"] = WeaponParts.None,
        ["compoundbow"] = WeaponParts.None,
        ["slingshot"] = WeaponParts.None,
        ["pistol"] = WeaponParts.None,
        ["smg"] = WeaponParts.LongMagazine | WeaponParts.Suppressor,
        ["nailgun"] = WeaponParts.None,
        ["revolver"] = WeaponParts.Cylinder,
        ["assaultrifle"] = WeaponParts.LongMagazine | WeaponParts.Sling,
        ["huntingrifle"] = WeaponParts.Scope,
        ["callowayrifle"] = WeaponParts.Scope,
        ["shotgun"] = WeaponParts.Sling,
        ["sawedoff"] = WeaponParts.Tape,
        ["marshalrevolver"] = WeaponParts.Cylinder | WeaponParts.Brass,
        ["governorsabre"] = WeaponParts.Brass,
        ["sergeantknife"] = WeaponParts.Brass,
    };

    private static readonly Color[] accents =
    [
        new(0.86f, 0.74f, 0.2f), new(0.78f, 0.2f, 0.16f), new(0.9f, 0.9f, 0.86f), new(0.2f, 0.45f, 0.78f), new(0.16f, 0.16f, 0.18f), new(0.9f, 0.5f, 0.14f),
    ];

    private static readonly object gate = new();
    private static readonly Dictionary<int, WeaponLook> looks = [];
    private static string[]? ids;
    private static Dictionary<string, int>? codes;

    /// <summary>Gets the weapon item ids in the order that gives them their code, the same on every peer.</summary>
    public static IReadOnlyList<string> Ids
    {
        get
        {
            lock (gate)
            {
                if (ids is null)
                {
                    ids = [.. ItemCatalog.All.Concat(ItemCatalogLegendary.All).Where(i => i.Kind == ItemKind.Weapon).Select(i => i.Id).Order(StringComparer.Ordinal)];
                    codes = ids.Select((id, i) => (id, i)).ToDictionary(p => p.id, p => p.i + 1);
                }

                return ids;
            }
        }
    }

    /// <summary>Returns the code of a weapon item, or zero for anything that is not a weapon.</summary>
    public static int Code(string? itemId)
    {
        if (itemId is null)
        {
            return 0;
        }

        _ = Ids;
        lock (gate)
        {
            return codes!.GetValueOrDefault(itemId);
        }
    }

    /// <summary>Returns the look of the weapon with a look code (an item code, with the mod mask of <see cref="ModLook"/> above it), or null for no weapon or an unknown code.</summary>
    public static WeaponLook? Get(int code)
    {
        IReadOnlyList<string> all = Ids;
        int item = ModLook.CodeOf(code);
        if (item <= 0 || item > all.Count)
        {
            return null;
        }

        lock (gate)
        {
            if (looks.TryGetValue(code, out WeaponLook? known))
            {
                return known;
            }
        }

        WeaponLook made = Build(item, all[item - 1]);
        if (ModLook.MaskOf(code) != 0)
        {
            made = Modded(made, code);
        }

        if (ModLook.ConditionParts(code) != WeaponParts.None && made.Style is not (WeaponStyle.Pistol or WeaponStyle.Rifle or WeaponStyle.Shotgun or WeaponStyle.Crossbow))
        {
            made = made with { Code = code, Parts = made.Parts | ModLook.ConditionParts(code) };
        }

        lock (gate)
        {
            looks[code] = made;
        }

        return made;
    }

    /// <summary>Returns the look of a weapon item, or null when the item is not a weapon.</summary>
    public static WeaponLook? Of(string? itemId)
        => Get(Code(itemId));

    /// <summary>Returns the look of a held stack with its fitted mods, or null when it is not a weapon.</summary>
    public static WeaponLook? Of(ItemStack? stack)
        => stack is null ? null : Get(ModLook.Of(stack));

    // A mod only paints what its kind of weapon can carry: studs and a whetted edge on melee weapons, a scope or can or magazine on guns.
    private static WeaponLook Modded(WeaponLook plain, int code)
    {
        bool ranged = plain.Style is WeaponStyle.Pistol or WeaponStyle.Rifle or WeaponStyle.Shotgun or WeaponStyle.Crossbow;
        WeaponParts fitted = ModLook.Parts(ModLook.MaskOf(code));
        WeaponParts melee = WeaponParts.Sharpened | WeaponParts.Weighted | WeaponParts.GripStuds;
        WeaponParts gun = WeaponParts.Scope | WeaponParts.Suppressor | WeaponParts.LongMagazine | WeaponParts.Fitted;
        fitted &= ranged ? gun | WeaponParts.Reinforced : melee | WeaponParts.Reinforced;
        return plain with { Code = code, Parts = plain.Parts | fitted };
    }

    /// <summary>Returns whether a named weapon has details of its own.</summary>
    public static bool IsUnique(string id)
        => unique.Contains(id);

    private static WeaponLook Build(int code, string id)
    {
        ItemDef def = ItemCatalog.Get(id);
        List<ItemDef> peers = [.. Ids.Select(ItemCatalog.Get).Where(i => i.Style == def.Style)];
        float reach = Spread(peers.Select(p => (float)p.Reach).ToList(), def.Reach);
        float heft = Spread(peers.Select(p => (float)p.Damage).ToList(), def.Damage);
        float jitter = (FigureMath.Hash(code, 3) - 0.5f) * 0.03f;
        float cap = MaxLength(id, def.Style);
        float length = Math.Clamp(0.82f + (0.4f * reach) + jitter, 0.8f, cap);
        float girth = Math.Clamp(0.9f + (0.22f * heft) + ((FigureMath.Hash(code, 5) - 0.5f) * 0.03f), 0.85f, 1.2f);
        (Color head, Color handle) = Sample(id);
        head = Brighten(head, def.Style is WeaponStyle.Knife or WeaponStyle.Machete or WeaponStyle.Cleaver ? 0.5f : 0.3f);
        handle = Brighten(handle, 0.2f);
        WeaponParts extra = parts.TryGetValue(id, out WeaponParts known) ? known : Roll(code, def.Style);
        Color accent = accents[(int)(FigureMath.Hash(code, 9) * accents.Length) % accents.Length];
        return new WeaponLook(code, def.Style, length, girth, head, handle, accent, extra, IsUnique(id) ? id : null) { Shape = shaped.Contains(id) ? id : null };
    }

    // A longer weapon would leave the 64 pixel frame in its swing or aim, so each style has the longest it may be; the pipe style swings from the hip, long guns reach out when aimed and the halberd carries a spearhead on top.
    private static float MaxLength(string id, WeaponStyle style)
    {
        if (id == "wardenhalberd")
        {
            return 0.84f;
        }

        return style switch
        {
            WeaponStyle.Pipe => 0.92f,
            WeaponStyle.Rifle or WeaponStyle.Shotgun or WeaponStyle.Crossbow => 1.0f,
            WeaponStyle.Pistol => 1.1f,
            WeaponStyle.Cleaver => 0.95f,
            WeaponStyle.Knife => 1.04f,
            WeaponStyle.Bat => 1.0f,
            WeaponStyle.Crowbar => 1.0f,
            WeaponStyle.Machete => 1.0f,
            WeaponStyle.FireAxe => 0.96f,
            _ => 1.0f,
        };
    }

    // A blade or barrel painted nearly black would lose its shading, so dark samples are lifted to a floor of brightness.
    private static Color Brighten(Color color, float floor)
    {
        float luma = (color.R + color.G + color.B) / 3f;
        return luma >= floor ? color : color.Lightened((floor - luma) / (1f - luma));
    }

    private static float Spread(List<float> values, float value)
    {
        float lo = values.Min();
        float hi = values.Max();
        return hi - lo < 0.01f ? 0.5f : (value - lo) / (hi - lo);
    }

    private static WeaponParts Roll(int code, WeaponStyle style)
    {
        float roll = FigureMath.Hash(code, 11);
        bool ranged = style is WeaponStyle.Pistol or WeaponStyle.Rifle or WeaponStyle.Shotgun or WeaponStyle.Crossbow;
        if (ranged)
        {
            return roll < 0.4f ? WeaponParts.None : roll < 0.65f ? WeaponParts.Sling : roll < 0.85f ? WeaponParts.Scope : WeaponParts.Suppressor;
        }

        return roll < 0.4f ? WeaponParts.None : roll < 0.6f ? WeaponParts.Tape : roll < 0.8f ? WeaponParts.Wire : WeaponParts.Bandage;
    }

    private static (Color Head, Color Handle) Sample(string id)
    {
        PixelCanvas icon = ItemIcons.Icon(LegendaryRules.IconOf(id));
        return (Dominant(icon, (x, y) => x - y >= 6), Dominant(icon, (x, y) => x - y <= -4));
    }

    // The commonest colour of an icon region, left out the dark outline, so the hand matches what the player sees in the pack.
    private static Color Dominant(PixelCanvas icon, Func<int, int, bool> region)
    {
        Dictionary<int, (int Count, float R, float G, float B)> buckets = [];
        for (int y = 0; y < icon.Height; y++)
        {
            for (int x = 0; x < icon.Width; x++)
            {
                Color c = icon.Get(x, y);
                if (c.A < 0.9f || !region(x, y) || (c.R + c.G + c.B) / 3f < 0.17f)
                {
                    continue;
                }

                int key = ((int)(c.R * 5.99f) * 36) + ((int)(c.G * 5.99f) * 6) + (int)(c.B * 5.99f);
                (int count, float r, float g, float b) = buckets.GetValueOrDefault(key);
                buckets[key] = (count + 1, r + c.R, g + c.G, b + c.B);
            }
        }

        if (buckets.Count == 0)
        {
            return new Color(0.5f, 0.5f, 0.52f);
        }

        (int best, float br, float bg, float bb) = buckets.Values.OrderByDescending(v => v.Count).First();
        return new Color(br / best, bg / best, bb / best);
    }
}
