namespace Markwardt.ZombieSurvival;

/// <summary>What a hint looks at: how long the player has played, whether it is night, whether they carry a weapon and the counters of the game.</summary>
public sealed record HintContext(double PlayMinutes, bool Night, bool HasWeapon, IReadOnlyDictionary<PlayStat, int> Stats)
{
    /// <summary>Returns a counter of the game, zero when it is not known.</summary>
    public int Get(PlayStat stat)
        => Stats.GetValueOrDefault(stat);
}
