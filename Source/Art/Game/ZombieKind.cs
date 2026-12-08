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

    /// <summary>Thin and dark; lies unseen in the dark of tunnels and lunges at whoever comes close, most of all at a flashlight.</summary>
    Stalker = 8,

    /// <summary>Armored in army gear and a helmet; tough, hits hard and shrugs off light blows.</summary>
    Soldier = 9,

    /// <summary>Bloated and pale blue; fast in water and its blows poison.</summary>
    Drowned = 10,

    /// <summary>A huge pulsing nest of flesh that barely moves and keeps birthing walkers and crawlers until it is destroyed.</summary>
    HiveMother = 11,

    /// <summary>Lean and amphibious; waits in the water and bursts out to grab and slow its victim.</summary>
    Swimmer = 12,

    /// <summary>Huge, slow and very tough; its blows are heavy and its death is a shock wave.</summary>
    Grinder = 13,

    /// <summary>A pale armored skeleton like elite that heals itself when left alone.</summary>
    Revenant = 14,

    /// <summary>The huge armored guardian of Old Town with a lantern; only ever the elite of the alarm hardware source.</summary>
    Warden = 15,

    /// <summary>A gaunt zombie in scrubs that keeps its distance and spits acid, which pools on the ground where its target stood.</summary>
    Spitter = 16,

    /// <summary>A zombie in a hard hat and hi-vis vest with a sledge: it hammers doors and barricades far faster than any other and never tires of it.</summary>
    Sapper = 17,

    /// <summary>A hollow chested zombie that keeps its distance and howls again and again, calling every zombie within a long way after whoever it has found.</summary>
    Howler = 18,

    /// <summary>A zombie in old butcher's clothes with hooks for hands: fast on its feet, and its wounds keep bleeding.</summary>
    Ripper = 19,
}
