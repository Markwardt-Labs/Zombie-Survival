namespace Markwardt.ZombieSurvival;

/// <summary>The special locations of the city: twenty-six named places with a unique person and a function each, in every district. Where they stand is decided by <see cref="SpecialPlanner"/> from the seed; who they are and what they do is fixed here.</summary>
public static partial class SpecialCatalog
{
    private static readonly Lazy<IReadOnlyList<SpecialLocation>> all = new(() => [.. Early(), .. Late(), .. Fourth(), .. Fifth(), .. Sixth(), .. Seventh(), .. Ninth()]);

    /// <summary>Gets every location in order of its id.</summary>
    public static IReadOnlyList<SpecialLocation> All => all.Value;

    /// <summary>Returns the location with a key, or null.</summary>
    public static SpecialLocation? Find(string key)
        => All.FirstOrDefault(l => l.Key == key);

    /// <summary>Returns the location with a number, or null.</summary>
    public static SpecialLocation? Get(int id)
        => id >= 0 && id < All.Count ? All[id] : null;

    /// <summary>Returns the location a speaker id belongs to, or null when it is not a place.</summary>
    public static SpecialLocation? OfSpeaker(int speaker)
        => Get(PlaceRules.LocationOf(speaker));

    /// <summary>Returns the locations of a district.</summary>
    public static IEnumerable<SpecialLocation> In(District district)
        => All.Where(l => l.District == district);

    internal static SurvivorLook Look(bool female, int skin, int hairStyle, int hairColor, int shirt, int pant, int headwear = 0, int accessory = 0, int vest = 0, int pack = 0, int beard = 0)
        => new SurvivorLook { Female = female, Skin = skin, HairStyle = hairStyle, HairColor = hairColor, Shirt = shirt, Pant = pant, Headwear = headwear, Accessory = accessory, Vest = vest, Pack = pack, Beard = beard }.Normalized();
}
