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

    /// <summary>Returns a district as it reads inside a sentence, such as the Medical District or Downtown.</summary>
    public static string DistrictPhrase(District district)
        => district switch
        {
            District.Suburbs => "the Suburbs",
            District.Medical => "the Medical District",
            District.Military => "the Military Reserve",
            District.Industrial => "the Industrial Zone",
            District.Waterfront => "the Waterfront",
            _ => DistrictName(district),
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
            ContractKind.Recover => "Recover",
            ContractKind.Hold => "Hold a spot",
            ContractKind.Sweep => "Sweep",
            ContractKind.Rush => "Rush order",
            ContractKind.Scout => "Scout a route",
            ContractKind.Nest => "Clear a nest",
            ContractKind.Strip => "Strip a vehicle",
            ContractKind.Medevac => "Medicine run",
            ContractKind.Chaperone => "Chaperone",
            ContractKind.Patrol => "Walk the beat",
            ContractKind.Bounty => "Bounty",
            ContractKind.Resupply => "Resupply",
            ContractKind.Stakeout => "Stakeout",
            ContractKind.Cache => "Dig up a cache",
            ContractKind.Canvass => "Canvass",
            ContractKind.Cull => "Cull",
            ContractKind.Haul => "Haul",
            ContractKind.Vigil => "Night vigil",
            ContractKind.Courier => "Courier run",
            ContractKind.Reclaim => "Reclaim",
            _ => ContractTextNinth.KindName(kind) ?? "Salvage",
        };

    /// <summary>Returns the one line title of a job, such as "Clear 12 zombies in Downtown".</summary>
    public static string Title(Contract job, Func<int, string> placeName)
        => job.Kind switch
        {
            ContractKind.Clear => $"Clear {job.Count} zombies in {DistrictPhrase(job.District)}",
            ContractKind.Fetch => $"Fetch {job.Count} {Plural(job.Item, job.Count)}",
            ContractKind.Deliver => $"Deliver {job.Count} {Plural(job.Item, job.Count)} to {placeName(job.Building)}",
            ContractKind.Escort => $"Escort {job.Person} to {placeName(job.Building)}",
            ContractKind.Hunt => $"Hunt the marked {(job.Item.Length > 0 ? job.Item : "brute")} in {DistrictPhrase(job.District)}",
            ContractKind.Survey => $"Survey {job.Spots.Count} spots in {DistrictPhrase(job.District)}",
            ContractKind.Defend => "Hold the base through the next raid",
            ContractKind.Recover => $"Recover a lost satchel in {DistrictPhrase(job.District)}",
            ContractKind.Hold => $"Hold a street corner in {DistrictPhrase(job.District)} for {job.Count} seconds",
            ContractKind.Sweep => $"Sweep the buildings of {DistrictPhrase(job.District)}: {job.Count} zombies indoors",
            ContractKind.Rush => $"Rush {job.Count} {Plural(job.Item, job.Count)} to a board",
            ContractKind.Scout => $"Scout the streets of {DistrictPhrase(job.District)}: {job.Spots.Count} far apart spots",
            ContractKind.Nest => $"Clear a nest in {DistrictPhrase(job.District)}: {job.Count} zombies indoors",
            ContractKind.Strip => $"Strip a wrecked vehicle in {DistrictPhrase(job.District)}",
            ContractKind.Medevac => $"Carry {job.Count} {Plural(job.Item, job.Count)} to {placeName(job.Building)} before it is too late",
            ContractKind.Chaperone => $"Walk {job.Person} to the safehouse at {placeName(job.Building)}",
            ContractKind.Patrol => $"Walk the beat in {DistrictPhrase(job.District)}: {job.Spots.Count} corners",
            ContractKind.Bounty => $"Collect the bounty on a {job.Item} in {DistrictPhrase(job.District)}",
            ContractKind.Resupply => $"Resupply the board with {job.Count} {Plural(job.Item, job.Count)}",
            ContractKind.Stakeout => $"Watch a corner of {DistrictPhrase(job.District)} for {job.Count} seconds",
            ContractKind.Cache => $"Dig up a buried cache in {DistrictPhrase(job.District)}",
            ContractKind.Canvass => $"Canvass {DistrictPhrase(job.District)}: {job.Spots.Count} spots",
            ContractKind.Cull => $"Cull {job.Count} of the dead in {DistrictPhrase(job.District)}",
            ContractKind.Haul => $"Haul {job.Count} {Plural(job.Item, job.Count)} to a board",
            ContractKind.Vigil => $"Keep vigil at a corner of {DistrictPhrase(job.District)} for {job.Count} seconds",
            ContractKind.Courier => $"Courier {job.Count} {Plural(job.Item, job.Count)} to {placeName(job.Building)}",
            ContractKind.Reclaim => $"Reclaim a looter's stash in {DistrictPhrase(job.District)}",
            _ => ContractTextNinth.Title(job, placeName, Plural) ?? $"Salvage the wreck in {DistrictPhrase(job.District)}",
        };

    /// <summary>Returns the longer description shown under the title.</summary>
    public static string Detail(Contract job)
        => job.Kind switch
        {
            ContractKind.Clear => "Zombies put down anywhere in the district count. Hand the job in at a board.",
            ContractKind.Fetch => "Carry them to a board and hand them in from your bag.",
            ContractKind.Deliver => "The parcel goes in your bag when you take the job. Hand it over inside the outpost, then report at a board.",
            ContractKind.Escort => "The survivor follows you when you take the job. Walk them to the door of the building, then report at a board.",
            ContractKind.Hunt => job.Item.Length > 0 ? $"A marked {job.Item} works the streets of the district. Kill it, then report at a board." : "A marked brute walks the streets of the district. Kill it, then report at a board.",
            ContractKind.Survey => "Walk to each flagged spot in the streets of the district, then report at a board.",
            ContractKind.Defend => "A raid on the base has to end without the base being breached. Report at a board afterwards.",
            ContractKind.Recover => "Someone dropped their satchel running from the dead. It lies at the flagged spot in the streets of the district. Hold {interact} there to pick it up, then report at a board.",
            ContractKind.Hold => "Someone wants eyes on a corner. Stand at the flagged spot in the streets of the district until the time runs out. Walking off stops the count but keeps it. Report at a board afterwards.",
            ContractKind.Sweep => "Only zombies put down inside the buildings of the district count. Hand the job in at a board.",
            ContractKind.Rush => "Someone needs it today, so the job is short. Carry the items to a board and hand them in from your bag.",
            ContractKind.Scout => "Someone wants to know if a route is safe to walk. Stand at both flagged spots in the streets of the district, then report at a board.",
            ContractKind.Nest => "The dead have gathered in the buildings of the district. Only zombies put down indoors count, and a nest is thicker than a sweep. Hand the job in at a board.",
            ContractKind.Strip => "A wrecked vehicle stands on a street of the district with good parts left in it. Hold {interact} at it to strip it (faster with a tool), then report at a board.",
            ContractKind.Medevac => "Someone at the outpost is sick. The medicine goes in your bag when you take the job and the time is short. Hand it over inside the outpost, then report at a board.",
            ContractKind.Chaperone => "A stranger has to get to a safehouse and will not walk it alone. They follow you through doors. Walk them to the door of the building, then report at a board.",
            ContractKind.Patrol => "The street wants to know it is being watched. Walk to each flagged corner of the district, then report at a board.",
            ContractKind.Bounty => $"Someone is paying for one {job.Item} that works the streets of the district. Kill it, then report at a board.",
            ContractKind.Resupply => "The stores at the board ran short. Carry the items to a board and hand them in from your bag.",
            ContractKind.Stakeout => "Someone wants a long look at a corner. Stand at the flagged spot in the streets of the district until the time runs out. Walking off stops the count but keeps it. Report at a board afterwards.",
            ContractKind.Canvass => "Someone wants to know who is still alive behind the doors of a district. Stand at each flagged spot in the streets, then report at a board.",
            ContractKind.Cull => "The streets of the district are too thick to walk. Put down the number asked, anywhere in the district, then report at a board.",
            ContractKind.Haul => "The base is short of building stock. Carry the stack to a board and hand it in from your bag.",
            ContractKind.Vigil => "A long watch. Stand at the flagged spot in the streets of the district until the time runs out. Walking off stops the count but keeps it. Report at a board afterwards.",
            ContractKind.Courier => "A sealed parcel has to reach an outpost within a day. It goes in your bag when you take the job. Hand it over inside the outpost, then report at a board.",
            ContractKind.Reclaim => "A looter left a stash behind in the district. It lies at the flagged spot in the streets. Hold {interact} there to take it back, then report at a board.",
            ContractKind.Cache => "Someone buried a cache when the street emptied. It lies at the flagged spot in the streets of the district. Hold {interact} there to dig it up, then report at a board.",
            _ => ContractTextNinth.Detail(job) ?? "A wreck stands on a street of the district. Hold {interact} at it to strip it, then report at a board.",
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
        if (ContractRules.CarriesItems(job.Kind))
        {
            int have = Math.Min(job.Count, bagCount(job.Item));
            string verb = job.Kind == ContractKind.Rush ? "rush" : "fetch";
            return have >= job.Count ? $"Contract: {job.Count} {Plural(job.Item, job.Count)} ready, hand in at a board" : $"Contract: {verb} {Plural(job.Item, job.Count)}  {have} / {job.Count}";
        }

        if (job.Ready)
        {
            return $"Contract: {Short(job, placeName)} done, report at a board";
        }

        return job.Kind switch
        {
            ContractKind.Clear => $"Contract: clear {DistrictPhrase(job.District)}  {job.Progress} / {job.Count}",
            ContractKind.Survey => $"Contract: survey {DistrictPhrase(job.District)}  {job.Progress} / {job.Goal}",
            ContractKind.Deliver => $"Contract: deliver to {placeName(job.Building)}",
            ContractKind.Escort => $"Contract: escort {job.Person} to {placeName(job.Building)}",
            ContractKind.Hunt => $"Contract: hunt the {(job.Item.Length > 0 ? job.Item : "brute")} in {DistrictPhrase(job.District)}",
            ContractKind.Defend => "Contract: hold the base through a raid",
            ContractKind.Recover => $"Contract: find the satchel in {DistrictPhrase(job.District)}",
            ContractKind.Hold => $"Contract: hold the flagged spot in {DistrictPhrase(job.District)}  {job.Progress} / {job.Count} s",
            ContractKind.Sweep => $"Contract: sweep {DistrictPhrase(job.District)}  {job.Progress} / {job.Count}",
            ContractKind.Scout => $"Contract: scout {DistrictPhrase(job.District)}  {job.Progress} / {job.Goal}",
            ContractKind.Nest => $"Contract: clear the nest in {DistrictPhrase(job.District)}  {job.Progress} / {job.Count}",
            ContractKind.Strip => $"Contract: strip the vehicle in {DistrictPhrase(job.District)}",
            ContractKind.Medevac => $"Contract: medicine to {placeName(job.Building)}",
            ContractKind.Chaperone => $"Contract: walk {job.Person} to {placeName(job.Building)}",
            ContractKind.Patrol => $"Contract: walk the beat in {DistrictPhrase(job.District)}  {job.Progress} / {job.Goal}",
            ContractKind.Bounty => $"Contract: the {job.Item} in {DistrictPhrase(job.District)}",
            ContractKind.Stakeout => $"Contract: watch the flagged spot in {DistrictPhrase(job.District)}  {job.Progress} / {job.Count} s",
            ContractKind.Cache => $"Contract: dig up the cache in {DistrictPhrase(job.District)}",
            ContractKind.Canvass => $"Contract: canvass {DistrictPhrase(job.District)}  {job.Progress} / {job.Goal}",
            ContractKind.Cull => $"Contract: cull the dead of {DistrictPhrase(job.District)}  {job.Progress} / {job.Count}",
            ContractKind.Haul => $"Contract: haul {job.Count} {Plural(job.Item, job.Count)} to a board",
            ContractKind.Vigil => $"Contract: keep vigil in {DistrictPhrase(job.District)}  {job.Progress} / {job.Count} s",
            ContractKind.Courier => $"Contract: courier {Plural(job.Item, job.Count)} to {placeName(job.Building)}",
            ContractKind.Reclaim => $"Contract: take back the stash in {DistrictPhrase(job.District)}",
            _ => ContractTextNinth.Tracker(job, placeName) ?? $"Contract: salvage the wreck in {DistrictPhrase(job.District)}",
        };
    }

    /// <summary>Returns a few words for a job.</summary>
    public static string Short(Contract job, Func<int, string> placeName)
        => job.Kind switch
        {
            ContractKind.Clear => $"clear {DistrictPhrase(job.District)}",
            ContractKind.Fetch => $"fetch {Plural(job.Item, job.Count)}",
            ContractKind.Deliver => $"delivery to {placeName(job.Building)}",
            ContractKind.Escort => $"escort of {job.Person}",
            ContractKind.Hunt => "hunt",
            ContractKind.Survey => $"survey of {DistrictPhrase(job.District)}",
            ContractKind.Defend => "defense",
            ContractKind.Recover => "recovery",
            ContractKind.Hold => "watch",
            ContractKind.Sweep => $"sweep of {DistrictPhrase(job.District)}",
            ContractKind.Rush => $"rush of {Plural(job.Item, job.Count)}",
            ContractKind.Scout => $"scouting of {DistrictPhrase(job.District)}",
            ContractKind.Nest => $"nest in {DistrictPhrase(job.District)}",
            ContractKind.Strip => "vehicle strip",
            ContractKind.Medevac => $"medicine run to {placeName(job.Building)}",
            ContractKind.Chaperone => $"walk with {job.Person}",
            ContractKind.Patrol => $"patrol of {DistrictPhrase(job.District)}",
            ContractKind.Bounty => $"bounty on a {job.Item}",
            ContractKind.Resupply => $"resupply of {Plural(job.Item, job.Count)}",
            ContractKind.Stakeout => "stakeout",
            ContractKind.Cache => "cache",
            ContractKind.Canvass => $"canvass of {DistrictPhrase(job.District)}",
            ContractKind.Cull => $"cull in {DistrictPhrase(job.District)}",
            ContractKind.Haul => $"haul of {Plural(job.Item, job.Count)}",
            ContractKind.Vigil => "vigil",
            ContractKind.Courier => $"courier run to {placeName(job.Building)}",
            ContractKind.Reclaim => "reclaimed stash",
            _ => ContractTextNinth.Short(job, placeName) ?? "salvage",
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
        => SocialVisualRules.Counted(ItemCatalog.Get(item).Name, count);
}
