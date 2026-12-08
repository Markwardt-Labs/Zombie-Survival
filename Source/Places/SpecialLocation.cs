namespace Markwardt.ZombieSurvival;

/// <summary>When a location lets players use its service: from which day, from which contract reputation level and from which trust. Below the bar the character says so in their own words.</summary>
/// <param name="FromDay">The first day the service is open.</param>
/// <param name="Reputation">The contract reputation level needed.</param>
/// <param name="Trust">The trust the character must have in the players, from 0 to <see cref="DialogueState.MaxTrust"/>.</param>
public sealed record SpecialRule(int FromDay = 1, int Reputation = 1, int Trust = 0);

/// <summary>The words of a special character that are theirs alone: how they greet, who they say they are, where they come from, what they chat about and what they say to themselves.</summary>
public sealed record PlaceVoice
{
    /// <summary>Gets the greeting of the first meeting.</summary>
    public required string First { get; init; }

    /// <summary>Gets the greeting when the players come back.</summary>
    public required string Back { get; init; }

    /// <summary>Gets the answer to "who are you".</summary>
    public required string About { get; init; }

    /// <summary>Gets the story of how they came to be here.</summary>
    public required string Past { get; init; }

    /// <summary>Gets what they say about the place and the work.</summary>
    public required string Work { get; init; }

    /// <summary>Gets the lines of small talk, one after another.</summary>
    public required string[] Chat { get; init; }

    /// <summary>Gets the line that introduces their rumours.</summary>
    public required string Rumors { get; init; }

    /// <summary>Gets the parting line.</summary>
    public required string Bye { get; init; }

    /// <summary>Gets the lines said aloud in a speech bubble, unprompted.</summary>
    public required string[] Barks { get; init; }

    /// <summary>Gets the line said with the one gift of the first visit.</summary>
    public required string Gift { get; init; }
}

/// <summary>A unique person who lives in a special location.</summary>
/// <param name="Name">The first name shown in the dialogue.</param>
/// <param name="Title">The short role under the name.</param>
/// <param name="Personality">The personality line, as for any survivor.</param>
/// <param name="Tone">How they sound.</param>
/// <param name="Look">How they look. It is fixed so the same person is recognised in every world.</param>
/// <param name="Voice">Their own words.</param>
public sealed record SpecialCharacter(string Name, string Title, string Personality, DialogueTone Tone, SurvivorLook Look, PlaceVoice Voice);

/// <summary>A named, hand written place of the city: one character in one building with one function.</summary>
public sealed record SpecialLocation
{
    /// <summary>Gets the number of the location in the catalog.</summary>
    public required int Id { get; init; }

    /// <summary>Gets the short lower case key used in tree ids, rumour keys and saves.</summary>
    public required string Key { get; init; }

    /// <summary>Gets the name of the place, such as Calloway Arms.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the district it stands in.</summary>
    public required District District { get; init; }

    /// <summary>Gets the kinds of building it can take, best fit first. When the district has none of them any ordinary building will do.</summary>
    public required BuildingType[] Kinds { get; init; }

    /// <summary>Gets the kinds of room the character prefers to stand in, best first.</summary>
    public RoomType[] Rooms { get; init; } = [];

    /// <summary>Gets whether the building is chosen at the edge of its street, for a hermit.</summary>
    public bool Edge { get; init; }

    /// <summary>Gets what the place does.</summary>
    public required SpecialService Service { get; init; }

    /// <summary>Gets the noun of the function, such as gunsmith, used in the journal and in rumours.</summary>
    public required string Noun { get; init; }

    /// <summary>Gets the one line about what the place offers, for the journal.</summary>
    public required string Summary { get; init; }

    /// <summary>Gets when the service opens.</summary>
    public SpecialRule Rule { get; init; } = new();

    /// <summary>Gets the person who lives there.</summary>
    public required SpecialCharacter Character { get; init; }

    /// <summary>Gets the key of the dialogue tree.</summary>
    public string TreeKey => $"place.{Key}";

    /// <summary>Gets the id talk counts, trust and flags are kept under: below the trader's, one for each place.</summary>
    public int SpeakerId => PlaceRules.SpeakerId(Id);

    /// <summary>Gets the key of the rumour and journal entry of the place.</summary>
    public string RumorKey => $"place.{Key}";
}
