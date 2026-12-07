namespace Markwardt.ZombieSurvival;

/// <summary>Which props a player can climb into to hide: tall or large pieces with room to crouch inside or behind.</summary>
public static class Shelters
{
    /// <summary>The distance in pixels within which an awake zombie stops a player from hiding, so hiding only works after getting far away.</summary>
    public static readonly float SafeDistance = 320f;

    /// <summary>The distance in pixels at which a zombie that walks up to a hiding spot finds the player in it.</summary>
    public static readonly float FindDistance = 38f;

    private static readonly HashSet<string> interior = ["wardrobe", "lockers", "bed", "bunk_bed", "hospital_bed", "shower_stall", "car", "closet", "supply_closet", "big_crate"];

    private static readonly HashSet<string> street = ["dumpster", "car_wreck", "car_van", "truck", "porta_potty", "shipping_container"];

    /// <summary>Returns whether an interior prop can be hidden in.</summary>
    public static bool IsInterior(string id)
        => interior.Contains(id);

    /// <summary>Returns whether an outdoor prop can be hidden in: only things a person fits inside (a dumpster, a vehicle, a toilet cabin, a container), never behind.</summary>
    public static bool IsStreet(string id)
        => street.Contains(id);
}
