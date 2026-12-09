namespace Markwardt.ZombieSurvival;

/// <summary>Who a simulated person is and where they belong.</summary>
/// <param name="Key">The key of the person (<see cref="NpcKeys.Of"/>).</param>
/// <param name="Kind">The kind of person.</param>
/// <param name="Zone">The zone they stay in.</param>
/// <param name="Home">Their post, where they return to once the threat has passed.</param>
/// <param name="Profile">How they fight.</param>
/// <param name="Member">The roster id of a recruit, or minus one.</param>
/// <param name="Helpless">Whether the person lies hurt and can only be killed, never fight or run.</param>
/// <param name="Downs">Whether the person is knocked down for a while instead of dying, as a specialist is so that a campaign cannot lose one.</param>
public sealed record NpcSpec(int Key, NpcKind Kind, int Zone, Vector2 Home, NpcProfile Profile, int Member = -1, bool Helpless = false, bool Downs = false);
