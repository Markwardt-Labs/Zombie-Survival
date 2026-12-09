namespace Markwardt.ZombieSurvival;

/// <summary>One chalk stroke of a tally, in the pixels of the slate: a short upright or the slanted stroke that closes a group of five.</summary>
/// <param name="X0">The start x.</param>
/// <param name="Y0">The start y.</param>
/// <param name="X1">The end x.</param>
/// <param name="Y1">The end y.</param>
public readonly record struct TallyStroke(int X0, int Y0, int X1, int Y1);

/// <summary>Pure rules for the diegetic readouts of the base: the chalk tally of days and kills on the slate, the pinned notes on the cork board and the look of the workbench as the stations around it are built. Cosmetic only.</summary>
public static class BaseTally
{
    /// <summary>The marks in one group: four upright strokes and a slanted one across them.</summary>
    public static readonly int GroupSize = 5;

    /// <summary>The groups in one row of the slate.</summary>
    public static readonly int GroupsPerRow = 6;

    /// <summary>The rows each tally has on the slate.</summary>
    public static readonly int Rows = 2;

    /// <summary>The most marks a tally shows, after which the slate is full.</summary>
    public static int Capacity => GroupSize * GroupsPerRow * Rows;

    /// <summary>The kills one chalk mark stands for.</summary>
    public static readonly int KillsPerMark = 10;

    /// <summary>The most notes pinned on the cork board.</summary>
    public static readonly int MaxPins = 12;

    /// <summary>The pixels between the left edges of two groups.</summary>
    public static readonly int GroupStep = 9;

    /// <summary>The height of a mark in pixels.</summary>
    public static readonly int MarkHeight = 6;

    /// <summary>The pixels between the rows of one tally.</summary>
    public static readonly int RowStep = 8;

    /// <summary>Returns the marks for the days survived: one a day, none on the first day.</summary>
    public static int DayMarks(int day)
        => Math.Clamp(day - 1, 0, Capacity);

    /// <summary>Returns the marks for kills: one for every ten.</summary>
    public static int KillMarks(int kills)
        => Math.Clamp(Math.Max(0, kills) / KillsPerMark, 0, Capacity);

    /// <summary>Returns how many notes are pinned for the number of different notes read.</summary>
    public static int Pins(int notesRead)
        => Math.Clamp(notesRead, 0, MaxPins);

    /// <summary>Returns the strokes of a tally of some marks, with its top left corner at the origin: groups of five in rows.</summary>
    public static IReadOnlyList<TallyStroke> Strokes(int marks, int originX, int originY)
    {
        List<TallyStroke> strokes = [];
        int count = Math.Clamp(marks, 0, Capacity);
        for (int mark = 0; mark < count; mark++)
        {
            int group = mark / GroupSize;
            int inGroup = mark % GroupSize;
            int x = originX + ((group % GroupsPerRow) * GroupStep);
            int y = originY + ((group / GroupsPerRow) * RowStep);
            if (inGroup < GroupSize - 1)
            {
                int stroke = x + (inGroup * 2);
                strokes.Add(new TallyStroke(stroke, y, stroke, y + MarkHeight - 1));
            }
            else
            {
                strokes.Add(new TallyStroke(x - 1, y + MarkHeight - 2, x + 7, y + 1));
            }
        }

        return strokes;
    }

    /// <summary>Returns the top left corner of pinned note <paramref name="index"/> on the board of a size: four columns of three, each a little off true so they look hung by hand.</summary>
    public static (int X, int Y, int Tilt) PinSlot(int index, int seed)
    {
        int column = index % 4;
        int row = index / 4;
        int jitterX = (int)(((uint)(seed + (index * 7919)) * 2654435761u >> 28) % 3);
        int jitterY = (int)(((uint)(seed + (index * 104729)) * 2246822519u >> 28) % 3);
        return (4 + (column * 9) + jitterX, 4 + (row * 8) + jitterY, (index * 5) % 3);
    }

    /// <summary>Returns the look of the workbench from the stations built around it: 0 a plain bench, 1 with a vise once the shop has a forge, loom, armory or another bench, 2 with a vise, an anvil and plans on the wall once the foundry or heavy armory stands.</summary>
    public static int BenchTier(IEnumerable<string> projects)
    {
        HashSet<string> built = [.. projects];
        if (built.Contains(BaseProjects.HeavyArmory) || built.Contains(BaseProjects.Foundry))
        {
            return 2;
        }

        string[] second = [BaseProjects.Forge, BaseProjects.Loom, BaseProjects.Armory, BaseProjects.WhetstoneBench, BaseProjects.TrapShed, BaseProjects.RepairRack, BaseProjects.ToolWall];
        return second.Any(built.Contains) ? 1 : 0;
    }

    /// <summary>The day from which the stations of the base look used: soot, stains and a second layer of clutter.</summary>
    public static readonly int WornDay = 8;

    /// <summary>The day from which the stations of the base look old and heavily used.</summary>
    public static readonly int OldDay = 25;

    /// <summary>Returns how used the stations of the base look on a day: 0 new, 1 worn from day 8 and 2 old from day 25.</summary>
    public static int Wear(int day)
        => day >= OldDay ? 2 : day >= WornDay ? 1 : 0;

    /// <summary>Returns the look of the generator from the power users built around it: 0 alone, 1 with a cable coil and a spare can once two users hang on it, 2 with a solar panel on top once five do.</summary>
    public static int PowerTier(IEnumerable<string> projects)
    {
        int users = projects.Count(p => p != BaseProjects.Generator && ProjectStage.NeedsPower(p));
        return users >= 5 ? 2 : users >= 2 ? 1 : 0;
    }
}
