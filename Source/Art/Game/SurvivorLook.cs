namespace Markwardt.ZombieSurvival;

/// <summary>The chosen looks of a player character.</summary>
public sealed record SurvivorLook
{
    public static readonly Color[] Shirts =
    [
        new(0.74f, 0.22f, 0.2f), new(0.2f, 0.42f, 0.7f), new(0.28f, 0.55f, 0.32f), new(0.82f, 0.62f, 0.2f),
        new(0.55f, 0.3f, 0.62f), new(0.85f, 0.85f, 0.8f), new(0.3f, 0.3f, 0.34f), new(0.82f, 0.45f, 0.2f),
        new(0.2f, 0.58f, 0.6f), new(0.88f, 0.5f, 0.6f), new(0.45f, 0.32f, 0.22f), new(0.55f, 0.62f, 0.3f),
    ];

    public static readonly Color[] Pants =
    [
        new(0.2f, 0.26f, 0.42f), new(0.25f, 0.22f, 0.2f), new(0.34f, 0.36f, 0.3f), new(0.15f, 0.15f, 0.18f),
        new(0.45f, 0.38f, 0.28f), new(0.5f, 0.52f, 0.56f), new(0.36f, 0.2f, 0.22f), new(0.18f, 0.32f, 0.3f),
    ];

    public static readonly Color[] HairColors =
    [
        new(0.12f, 0.09f, 0.08f), new(0.35f, 0.2f, 0.1f), new(0.7f, 0.5f, 0.2f), new(0.8f, 0.76f, 0.6f),
        new(0.6f, 0.2f, 0.12f), new(0.55f, 0.55f, 0.58f), new(0.22f, 0.14f, 0.1f), new(0.5f, 0.28f, 0.5f),
    ];

    public static readonly Color[] Skins =
    [
        new(0.96f, 0.78f, 0.66f), new(0.88f, 0.68f, 0.5f), new(0.8f, 0.58f, 0.4f), new(0.72f, 0.5f, 0.34f),
        new(0.6f, 0.42f, 0.28f), new(0.5f, 0.34f, 0.24f), new(0.42f, 0.28f, 0.2f), new(0.36f, 0.24f, 0.17f),
    ];

    public static readonly string[] HairStyleNames = ["Bald", "Short", "Long", "Ponytail", "Mohawk", "Curly", "Bob", "Bun"];

    public static readonly string[] HeadwearNames = ["None", "Cap", "Beanie"];

    /// <summary>Gets whether the character has the female body build.</summary>
    public bool Female { get; init; }

    public int Skin { get; init; }

    public int HairStyle { get; init; } = 1;

    public int HairColor { get; init; }

    public int Shirt { get; init; }

    public int Pant { get; init; }

    public int Headwear { get; init; }

    /// <summary>Gets the worn extra of a specialist: 0 none, 1 goggles, 2 hard hat, 3 helmet, 4 bandana. It is not part of the character editor.</summary>
    public int Accessory { get; init; }

    /// <summary>Gets the helmet worn over the head, from the worn armor: 0 none, 1 bike helmet, 2 hockey mask, 3 riot helmet. It is not part of the character editor or the saved appearance.</summary>
    public int Helmet { get; init; }

    /// <summary>Gets the vest or jacket worn over the body, from the worn armor: 0 none, 1 to 7 as in <see cref="ArmorRules"/>. It is not part of the character editor or the saved appearance.</summary>
    public int Vest { get; init; }

    /// <summary>Builds a random look.</summary>
    public static SurvivorLook Random(SeededRandom random)
        => new SurvivorLook
        {
            Female = random.Chance(0.5f),
            Skin = random.Int(0, Skins.Length),
            HairStyle = random.Int(0, HairStyleNames.Length),
            HairColor = random.Int(0, HairColors.Length),
            Shirt = random.Int(0, Shirts.Length),
            Pant = random.Int(0, Pants.Length),
            Headwear = random.Chance(0.2f) ? random.Int(1, HeadwearNames.Length) : 0,
        }.Normalized();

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
        };

    /// <summary>Encodes the look as a short string for storing and sending to other players.</summary>
    public string Encode()
        => $"{Shirt},{Pant},{HairStyle},{HairColor},{Skin},{Headwear},{(Female ? 1 : 0)}{(Accessory > 0 || Helmet > 0 || Vest > 0 ? $",{Accessory}" : string.Empty)}{(Helmet > 0 || Vest > 0 ? $",{Helmet},{Vest}" : string.Empty)}";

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
            Accessory = parts.Length > 7 ? Math.Clamp(parts[7], 0, 4) : 0,
            Helmet = parts.Length > 9 ? Math.Clamp(parts[8], 0, 3) : 0,
            Vest = parts.Length > 9 ? Math.Clamp(parts[9], 0, 7) : 0,
        }.Normalized();
    }

    private static int Wrap(int value, int count)
        => ((value % count) + count) % count;
}
