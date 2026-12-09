namespace Markwardt.ZombieSurvival;

/// <summary>How old a person of <see cref="PeopleOutfits"/> looks: elders stoop and have grey hair, teens are small.</summary>
public enum PeopleAge
{
    /// <summary>A grown person of ordinary build.</summary>
    Adult,

    /// <summary>A stooped person with grey or white hair.</summary>
    Elder,

    /// <summary>A small, slight young person.</summary>
    Teen,
}

/// <summary>One complete person of round eleven: a name for the look, the age and the look itself.</summary>
/// <param name="Name">What the person is.</param>
/// <param name="Age">How old they look.</param>
/// <param name="Look">The whole look: face, hair, clothes, extras and body build.</param>
public sealed record PeopleOutfit(string Name, PeopleAge Age, SurvivorLook Look);

/// <summary>Twenty civilian outfits with their own hair, hats, garments and body builds, so the people of the city are not all the same adult in different shirts. Pure data. Strangers and survivors wear them now and then (<see cref="Vary"/>), drawn from a stream of their own so no older choice shifts.</summary>
public static class PeopleOutfits
{
    /// <summary>The share of strangers and survivors that are dressed from this list.</summary>
    public static readonly float Share = 0.22f;

    private static SurvivorLook Make(bool female, int skin, int style, int hairColor, int shirt, int pant, int vest, int accessory, int pack, int beard, int build)
        => SpecialCatalog.Look(female, skin, style, hairColor, shirt, pant, 0, accessory, vest, pack, beard) with { Build = build };

    /// <summary>Gets the twenty outfits.</summary>
    public static IReadOnlyList<PeopleOutfit> All { get; } =
    [
        new("Old fisherman", PeopleAge.Elder, Make(false, 2, 1, 11, 6, 4, 41, 19, 0, 5, 4)),
        new("Knitting granny", PeopleAge.Elder, Make(true, 0, 7, 11, 17, 13, 16, 6, 0, 0, 4)),
        new("Skater teen", PeopleAge.Teen, Make(false, 3, 9, 10, 7, 0, 42, 27, 1, 0, 5)),
        new("Varsity teen", PeopleAge.Teen, Make(true, 1, 11, 14, 9, 8, 48, 0, 1, 0, 5)),
        new("Hospital patient", PeopleAge.Adult, Make(false, 0, 8, 5, 5, 3, 43, 0, 0, 1, 1)),
        new("Farmer in overalls", PeopleAge.Adult, Make(false, 2, 1, 9, 2, 4, 44, 28, 0, 4, 2)),
        new("Lumberjack", PeopleAge.Adult, Make(false, 4, 13, 6, 3, 0, 46, 20, 0, 5, 3)),
        new("Brother in a habit", PeopleAge.Adult, Make(false, 1, 18, 1, 10, 4, 47, 0, 0, 3, 0)),
        new("Sunday sundress", PeopleAge.Adult, Make(true, 8, 3, 2, 12, 11, 49, 18, 0, 0, 0)),
        new("Rain slicker deckhand", PeopleAge.Adult, Make(true, 5, 12, 0, 8, 7, 45, 0, 0, 0, 6)),
        new("Puffer skier", PeopleAge.Adult, Make(true, 7, 6, 4, 7, 10, 50, 27, 0, 0, 0)),
        new("Surgical nurse", PeopleAge.Adult, Make(true, 6, 22, 6, 1, 7, 34, 31, 0, 0, 0)),
        new("Canteen worker", PeopleAge.Adult, Make(true, 3, 7, 1, 0, 3, 13, 30, 0, 0, 2)),
        new("Birthday kid", PeopleAge.Teen, Make(false, 0, 4, 12, 3, 5, 33, 32, 0, 0, 5)),
        new("Shawled widow", PeopleAge.Elder, Make(true, 1, 7, 11, 6, 3, 51, 18, 0, 0, 4)),
        new("Tall night watchman", PeopleAge.Adult, Make(false, 6, 17, 6, 14, 3, 38, 23, 0, 1, 6)),
        new("Street busker", PeopleAge.Adult, Make(true, 4, 15, 1, 10, 4, 42, 27, 4, 0, 0)),
        new("Baker's helper", PeopleAge.Adult, Make(false, 2, 1, 1, 8, 2, 13, 12, 0, 0, 3)),
        new("Ferry sailor", PeopleAge.Adult, Make(false, 3, 8, 7, 13, 5, 41, 29, 0, 5, 3)),
        new("Retired colonel", PeopleAge.Elder, Make(false, 0, 1, 11, 18, 4, 48, 8, 0, 3, 4)),
    ];

    /// <summary>Returns the outfit that replaces a look about one time in five, from a stream of the look and a key, or the look itself. Never draws from the caller's random.</summary>
    public static SurvivorLook Vary(SurvivorLook look, int key)
    {
        SeededRandom random = SeededRandom.From(look.Shirt + (look.Pant * 31) + (look.Skin * 131), 1101, key);
        if (!random.Chance(Share))
        {
            return look;
        }

        SurvivorLook picked = All[random.Int(0, All.Count)].Look;
        return picked with { Skin = look.Skin };
    }
}
