namespace Markwardt.ZombieSurvival;

/// <summary>Decides which radio broadcast goes out next and how long it takes to read.</summary>
public static class StoryPlan
{
    /// <summary>The seconds that must pass between two broadcasts.</summary>
    public static readonly double MinGap = 180.0;

    /// <summary>The seconds the first broadcast after loading a game waits at most, so a reload does not stall the story for the full gap.</summary>
    public static readonly double LoadDelay = 45.0;

    /// <summary>The seconds before the first line, for the tuning sound.</summary>
    public static readonly float LeadIn = 1.2f;

    /// <summary>The seconds the subtitles stay after the last line.</summary>
    public static readonly float Linger = 4f;

    /// <summary>Returns the next broadcast to send, or null. Nothing is sent before a base is picked. The first beat in catalog order whose condition holds wins, and only an urgent one skips the gap.</summary>
    public static StoryBeat? Next(IReadOnlySet<string> done, StorySnapshot snapshot, double now, double lastAt)
    {
        if (!snapshot.BaseSet)
        {
            return null;
        }

        bool gapPassed = now - lastAt >= MinGap;
        foreach (StoryBeat beat in StoryCatalog.All)
        {
            if (!done.Contains(beat.Id) && !SignedOff(beat, done, snapshot) && beat.When(snapshot) && (gapPassed || beat.Urgent))
            {
                return beat;
            }
        }

        return null;
    }

    // Once Harbor Watch has closed the band after the win, only its one late word still goes out in its name.
    private static bool SignedOff(StoryBeat beat, IReadOnlySet<string> done, StorySnapshot snapshot)
        => snapshot.FinalWon && done.Contains("final_won") && beat.Speaker == StoryCatalog.Station && beat.Id != "after_band_last";

    /// <summary>Returns the seconds a line stays on its own before the next one shows, longer for longer lines.</summary>
    public static float LineSeconds(string line)
        => Math.Clamp(1.6f + (line.Length * 0.045f), 2.6f, 6f);

    /// <summary>Returns the seconds from the start of a broadcast to the moment its last line has been read and the subtitles have gone.</summary>
    public static float TotalSeconds(StoryBeat beat)
        => LeadIn + beat.Lines.Sum(LineSeconds) + Linger;

    /// <summary>Returns the second a line appears at, counted from the start of the broadcast.</summary>
    public static float LineStart(StoryBeat beat, int index)
        => LeadIn + beat.Lines.Take(index).Sum(LineSeconds);
}
