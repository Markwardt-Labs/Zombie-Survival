namespace Markwardt.ZombieSurvival;

/// <summary>Colors and variation of one drawn figure.</summary>
public sealed record FigureLook
{
    private static readonly Color[] zombieSkins =
    [
        new(0.52f, 0.60f, 0.46f), new(0.72f, 0.72f, 0.64f), new(0.56f, 0.48f, 0.56f), new(0.64f, 0.66f, 0.42f),
        new(0.58f, 0.60f, 0.58f), new(0.50f, 0.58f, 0.62f), new(0.62f, 0.56f, 0.46f), new(0.66f, 0.52f, 0.44f), new(0.46f, 0.52f, 0.44f), new(0.7f, 0.64f, 0.6f), new(0.42f, 0.46f, 0.52f),
    ];

    private static readonly Color[] zombieShirts =
    [
        new(0.55f, 0.22f, 0.20f), new(0.28f, 0.36f, 0.52f), new(0.40f, 0.45f, 0.28f), new(0.45f, 0.34f, 0.24f),
        new(0.62f, 0.62f, 0.55f), new(0.30f, 0.30f, 0.34f), new(0.62f, 0.50f, 0.22f), new(0.25f, 0.42f, 0.40f), new(0.5f, 0.3f, 0.45f),
    ];

    private static readonly Color[] zombiePants =
    [
        new(0.22f, 0.28f, 0.42f), new(0.45f, 0.40f, 0.30f), new(0.16f, 0.16f, 0.18f), new(0.34f, 0.26f, 0.20f), new(0.35f, 0.36f, 0.34f),
    ];

    private static readonly Color[] zombieHair =
    [
        new(0.12f, 0.10f, 0.10f), new(0.32f, 0.2f, 0.12f), new(0.55f, 0.46f, 0.26f), new(0.6f, 0.6f, 0.58f), new(0.5f, 0.24f, 0.12f), new(0.82f, 0.8f, 0.76f), new(0.2f, 0.14f, 0.22f), new(0.42f, 0.34f, 0.2f),
    ];

    /// <summary>The highest hair style id a survivor can have; zombies keep to the first eight.</summary>
    public static readonly int MaxHairStyle = 27;

    public FigureKind Kind { get; init; } = FigureKind.Survivor;

    public Color Skin { get; init; } = new(0.86f, 0.66f, 0.54f);

    public Color Hair { get; init; } = new(0.25f, 0.16f, 0.1f);

    public Color Shirt { get; init; } = new(0.3f, 0.4f, 0.55f);

    public Color Pants { get; init; } = new(0.25f, 0.28f, 0.38f);

    public Color Shoes { get; init; } = new(0.2f, 0.14f, 0.1f);

    /// <summary>Gets whether the figure has the female body build.</summary>
    public bool Female { get; init; }

    /// <summary>Gets the hair style: 0 bald, 1 short, 2 long, 3 ponytail, 4 mohawk, 5 curly, 6 bob, 7 bun, 8 buzz cut, 9 pompadour, 10 afro, 11 pigtails, 12 braid, 13 mullet.</summary>
    public int HairStyle { get; init; } = 1;

    /// <summary>Gets the headwear: 0 none, 1 cap, 2 beanie.</summary>
    public int Headwear { get; init; }

    /// <summary>Gets the specialist extra: 0 none, 1 goggles, 2 hard hat, 3 helmet, 4 bandana.</summary>
    public int Accessory { get; init; }

    /// <summary>Gets the worn helmet: 0 none, 1 bike helmet, 2 hockey mask, 3 riot helmet.</summary>
    public int Helmet { get; init; }

    /// <summary>Gets the worn vest or jacket: 0 none, 1 to 7.</summary>
    public int Vest { get; init; }

    /// <summary>Gets the pack a survivor carries on their back: 0 none, 1 backpack, 2 satchel and bedroll.</summary>
    public int Pack { get; init; }

    /// <summary>Gets the facial hair of a survivor: 0 none, 1 stubble, 2 goatee, 3 mustache, 4 short beard, 5 full beard.</summary>
    public int Beard { get; init; }

    /// <summary>Gets the cut of a survivor's top (see <see cref="SurvivorLook.TopNames"/>).</summary>
    public int Top { get; init; }

    /// <summary>Gets what covers a survivor's legs (see <see cref="SurvivorLook.LegsNames"/>).</summary>
    public int Legs { get; init; }

    /// <summary>Gets a survivor's footwear (see <see cref="SurvivorLook.ShoeNames"/>).</summary>
    public int Footwear { get; init; }

    /// <summary>Gets a survivor's eyewear (see <see cref="SurvivorLook.EyewearNames"/>).</summary>
    public int Eyewear { get; init; }

    /// <summary>Gets what a survivor wears about the neck (see <see cref="SurvivorLook.NeckNames"/>).</summary>
    public int Neck { get; init; }

    /// <summary>Gets the district outfit of a zombie (see <see cref="ZombieOutfits"/>): 0 is the ordinary random clothes, the others are scrubs, uniforms, hi-vis workwear, wet suits, old fashioned clothes and suits.</summary>
    public int Outfit { get; init; }

    /// <summary>Gets the body build of a zombie: 0 ordinary, 1 lanky, 2 stout, 3 broad shouldered, 4 hunched (stooped spine, short neck, head low and forward), 5 small adult (shorter torso, arms and head). The legs and poses are the same, so the feet stay where they are.</summary>
    public int Build { get; init; }

    /// <summary>Gets how torn a zombie's clothes are: 0 as drawn, 1 extra rips, 2 shredded.</summary>
    public int Torn { get; init; }

    /// <summary>Gets the anatomy or gear of a special zombie kind (see <see cref="FigureRenderer"/>): 0 none, 1 acid sacs, 2 gas tank and charges, 3 bone blades, 4 slime coat, 5 hood and cloak with long claws, 6 torn open belly, 7 spiked plates, 8 vocal sac, 9 spines and claws.</summary>
    public int Mutation { get; init; }

    /// <summary>Gets how a zombie holds itself while it stands and walks.</summary>
    public ZombieCarriage Carriage { get; init; }

    /// <summary>Gets how a zombie lands when it dies.</summary>
    public ZombieFall Fall { get; init; }

    /// <summary>Gets what is stuck in, hanging from or missing from a zombie.</summary>
    public ZombieRelic Relic { get; init; }

    /// <summary>Gets whether a zombie wears a lanyard with an identity badge.</summary>
    public bool Lanyard { get; init; }

    /// <summary>Gets what a living figure wears for its numbers: gear, skill marks, serum and a kerchief.</summary>
    public FigureKit Kit { get; init; }

    /// <summary>Gets whether a figure wears the fur collar and spiked shoulder plate of the leader of a hostile band.</summary>
    public bool Chief { get; init; }

    public int Seed { get; init; }

    public static FigureLook RandomZombie(FigureKind kind, int seed)
    {
        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)seed * 40503UL) + ((ulong)kind * 7919UL) + 3UL };
        Color Pick(Color[] list) => list[r.RandiRange(0, list.Length - 1)];
        Color Jitter(Color c) => new(
            Math.Clamp(c.R + r.RandfRange(-0.04f, 0.04f), 0f, 1f),
            Math.Clamp(c.G + r.RandfRange(-0.04f, 0.04f), 0f, 1f),
            Math.Clamp(c.B + r.RandfRange(-0.04f, 0.04f), 0f, 1f));
        Color shoes = r.Randf() < 0.5f ? new Color(0.17f, 0.14f, 0.12f) : new Color(0.3f, 0.22f, 0.16f);
        float roll = r.Randf();
        int hairStyle = r.RandiRange(0, 7);
        bool female = kind != FigureKind.Brute && r.Randf() < 0.5f;
        bool added = kind >= FigureKind.Riot;
        if (added)
        {
            female = false;
            hairStyle = kind switch { FigureKind.Screamer => 2, FigureKind.Bloater => hairStyle % 2, FigureKind.Crawler => hairStyle, FigureKind.Drowned => 2, _ => 0 };
        }

        return new FigureLook
        {
            Kind = kind,
            Skin = Jitter(Pick(zombieSkins)),
            Hair = Jitter(Pick(zombieHair)),
            Shirt = Jitter(Pick(zombieShirts)),
            Pants = Jitter(Pick(zombiePants)),
            Shoes = shoes,
            HairStyle = hairStyle,
            Female = female,
            Headwear = kind == FigureKind.Brute || added ? 0 : roll < 0.84f ? 0 : roll < 0.92f ? 1 : 2,
            Seed = seed,
        };
    }

    public static FigureLook Survivor(Color shirt, Color pants, int hairStyle, Color hair, Color skin, bool female = false)
        => new()
        {
            Female = female,
            Kind = FigureKind.Survivor,
            Skin = skin,
            Hair = hair,
            Shirt = shirt,
            Pants = pants,
            HairStyle = Math.Clamp(hairStyle, 0, MaxHairStyle),
        };
}
