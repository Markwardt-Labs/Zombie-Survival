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
}
