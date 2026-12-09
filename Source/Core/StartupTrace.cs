namespace Markwardt.ZombieSurvival;

/// <summary>Names how long the phases of startup take and which of them made a slow frame. It does nothing unless the command line has <c>--trace-startup</c> or <c>--auto</c>, so a normal run pays only a flag check.</summary>
public static class StartupTrace
{
    /// <summary>The scopes shorter than this many milliseconds are only counted in the totals, not printed on their own; <c>--trace-floor=N</c> changes it.</summary>
    public static double PrintFloor { get; private set; } = 15.0;

    private static readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();

    private static readonly object gate = new();

    private static readonly List<(string Name, double Milliseconds)> recent = [];

    private static readonly Dictionary<string, (double Total, int Count, double Worst)> totals = [];

    [ThreadStatic]
    private static int depth;

    /// <summary>Gets whether phases are being timed.</summary>
    public static bool Enabled { get; private set; }

    /// <summary>Gets the milliseconds since the trace clock started.</summary>
    public static double Now => clock.Elapsed.TotalMilliseconds;

    /// <summary>Turns tracing on when the arguments ask for it.</summary>
    public static void Configure(IEnumerable<string> arguments)
    {
        string[] list = [.. arguments];
        Enabled = list.Any(a => a == "--trace-startup" || a.StartsWith("--auto", StringComparison.Ordinal));
        string? floor = list.FirstOrDefault(a => a.StartsWith("--trace-floor=", StringComparison.Ordinal));
        if (floor != null && double.TryParse(floor["--trace-floor=".Length..], System.Globalization.CultureInfo.InvariantCulture, out double value))
        {
            PrintFloor = value;
        }
    }

    /// <summary>Starts timing a phase until the returned scope is disposed.</summary>
    public static Scope Begin(string name)
    {
        if (!Enabled)
        {
            return default;
        }

        depth++;
        return new Scope(name, Now, depth);
    }

    /// <summary>Prints a line for a point in time, such as the first playable frame.</summary>
    public static void Mark(string name)
    {
        if (Enabled)
        {
            GD.Print($"TRACE {Now,8:0} ms  ## {name}");
        }
    }

    /// <summary>Prints the totals of every phase, longest first.</summary>
    public static void Report()
    {
        if (!Enabled)
        {
            return;
        }

        lock (gate)
        {
            foreach ((string name, (double total, int count, double worst)) in totals.OrderByDescending(t => t.Value.Total).Take(40))
            {
                GD.Print($"TRACE total {total,8:0.0} ms  x{count,-4} worst {worst,7:0.0} ms  {name}");
            }
        }
    }

    /// <summary>Returns the totals of every phase since the last call and starts them again, for comparing what a stretch of frames spent its time on.</summary>
    public static List<(string Name, double Total, int Count, double Worst)> TakeTotals()
    {
        lock (gate)
        {
            List<(string, double, int, double)> copy = [.. totals.Select(t => (t.Key, t.Value.Total, t.Value.Count, t.Value.Worst))];
            totals.Clear();
            return copy;
        }
    }

    /// <summary>Takes the phases that ended since the last call, for naming what made a frame slow.</summary>
    public static List<(string Name, double Milliseconds)> TakeRecent()
    {
        lock (gate)
        {
            List<(string, double)> copy = [.. recent];
            recent.Clear();
            return copy;
        }
    }

    private static void End(string name, double start, int level)
    {
        double elapsed = Now - start;
        depth = level - 1;
        lock (gate)
        {
            totals.TryGetValue(name, out (double Total, int Count, double Worst) entry);
            totals[name] = (entry.Total + elapsed, entry.Count + 1, Math.Max(entry.Worst, elapsed));
            if (level == 1 || elapsed >= PrintFloor)
            {
                recent.Add((name, elapsed));
            }
        }

        if (elapsed >= PrintFloor)
        {
            GD.Print($"TRACE {Now,8:0} ms  {new string(' ', (level - 1) * 2)}{name} {elapsed:0.0} ms");
        }
    }

    /// <summary>One running phase; disposing it records the time.</summary>
    public readonly struct Scope(string name, double start, int level) : IDisposable
    {
        /// <summary>Records the phase.</summary>
        public void Dispose()
        {
            if (name != null)
            {
                End(name, start, level);
            }
        }
    }
}
