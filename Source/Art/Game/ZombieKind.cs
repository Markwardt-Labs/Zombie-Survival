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

    /// <summary>A thin dark runner that comes out at night: it sees much farther in the dark and its claws leave a bleed.</summary>
    Prowler = 20,

    /// <summary>A bloated walker soaked in refuse: slow, and its blows poison; it bursts into a puddle of acid when it dies.</summary>
    Sludge = 21,

    /// <summary>A walker that lies in the street or a room like a corpse and rises when someone comes close; fast once it is up.</summary>
    Lurker = 22,

    /// <summary>A swollen walker, rotten through: slow, and it bursts into a cloud of gas when it dies.</summary>
    Rotter = 23,

    /// <summary>A brute gone lean and angry: not as tough, much faster, and each blow hits hard.</summary>
    Mauler = 24,

    /// <summary>A small, fast zombie that comes in packs of three to five and bites hard for its size.</summary>
    Swarmer = 25,

    /// <summary>A bloated zombie that leaks gas as it walks and bursts in a cloud when it dies.</summary>
    Miasma = 26,

    /// <summary>A heavy, slow zombie in welded plate: it shrugs off most weapons and hits like a truck.</summary>
    Juggernaut = 27,

    /// <summary>A gaunt zombie with a sack of rubble that keeps its distance and lobs bricks and chunks of concrete after a slow wind-up; the brick lands where the target stood.</summary>
    Pitcher = 28,

    /// <summary>A hunched zombie in a robe that rings a hand bell on a cord: the dead of the street follow the sound to wherever it is rung.</summary>
    Bellringer = 29,

    /// <summary>A slow zombie wrapped in plastic sheeting from a quarantine tent: it rustles as it walks and is hard to make out at night.</summary>
    Shroud = 30,

    /// <summary>A gaunt, dust grey zombie with worn down claws that lies buried in a pile of rubble and bursts out of it when someone comes close.</summary>
    Gnawer = 31,

    /// <summary>A zombie in a welder's mask and leather apron with a hissing blowtorch: it burns through doors and barricades far faster than most, and the torch sputters as it comes.</summary>
    Welder = 32,

    /// <summary>A gaunt zombie in waders and a sou'wester with a long boat hook: it strikes from far beyond the reach of any other zombie.</summary>
    Angler = 33,

    /// <summary>A zombie in a stained smock that drags an IV stand along: the drip heals it when it is left alone, until a heavy blow cripples it.</summary>
    Orderly = 34,
}
