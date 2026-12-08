namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Forces the faction ranks and the standing tier the world shows, for automated runs.</summary>
    public void DebugSocialRanks(int traders, int wardens, int ashen, StandingTier tier)
        => socialRanks = (traders, wardens, ashen, tier);

    /// <summary>Makes every hostile camp dress its street whatever group was reached, for automated runs.</summary>
    public void DebugDressAllCamps()
        => allCampsDressed = true;

    /// <summary>Sets the number of nights survived, for automated runs.</summary>
    public void DebugNights(int nights)
        => Progress.Nights = nights;

    /// <summary>Returns the planned camp members of the street of a zone, for automated runs.</summary>
    public IReadOnlyList<HostileSpawn> DebugCampsIn(int zone)
        => [.. HostileCamps.Camps.Where(c => c.Street == zone)];

    /// <summary>Wipes out a camp district so its tent comes down, for automated runs.</summary>
    public void DebugFreeCamp(District district)
    {
        foreach (HostileSpawn spawn in HostileCamps.Camps.Where(c => c.District == district))
        {
            HostileCamps.Kill(spawn.CampId);
        }
    }

    /// <summary>Makes a survivor request of a kind open for a roster member, for automated runs.</summary>
    public void DebugRequestFor(int member, RequestKind kind, string item = "beans")
    {
        SurvivorMember? asker = Survivors.Find(member);
        if (asker == null)
        {
            return;
        }

        Requests.Add(new SurvivorRequest { Id = Requests.TakeId(), Member = asker.Id, Name = asker.Name, Kind = kind, Item = item, Count = 3, Building = City.Buildings.First(b => !b.IsManor).Id, Left = 900f, Total = 1200f });
        BroadcastRequests();
    }

    /// <summary>Starts the final phase of the beacon or ends it in a win, for automated runs.</summary>
    public void DebugBeaconPhase(BeaconPhase phase)
    {
        Campaign.Beacon = phase;
        endingSeen = true;
    }

    /// <summary>Sets the event of the world, for automated runs.</summary>
    public void DebugEvent(WorldEventKind kind)
        => eventKind = kind;

    /// <summary>Gets the trader figure, for automated runs.</summary>
    public TraderActor? DebugTraderActor
        => traderActor;

    /// <summary>Returns where the trader stands, or null.</summary>
    public (int Zone, Vector2 Position)? DebugTraderSpot
        => trader == null ? null : (trader.Zone, trader.Position);
}
