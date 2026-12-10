namespace Markwardt.ZombieSurvival;

/// <summary>The chosen looks of a player character.</summary>
public sealed record SurvivorLook
{
    public static readonly Color[] Shirts =
    [
        new(0.74f, 0.22f, 0.2f), new(0.2f, 0.42f, 0.7f), new(0.28f, 0.55f, 0.32f), new(0.82f, 0.62f, 0.2f),
        new(0.55f, 0.3f, 0.62f), new(0.85f, 0.85f, 0.8f), new(0.3f, 0.3f, 0.34f), new(0.82f, 0.45f, 0.2f),
        new(0.2f, 0.58f, 0.6f), new(0.88f, 0.5f, 0.6f), new(0.45f, 0.32f, 0.22f), new(0.55f, 0.62f, 0.3f),
        new(0.9f, 0.85f, 0.5f), new(0.35f, 0.5f, 0.75f), new(0.15f, 0.15f, 0.2f), new(0.6f, 0.4f, 0.3f), new(0.4f, 0.6f, 0.5f), new(0.78f, 0.3f, 0.5f),
        new(0.9f, 0.9f, 0.62f), new(0.22f, 0.3f, 0.5f), new(0.62f, 0.18f, 0.3f), new(0.3f, 0.45f, 0.3f), new(0.95f, 0.75f, 0.6f), new(0.5f, 0.5f, 0.56f),
        new(0.45f, 0.12f, 0.12f), new(0.4f, 0.75f, 0.85f), new(0.62f, 0.7f, 0.62f), new(0.72f, 0.6f, 0.42f),
    ];

    public static readonly Color[] Pants =
    [
        new(0.2f, 0.26f, 0.42f), new(0.25f, 0.22f, 0.2f), new(0.34f, 0.36f, 0.3f), new(0.15f, 0.15f, 0.18f),
        new(0.45f, 0.38f, 0.28f), new(0.5f, 0.52f, 0.56f), new(0.36f, 0.2f, 0.22f), new(0.18f, 0.32f, 0.3f),
        new(0.3f, 0.3f, 0.45f), new(0.55f, 0.45f, 0.3f), new(0.12f, 0.2f, 0.14f), new(0.6f, 0.6f, 0.62f),
        new(0.7f, 0.62f, 0.45f), new(0.28f, 0.22f, 0.3f), new(0.4f, 0.45f, 0.5f), new(0.62f, 0.3f, 0.22f),
        new(0.35f, 0.5f, 0.72f), new(0.82f, 0.8f, 0.74f),
    ];

    public static readonly Color[] HairColors =
    [
        new(0.12f, 0.09f, 0.08f), new(0.35f, 0.2f, 0.1f), new(0.7f, 0.5f, 0.2f), new(0.8f, 0.76f, 0.6f),
        new(0.6f, 0.2f, 0.12f), new(0.55f, 0.55f, 0.58f), new(0.22f, 0.14f, 0.1f), new(0.5f, 0.28f, 0.5f),
        new(0.9f, 0.85f, 0.7f), new(0.4f, 0.25f, 0.15f), new(0.15f, 0.25f, 0.45f),
        new(0.95f, 0.94f, 0.9f), new(0.45f, 0.1f, 0.1f), new(0.2f, 0.45f, 0.4f), new(0.85f, 0.4f, 0.55f),
        new(0.95f, 0.45f, 0.12f), new(0.3f, 0.6f, 0.85f), new(0.74f, 0.68f, 0.52f),
    ];

    /// <summary>The colors of shoes and boots; the first is the dark brown every figure wore before the choice.</summary>
    public static readonly Color[] ShoeColors =
    [
        new(0.2f, 0.14f, 0.1f), new(0.1f, 0.1f, 0.12f), new(0.46f, 0.3f, 0.18f), new(0.72f, 0.56f, 0.34f), new(0.82f, 0.82f, 0.8f), new(0.46f, 0.48f, 0.52f),
        new(0.66f, 0.18f, 0.16f), new(0.2f, 0.34f, 0.62f), new(0.28f, 0.4f, 0.24f), new(0.88f, 0.7f, 0.2f), new(0.82f, 0.42f, 0.56f), new(0.4f, 0.2f, 0.42f),
    ];

    public static readonly Color[] Skins =
    [
        new(0.96f, 0.78f, 0.66f), new(0.88f, 0.68f, 0.5f), new(0.8f, 0.58f, 0.4f), new(0.72f, 0.5f, 0.34f),
        new(0.6f, 0.42f, 0.28f), new(0.5f, 0.34f, 0.24f), new(0.42f, 0.28f, 0.2f), new(0.36f, 0.24f, 0.17f),
        new(0.99f, 0.86f, 0.76f), new(0.3f, 0.2f, 0.15f), new(0.78f, 0.62f, 0.5f),
    ];

    /// <summary>The counts of the first colors, which random survivors still draw from, so a seeded look stays what it was; the later colors are only reached by the editor and by the extras stream.</summary>
    private static readonly int firstShirts = 18;

    private static readonly int firstPants = 12;

    private static readonly int firstHairColors = 11;

    private static readonly int firstSkins = 8;

    /// <summary>The choices that existed when the seeded extras were fixed; options added since are not drawn there, so every seeded person keeps their look.</summary>
    private static readonly int seededShirts = 24;

    private static readonly int seededPants = 16;

    private static readonly int seededHairColors = 15;

    private static readonly int seededSkins = 11;

    private static readonly int seededHairStyles = 24;

    private static readonly int seededBeards = 6;

    private static readonly int seededHeadwear = 4;

    /// <summary>The first hair styles, which random survivors still draw from, so a seeded look stays what it was; the later styles (buzz cut, pompadour, afro, pigtails, braid, mullet) are reached by the editor and by the extras stream.</summary>
    private static readonly int firstHairStyles = 8;

    public static readonly string[] HairStyleNames = ["Bald", "Short", "Long", "Ponytail", "Mohawk", "Curly", "Bob", "Bun", "Buzz cut", "Pompadour", "Afro", "Pigtails", "Braid", "Mullet", "Twin buns", "Dreadlocks", "Side swept", "Undercut", "Top knot", "Shag", "Pixie", "Flat top", "Bangs", "Low bun", "High ponytail", "Cornrows", "Spiky", "Curtains"];

    /// <summary>The facial hair choices: none, stubble, goatee, mustache, short beard, full beard, long beard and mutton chops.</summary>
    public static readonly string[] BeardNames = ["None", "Stubble", "Goatee", "Mustache", "Short beard", "Full beard", "Long beard", "Chops"];

    public static readonly string[] HeadwearNames = ["None", "Cap", "Beanie", "Bowler"];

    /// <summary>The tops worn under armor, drawn in the shirt color: the plain button shirt first.</summary>
    public static readonly string[] TopNames = ["Shirt", "T-shirt", "Hoodie", "Jacket", "Striped", "Plaid", "Tank top", "Sweater", "Raglan", "Long coat"];

    /// <summary>What covers the legs, drawn in the trouser color: plain trousers first.</summary>
    public static readonly string[] LegsNames = ["Trousers", "Cargo", "Shorts", "Skirt", "Patched", "Track", "Rolled up", "Camo"];

    /// <summary>The footwear, drawn in the shoe color: plain shoes first.</summary>
    public static readonly string[] ShoeNames = ["Shoes", "Boots", "Sneakers", "Tall boots", "Sandals", "Laced boots"];

    /// <summary>The eyewear: none, then glasses, sunglasses, round glasses, an eyepatch and goggles pushed up.</summary>
    public static readonly string[] EyewearNames = ["None", "Glasses", "Shades", "Round", "Eyepatch", "Goggles"];

    /// <summary>What is worn about the neck.</summary>
    public static readonly string[] NeckNames = ["None", "Scarf", "Bandana", "Necklace", "Tie"];

    /// <summary>The neck wear of a cloth pulled up over mouth and nose, worn against dust and smoke; it is past <see cref="NeckNames"/> because nobody picks or saves it.</summary>
    public static readonly int FaceCloth = 5;

    /// <summary>The body builds the character editor offers, as (name, <see cref="Build"/>): the elder's stoop and the teen's small body belong to other people.</summary>
    public static readonly (string Name, int Build)[] BuildChoices = [("Ordinary", 0), ("Lanky", 1), ("Stout", 2), ("Broad", 3)];

    /// <summary>The accessory hats the character editor offers (besides <see cref="HeadwearNames"/>), as (name, <see cref="Accessory"/> id); glasses are kept for looks saved before eyewear had its own choice.</summary>
    public static readonly (string Name, int Accessory)[] ExtraChoices = [("None", 0), ("Glasses", 6), ("Straw hat", 7), ("Flat cap", 16), ("Beret", 17), ("Headscarf", 18), ("Mariner cap", 19), ("Watch cap", 20), ("Ushanka", 21), ("Sun visor", 22), ("Fedora", 23), ("Cowboy hat", 26), ("Bucket hat", 28), ("Bobble hat", 27), ("Sailor cap", 29), ("Turban", 24), ("Headband", 14), ("Headphones", 10), ("Hood", 9)];

    /// <summary>Every hat of the editor in one list: none, the headwear and then the accessory hats, as (name, <see cref="Headwear"/>, <see cref="Accessory"/>).</summary>
    public static readonly (string Name, int Headwear, int Accessory)[] HatChoices =
    [
        .. HeadwearNames.Select((n, i) => (n, i, 0)),
        .. ExtraChoices.Where(c => c.Accessory is not (0 or 6)).Select(c => (c.Name, 0, c.Accessory)),
    ];

    /// <summary>Returns the place of the hat a look wears among <see cref="HatChoices"/>, or 0 when it wears none the editor offers.</summary>
    public static int HatIndex(SurvivorLook look)
        => Math.Max(0, look.Headwear > 0 ? Array.FindIndex(HatChoices, c => c.Headwear == look.Headwear) : Array.FindIndex(HatChoices, c => c.Headwear == 0 && c.Accessory == look.Accessory));

    /// <summary>Returns the look wearing the hat at a place of <see cref="HatChoices"/>; glasses held as an accessory move to the eyewear.</summary>
    public SurvivorLook WithHat(int index)
    {
        (_, int headwear, int accessory) = HatChoices[Wrap(index, HatChoices.Length)];
        return this with { Headwear = headwear, Accessory = accessory, Eyewear = Accessory == GlassesAccessory && Eyewear == 0 ? 1 : Eyewear };
    }

    /// <summary>The packs the character editor offers, as (name, <see cref="Pack"/> id).</summary>
    public static readonly (string Name, int Pack)[] PackChoices = [("None", 0), ("Backpack", 1), ("Satchel", 2), ("Courier bag", 4), ("Basket", 5)];

    /// <summary>Returns the place of an accessory among <see cref="ExtraChoices"/>, or 0 when the editor does not offer it.</summary>
    public static int ExtraIndex(int accessory)
        => Math.Max(0, Array.FindIndex(ExtraChoices, c => c.Accessory == accessory));

    /// <summary>Returns the place of a pack among <see cref="PackChoices"/>, or 0 when the editor does not offer it.</summary>
    public static int PackIndex(int pack)
        => Math.Max(0, Array.FindIndex(PackChoices, c => c.Pack == pack));

    /// <summary>Returns the place of a build among <see cref="BuildChoices"/>, or 0 when the editor does not offer it.</summary>
    public static int BuildIndex(int build)
        => Math.Max(0, Array.FindIndex(BuildChoices, c => c.Build == build));

    /// <summary>Gets whether the character has the female body build.</summary>
    public bool Female { get; init; }

    public int Skin { get; init; }

    public int HairStyle { get; init; } = 1;

    public int HairColor { get; init; }

    public int Shirt { get; init; }

    public int Pant { get; init; }

    public int Headwear { get; init; }

    /// <summary>The accessory id of glasses; 5 is the trader's hat, so glasses use their own id.</summary>
    public static readonly int GlassesAccessory = 6;

    /// <summary>The highest accessory id: 6 glasses, 7 straw hat, 8 peaked cap, 9 hood, 10 headset, 11 police cap, 12 chef toque, 13 hazmat hood, 14 headband, 15 nurse cap, 16 flat cap, 17 beret, 18 headscarf, 19 mariner cap, 20 knit watch cap, 21 ushanka, 22 sun visor, 23 fedora, 24 turban, 25 welding mask, 26 cowboy hat, 27 bobble hat, 28 bucket hat, 29 sailor's cap, 30 hair net, 31 surgical cap, 32 paper crown.</summary>
    public static readonly int MaxAccessory = 32;

    /// <summary>The highest vest id: 1 to 7 armor, 8 to 12 zombie district wear, 13 to 26 character garments (apron, leather apron, lab coat, cardigan, coveralls, robe, uniform, tracksuit, trench coat, hooded coat, shawl, scarf, tailor's tape, bar apron), 27 to 34 more (police shirt, chef jacket, mechanic coveralls, hazmat suit, janitor apron, tourist shirt, jersey, nurse tunic), 35 to 40 more (poncho, butcher apron, duster, waistcoat, oilskin slicker, knit scarf), 41 to 51 round eleven (fisherman's sweater, denim jacket, hospital gown, overalls, rain slicker, flannel shirt, monk's habit, varsity jacket, sundress, puffer jacket, tartan shawl), 52 to 55 the clothes of the gangs (butcher's smock, oilskin coat, prison jumpsuit, sacking coat).</summary>
    public static readonly int MaxVest = 55;

    /// <summary>The highest helmet id: 1 bike helmet, 2 hockey mask, 3 riot helmet, 4 gas mask, 5 hard hat, 6 pot helm, 7 wool cap, 8 sun hat, 9 bandana, 10 balaclava, 11 leather hood, 12 sallet, 13 moto helmet, 14 welding mask, 15 army helmet, 16 sou'wester, 17 sacking hood.</summary>
    public static readonly int MaxHelmet = 17;

    /// <summary>The highest pack id: 1 backpack, 2 satchel with a bedroll, 3 peddler's frame, 4 courier bag, 5 wicker basket.</summary>
    public static readonly int MaxPack = 5;

    /// <summary>Gets the worn extra: 0 none, 1 goggles, 2 hard hat, 3 helmet, 4 bandana, 5 the trader's hat, 6 glasses, 7 straw hat, 8 peaked cap, 9 hood, 10 headset, 11 to 15 the work hats of zombie outfits, 16 to 20 flat cap, beret, headscarf, mariner cap and knit watch cap. It is not part of the character editor.</summary>
    public int Accessory { get; init; }

    /// <summary>Gets the helmet worn over the head, from the worn armor: 0 none, 1 to 15 as in <see cref="MaxHelmet"/>. It is not part of the character editor or the saved appearance.</summary>
    public int Helmet { get; init; }

    /// <summary>Gets the vest, jacket or garment worn over the body: 0 none, 1 to 7 as in <see cref="ArmorRules"/>, 13 and up the garments of characters (see <see cref="MaxVest"/>). It is not part of the character editor or the saved appearance, and ids only ever grow so old saved looks stay valid.</summary>
    public int Vest { get; init; }

    /// <summary>Gets the pack carried on the back: 0 none, 1 backpack, 2 satchel with a bedroll, 3 peddler's frame, 4 courier bag, 5 wicker basket. It is not part of the character editor.</summary>
    public int Pack { get; init; }

    /// <summary>Gets the facial hair (see <see cref="BeardNames"/>), drawn in the hair color. It is part of the character editor and the saved appearance, appended last so older looks decode with none.</summary>
    public int Beard { get; init; }

    /// <summary>Gets the body build (see <see cref="FigureLook.Build"/>): 0 ordinary, 4 stooped (an elder), 5 small (a teen), 1 lanky, 2 stout, 3 broad. It is not part of the character editor and is appended last to the saved appearance.</summary>
    public int Build { get; init; }

    /// <summary>Gets the top (see <see cref="TopNames"/>). This and the choices below are appended after the build to the saved appearance, so older looks decode with the plain ones.</summary>
    public int Top { get; init; }

    /// <summary>Gets what covers the legs (see <see cref="LegsNames"/>).</summary>
    public int Legs { get; init; }

    /// <summary>Gets the footwear (see <see cref="ShoeNames"/>).</summary>
    public int Shoes { get; init; }

    /// <summary>Gets the color of the footwear (see <see cref="ShoeColors"/>).</summary>
    public int ShoeColor { get; init; }

    /// <summary>Gets the eyewear (see <see cref="EyewearNames"/>).</summary>
    public int Eyewear { get; init; }

    /// <summary>Gets what is worn about the neck (see <see cref="NeckNames"/>).</summary>
    public int Neck { get; init; }

    /// <summary>Gets what the character wears for its numbers (see <see cref="FigureKit"/>). It follows the bag and the skills, so it is never part of the saved or sent appearance.</summary>
    public FigureKit Kit { get; init; }

    /// <summary>Gets a handful of varied looks (clothes, hair, hats, glasses, jackets and packs) that the gallery scenario draws.</summary>
    public static SurvivorLook[] Gallery { get; } = Enumerable.Range(0, 16).Select(i => Random(new SeededRandom(1000 + i))).ToArray();

    /// <summary>Gets twenty hairstyle and hat pairs of round eight, as (hair style, accessory), that the gallery draws and that character outfits may use.</summary>
    public static readonly (int HairStyle, int Accessory)[] NinthCombos =
    [
        (14, 0), (14, 22), (15, 0), (15, 23), (16, 0), (16, 25), (17, 0), (17, 21), (18, 0), (18, 24),
        (19, 0), (19, 26), (3, 21), (2, 22), (3, 23), (4, 24), (6, 26), (7, 22), (5, 25), (12, 21),
    ];

    /// <summary>Builds a random look.</summary>
    public static SurvivorLook Random(SeededRandom random)
        => new SurvivorLook
        {
            Female = random.Chance(0.5f),
            Skin = random.Int(0, firstSkins),
            HairStyle = random.Int(0, firstHairStyles),
            HairColor = random.Int(0, firstHairColors),
            Shirt = random.Int(0, firstShirts),
            Pant = random.Int(0, firstPants),
            Headwear = random.Chance(0.2f) ? random.Int(1, seededHeadwear) : 0,
        }.Normalized().WithExtras();

    /// <summary>Adds the extras of a random survivor (glasses, a jacket and a pack) from a stream seeded by the look itself, so the caller's random is not advanced and the choices above never shift.</summary>
    private SurvivorLook WithExtras()
    {
        SeededRandom extra = SeededRandom.From((Shirt * 31) + (Pant * 17) + (HairStyle * 7) + (HairColor * 3) + Skin + 1, 18);
        int accessory = extra.Chance(0.16f) ? GlassesAccessory : 0;
        int vest = extra.Chance(0.26f) ? new[] { 1, 3, 2, 5 }[extra.Int(0, 4)] : 0;
        int pack = extra.Chance(0.22f) ? extra.Int(1, 3) : 0;
        int garment = new[] { 16, 17, 20, 21, 22, 15, 19 }[extra.Int(0, 7)];
        if (extra.Chance(vest > 0 ? 0.3f : 0.1f))
        {
            vest = garment;
        }

        // The fourth round draws come last, so the choices above never shift: later colors, workwear and hats.
        int skin = extra.Chance(0.12f) ? firstSkins + extra.Int(0, seededSkins - firstSkins) : Skin;
        int hair = extra.Chance(0.12f) ? firstHairColors + extra.Int(0, seededHairColors - firstHairColors) : HairColor;
        int shirt = extra.Chance(0.15f) ? firstShirts + extra.Int(0, seededShirts - firstShirts) : Shirt;
        int pants = extra.Chance(0.12f) ? firstPants + extra.Int(0, seededPants - firstPants) : Pant;
        if (extra.Chance(0.1f))
        {
            vest = 27 + extra.Int(0, 8);
        }

        if (accessory == 0 && extra.Chance(0.1f))
        {
            accessory = extra.Chance(0.5f) ? 7 : 11 + extra.Int(0, 5);
        }

        // The later hair styles, facial hair and wardrobe come last of all, again so nothing above shifts.
        int style = HairStyle;
        if (extra.Chance(0.3f))
        {
            style = firstHairStyles + extra.Int(0, 6);
        }

        int beard = !Female && extra.Chance(0.22f) ? 1 + extra.Int(0, seededBeards - 1) : 0;
        if (accessory == 0 && Headwear == 0 && extra.Chance(0.08f))
        {
            accessory = 16 + extra.Int(0, 5);
        }

        if (vest == 0 && extra.Chance(0.07f))
        {
            vest = 35 + extra.Int(0, 6);
        }

        if (pack == 0 && extra.Chance(0.08f))
        {
            pack = 3 + extra.Int(0, 3);
        }

        // Round eight styles and hats come last of all, from the same stream.
        if (extra.Chance(0.2f))
        {
            style = 14 + extra.Int(0, seededHairStyles - 14);
        }

        if (accessory == 0 && Headwear == 0 && extra.Chance(0.1f))
        {
            accessory = 21 + extra.Int(0, 6);
        }

        // Round ten styles come last of all, again from the same stream.
        if (extra.Chance(0.12f))
        {
            style = 20 + extra.Int(0, seededHairStyles - 20);
        }

        return this with { Accessory = accessory, Vest = vest, Pack = pack, Skin = skin, HairColor = hair, Shirt = shirt, Pant = pants, HairStyle = style, Beard = beard };
    }

    /// <summary>Returns the look with every choice brought into its valid range.</summary>
    public SurvivorLook Normalized()
        => this with
        {
            Skin = Wrap(Skin, Skins.Length),
            HairStyle = Wrap(HairStyle, HairStyleNames.Length),
            HairColor = Wrap(HairColor, HairColors.Length),
            Shirt = Wrap(Shirt, Shirts.Length),
            Pant = Wrap(Pant, Pants.Length),
            Headwear = Wrap(Headwear, HeadwearNames.Length),
            Beard = Wrap(Beard, BeardNames.Length),
            Top = Wrap(Top, TopNames.Length),
            Legs = Wrap(Legs, LegsNames.Length),
            Shoes = Wrap(Shoes, ShoeNames.Length),
            ShoeColor = Wrap(ShoeColor, ShoeColors.Length),
            Eyewear = Wrap(Eyewear, EyewearNames.Length),
            Neck = Wrap(Neck, NeckNames.Length),
        };

    /// <summary>Returns a random look that also draws on the whole wardrobe, for the character editor's Randomize and a fresh character.</summary>
    public static SurvivorLook RandomOutfit(SeededRandom random)
    {
        SurvivorLook look = Random(random);
        look = look with
        {
            Shirt = random.Int(0, Shirts.Length),
            Pant = random.Int(0, Pants.Length),
            HairStyle = random.Int(0, HairStyleNames.Length),
            HairColor = random.Int(0, HairColors.Length),
            Skin = random.Int(0, Skins.Length),
            Beard = !look.Female && random.Chance(0.35f) ? random.Int(1, BeardNames.Length) : 0,
            Accessory = 0,
            Headwear = 0,
            Vest = 0,
            Pack = random.Chance(0.25f) ? PackChoices[random.Int(1, PackChoices.Length)].Pack : 0,
        };
        if (random.Chance(0.35f))
        {
            look = look.WithHat(random.Int(1, HatChoices.Length));
        }

        return look.WithWardrobe(random);
    }

    /// <summary>Returns the look with a top, legs, shoes, eyewear and neckwear drawn from a random, the plain ones most often. Nothing else changes.</summary>
    public SurvivorLook WithWardrobe(SeededRandom random)
        => this with
        {
            Top = random.Chance(0.7f) ? random.Int(1, TopNames.Length) : 0,
            Legs = DrawnLegs(random),
            Shoes = random.Chance(0.6f) ? random.Int(1, ShoeNames.Length) : 0,
            ShoeColor = random.Int(0, ShoeColors.Length),
            Eyewear = random.Chance(0.2f) ? random.Int(1, EyewearNames.Length) : 0,
            Neck = random.Chance(0.2f) ? random.Int(1, NeckNames.Length) : 0,
        };

    // A random man is not put in a skirt; the editor still offers it to anyone.
    private int DrawnLegs(SeededRandom random)
    {
        int legs = random.Chance(0.5f) ? random.Int(1, LegsNames.Length) : 0;
        return legs == 3 && !Female ? 0 : legs;
    }

    /// <summary>Encodes the look as a short string for storing and sending to other players.</summary>
    public string Encode()
    {
        string basic = $"{Shirt},{Pant},{HairStyle},{HairColor},{Skin},{Headwear},{(Female ? 1 : 0)}";
        if (Top > 0 || Legs > 0 || Shoes > 0 || ShoeColor > 0 || Eyewear > 0 || Neck > 0)
        {
            return $"{basic},{Accessory},{Helmet},{Vest},{Pack},{Beard},{Build},{Top},{Legs},{Shoes},{ShoeColor},{Eyewear},{Neck}";
        }

        if (Build > 0)
        {
            return $"{basic},{Accessory},{Helmet},{Vest},{Pack},{Beard},{Build}";
        }

        return basic + $"{(Accessory > 0 || Helmet > 0 || Vest > 0 || Pack > 0 || Beard > 0 ? $",{Accessory}" : string.Empty)}{(Helmet > 0 || Vest > 0 || Pack > 0 || Beard > 0 ? $",{Helmet},{Vest}" : string.Empty)}{(Pack > 0 || Beard > 0 ? $",{Pack}" : string.Empty)}{(Beard > 0 ? $",{Beard}" : string.Empty)}";
    }

    /// <summary>Decodes a look from <see cref="Encode"/>, falling back to the default for bad text.</summary>
    public static SurvivorLook Decode(string text)
    {
        int[] parts = text.Split(',').Select(p => int.TryParse(p, System.Globalization.CultureInfo.InvariantCulture, out int value) ? value : 0).ToArray();
        if (parts.Length < 6)
        {
            return new SurvivorLook();
        }

        return new SurvivorLook
        {
            Shirt = parts[0],
            Pant = parts[1],
            HairStyle = parts[2],
            HairColor = parts[3],
            Skin = parts[4],
            Headwear = parts[5],
            Female = parts.Length > 6 && parts[6] == 1,
            Accessory = parts.Length > 7 ? Math.Clamp(parts[7], 0, MaxAccessory) : 0,
            Helmet = parts.Length > 9 ? Math.Clamp(parts[8], 0, MaxHelmet) : 0,
            Vest = parts.Length > 9 ? Math.Clamp(parts[9], 0, MaxVest) : 0,
            Pack = parts.Length > 10 ? Math.Clamp(parts[10], 0, MaxPack) : 0,
            Beard = parts.Length > 11 ? Math.Clamp(parts[11], 0, BeardNames.Length - 1) : 0,
            Build = parts.Length > 12 ? Math.Clamp(parts[12], 0, 6) : 0,
            Top = Part(13, TopNames.Length),
            Legs = Part(14, LegsNames.Length),
            Shoes = Part(15, ShoeNames.Length),
            ShoeColor = Part(16, ShoeColors.Length),
            Eyewear = Part(17, EyewearNames.Length),
            Neck = Part(18, NeckNames.Length),
        }.Normalized();

        int Part(int index, int count) => parts.Length > index ? Math.Clamp(parts[index], 0, count - 1) : 0;
    }

    private static int Wrap(int value, int count)
        => ((value % count) + count) % count;
}
