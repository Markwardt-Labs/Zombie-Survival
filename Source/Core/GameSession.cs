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

    public int Shirt { get; init; }

    public int Hair { get; init; }
}
