namespace Markwardt.ZombieSurvival;

/// <summary>How a walking or running zombie holds itself: its arms, head and gait. Cosmetic only.</summary>
public enum ZombieCarriage
{
    /// <summary>The kind's own stance: a walker reaches out with both arms, a runner pumps.</summary>
    Plain,

    /// <summary>Both arms hang dead and the head lolls forward.</summary>
    Hanging,

    /// <summary>One arm still reaches while the other hangs.</summary>
    OneArm,

    /// <summary>Hunched over with both arms drawn into the belly.</summary>
    Clutching,

    /// <summary>Upright and stiff with the head thrown back.</summary>
    Craning,

    /// <summary>One arm grasps high above the head.</summary>
    Grasping,

    /// <summary>One stiff leg drags behind and the body lurches over it.</summary>
    Limping,

    /// <summary>A runner with both arms trailing behind and the head thrust forward.</summary>
    Trailing,
}

/// <summary>How a zombie lands when it dies, which is also how a dormant one lies and rises. Cosmetic only.</summary>
public enum ZombieFall
{
    /// <summary>Pitches forward onto its face.</summary>
    Pitch,

    /// <summary>Goes over backwards and lies face up.</summary>
    OnBack,

    /// <summary>Drops to its knees and ends curled on its side.</summary>
    Crumple,

    /// <summary>Lands face down with one arm flung out and a leg bent.</summary>
    Sprawl,
}

/// <summary>Something stuck in, hanging from or missing from a zombie. Cosmetic only.</summary>
public enum ZombieRelic
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>A knife left in the back.</summary>
    Knife,

    /// <summary>Arrows in the back and chest.</summary>
    Arrows,

    /// <summary>A bent length of rebar run through the body.</summary>
    Rebar,

    /// <summary>A shard of window glass in the shoulder.</summary>
    Glass,

    /// <summary>A cleaver buried in the shoulder.</summary>
    Cleaver,

    /// <summary>A garden fork left in the back.</summary>
    Fork,

    /// <summary>A snapped rope round the neck.</summary>
    Noose,

    /// <summary>A shopping bag still looped on the arm.</summary>
    ShoppingBag,

    /// <summary>A briefcase still gripped in the hand.</summary>
    Briefcase,

    /// <summary>An intravenous line and its bag dragging behind.</summary>
    IvLine,

    /// <summary>A stuffed bear held by one paw.</summary>
    Teddy,

    /// <summary>Torn fishing net draped over the shoulders.</summary>
    Net,

    /// <summary>Strands of weed hanging off the body.</summary>
    Weed,

    /// <summary>Headphones still round the neck.</summary>
    Headphones,

    /// <summary>The near arm torn off.</summary>
    NoNearArm,

    /// <summary>The far arm torn off.</summary>
    NoFarArm,

    /// <summary>Ribs showing through a torn side.</summary>
    Ribs,

    /// <summary>A stained bandage round the head.</summary>
    Bandage,

    /// <summary>A splint strapped to the leg.</summary>
    Splint,

    /// <summary>A broken pair of handcuffs on the wrist.</summary>
    Cuffs,

    /// <summary>A harpoon through the body with its line trailing.</summary>
    Harpoon,
}

/// <summary>Picks the cosmetic traits of the sheet of an ordinary zombie from its kind, variant and style, which every machine has, so the dead differ the same way everywhere.</summary>
public static class ZombieTraits
{
    private static readonly (ZombieCarriage Carriage, int Weight)[] walkers =
    [
        (ZombieCarriage.Plain, 28), (ZombieCarriage.Hanging, 17), (ZombieCarriage.OneArm, 14), (ZombieCarriage.Clutching, 11), (ZombieCarriage.Craning, 10), (ZombieCarriage.Grasping, 8), (ZombieCarriage.Limping, 12),
    ];

    private static readonly (ZombieCarriage Carriage, int Weight)[] runners =
    [
        (ZombieCarriage.Plain, 38), (ZombieCarriage.Trailing, 26), (ZombieCarriage.Grasping, 20), (ZombieCarriage.OneArm, 16),
    ];

    private static readonly (ZombieFall Fall, int Weight)[] falls =
    [
        (ZombieFall.Pitch, 36), (ZombieFall.OnBack, 30), (ZombieFall.Crumple, 18), (ZombieFall.Sprawl, 16),
    ];

    /// <summary>The percentage of ordinary zombie sheets that carry a relic.</summary>
    public static readonly int RelicShare = 56;

    /// <summary>Returns whether the sheets of a kind have these traits: the ordinary people, not the armored or monstrous kinds, whose own shape must stay readable.</summary>
    public static bool Applies(ZombieKind kind)
        => kind is ZombieKind.Walker or ZombieKind.Runner or ZombieKind.Crawler or ZombieKind.Brute;

    /// <summary>Returns how the zombies of a sheet hold themselves; only walkers and runners differ.</summary>
    public static ZombieCarriage CarriageOf(ZombieKind kind, int variant, int style)
        => kind switch
        {
            ZombieKind.Walker => Weighted(walkers, Roll(kind, variant, style, 41)),
            ZombieKind.Runner => Weighted(runners, Roll(kind, variant, style, 41)),
            _ => ZombieCarriage.Plain,
        };

    /// <summary>Returns how the zombies of a sheet fall.</summary>
    public static ZombieFall FallOf(ZombieKind kind, int variant, int style)
        => kind is ZombieKind.Walker or ZombieKind.Runner or ZombieKind.Brute ? Weighted(falls, Roll(kind, variant, style, 43)) : ZombieFall.Pitch;

    /// <summary>Returns what the zombies of a sheet carry: a bit over half carry something that fits their clothes.</summary>
    public static ZombieRelic RelicOf(ZombieKind kind, int variant, int style)
    {
        if (!Applies(kind) || Roll(kind, variant, style, 47) % 100 >= RelicShare)
        {
            return ZombieRelic.None;
        }

        ZombieRelic[] pool = Pool(ZombieOutfits.OutfitOf(variant));
        ZombieRelic relic = pool[Roll(kind, variant, style, 53) % pool.Length];
        bool stuck = relic is ZombieRelic.Knife or ZombieRelic.Arrows or ZombieRelic.Rebar or ZombieRelic.Glass or ZombieRelic.Cleaver or ZombieRelic.Fork or ZombieRelic.Harpoon;

        // A brute is too big to be dressed up with small things and a crawler drags whatever hung from it away, so both keep only what is stuck in them.
        return kind is ZombieKind.Brute or ZombieKind.Crawler && !stuck ? ZombieRelic.None : relic;
    }

    /// <summary>Returns the relics that suit an outfit: what a person dressed like that would have had on them or run into.</summary>
    public static ZombieRelic[] Pool(int outfit)
        => outfit switch
        {
            1 or 14 or 28 => [ZombieRelic.IvLine, ZombieRelic.IvLine, ZombieRelic.Bandage, ZombieRelic.Splint, ZombieRelic.NoFarArm, ZombieRelic.Ribs, ZombieRelic.Teddy],
            2 or 30 => [ZombieRelic.Bandage, ZombieRelic.Arrows, ZombieRelic.NoFarArm, ZombieRelic.NoNearArm, ZombieRelic.Knife, ZombieRelic.Splint, ZombieRelic.Rebar],
            7 or 15 => [ZombieRelic.Cuffs, ZombieRelic.Cuffs, ZombieRelic.Knife, ZombieRelic.Glass, ZombieRelic.NoFarArm, ZombieRelic.Bandage],
            3 or 9 or 27 or 36 => [ZombieRelic.Rebar, ZombieRelic.Rebar, ZombieRelic.Cleaver, ZombieRelic.Glass, ZombieRelic.NoNearArm, ZombieRelic.Splint],
            4 or 23 or 24 or 29 or 33 => [ZombieRelic.Net, ZombieRelic.Net, ZombieRelic.Harpoon, ZombieRelic.Weed, ZombieRelic.Weed, ZombieRelic.Ribs],
            5 or 26 => [ZombieRelic.Noose, ZombieRelic.Fork, ZombieRelic.Arrows, ZombieRelic.Knife, ZombieRelic.Bandage],
            6 or 20 or 31 => [ZombieRelic.Briefcase, ZombieRelic.Briefcase, ZombieRelic.Glass, ZombieRelic.Headphones, ZombieRelic.Knife, ZombieRelic.NoNearArm],
            12 or 13 or 16 or 17 or 18 or 22 => [ZombieRelic.ShoppingBag, ZombieRelic.Headphones, ZombieRelic.Splint, ZombieRelic.Arrows, ZombieRelic.Glass, ZombieRelic.NoNearArm],
            8 or 21 => [ZombieRelic.Cleaver, ZombieRelic.Knife, ZombieRelic.Glass, ZombieRelic.Bandage, ZombieRelic.NoFarArm],
            10 or 11 or 19 => [ZombieRelic.Rebar, ZombieRelic.Glass, ZombieRelic.NoFarArm, ZombieRelic.Ribs, ZombieRelic.Cuffs],
            25 or 32 => [ZombieRelic.Ribs, ZombieRelic.NoNearArm, ZombieRelic.NoFarArm, ZombieRelic.Noose, ZombieRelic.Fork, ZombieRelic.Rebar],
            34 or 35 => [ZombieRelic.Ribs, ZombieRelic.IvLine, ZombieRelic.Glass, ZombieRelic.Bandage],
            37 => [ZombieRelic.Knife, ZombieRelic.Noose, ZombieRelic.Arrows],
            _ => [ZombieRelic.Knife, ZombieRelic.Arrows, ZombieRelic.Glass, ZombieRelic.Ribs, ZombieRelic.NoNearArm, ZombieRelic.NoFarArm, ZombieRelic.Noose, ZombieRelic.ShoppingBag, ZombieRelic.Headphones, ZombieRelic.Bandage, ZombieRelic.Teddy, ZombieRelic.Fork],
        };

    private static T Weighted<T>((T Value, int Weight)[] options, int roll)
    {
        int point = roll % options.Sum(o => o.Weight);
        foreach ((T value, int weight) in options)
        {
            point -= weight;
            if (point < 0)
            {
                return value;
            }
        }

        return options[0].Value;
    }

    private static int Roll(ZombieKind kind, int variant, int style, int salt)
    {
        unchecked
        {
            uint h = ((uint)variant * 2654435761u) ^ ((uint)((style * 31) + (int)kind) * 2246822519u) ^ ((uint)salt * 3266489917u);
            h ^= h >> 15;
            h *= 2654435769u;
            h ^= h >> 13;
            h *= 3266489917u;
            h ^= h >> 16;
            return (int)(h & 0x7FFFFFFF);
        }
    }
}
