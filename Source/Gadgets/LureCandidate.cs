namespace Markwardt.ZombieSurvival;

/// <summary>What a lure needs to know about a zombie to decide whether it is drawn in.</summary>
public readonly record struct LureCandidate(Vector2 Position, ZombieState State, bool Elite, ZombieKind Kind);
