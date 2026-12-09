namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets the simulated people the host holds now, for automated runs.</summary>
    public IReadOnlyCollection<NpcBody> DebugNpcBodies => npcBodies.Values;

    /// <summary>Makes the host look again for the simulated people of the zones players stand in, for automated runs.</summary>
    public void DebugRefreshNpcs()
        => RefreshNpcs();

    /// <summary>Removes every zombie of a zone, for automated runs.</summary>
    public void DebugRemoveZombies(int zone)
    {
        foreach (ZombieActor zombie in Zombies.Values.Where(z => z.Zone == zone).ToList())
        {
            RemoveZombie(zombie);
        }
    }

    /// <summary>Takes the simulated people of a zone out of play until the next refresh of the people, so zombies hunt only the players there, for automated runs that step the zombies by hand.</summary>
    public void DebugDropNpcs(int zone)
    {
        foreach (NpcBody body in npcBodies.Values.Where(b => b.Zone == zone).ToList())
        {
            npcBodies.Remove(body.Key);
        }

        zoneNpcs.Remove(zone);
    }

    /// <summary>Puts a stranger in a street, for automated runs. Returns the key of the person.</summary>
    public int DebugAddStranger(int zone, Vector2 position)
    {
        StrangerSpot spot = StrangerPlan.Make(Seed, nextStrangerId, zone, position, false);
        nextStrangerId = StrangerPlan.NextId(nextStrangerId);
        AddStrangers([spot], PlayedSeconds + 900.0);
        return NpcKeys.Of(NpcKind.Stranger, spot.Id);
    }

    /// <summary>Names what a zombie hunts: the player, a party member, a survivor, or the kind of person, for automated runs.</summary>
    public static string DebugHuntLabel(int key)
        => key == NpcTargeting.None ? "nobody" : key >= NpcKeys.PlayerBase ? "player" : key >= NpcKeys.PartyBase ? "party" : key >= NpcKeys.SurvivorBase ? "survivor" : NpcKeys.KindOf(key).ToString().ToLowerInvariant();

    /// <summary>Counts the awake zombies of a zone by what they hunt, for automated runs.</summary>
    public Dictionary<string, int> DebugHunts(int zone)
        => ZombiesInZone(zone).Where(z => z.Alive && z.Targetable).GroupBy(z => DebugHuntLabel(z.HuntKey)).ToDictionary(g => g.Key, g => g.Count());

    /// <summary>Returns the living waiting survivors of a zone, for automated runs.</summary>
    public IEnumerable<SurvivorActor> DebugSurvivorFigures(int zone)
        => survivorActors.Values.Where(a => a.Zone == zone);

    /// <summary>Gets the party figures the host holds, for automated runs.</summary>
    public IReadOnlyCollection<PartyActor> DebugParty => partyActors.Values;
}
