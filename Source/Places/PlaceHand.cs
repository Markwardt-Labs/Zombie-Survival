namespace Markwardt.ZombieSurvival;

/// <summary>Where an extra resident of a place stands: by the work of the room, by a window or the door with a weapon, or simply in the room.</summary>
public enum HandPose
{
    /// <summary>Beside the first work piece of the place, now and then bent over it.</summary>
    Work,

    /// <summary>At the window nearest the door, watching the street with a weapon.</summary>
    Guard,

    /// <summary>In the room near the keeper, doing nothing in particular.</summary>
    Idle,
}

/// <summary>The words of an extra resident: what they say about themselves, the work, the keeper and the street, and what they mutter to themselves.</summary>
public sealed record HandVoice
{
    /// <summary>Gets the greeting of the first meeting.</summary>
    public required string First { get; init; }

    /// <summary>Gets the greeting when the players come back.</summary>
    public required string Back { get; init; }

    /// <summary>Gets the answer to "who are you".</summary>
    public required string About { get; init; }

    /// <summary>Gets what they do in the place.</summary>
    public required string Work { get; init; }

    /// <summary>Gets what they say about the keeper of the place.</summary>
    public required string Keeper { get; init; }

    /// <summary>Gets a piece of local advice.</summary>
    public required string Advice { get; init; }

    /// <summary>Gets two lines of small talk.</summary>
    public required string[] Chat { get; init; }

    /// <summary>Gets the parting line.</summary>
    public required string Bye { get; init; }

    /// <summary>Gets the lines said aloud in a speech bubble, unprompted.</summary>
    public required string[] Barks { get; init; }
}

/// <summary>A person who lives in a special location beside its keeper: a helper, apprentice or guard with a name, a look and a few words of their own, but no service.</summary>
/// <param name="Key">The key of the place they live in.</param>
/// <param name="Index">Their number among the residents of the place, from 1 (the keeper is 0).</param>
/// <param name="Name">The first name shown in the dialogue.</param>
/// <param name="Title">The short role under the name.</param>
/// <param name="Personality">The personality line.</param>
/// <param name="Tone">How they sound.</param>
/// <param name="Look">How they look.</param>
/// <param name="Pose">Where they stand.</param>
/// <param name="Weapon">What they hold, which is also what they fight with.</param>
/// <param name="Voice">Their own words.</param>
public sealed record PlaceHand(string Key, int Index, string Name, string Title, string Personality, DialogueTone Tone, SurvivorLook Look, HandPose Pose, WeaponStyle Weapon, HandVoice Voice)
{
    /// <summary>Gets the key of the dialogue tree: the tree of the place and the number of the person.</summary>
    public string TreeKey => $"place.{Key}.{Index}";

    /// <summary>Gets the id talk counts, trust and flags are kept under: below the speaker ids of the places.</summary>
    public int SpeakerId => PlaceRules.HandSpeakerId(Location.Id, Index);

    /// <summary>Gets the place they live in.</summary>
    public SpecialLocation Location => SpecialCatalog.Find(Key)!;

    /// <summary>Gets the key of the simulated person, saved when they die.</summary>
    public int NpcKey => NpcKeys.OfHand(Location.Id, Index);
}

/// <summary>Where one extra resident stands in one world.</summary>
/// <param name="Hand">The person.</param>
/// <param name="Position">Where they stand in the room of the place.</param>
public sealed record HandPlan(PlaceHand Hand, Vector2 Position);
