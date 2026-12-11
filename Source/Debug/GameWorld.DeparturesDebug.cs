namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Runs out the trader's visit and every stranger's stay at once, for automated runs.</summary>
    public void DebugEndStays()
    {
        if (trader != null)
        {
            trader.Left = 0f;
        }

        for (int i = 0; i < strangers.Count; i++)
        {
            strangers[i] = (strangers[i].Spot, 0.0);
        }
    }

    /// <summary>Lets go of every zombie of a zone as the end of a raid does, for automated runs.</summary>
    public void DebugWithdraw(int zone)
        => Withdraw(ZombiesInZone(zone).ToList());

    /// <summary>Sends the first survivor of the roster to keep an outpost, for automated runs.</summary>
    public bool DebugKeep(int outpost)
    {
        bool kept = Survivors.Members.FirstOrDefault() is { } member && Survivors.TrySetRole(member.Id, SurvivorRole.Outpost, outpost);
        BroadcastSurvivors();
        return kept;
    }

    /// <summary>Puts scouts at the door of an outpost and has its keeper win the fight, for automated runs. Returns how many there were.</summary>
    public int DebugRepelScouts(int outpost)
    {
        if (SpawnScouts(outpost) is not { } band || MarkerGround.Of(City, outpost) is not { } ground)
        {
            return 0;
        }

        List<HostileActor> scouts = LivingMembers(band).ToList();
        for (int i = 0; i < scouts.Count; i++)
        {
            scouts[i].Position = new Vector2(ground.DoorX - 40f - (i * 26f), CityMap.LaneY + ((i % 2) * 8f));
        }

        KeeperVolley(outpost, scouts);
        band.Settled = true;
        return scouts.Count;
    }

    /// <summary>Builds the first barricade project so that raids are drawn to the base, for automated runs.</summary>
    public void DebugBuildForRaid()
    {
        Campaign.AddProject(BaseProjects.Palisade);
        BroadcastCampaign();
    }

    /// <summary>Stands the raiders around the local player, for automated runs. Returns how many.</summary>
    public int DebugBringRaiders(int zone)
    {
        int index = 0;
        foreach (ZombieActor zombie in raiders.Select(id => Zombies.GetValueOrDefault(id)).OfType<ZombieActor>().Where(z => z.Alive && z.Zone == zone))
        {
            zombie.Position = Local.Position + new Vector2(110f + (index * 24f), (index % 3 * 9f) - 9f);
            index++;
        }

        return index;
    }
}
