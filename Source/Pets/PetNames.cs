namespace Markwardt.ZombieSurvival;

/// <summary>The default names of pets: a pool for each family of species, and the pick for a seed, which is the same on every machine.</summary>
public static class PetNames
{
    private static readonly string[] cats = ["Mittens", "Smudge", "Biscuit", "Pickle", "Soot", "Marmalade", "Juniper", "Tuxedo", "Whiskers", "Ember", "Pebble", "Clementine", "Muffin", "Shadow", "Nutmeg", "Olive"];

    private static readonly string[] kittens = ["Pip", "Fuzz", "Button", "Mochi", "Tuft", "Dot", "Sprout", "Noodle", "Peanut", "Sprite", "Bean", "Wisp"];

    private static readonly string[] birds = ["Chirpy", "Pepper", "Sunny", "Tweet", "Skye", "Kiwi", "Nibs", "Poppy", "Flick", "Mango", "Pip", "Dusty"];

    private static readonly string[] parrots = ["Captain", "Rio", "Polly", "Beaky", "Zazu", "Gumbo", "Echo", "Paco"];

    private static readonly string[] crows = ["Edgar", "Raven", "Ink", "Jet", "Poe", "Cinder", "Midnight", "Bishop"];

    private static readonly string[] small = ["Clover", "Hazel", "Thistle", "Acorn", "Bramble", "Maple", "Turnip", "Biscotti", "Cocoa", "Fennel", "Walnut", "Sorrel"];

    private static readonly string[] reptiles = ["Shelly", "Pebbles", "Moss", "Tortellini", "Slowpoke", "Gus", "Mossy", "Rocky"];

    private static readonly string[] farm = ["Henrietta", "Nugget", "Penny", "Clucky", "Waffles", "Dumpling", "Biddy", "Puddle", "Quackers", "Fluff"];

    /// <summary>Returns the pool of names for a species.</summary>
    public static IReadOnlyList<string> Pool(PetSpecies species)
        => species switch
        {
            PetSpecies.Cat => cats,
            PetSpecies.Kitten => kittens,
            PetSpecies.Parrot => parrots,
            PetSpecies.Crow => crows,
            PetSpecies.Pigeon or PetSpecies.Sparrow or PetSpecies.Canary => birds,
            PetSpecies.Turtle => reptiles,
            PetSpecies.Chicken or PetSpecies.Duckling => farm,
            _ => small,
        };

    /// <summary>Returns the default name of a pet of a species from its seed. The same seed always gives the same name.</summary>
    public static string For(PetSpecies species, int seed)
    {
        IReadOnlyList<string> pool = Pool(species);
        return pool[SeededRandom.From(seed, 8301, (int)species).Int(0, pool.Count)];
    }
}
