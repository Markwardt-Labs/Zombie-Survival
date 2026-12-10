namespace Markwardt.ZombieSurvival;

/// <summary>The words of the eight kitchen and bounty jobs of the ninth round. Each plays like an older job (see <see cref="ContractRules.Mechanic"/>), so only the wording differs.</summary>
public static class ContractTextNinth
{
    /// <summary>Returns the short name of a kind, or null when it is not one of the ninth round.</summary>
    public static string? KindName(ContractKind kind)
        => kind switch
        {
            ContractKind.RationRun => "Ration run",
            ContractKind.SupperRun => "Supper run",
            ContractKind.PantryReclaim => "Find the pantry",
            ContractKind.QuietWatch => "Quiet watch",
            ContractKind.KitchenCanvass => "Kitchen canvass",
            ContractKind.SwarmBounty => "Pack leader",
            ContractKind.GasBounty => "Gasbag",
            ContractKind.PlateBounty => "Plated brute",
            _ => null,
        };

    /// <summary>Returns the one line title of a job, or null when it is not one of the ninth round.</summary>
    public static string? Title(Contract job, Func<int, string> placeName, Func<string, int, string> plural)
        => job.Kind switch
        {
            ContractKind.RationRun => $"Bring in {job.Count} {plural(job.Item, job.Count)} for the kitchens",
            ContractKind.SupperRun => $"Carry {job.Count} {plural(job.Item, job.Count)} to {placeName(job.Building)} while hot",
            ContractKind.PantryReclaim => $"Find a hidden pantry in {ContractText.DistrictPhrase(job.District)}",
            ContractKind.QuietWatch => $"Keep a quiet watch in {ContractText.DistrictPhrase(job.District)} for {job.Count} seconds",
            ContractKind.KitchenCanvass => $"Knock on the kitchens of {ContractText.DistrictPhrase(job.District)}: {job.Spots.Count} spots",
            ContractKind.SwarmBounty => $"Put down the leader of a swarmer pack in {ContractText.DistrictPhrase(job.District)}",
            ContractKind.GasBounty => $"Put down a gas bloated zombie in {ContractText.DistrictPhrase(job.District)}",
            ContractKind.PlateBounty => $"Put down a welded plate juggernaut in {ContractText.DistrictPhrase(job.District)}",
            _ => null,
        };

    /// <summary>Returns the longer description of a job, or null when it is not one of the ninth round.</summary>
    public static string? Detail(Contract job)
        => job.Kind switch
        {
            ContractKind.RationRun => "The kitchens are running short. Carry what is asked to a board and hand it in from your bag.",
            ContractKind.SupperRun => "A hot meal for an outpost that has been on beans for a week. The dishes go in your bag when you take the job. Hand them over inside the outpost, then report at a board.",
            ContractKind.PantryReclaim => "Someone walled a pantry up before the end and forgot where. It lies at the flagged spot in the streets. Hold {interact} there to take it back, then report at a board.",
            ContractKind.QuietWatch => "A short watch at a corner while the cooks work. Stand at the flagged spot until the time runs out. Walking off stops the count but keeps it.",
            ContractKind.KitchenCanvass => "Someone wants to know which kitchens in the district still have a fire. Stand at each flagged spot in the streets, then report at a board.",
            ContractKind.SwarmBounty => "A pack of small fast ones keeps pulling people off the street, and one of them leads. Kill it, then report at a board. The rest of the pack comes with it.",
            ContractKind.GasBounty => "A zombie swollen with gas drifts through the district and the cloud it leaves keeps people indoors. Kill it from a distance, then report at a board.",
            ContractKind.PlateBounty => "Somebody welded plate over a big one and left it to walk. It shrugs off most weapons. Kill it, then report at a board.",
            _ => null,
        };

    /// <summary>Returns the line of the tracker for a job, or null when it is not one of the ninth round.</summary>
    public static string? Tracker(Contract job, Func<int, string> placeName)
        => job.Kind switch
        {
            ContractKind.SupperRun => $"Contract: supper to {placeName(job.Building)}",
            ContractKind.PantryReclaim => $"Contract: find the pantry in {ContractText.DistrictPhrase(job.District)}",
            ContractKind.QuietWatch => $"Contract: keep watch in {ContractText.DistrictPhrase(job.District)}  {job.Progress} / {job.Count} s",
            ContractKind.KitchenCanvass => $"Contract: knock on kitchens in {ContractText.DistrictPhrase(job.District)}  {job.Progress} / {job.Goal}",
            ContractKind.SwarmBounty => $"Contract: the pack leader in {ContractText.DistrictPhrase(job.District)}",
            ContractKind.GasBounty => $"Contract: the gasbag in {ContractText.DistrictPhrase(job.District)}",
            ContractKind.PlateBounty => $"Contract: the plated brute in {ContractText.DistrictPhrase(job.District)}",
            _ => null,
        };

    /// <summary>Returns the few words naming a finished job, or null when it is not one of the ninth round.</summary>
    public static string? Short(Contract job, Func<int, string> placeName)
        => job.Kind switch
        {
            ContractKind.RationRun => "ration run",
            ContractKind.SupperRun => $"supper run to {placeName(job.Building)}",
            ContractKind.PantryReclaim => "hidden pantry",
            ContractKind.QuietWatch => "quiet watch",
            ContractKind.KitchenCanvass => $"kitchen canvass of {ContractText.DistrictPhrase(job.District)}",
            ContractKind.SwarmBounty => "swarmer pack leader",
            ContractKind.GasBounty => "gasbag",
            ContractKind.PlateBounty => "plated brute",
            _ => null,
        };
}
