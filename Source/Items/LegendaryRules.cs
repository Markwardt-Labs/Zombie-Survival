namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the named weapons: where each is found and what its sprite is.</summary>
public static class LegendaryRules
{
    /// <summary>The trust a place must have in the players to give its weapon away.</summary>
    public static readonly int GiftTrust = 3;

    /// <summary>Returns the ordinary item whose icon a named weapon shows, so no new art is needed.</summary>
    public static string IconOf(string id)
        => id switch
        {
            "marshalrevolver" => "revolver",
            "stationaxe" => "axe",
            "nailbat" => "spikedbat",
            "callowayrifle" => "huntingrifle",
            "odessacleaver" => "cleaver",
            "ferrymanhook" => "boathook",
            "governorsabre" => "sabre",
            "bullsledge" => "sledge",
            "sergeantknife" => "combatknife",
            "wardenhalberd" => "halligan",
            "revenantblade" => "katana",
            _ => ItemCatalogFourth.IconOf(id) ?? id,
        };

    /// <summary>Returns the named weapon the keeper of a special place gives to players they trust, or null.</summary>
    public static string? PlaceGift(string placeKey)
        => placeKey switch
        {
            "post" => "marshalrevolver",
            "hall" => "nailbat",
            "arms" => "callowayrifle",
            "kitchen" => "odessacleaver",
            "ferry" => "ferrymanhook",
            _ => null,
        };

    /// <summary>Returns the words a keeper says as they hand a weapon over.</summary>
    public static string GiftLine(string id)
        => id switch
        {
            "marshalrevolver" => "Take it. It has seen the old road and it will see the new one. Keep it oiled and do not draw it for show.",
            "nailbat" => "The girl who named it is gone, but she would want it used. Treat Dolores kindly.",
            "callowayrifle" => "I zeroed it the week the lights went out. One shot, one go through. Do not waste them.",
            "odessacleaver" => "Twenty years on one stone. It is yours now. It still wants a stone, mind.",
            "ferrymanhook" => "Brass tip, ash shaft. It has pulled a good many things out of the water. Do the same.",
            _ => "Look after it.",
        };

    /// <summary>Returns the named weapon a hidden stash of a district can hold, or null: the station axe under Downtown and the governor's sabre in Old Town.</summary>
    public static string? StashPrize(District district)
        => district switch
        {
            District.Downtown => "stationaxe",
            District.OldTown => "governorsabre",
            _ => null,
        };

    /// <summary>Returns the named weapon the guardian of a kind drops, or null: the guardians that had names in the stories.</summary>
    public static string? EliteDrop(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Brute => "bullsledge",
            ZombieKind.Soldier => "sergeantknife",
            ZombieKind.Warden => "wardenhalberd",
            ZombieKind.Revenant => "revenantblade",
            _ => null,
        };

    /// <summary>Returns the chance that a hidden stash holds its district's named weapon, once.</summary>
    public static float StashChance
        => 0.5f;

    /// <summary>Returns every named weapon id.</summary>
    public static IEnumerable<string> All
        => ItemCatalogLegendary.All.Select(i => i.Id);
}
