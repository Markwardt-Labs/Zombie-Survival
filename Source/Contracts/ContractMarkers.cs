namespace Markwardt.ZombieSurvival;

/// <summary>Which street prop marks the spot of a contract job in the world: a dropped bag for a recovery and a sandbag nest for a watch. Other kinds keep the survey flag.</summary>
public static class ContractMarkers
{
    /// <summary>Returns the id of the street prop that marks a job of the kind, or null when it uses the survey flag.</summary>
    public static string? PropFor(ContractKind kind)
        => ContractRules.Mechanic(kind) switch
        {
            ContractKind.Recover => "duffel_st",
            ContractKind.Hold => "sandbag_nest",
            _ => null,
        };

    /// <summary>The share of its time a job may have left before its marker shows it is running late.</summary>
    public static readonly float LateShare = 0.2f;

    /// <summary>Returns the state a marker shows: open while there is time, late in the last fifth of it and done once the work is finished and only the hand in is left.</summary>
    public static ContractMarkState StateOf(bool ready, float left, float total)
        => ready ? ContractMarkState.Done : total > 0f && left / total < LateShare ? ContractMarkState.Late : ContractMarkState.Open;
}

/// <summary>How the marker of a contract job at its site reads.</summary>
public enum ContractMarkState : byte
{
    /// <summary>Work to do and time to do it.</summary>
    Open,

    /// <summary>Work to do but the time is almost gone: the marker is reddened.</summary>
    Late,

    /// <summary>The work is done: a green pennant stands at the site until the job is handed in.</summary>
    Done,
}
