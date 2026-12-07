namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Spawns one hostile of each rank in a row beside the local player, for automated runs.</summary>
    public List<HostileActor> DebugSpawnHostileRow(float start, float gap)
    {
        List<HostileActor> row = [];
        HostileKind[] kinds = [HostileKind.Scout, HostileKind.Scout, HostileKind.Raider, HostileKind.Raider, HostileKind.Leader];
        for (int i = 0; i < kinds.Length; i++)
        {
            Vector2 at = Local.Position + new Vector2(start + (i * gap), ((i % 2) * 12) - 6);
            row.Add(SpawnHostile(kinds[i], Local.Zone, at, null));
        }

        return row;
    }

    /// <summary>Kills a hostile the way a blow would, for automated runs.</summary>
    public void DebugKillHostile(HostileActor hostile)
    {
        if (hostile.TakeHit(10000f, Vector2.Zero, Local.PeerId))
        {
            OnHostileKilled(hostile, Local.PeerId);
        }
    }

    /// <summary>Makes the first street building a base and a second one an outpost, and returns the outpost building, for automated runs.</summary>
    public int DebugClaimOutpost(int street)
    {
        List<BuildingInfo> candidates = City.Buildings.Where(b => b.Street == street && !b.IsManor && b.FrontGate >= 0).OrderBy(b => b.DoorX).ToList();
        Campaign.SetBase(candidates[0].Id);
        Campaign.AddOutpost(candidates[2].Id);
        BroadcastCampaign();
        return candidates[2].Id;
    }

    /// <summary>Sends scouts at an outpost now, for automated runs.</summary>
    public HostileBand? DebugScouts(int outpost)
        => SpawnScouts(outpost);

    /// <summary>Sends an ambush at the local player now, for automated runs.</summary>
    public HostileBand? DebugCaravan()
        => SpawnCaravan([Local]);

    /// <summary>Wrecks the front door of a building, for automated runs.</summary>
    public void DebugBreakDoor(int building)
        => BashDoor(City.Gates[City.Buildings[building].FrontGate].DoorId, City.Buildings[building].Street, 100000f, Local.Position);

    /// <summary>Spawns every planned camp member now regardless of the group, for automated runs.</summary>
    public int DebugSpawnCamps()
    {
        int count = 0;
        foreach (HostileSpawn spawn in HostileCamps.Camps.Where(c => !HostileCamps.IsKilled(c.CampId) && !Hostiles.Values.Any(h => h.CampId == c.CampId)))
        {
            if (!campBands.TryGetValue(spawn.District, out HostileBand? band))
            {
                band = new HostileBand(nextBandId++, HostileBandKind.Camp);
                campBands[spawn.District] = band;
            }

            HostileActor member = SpawnHostile(spawn.Kind, spawn.Street, spawn.Position, band);
            member.CampId = spawn.CampId;
            member.Post = spawn.Position;
            count++;
        }

        return count;
    }

    /// <summary>Returns a summary of the hostile survivors, for automated runs.</summary>
    public string DebugHostileSummary()
        => $"hostiles={Hostiles.Count} alive={Hostiles.Values.Count(h => h.Alive)} bands={bands.Count} outposts={Campaign.Outposts.Count} lost={HostileCamps.Lost} hp={Local.Health:0}";
}
