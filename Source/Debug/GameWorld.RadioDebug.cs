namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Puts a radio contact on the air for some seconds on this machine, for automated runs.</summary>
    public void DebugContact(float seconds)
        => contactLeft = seconds;

    /// <summary>Marks every open task request as seen through, for automated runs.</summary>
    public void DebugMeetRequests()
    {
        foreach (SurvivorRequest request in Requests.Active)
        {
            request.Met = true;
        }

        requestCheck = 0f;
    }

    /// <summary>Takes a fetch job of the board, writing one when the board has none, for automated runs.</summary>
    public void DebugTakeFetchJob()
    {
        Contract job = new() { Id = 9001, Kind = ContractKind.Fetch, Item = "bandage", Count = 4, Left = 600f, Total = 600f };
        Contracts.Load(Contracts.ToData() with { Active = [.. Contracts.Active, job] });
        BroadcastContracts();
    }
}
