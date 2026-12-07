namespace Markwardt.ZombieSurvival;

/// <summary>The chosen looks of a player character.</summary>
public sealed record SurvivorLook
{
    public static readonly Color[] Shirts =
    [
        new(0.74f, 0.22f, 0.2f), new(0.2f, 0.42f, 0.7f), new(0.28f, 0.55f, 0.32f), new(0.82f, 0.62f, 0.2f),
        new(0.55f, 0.3f, 0.62f), new(0.85f, 0.85f, 0.8f), new(0.3f, 0.3f, 0.34f), new(0.82f, 0.45f, 0.2f),
    ];

    public static readonly Color[] Pants =
    [
        new(0.2f, 0.26f, 0.42f), new(0.25f, 0.22f, 0.2f), new(0.34f, 0.36f, 0.3f), new(0.15f, 0.15f, 0.18f),
    ];

    public static readonly Color[] HairColors =
    [
        new(0.12f, 0.09f, 0.08f), new(0.35f, 0.2f, 0.1f), new(0.7f, 0.5f, 0.2f), new(0.8f, 0.76f, 0.6f), new(0.6f, 0.2f, 0.12f), new(0.55f, 0.55f, 0.58f),
    ];

    public static readonly Color[] Skins =
    [
        new(0.96f, 0.78f, 0.66f), new(0.88f, 0.68f, 0.5f), new(0.72f, 0.5f, 0.34f), new(0.5f, 0.34f, 0.24f), new(0.36f, 0.24f, 0.17f),
    ];

    public int Shirt { get; init; }

    public int Pant { get; init; }

    public int HairStyle { get; init; }

    public int HairColor { get; init; }

    public int Skin { get; init; }

    public int Headwear { get; init; }

    /// <summary>Builds a look from a name and the two choices the player makes in the menu.</summary>
    public static SurvivorLook For(string name, int shirt, int hair)
    {
        SeededRandom random = SeededRandom.From(name.GetHashCode(StringComparison.Ordinal), 31);
        return new SurvivorLook
        {
            Shirt = Math.Abs(shirt) % Shirts.Length,
            Pant = random.Int(0, Pants.Length),
            HairStyle = Math.Abs(hair) % 6,
            HairColor = random.Int(0, HairColors.Length),
            Skin = random.Int(0, Skins.Length),
            Headwear = random.Chance(0.2f) ? random.Int(1, 3) : 0,
        };
    }

    /// <summary>Encodes the look as a short string for sending to other players.</summary>
    public string Encode()
        => $"{Shirt},{Pant},{HairStyle},{HairColor},{Skin},{Headwear}";

    /// <summary>Decodes a look from <see cref="Encode"/>.</summary>
    public static SurvivorLook Decode(string text)
    {
        int[] parts = text.Split(',').Select(p => int.TryParse(p, out int value) ? value : 0).ToArray();
        if (parts.Length < 6)
        {
            return new SurvivorLook();
        }

        return new SurvivorLook { Shirt = parts[0], Pant = parts[1], HairStyle = parts[2], HairColor = parts[3], Skin = parts[4], Headwear = parts[5] };
    }
}
