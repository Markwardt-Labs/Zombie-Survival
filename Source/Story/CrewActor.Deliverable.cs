namespace Markwardt.ZombieSurvival;

public sealed partial class CrewActor
{
    private readonly RequestDisplay request;

    /// <summary>Gets the stage of the candle burnt for an open request, or minus one with none.</summary>
    public int CandleShown => request.CandleShown;

    /// <summary>Gets whether the sick person of a medicine request lies beside the survivor.</summary>
    public bool SickShown => request.SickShown;

    /// <summary>Gets what stands beside the survivor for their request: `want:item`, `task:kind`, `full:item`, `done`, or empty.</summary>
    public string DeliverableShown => request.DeliverableShown;

    /// <summary>Returns what should stand beside a survivor with a request open, or after the last one was met.</summary>
    public static string DeliverableKey(SurvivorRequest? request, string? brought)
        => RequestDisplay.Key(request, brought);
}
