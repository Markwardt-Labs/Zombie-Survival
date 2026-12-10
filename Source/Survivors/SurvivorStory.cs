namespace Markwardt.ZombieSurvival;

/// <summary>The one thing a survivor carried out with them, which stands beside them in the world. Values are drawn by <see cref="BelongingArt"/>; add new ones at the end.</summary>
public enum Belonging
{
    Radio,
    Photograph,
    CookingPot,
    Toolbox,
    Drawing,
    Boots,
    Guitar,
    Birdcage,
    Suitcase,
    Knitting,
    Chessboard,
    ViolinCase,
    BikeWheel,
    SeedTray,
    RecipeTin,
    DoctorBag,
    Typewriter,
    Camera,
    Teapot,
    FishingRod,
    ButtonJar,
    SewingMachine,
    Telescope,
    Globe,
    RecordPlayer,
    PottedPlant,
    Books,
    MantelClock,
    DogBowl,
    ToyBear,
    LunchPail,
    Easel,
    MapRolls,
    Trophy,
    Lantern,
    Mailbag,
}

/// <summary>What a survivor busies their hands with beside their belonging, which decides the idle poses they take.</summary>
public enum SurvivorHabit
{
    /// <summary>The ordinary calm poses.</summary>
    None,

    /// <summary>Hammering and tinkering.</summary>
    Craft,

    /// <summary>Stirring a pot.</summary>
    Cook,

    /// <summary>Writing and sorting papers.</summary>
    Clerk,
}

/// <summary>Who a person was and what they miss: how they ended up here, the thing they carried out, the small favour they would be glad of and what they give back for it.</summary>
/// <param name="Id">The stable id, which the done flag of the favour is kept under.</param>
/// <param name="Thing">The belonging that stands beside them.</param>
/// <param name="Name">What the belonging is called in a sentence, such as radio.</param>
/// <param name="Habit">What they do with their hands.</param>
/// <param name="Past">How they ended up here.</param>
/// <param name="Memory">What they say about the belonging.</param>
/// <param name="Ask">What they would be glad of, ending the memory.</param>
/// <param name="Thanks">What they say when they get it.</param>
/// <param name="After">What they say about the belonging afterwards.</param>
/// <param name="Want">The item asked for.</param>
/// <param name="WantCount">How many are asked for.</param>
/// <param name="Gift">The item given back.</param>
/// <param name="GiftCount">How many are given back.</param>
/// <param name="Skill">The skill they teach a little of in return.</param>
/// <param name="Barks">Short lines they say to themselves while waiting.</param>
public sealed record SurvivorStory(string Id, Belonging Thing, string Name, SurvivorHabit Habit, string Past, string Memory, string Ask, string Thanks, string After, string Want, int WantCount, string Gift, int GiftCount, SkillKind Skill, string[] Barks)
{
    /// <summary>Gets what this person says about their old work, which differs between people of one trade.</summary>
    public string Work { get; init; } = string.Empty;

    /// <summary>Gets the flag that says the favour was done for a speaker.</summary>
    public static string DoneFlag(int speaker)
        => $"story.{speaker.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
}
