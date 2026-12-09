namespace Markwardt.ZombieSurvival;

/// <summary>The numbers that tell human figures apart: a key for each simulated person that is saved when they die, and a key for each thing a zombie may hunt.</summary>
public static class NpcKeys
{
    /// <summary>The offset of the keys of waiting survivors, party members and players among the hunt keys, above every <see cref="NpcKind"/> key.</summary>
    public static readonly int SurvivorBase = 0x20000000;

    public static readonly int PartyBase = 0x40000000;

    public static readonly int PlayerBase = 0x60000000;

    /// <summary>Returns the key of a person of a kind with a number below 16 million.</summary>
    public static int Of(NpcKind kind, int id)
        => ((int)kind << 24) | (id & 0xFFFFFF);

    /// <summary>Returns the kind a key was made with.</summary>
    public static NpcKind KindOf(int key)
        => (NpcKind)(key >> 24);

    /// <summary>Returns the number a key was made with.</summary>
    public static int IdOf(int key)
        => key & 0xFFFFFF;

    /// <summary>Returns the key of a person of a street encounter: the zone and number of the encounter and the place of the person in its picture.</summary>
    public static int OfEncounter(int zone, int index, int person)
        => Of(NpcKind.Encounter, (((zone * 64) + index) * 4) + person);

    /// <summary>Returns the key of an extra resident of a special location: the number of the location and the place of the person (1 to 3) among those who live there.</summary>
    public static int OfHand(int location, int hand)
        => Of(NpcKind.Hand, (location * 4) + hand);

    /// <summary>Returns the hunt key of a player.</summary>
    public static int OfPlayer(int peer)
        => PlayerBase + peer;

    /// <summary>Returns the hunt key of a party member.</summary>
    public static int OfParty(int id)
        => PartyBase + id;

    /// <summary>Returns the hunt key of a waiting survivor.</summary>
    public static int OfSurvivor(int id)
        => SurvivorBase + id;
}
