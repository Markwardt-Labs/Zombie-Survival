namespace Markwardt.ZombieSurvival;

/// <summary>The pure plan of the first hours: later hints about gear, weather and comforts follow the first 25 in the order they are offered, each once, and never more than one every four minutes.</summary>
public static class HintPlan
{
    /// <summary>The seconds of play between two hints.</summary>
    public static readonly double Gap = 240.0;

    /// <summary>The seconds of play before the first hint can show.</summary>
    public static readonly double FirstDelay = 60.0;

    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "search", Title = "Search containers", Text = "Cabinets, crates, desks and drawers hold supplies. Stand at one and hold {interact} to search it. Each search turns up at least one item.", When = c => c.PlayMinutes >= 1.5 && c.Get(PlayStat.Searched) == 0 },
        new() { Id = "weapon", Title = "Take a weapon out", Text = "Fists are weak. Weapons are found as loot and break with use: press the number key of its bag slot to take it out and again to put it away.", When = c => c.PlayMinutes >= 3 && !c.HasWeapon && c.Get(PlayStat.Searched) >= 2 },
        new() { Id = "night", Title = "Nights are dark", Text = "Buildings are almost black at night. {flashlight} switches the flashlight on, one battery lasts five minutes. Fires and braziers light the street.", When = c => c.Night && c.PlayMinutes >= 2 },
        new() { Id = "firstkill", Title = "Noise draws zombies", Text = "Running and fighting are loud. Walking near an unaware zombie keeps you unseen, and a zombie that loses you wanders off again.", When = c => c.Get(PlayStat.Kills) >= 1 },
        new() { Id = "survey", Title = "Pick a base", Text = "Open the Base page with {base} inside a building you have cleared and choose Make this my base. Sources, outposts and projects all start from the base.", When = c => c.PlayMinutes >= 5 && c.Get(PlayStat.BaseSet) == 0 },
        new() { Id = "barricade", Title = "Barricade a door", Text = "Stand at a shut door from inside and press {secondary} to nail a barricade across it. Zombies take much longer to break through. {unbarricade} takes it off again.", When = c => c.PlayMinutes >= 6 && c.Get(PlayStat.Searched) >= 3 },
        new() { Id = "hide", Title = "Hide from zombies", Text = "Wardrobes, lockers, beds and dumpsters hide you when you press {interact}, as long as no zombie is near. A zombie that walks right up to the spot finds you.", When = c => c.Get(PlayStat.Kills) >= 3 },
        new() { Id = "compass", Title = "Follow the compass", Text = "The Locations page lists the places you have found. Papers in desks, shelves and cabinets sometimes name one. Press Track beside it and the compass at the top right points toward it.", When = c => c.PlayMinutes >= 8 && c.Get(PlayStat.Connected) == 0 },
        new() { Id = "skills", Title = "Skills grow by doing", Text = "Fighting, searching, sneaking, healing and crafting train skills. {skills} shows them: each level gives a small bonus and levels 3, 5, 8 and 10 unlock a perk.", When = c => c.Get(PlayStat.Kills) >= 8 || c.Get(PlayStat.Searched) >= 8 },
        new() { Id = "craft", Title = "Make things at the base", Text = "Inside the base, the Base page ({base}) has Projects and crafting. Bandages, rope, tape and more can be made from what you carry.", When = c => c.Get(PlayStat.BaseSet) == 1 && c.Get(PlayStat.Searched) >= 6 && c.Get(PlayStat.Crafted) == 0 },
        new() { Id = "recruit", Title = "Survivors hide in buildings", Text = "About one building in six hides a survivor. Clear the building of zombies, then talk to them with {interact}. Some ask for beans, water or bandages first.", When = c => c.Get(PlayStat.Cleared) >= 1 && c.Get(PlayStat.Survivors) == 0 },
        new() { Id = "people", Title = "Give survivors roles", Text = "{people} opens the People panel. Farmers grow food, crafters save materials, medics heal, guards defend and keepers man outposts.", When = c => c.Get(PlayStat.Survivors) >= 1 },
        new() { Id = "journal", Title = "Requests and notes", Text = "Recruited survivors ask for help now and then. {journal} lists their requests with the time left, and the notes you have read.", When = c => c.Get(PlayStat.Survivors) >= 1 && c.PlayMinutes >= 10 },
        new() { Id = "outpost", Title = "Claim outposts", Text = "A cleared building with a barricaded front door can be claimed as an outpost on the Base page ({base}). Outposts extend the base toward far sources.", When = c => c.Get(PlayStat.BaseSet) == 1 && c.Get(PlayStat.Cleared) >= 2 && c.Get(PlayStat.Outposts) == 0 },
        new() { Id = "keepers", Title = "Outposts need keepers", Text = "An outpost with nobody to man it breaks the chain. Give a survivor the Keeper role for it in the People panel.", When = c => c.Get(PlayStat.Outposts) >= 1 && c.Get(PlayStat.Survivors) >= 1 },
        new() { Id = "horde", Title = "Hordes come", Text = "Now and then a chorus of roars warns of a horde. Get inside, barricade the door and wait until it thins out.", When = c => c.PlayMinutes >= 12 && c.Get(PlayStat.Hordes) == 0 },
        new() { Id = "notes", Title = "Read the notes you find", Text = "Papers in your bag can be read by using them. Some are advice, some tell the story, and map notes point to a hidden survivor.", When = c => c.Get(PlayStat.Searched) >= 15 && c.Get(PlayStat.Notes) == 0 },
        new() { Id = "projects", Title = "Build base projects", Text = "Each connected source unlocks projects in the Projects tab of the base, paid from the base storage. They raise your defense.", When = c => c.Get(PlayStat.Connected) >= 1 && c.Get(PlayStat.Projects) == 0 },
        new() { Id = "raids", Title = "Raids", Text = "A base with projects and outposts draws raids. Defense and guards put raiders down, and being at the base helps. Unpaid raids empty the storage.", When = c => c.Get(PlayStat.Projects) >= 1 && c.Get(PlayStat.RaidsRepelled) == 0 },
        new() { Id = "party", Title = "Take a party along", Text = "Give a survivor the Party role in the People panel and they follow you, fight beside you and make ambushes less likely. Hold {party} to give them orders.", When = c => c.Get(PlayStat.Survivors) >= 2 && c.Get(PlayStat.PartySize) == 0 },
        new() { Id = "elite", Title = "Sources are guarded", Text = "Every source is guarded by an elite zombie, which has to die before the source can be connected. Bring good weapons, medicine and friends.", When = c => c.Get(PlayStat.Kills) >= 30 && c.Get(PlayStat.ElitesKilled) == 0 },
        new() { Id = "stations", Title = "Stations and junctions", Text = "Subway stations, the rubble checkpoint and tunnel junctions can be claimed as outposts too, with planks, nails and sandbags, standing right at them.", When = c => c.Get(PlayStat.Districts) >= 3 && c.Get(PlayStat.StationsHeld) == 0 },
        new() { Id = "water", Title = "Dirty water", Text = "Plain water and soda can make you sick. Connect the Water source and build the Water Purifier, or drink purified water and tea.", When = c => c.PlayMinutes >= 25 && c.Get(PlayStat.SafeWater) == 0 && c.Get(PlayStat.Survivors) >= 3 },
        new() { Id = "death", Title = "After a death", Text = "A death costs half of every stack in your bag; weapons are safe. You wake at the start, at the manor once you have reached it, or by the bed or bedroll you last rested at. An infirmary at the base raises you where you fell inside it.", When = c => c.Get(PlayStat.Deaths) >= 1 },
        new() { Id = "beacon", Title = "The alarm beacon", Text = "The tower, siren array and power link together make the beacon. Sounding it draws every zombie in the city to the base for the final raid.", When = c => c.Get(PlayStat.BeaconParts) >= 1 },
        .. HintPlanMore.All,
        .. HintPlanLiving.All,
        .. HintPlanFourth.All,
        .. HintPlanFifth.All,
        .. HintPlanSixth.All,
        .. HintPlanSeventh.All,
        .. HintPlanNinth.All,
        .. HintPlanTenth.All,
        .. HintPlanThirteenth.All,
        .. HintPlanGarden.All,
        .. HintPlanHaul.All,
        .. HintPlanCooking.All,
        .. HintPlanSurvival.All,
        .. HintPlanHazards.All,
        .. HintPlanFerals.All,
        .. HintPlanErrands.All,
    ];

    /// <summary>Returns the first hint, in plan order, that was not shown and whose condition holds, or null.</summary>
    public static Hint? Next(IReadOnlySet<string> shown, HintContext context)
        => All.FirstOrDefault(h => !shown.Contains(h.Id) && h.When(context));

    /// <summary>Returns whether enough play time has passed for a hint: the first after a minute, then one every four minutes.</summary>
    public static bool Due(double playSeconds, double lastShownAt)
        => playSeconds >= FirstDelay && (lastShownAt < 0.0 || playSeconds - lastShownAt >= Gap);

    /// <summary>Returns the hint with an id, or null.</summary>
    public static Hint? Find(string id)
        => All.FirstOrDefault(h => h.Id == id);
}
