namespace Markwardt.ZombieSurvival;

/// <summary>Spreads a costly question of a crowd (can I walk straight there, which way round) over physics ticks: so many may ask in one tick and the rest keep their last answer and ask again in the next.</summary>
public sealed class CrowdBudget(int perTick, float maxWait)
{
    private int left = perTick;

    /// <summary>Gets how many questions one tick answers.</summary>
    public int PerTick { get; } = perTick;

    /// <summary>Gets the seconds after which a question is answered even with nothing left, so nobody waits for ever.</summary>
    public float MaxWait { get; } = maxWait;

    /// <summary>Starts the next tick with the whole allowance.</summary>
    public void NewTick()
        => left = PerTick;

    /// <summary>Returns whether a question may be answered now, for an asker that has been turned away for some seconds.</summary>
    public bool Grant(float waited)
    {
        if (left > 0)
        {
            left--;
            return true;
        }

        return waited >= MaxWait;
    }
}
