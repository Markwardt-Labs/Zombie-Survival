namespace Markwardt.ZombieSurvival;

/// <summary>What the menu hands to the game when it starts.</summary>
public sealed class GameSession
{
    public SessionMode Mode { get; init; } = SessionMode.Host;

    public string PlayerName { get; init; } = "Survivor";

    public int Seed { get; init; }

    public bool OpenToNetwork { get; init; }

    public int Port { get; init; } = 7777;

    public string Address { get; init; } = "127.0.0.1";

    public SaveData? Save { get; init; }

    public string SlotName { get; init; } = string.Empty;

    /// <summary>Gets the difficulty chosen for a new game; a loaded game keeps the one in its save.</summary>
    public DifficultyLevel Difficulty { get; init; } = DifficultyLevel.Normal;

    public SurvivorLook Look { get; init; } = new();

    /// <summary>Gets the hour to start at instead of the default, used by automated runs.</summary>
    public float? StartHour { get; init; }
}
