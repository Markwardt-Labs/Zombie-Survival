namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Returns the zone and x of the base contract board, or null when the base has none, for automated runs.</summary>
    public (int Zone, float X)? DebugBoardSpot()
    {
        if (Campaign.Base < 0 || City.Buildings[Campaign.Base].Rooms.Count == 0)
        {
            return null;
        }

        ZoneInfo zone = City.Zones[City.Buildings[Campaign.Base].Rooms[0]];
        return BoardX(zone) is { } x ? (zone.Id, x) : null;
    }

    /// <summary>Takes over a base building with a radio room, for automated runs.</summary>
    public void DebugBaseWithBoard()
    {
        CampaignAction("base");
        DebugCampaign(c => c.AddProject(BaseProjects.RadioRoom));
    }

    /// <summary>Sets the reputation of the players, for automated runs.</summary>
    public void DebugReputation(int reputation)
    {
        Contracts.Load(Contracts.ToData() with { Reputation = reputation });
        BroadcastContracts();
    }

    /// <summary>Makes a taken job as good as done, for automated runs.</summary>
    public void DebugFinishContract(int id)
    {
        Contract? job = Contracts.FindActive(id);
        if (job == null)
        {
            return;
        }

        if (ContractRules.CarriesItems(job.Kind))
        {
            DebugGive(job.Item, job.Count);
        }
        else
        {
            job.Progress = job.Goal;
        }

        BroadcastContracts();
    }
}
