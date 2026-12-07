namespace Markwardt.ZombieSurvival;

/// <summary>Prints every frame longer than a limit while tracing startup, with the traced phases that ran inside it.</summary>
public sealed partial class StartupFrameWatch : Node
{
    /// <summary>The frame length in milliseconds above which a frame is reported: a frame of the 30 per second loading cap is 33.3 ms and is not slow.</summary>
    public static readonly double Limit = 34.0;

    private double last = StartupTrace.Now;

    private double worst;

    private int slow;

    private int frames;

    /// <summary>Gets the longest frame seen.</summary>
    public double Worst => worst;

    /// <summary>Gets the number of frames over the limit.</summary>
    public int Slow => slow;

    public override void _Process(double delta)
    {
        double now = StartupTrace.Now;
        double length = now - last;
        last = now;
        frames++;
        List<(string Name, double Milliseconds)> phases = StartupTrace.TakeRecent();
        worst = Math.Max(worst, length);
        if (length <= Limit)
        {
            return;
        }

        slow++;
        string inside = string.Join(", ", phases.OrderByDescending(p => p.Milliseconds).Take(4).Select(p => $"{p.Name} {p.Milliseconds:0}"));
        GD.Print($"TRACE {now,8:0} ms  SLOW FRAME #{frames} {length:0} ms  [{inside}]");
    }
}
