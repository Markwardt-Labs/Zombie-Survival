namespace Markwardt.ZombieSurvival;

/// <summary>The colours of a breed of dog.</summary>
public sealed record DogPalette
{
    public required Color Coat { get; init; }

    public required Color Light { get; init; }

    public required Color Dark { get; init; }

    /// <summary>Gets the chest and belly.</summary>
    public required Color Belly { get; init; }

    public required Color Ear { get; init; }

    public required Color Muzzle { get; init; }

    /// <summary>Gets the saddle or patch on the back, or the coat colour when there is none.</summary>
    public required Color Patch { get; init; }

    public required Color TailTip { get; init; }

    /// <summary>Gets whether the ears hang.</summary>
    public bool Floppy { get; init; }

    /// <summary>Gets whether the tail is a thick curl.</summary>
    public bool Curled { get; init; }

    /// <summary>Gets whether the face has a pale mask.</summary>
    public bool Mask { get; init; }

    /// <summary>Gets the ear shape that replaces the breed's: 0 keeps it, 1 big upright, 2 long floppy, 3 rose (folded over), 4 small pointed.</summary>
    public int EarShape { get; init; }

    /// <summary>Gets the tail shape that replaces the breed's: 0 keeps it, 1 bushy plume, 2 stub, 3 thin whip.</summary>
    public int TailShape { get; init; }

    /// <summary>Gets the snout: 0 keeps the breed's, 1 short and blunt, 2 long.</summary>
    public int Snout { get; init; }

    /// <summary>Gets whether the body is stocky, with a deeper chest and belly.</summary>
    public bool Stocky { get; init; }

    /// <summary>Returns the palette of a breed in a coat with one of <see cref="DogArt.Traits"/> builds that change the ears, tail, snout and body on top of the breed.</summary>
    public static DogPalette Of(DogBreed breed, int coat, int trait)
    {
        DogPalette p = Of(breed, coat);
        return (trait % DogArt.Traits) switch
        {
            1 => p with { EarShape = 1, Snout = 2 },
            2 => p with { EarShape = 2, Snout = 1 },
            3 => p with { EarShape = 3 },
            4 => p with { TailShape = 1, EarShape = 4 },
            5 => p with { TailShape = 2, EarShape = 2 },
            6 => p with { TailShape = 3, Snout = 2, EarShape = 4 },
            7 => p with { Stocky = true, Snout = 1, EarShape = 3 },
            8 => p with { Snout = 2, EarShape = 1, TailShape = 3 },
            9 => p with { TailShape = 1, EarShape = 2 },
            10 => p with { Stocky = true, TailShape = 2 },
            11 => p with { Curled = true, Snout = 2, EarShape = 4 },
            _ => p,
        };
    }

    /// <summary>Returns the palette of a breed.</summary>
    public static DogPalette Of(DogBreed breed)
        => breed switch
        {
            DogBreed.Shepherd => new DogPalette { Coat = Hex(0xb98445), Light = Hex(0xd6a35e), Dark = Hex(0x8a5e30), Belly = Hex(0xc99b62), Ear = Hex(0x3a2c26), Muzzle = Hex(0x3a2c26), Patch = Hex(0x3c2e28), TailTip = Hex(0x3a2c26) },
            DogBreed.Husky => new DogPalette { Coat = Hex(0x8c93a2), Light = Hex(0xb0b6c2), Dark = Hex(0x5e6474), Belly = Hex(0xe8e8ee), Ear = Hex(0x626878), Muzzle = Hex(0xe8e8ee), Patch = Hex(0x707788), TailTip = Hex(0xe8e8ee), Curled = true, Mask = true },
            DogBreed.Hound => new DogPalette { Coat = Hex(0xc59a5e), Light = Hex(0xdcb680), Dark = Hex(0x96703e), Belly = Hex(0xf0e6d2), Ear = Hex(0x6e4628), Muzzle = Hex(0xe2cba4), Patch = Hex(0xc59a5e), TailTip = Hex(0xf0e6d2), Floppy = true },
            _ => new DogPalette { Coat = Hex(0x8a5a36), Light = Hex(0xa87650), Dark = Hex(0x5e3c24), Belly = Hex(0xe0d6c4), Ear = Hex(0x4e3220), Muzzle = Hex(0xb89c80), Patch = Hex(0xe0d6c4), TailTip = Hex(0x5e3c24) },
        };

    /// <summary>Returns the palette of a breed in one of <see cref="DogArt.Coats"/> colourings: 0 is the breed's own, then a dark coat, a pale one, a spotted one with a white patch, a grey one, black and tan, brindle, ginger and slate with a white chest.</summary>
    public static DogPalette Of(DogBreed breed, int coat)
    {
        DogPalette p = Of(breed);
        return (coat % DogArt.Coats) switch
        {
            1 => p with { Coat = p.Coat.Darkened(0.5f), Light = p.Light.Darkened(0.45f), Dark = p.Dark.Darkened(0.5f), Patch = p.Patch.Darkened(0.45f), Belly = p.Belly.Darkened(0.35f) },
            2 => p with { Coat = p.Coat.Lightened(0.35f), Light = p.Light.Lightened(0.35f), Dark = p.Dark.Lightened(0.25f), Patch = p.Patch.Lightened(0.3f), Belly = Hex(0xf0e8d8) },
            3 => p with { Patch = Hex(0xece6d8), Muzzle = Hex(0xece6d8), Belly = Hex(0xece6d8), TailTip = Hex(0xece6d8) },
            4 => p with { Coat = p.Coat.Mixed(Hex(0x808690), 0.7f), Light = p.Light.Mixed(Hex(0x9aa0aa), 0.7f), Dark = p.Dark.Mixed(Hex(0x585e68), 0.7f), Patch = Hex(0x6a707a) },
            5 => p with { Coat = Hex(0x2c2a2e), Light = Hex(0x46423e), Dark = Hex(0x1a181c), Belly = Hex(0xa8743c), Muzzle = Hex(0xa8743c), Patch = Hex(0x1c1a1e), Ear = Hex(0x1a181c), TailTip = Hex(0x1a181c) },
            6 => p with { Coat = Hex(0x8a6a40), Light = Hex(0xa88858), Dark = Hex(0x4a3624), Belly = Hex(0xc8b088), Patch = Hex(0x3a2a1e), Ear = Hex(0x3a2a1e), TailTip = Hex(0x3a2a1e) },
            7 => p with { Coat = Hex(0xc8662e), Light = Hex(0xe08a4a), Dark = Hex(0x8a4220), Belly = Hex(0xf0d8b8), Patch = Hex(0xc8662e), Ear = Hex(0x8a4220), TailTip = Hex(0xf0d8b8) },
            8 => p with { Coat = Hex(0x6a7a90), Light = Hex(0x8a9ab0), Dark = Hex(0x424a5c), Belly = Hex(0xe8e8f0), Muzzle = Hex(0xe8e8f0), Patch = Hex(0x3a4252), Ear = Hex(0x424a5c), TailTip = Hex(0xe8e8f0) },
            _ => p,
        };
    }

    private static Color Hex(int rgb)
        => StreetPalette.Hex(rgb);
}
