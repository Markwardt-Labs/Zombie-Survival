namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    private static readonly Dictionary<HostileGang, string[]> gangTaunts = new()
    {
        [HostileGang.Toll] = ["Toll is everything in your bag.", "Road's closed. Pay or turn back.", "Hard hat zone, friend. Yours is soft."],
        [HostileGang.Poachers] = ["Easy now. Easy, little deer.", "I have tracked quicker than you.", "Your hide would stretch nicely."],
        [HostileGang.Burners] = ["Smell that? That is going to be you.", "Everything burns if you are patient.", "Stand still, you are nearly dry."],
        [HostileGang.Wardens] = ["Halt. This is a quarantine.", "Show your arms. Show them!", "You are not cleared to be here."],
        [HostileGang.Butchers] = ["Fresh cut coming in.", "Plenty of meat on that one.", "Hold still, I only need the one swing.", "The block is clean and waiting."],
        [HostileGang.Wreckers] = ["Whatever washes up here is ours.", "Hook him and haul him in!", "You are a long way from dry land."],
        [HostileGang.Convicts] = ["I am not going back in a cell.", "They locked us in and ran. Your turn.", "Nice boots. Mine had chains on."],
        [HostileGang.Harvesters] = ["Crows have been talking about you.", "Reaping time, stranger.", "You walked into the wrong field.", "Another one for the poles."],
    };

    /// <summary>Returns the taunts only the members of a gang call out, on top of the ones every enemy has; none for ordinary raiders.</summary>
    public static IReadOnlyList<string> GangTaunts(HostileGang gang)
        => gangTaunts.GetValueOrDefault(gang) ?? [];
}
