namespace Markwardt.ZombieSurvival;

/// <summary>A person passing through a street: one of a lone survivor or a scavenger party.</summary>
/// <param name="Id">The id talk counts are kept under, from <see cref="StrangerPlan.IdBase"/>.</param>
/// <param name="Zone">The street.</param>
/// <param name="Position">Where they stand.</param>
/// <param name="Name">The first name.</param>
/// <param name="Trade">What they did before the outbreak.</param>
/// <param name="Personality">The personality line.</param>
/// <param name="LookCode">The encoded <see cref="SurvivorLook"/>.</param>
/// <param name="Party">Whether they are one of a scavenger party, who stand together and search the cars.</param>
public sealed record StrangerSpot(int Id, int Zone, Vector2 Position, string Name, SurvivorTrade Trade, string Personality, string LookCode, bool Party);

/// <summary>The pure rules of the strangers who pass through the streets: who comes, when, how many, how long they stay and how they are sent to the other players. They can only be talked to, never recruited, robbed or hurt, and they are not saved.</summary>
public static class StrangerPlan
{
    /// <summary>The first id of a stranger, above every roster, dog and encounter id.</summary>
    public static readonly int IdBase = 3000;

    /// <summary>How many ids are kept for strangers.</summary>
    public static readonly int IdRange = 1000;

    /// <summary>The seconds a party stays in the street.</summary>
    public static readonly float StaySeconds = 540f;

    /// <summary>The most people in a party.</summary>
    public static readonly int MaxParty = 3;

    /// <summary>Returns whether an id belongs to a stranger.</summary>
    public static bool IsStranger(int id)
        => id >= IdBase && id < IdBase + IdRange;

    /// <summary>Returns whether strangers go about at an hour: by day only.</summary>
    public static bool CanCome(float hour)
        => hour is >= 6f and < 19.5f;

    /// <summary>Returns how many people come from a roll between zero and one: usually one, sometimes a party of two or three once the campaign has gone past the first group.</summary>
    public static int PartySize(float roll, int group)
        => group < 2 || roll < 0.55f ? 1 : roll < 0.88f ? 2 : MaxParty;

    /// <summary>Returns the id after the last of a number of strangers, wrapping inside the range.</summary>
    public static int NextId(int last)
        => last + 1 >= IdBase + IdRange ? IdBase : Math.Max(IdBase, last + 1);

    /// <summary>Makes the person with an id: a name, a trade, a personality and a look, all from the seed so a joiner sees the same people.</summary>
    public static StrangerSpot Make(int seed, int id, int zone, Vector2 position, bool party)
    {
        SeededRandom random = SeededRandom.From(seed, 740, id);
        bool female = random.Chance(0.5f);
        IReadOnlyList<string> names = female ? SurvivorNames.Female : SurvivorNames.Male;
        SurvivorTrade trade = random.Pick(Enum.GetValues<SurvivorTrade>());
        SurvivorLook look = PeopleOutfits.Vary(SurvivorLook.Random(random), id);
        return new StrangerSpot(id, zone, position, random.Pick(names), trade, random.Pick(SurvivorNames.Personalities), look.Encode(), party);
    }

    /// <summary>Returns the saved text of strangers for a joining player.</summary>
    public static string Encode(IEnumerable<StrangerSpot> spots)
        => JsonSerializer.Serialize(spots.Select(s => new object[] { s.Id, s.Zone, s.Position.X, s.Position.Y, s.Name, (int)s.Trade, s.Personality, s.LookCode, s.Party }).ToList());

    /// <summary>Reads the text of <see cref="Encode"/> back, skipping rows that are malformed or name a zone that does not exist.</summary>
    public static List<StrangerSpot> Decode(string json, int zones)
    {
        List<StrangerSpot> spots = [];
        try
        {
            foreach (JsonElement row in JsonSerializer.Deserialize<List<JsonElement>>(json) ?? [])
            {
                int id = row[0].GetInt32();
                int zone = row[1].GetInt32();
                int trade = row[5].GetInt32();
                if (!IsStranger(id) || zone < 0 || zone >= zones || !Enum.IsDefined((SurvivorTrade)trade))
                {
                    continue;
                }

                spots.Add(new StrangerSpot(id, zone, new Vector2(row[2].GetSingle(), row[3].GetSingle()), row[4].GetString() ?? "Stranger", (SurvivorTrade)trade, row[6].GetString() ?? string.Empty, row[7].GetString() ?? string.Empty, row[8].GetBoolean()));
            }
        }
        catch (JsonException)
        {
            return [];
        }
        catch (Exception ex) when (ex is InvalidOperationException or IndexOutOfRangeException or FormatException)
        {
            return [];
        }

        return spots;
    }
}
