namespace Markwardt.ZombieSurvival;

/// <summary>The first names and personality lines survivors are given. No name here is one of a place's keepers or residents.</summary>
public static class SurvivorNames
{
    public static IReadOnlyList<string> Female { get; } =
    [
        "Mara", "Ingrid", "Tessa", "Noemi", "Willa", "June", "Ottilie", "Pilar", "Hana", "Greta",
        "Lena", "Ruth", "Cora", "Dahlia", "Esme", "Frida", "Imani", "Joss", "Kira", "Lucia",
        "Maeve", "Nadia", "Opal", "Petra", "Romy", "Sunny", "Talia", "Uma", "Vera", "Yara",
    ];

    public static IReadOnlyList<string> Male { get; } =
    [
        "Gideon", "Theo", "Bram", "Emil", "Felix", "Hugo", "Ivan", "Jonas", "Kofi", "Leo",
        "Marcus", "Nico", "Otto", "Pablo", "Quinn", "Rhett", "Silas", "Tavish", "Ulrich", "Viktor",
        "Wes", "Xavi", "Yusuf", "Zane", "Abel", "Cyrus", "Dario", "Elias", "Floyd", "Hector",
    ];

    public static IReadOnlyList<string> Personalities { get; } =
    [
        "Hums quietly when nervous.",
        "Counts every day survived on a scrap of paper.",
        "Never sits with their back to a door.",
        "Talks to a stuffed rabbit and pretends not to.",
        "Dry sense of humor, even now.",
        "Hasn't slept properly in weeks.",
        "Fiercely loyal to anyone who shares food.",
        "Keeps a notebook of every street they have crossed.",
        "Too cheerful for the end of the world.",
        "Distrusts strangers, but not for long.",
        "Used to coach a kids' football team.",
        "Whistles old songs and gets shushed for it.",
        "Always the first to volunteer, the last to complain.",
        "Collects odd bottle caps for luck.",
        "Prays before every meal.",
        "Mutters plans under their breath.",
        "Won't say where they came from.",
        "Laughs loudest when it is most dangerous.",
        "Keeps their boots laced at all times.",
        "Misses coffee more than anything.",
        "Sharp eyed and quick to notice trouble.",
        "Gentle with everyone, rough with doors.",
        "Remembers every name they hear.",
        "Hoards pencils for no reason at all.",
    ];

    /// <summary>Returns the line a trade is known for.</summary>
    public static string Skill(SurvivorTrade trade)
        => trade switch
        {
            SurvivorTrade.Cook => "Cook: stretches the harvest as a farmer",
            SurvivorTrade.Nurse => "Nurse: heals twice as well as a medic",
            SurvivorTrade.Mechanic => "Mechanic: twice the work as an engineer",
            SurvivorTrade.Carpenter => "Carpenter: twice the work as a crafter",
            SurvivorTrade.Scout => "Scout: watches an outpost twice as well",
            SurvivorTrade.Soldier => "Soldier: counts double as a guard",
            _ => "Farmer: twice the harvest",
        };
}
