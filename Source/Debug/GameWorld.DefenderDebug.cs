namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gives the base guards and defenses for automated runs: recruits survivors as guards and builds the chosen projects. Returns how many guards joined.</summary>
    public int DebugSetupDefense(int guards, bool turret, bool fence)
    {
        int joined = 0;
        foreach (BuildingInfo building in City.Buildings.Where(b => !b.IsManor && b.Street == City.Buildings[Campaign.Base].Street && b.Id != Campaign.Base).Take(Math.Max(0, guards - Survivors.Capacity)))
        {
            Campaign.AddOutpost(building.Id);
        }

        foreach (SurvivorEncounter encounter in Encounters.Where(e => e.Specialist == null && !Survivors.HasRecruited(e.Id)).Take(guards))
        {
            if (Survivors.Add(encounter) && Survivors.TrySetRole(encounter.Id, SurvivorRole.Guard))
            {
                joined++;
            }
        }

        BroadcastSurvivors();
        Campaign.AddProject(BaseProjects.Palisade);
        if (turret)
        {
            Campaign.AddProject(BaseProjects.Turret);
        }

        if (fence)
        {
            Campaign.AddProject(BaseProjects.ElectricFence);
        }

        BroadcastCampaign();
        return joined;
    }

    /// <summary>Starts a raid at once and lets the defenders act on the next tick, for automated runs.</summary>
    public void DebugBeginRaid()
    {
        raidWarned = true;
        StartRaid();
        raidTick = RaidPlan.DefenseTick;
    }

    /// <summary>Holds the defenders back for a while so that raiders can come close, for automated runs.</summary>
    public void DebugHoldDefense()
        => raidTick = -20f;

    /// <summary>Lets the defenders act on the next tick of the raid, for automated runs.</summary>
    public void DebugDefendNow()
        => raidTick = RaidPlan.DefenseTick;

    /// <summary>Describes the raid and its defenders for automated runs.</summary>
    public string DebugDefenseSummary()
        => $"raid={RaidActive} visible={RaidVisible} raiders={raiders.Count} defenders={defenders.Count} dead={Zombies.Values.Count(z => !z.Alive)} alive={Zombies.Values.Count(z => z.Alive)}";
}
