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

    /// <summary>Returns the palette of a breed.</summary>
    public static DogPalette Of(DogBreed breed)
        => breed switch
        {
            DogBreed.Shepherd => new DogPalette { Coat = Hex(0xb98445), Light = Hex(0xd6a35e), Dark = Hex(0x8a5e30), Belly = Hex(0xc99b62), Ear = Hex(0x3a2c26), Muzzle = Hex(0x3a2c26), Patch = Hex(0x3c2e28), TailTip = Hex(0x3a2c26) },
            DogBreed.Husky => new DogPalette { Coat = Hex(0x8c93a2), Light = Hex(0xb0b6c2), Dark = Hex(0x5e6474), Belly = Hex(0xe8e8ee), Ear = Hex(0x626878), Muzzle = Hex(0xe8e8ee), Patch = Hex(0x707788), TailTip = Hex(0xe8e8ee), Curled = true, Mask = true },
            DogBreed.Hound => new DogPalette { Coat = Hex(0xc59a5e), Light = Hex(0xdcb680), Dark = Hex(0x96703e), Belly = Hex(0xf0e6d2), Ear = Hex(0x6e4628), Muzzle = Hex(0xe2cba4), Patch = Hex(0xc59a5e), TailTip = Hex(0xf0e6d2), Floppy = true },
            _ => new DogPalette { Coat = Hex(0x8a5a36), Light = Hex(0xa87650), Dark = Hex(0x5e3c24), Belly = Hex(0xe0d6c4), Ear = Hex(0x4e3220), Muzzle = Hex(0xb89c80), Patch = Hex(0xe0d6c4), TailTip = Hex(0x5e3c24) },
        };

    private static Color Hex(int rgb)
        => StreetPalette.Hex(rgb);
}
