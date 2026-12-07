namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of zombie. The numbers are the network form, so new kinds are only ever added at the end.</summary>
public enum ZombieKind : byte
{
    Walker = 0,
    Runner = 1,
    Brute = 2,

    /// <summary>Armored in police riot gear: slow, and shrugs off light hits.</summary>
    Riot = 3,

    /// <summary>Screams when it spots someone, calling every zombie nearby, then keeps its distance.</summary>
    Screamer = 4,

    /// <summary>Swollen and slow; bursts into a toxic cloud when it dies.</summary>
    Bloater = 5,

    /// <summary>Drags itself along the ground, rising out of furniture or the floor, and grabs hold to slow its victim.</summary>
    Crawler = 6,

    /// <summary>Charred and fast; leaves a patch of fire when it dies.</summary>
    Burned = 7,
}
