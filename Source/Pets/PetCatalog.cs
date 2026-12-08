namespace Markwardt.ZombieSurvival;

/// <summary>What is true of every pet of a species: how it looks and moves, how it sounds, where it is found and what it likes.</summary>
/// <param name="Species">The species.</param>
/// <param name="Name">The lower case word for it.</param>
/// <param name="Kind">The family it moves like.</param>
/// <param name="Variants">The number of coats or plumages, always at least three.</param>
/// <param name="Perches">Whether it may sit on a shoulder of its owner.</param>
/// <param name="Voice">The name of its sound in <see cref="SoundBank.Pets"/>.</param>
/// <param name="StreetWeight">How often it is found as a stray in a street.</param>
/// <param name="RoomWeight">How often it is found as someone's lost pet in a room.</param>
/// <param name="Food">The cheap foods it likes, which only make taming quicker and are never used up.</param>
/// <param name="Pace">A walk speed factor: 1 is a trotting cat.</param>
public sealed record PetSpeciesInfo(PetSpecies Species, string Name, PetKind Kind, int Variants, bool Perches, string Voice, float StreetWeight, float RoomWeight, IReadOnlyList<string> Food, float Pace);

/// <summary>The catalog of pet species.</summary>
public static class PetCatalog
{
    private static readonly string[] fish = ["tuna", "jerky"];

    private static readonly string[] seeds = ["crackers", "bread"];

    private static readonly string[] greens = ["fruit", "bread"];

    private static readonly PetSpeciesInfo[] all =
    [
        new(PetSpecies.Cat, "cat", PetKind.Feline, 6, false, "pet_meow", 3f, 1f, fish, 1f),
        new(PetSpecies.Kitten, "kitten", PetKind.Feline, 4, false, "pet_mew", 1.5f, 2f, fish, 1f),
        new(PetSpecies.Pigeon, "pigeon", PetKind.Bird, 3, false, "pet_coo", 2f, 0f, seeds, 0.8f),
        new(PetSpecies.Sparrow, "sparrow", PetKind.Bird, 3, true, "pet_chirp", 2f, 0f, seeds, 0.9f),
        new(PetSpecies.Canary, "canary", PetKind.Bird, 3, true, "pet_trill", 0.3f, 2f, seeds, 0.9f),
        new(PetSpecies.Parrot, "parrot", PetKind.Bird, 4, true, "pet_caw", 0.2f, 1f, greens, 0.9f),
        new(PetSpecies.Crow, "crow", PetKind.Bird, 3, false, "pet_caw", 1f, 0f, seeds, 0.9f),
        new(PetSpecies.Rabbit, "rabbit", PetKind.Small, 4, false, "pet_rustle", 1.2f, 1.5f, greens, 1.1f),
        new(PetSpecies.Hamster, "hamster", PetKind.Small, 3, true, "pet_squeak", 0.2f, 2f, seeds, 0.7f),
        new(PetSpecies.GuineaPig, "guinea pig", PetKind.Small, 3, false, "pet_squeak", 0.3f, 2f, greens, 0.7f),
        new(PetSpecies.Turtle, "turtle", PetKind.Waddler, 3, false, "pet_rustle", 0.5f, 1.5f, greens, 0.5f),
        new(PetSpecies.Ferret, "ferret", PetKind.Small, 3, false, "pet_squeak", 0.5f, 1f, fish, 1.2f),
        new(PetSpecies.Chicken, "chicken", PetKind.Waddler, 3, false, "pet_cluck", 0.6f, 0f, seeds, 0.8f),
        new(PetSpecies.Duckling, "duckling", PetKind.Waddler, 3, false, "pet_chirp", 0.5f, 0f, seeds, 0.7f),
    ];

    /// <summary>Gets every species, in the order of <see cref="PetSpecies"/>.</summary>
    public static IReadOnlyList<PetSpeciesInfo> All => all;

    /// <summary>Returns what is known of a species.</summary>
    public static PetSpeciesInfo Info(PetSpecies species)
        => all[(int)species];

    /// <summary>Returns the number of looks of a species.</summary>
    public static int Variants(PetSpecies species)
        => all[(int)species].Variants;

    /// <summary>Returns whether a species and look exist.</summary>
    public static bool IsValid(PetSpecies species, int variant)
        => Enum.IsDefined(species) && variant >= 0 && variant < all[(int)species].Variants;
}
