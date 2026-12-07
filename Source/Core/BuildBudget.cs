namespace Markwardt.ZombieSurvival;

/// <summary>A slice of time for work that is spread over frames: it starts when a frame begins and says whether there is time left for one more piece of work. The clock is a parameter so the rule can be tested.</summary>
public sealed class BuildBudget
{
    /// <summary>The milliseconds one frame may spend on spread out building before it leaves the rest for the next frame.</summary>
    public static readonly double FrameMilliseconds = 5.0;

    private readonly Func<double> clock;

    private double started;

    /// <summary>Creates a budget of a number of milliseconds measured by a clock that returns milliseconds.</summary>
    public BuildBudget(double milliseconds, Func<double>? clock = null)
    {
        Milliseconds = milliseconds;
        this.clock = clock ?? (() => System.Diagnostics.Stopwatch.GetTimestamp() * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
        Begin();
    }

    /// <summary>Gets the length of the slice in milliseconds.</summary>
    public double Milliseconds { get; }

    /// <summary>Gets the milliseconds used since <see cref="Begin"/>.</summary>
    public double Used => clock() - started;

    /// <summary>Gets whether there is time left for one more piece of work.</summary>
    public bool HasTime => Used < Milliseconds;

    /// <summary>Starts the slice now.</summary>
    public void Begin()
        => started = clock();
}
