namespace Markwardt.ZombieSurvival;

/// <summary>Records how long frames take, for automated runs that measure hitches.</summary>
public sealed partial class FrameProbe : Node
{
    private readonly List<double> frames = [];

    private bool counting;

    /// <summary>Gets the longest frame since the last reset, in milliseconds.</summary>
    public double MaxMilliseconds => frames.Count == 0 ? 0 : frames.Max() * 1000.0;

    /// <summary>Counts the frames longer than a limit in milliseconds.</summary>
    public int Over(double milliseconds)
        => frames.Count(f => f * 1000.0 > milliseconds);

    /// <summary>Gets the number of frames seen.</summary>
    public int Count => frames.Count;

    /// <summary>Forgets what was seen and starts counting again.</summary>
    public void Reset()
    {
        frames.Clear();
        counting = true;
    }

    public override void _Process(double delta)
    {
        if (counting)
        {
            frames.Add(delta);
        }
    }
}
