namespace Markwardt.ZombieSurvival;

/// <summary>How far a job on a worker thread has got, readable from the main thread while the worker writes it.</summary>
public sealed class LoadProgress
{
    private float fraction;

    /// <summary>Gets the fraction done, from 0 to 1.</summary>
    public float Fraction => Volatile.Read(ref fraction);

    /// <summary>Gets or sets whether the job runs on the art pool and ends early, as canceled, when the pool stops: every report is a place where it can.</summary>
    public bool Cooperative { get; init; }

    /// <summary>Records how far the job is; it never goes back.</summary>
    public void Report(float value)
    {
        if (Cooperative)
        {
            WorkerPool.Art.Check();
        }

        float clamped = Math.Clamp(value, 0f, 1f);
        if (clamped > Fraction)
        {
            Volatile.Write(ref fraction, clamped);
        }
    }
}
