namespace Markwardt.ZombieSurvival;

/// <summary>The words of the contracts: titles, descriptions, reward lines and the tracker line of the HUD.</summary>
public static class ContractText
{
    /// <summary>Returns the name of a district as shown to players.</summary>
    public static string DistrictName(District district)
        => district switch
        {
            District.OldTown => "Old Town",
            District.Downtown => "Downtown",
            _ => district.ToString(),
        };

    /// <summary>Returns the short name of the kind of job.</summary>
    public static string KindName(ContractKind kind)
        => kind switch
        {
            ContractKind.Clear => "Clear out",
            ContractKind.Fetch => "Fetch",
            ContractKind.Deliver => "Deliver",
            ContractKind.Escort => "Escort",
            ContractKind.Hunt => "Hunt",
            ContractKind.Survey => "Survey",
            ContractKind.Defend => "Defend the base",
            _ => "Salvage",
        };

    /// <summary>Returns the one line title of a job, such as "Clear 12 zombies in Downtown".</summary>
    public static string Title(Contract job, Func<int, string> placeName)
        => job.Kind switch
        {
            ContractKind.Clear => $"Clear {job.Count} zombies in {DistrictName(job.District)}",
            ContractKind.Fetch => $"Fetch {job.Count} {Plural(job.Item, job.Count)}",
            ContractKind.Deliver => $"Deliver {job.Count} {Plural(job.Item, job.Count)} to {placeName(job.Building)}",
            ContractKind.Escort => $"Escort {job.Person} to {placeName(job.Building)}",
            ContractKind.Hunt => $"Hunt the marked brute in {DistrictName(job.District)}",
            ContractKind.Survey => $"Survey {job.Spots.Count} spots in {DistrictName(job.District)}",
            ContractKind.Defend => "Hold the base through the next raid",
            _ => $"Salvage the wreck in {DistrictName(job.District)}",
        };

    /// <summary>Returns the longer description shown under the title.</summary>
    public static string Detail(Contract job)
        => job.Kind switch
        {
            ContractKind.Clear => "Zombies put down anywhere in the district count. Hand the job in at a board.",
            ContractKind.Fetch => "Carry them to a board and hand them in from your bag.",
            ContractKind.Deliver => "The parcel goes in your bag when you take the job. Hand it over inside the outpost, then report at a board.",
            ContractKind.Escort => "The survivor follows you when you take the job. Walk them to the door of the building, then report at a board.",
            ContractKind.Hunt => "A marked brute walks the streets of the district. Kill it, then report at a board.",
            ContractKind.Survey => "Walk to each flagged spot in the streets of the district, then report at a board.",
            ContractKind.Defend => "A raid on the base has to end without the base being breached. Report at a board afterwards.",
            _ => "A wreck stands on a street of the district. Hold E at it to strip it, then report at a board.",
        };

    /// <summary>Returns the reward as text, such as "6 Planks, 10 9mm Rounds, 20 reputation".</summary>
    public static string RewardLine(Contract job)
    {
        List<string> parts = job.Reward.Select(r => $"{r.Value} {ItemCatalog.Get(r.Key).Name}").ToList();
        parts.Add($"{job.Reputation} reputation");
        return string.Join(", ", parts);
    }

    /// <summary>Returns the line the HUD shows for a taken job. A fetch counts what the local bag holds.</summary>
    public static string Tracker(Contract job, Func<int, string> placeName, Func<string, int> bagCount)
    {
        if (job.Kind == ContractKind.Fetch)
        {
            int have = Math.Min(job.Count, bagCount(job.Item));
            return have >= job.Count ? $"Contract: {job.Count} {Plural(job.Item, job.Count)} ready, hand in at a board" : $"Contract: fetch {Plural(job.Item, job.Count)}  {have} / {job.Count}";
        }

        if (job.Ready)
        {
            return $"Contract: {Short(job, placeName)} done, report at a board";
        }

        return job.Kind switch
        {
            ContractKind.Clear => $"Contract: clear {DistrictName(job.District)}  {job.Progress} / {job.Count}",
            ContractKind.Survey => $"Contract: survey {DistrictName(job.District)}  {job.Progress} / {job.Goal}",
            ContractKind.Deliver => $"Contract: deliver to {placeName(job.Building)}",
            ContractKind.Escort => $"Contract: escort {job.Person} to {placeName(job.Building)}",
            ContractKind.Hunt => $"Contract: hunt the brute in {DistrictName(job.District)}",
            ContractKind.Defend => "Contract: hold the base through a raid",
            _ => $"Contract: salvage the wreck in {DistrictName(job.District)}",
        };
    }

    /// <summary>Returns a few words for a job.</summary>
    public static string Short(Contract job, Func<int, string> placeName)
        => job.Kind switch
        {
            ContractKind.Clear => $"clear {DistrictName(job.District)}",
            ContractKind.Fetch => $"fetch {Plural(job.Item, job.Count)}",
            ContractKind.Deliver => $"delivery to {placeName(job.Building)}",
            ContractKind.Escort => $"escort of {job.Person}",
            ContractKind.Hunt => "hunt",
            ContractKind.Survey => $"survey of {DistrictName(job.District)}",
            ContractKind.Defend => "defense",
            _ => "salvage",
        };

    /// <summary>Returns the line of job counters, listing only the ones above zero, or an empty text when there are none.</summary>
    public static string Counters(int active, int handedIn, int givenUp, int expired)
    {
        List<string> parts = [];
        if (active > 0)
        {
            parts.Add($"Active jobs {active}");
        }

        if (handedIn > 0)
        {
            parts.Add($"Handed in {handedIn}");
        }

        if (givenUp > 0)
        {
            parts.Add($"Given up {givenUp}");
        }

        if (expired > 0)
        {
            parts.Add($"Expired {expired}");
        }

        return string.Join("    ", parts);
    }

    private static string Plural(string item, int count)
    {
        string name = ItemCatalog.Get(item).Name;
        return count == 1 ? name : name.EndsWith('s') ? name : $"{name}s";
    }
}
