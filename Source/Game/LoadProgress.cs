namespace Markwardt.ZombieSurvival;

/// <summary>How far a job on a worker thread has got, readable from the main thread while the worker writes it.</summary>
public sealed class LoadProgress
{
    private float fraction;

    /// <summary>Gets the fraction done, from 0 to 1.</summary>
    public float Fraction => Volatile.Read(ref fraction);

    /// <summary>Records how far the job is; it never goes back.</summary>
    public void Report(float value)
    {
        float clamped = Math.Clamp(value, 0f, 1f);
        if (clamped > Fraction)
        {
            Volatile.Write(ref fraction, clamped);
        }
    }
}
