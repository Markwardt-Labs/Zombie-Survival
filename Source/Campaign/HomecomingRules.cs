namespace Markwardt.ZombieSurvival;

/// <summary>What a returned family sets out on the front of their building.</summary>
public enum HomecomingPiece : byte
{
    /// <summary>A bedsheet banner hung from a window, painted with a house and a sun.</summary>
    Banner,

    /// <summary>A half barrel of flowers by the door.</summary>
    FlowerTub,

    /// <summary>A young tree planted in a drum.</summary>
    Sapling,

    /// <summary>A handcart still loaded with a mattress, a chair and pans.</summary>
    MovingCart,

    /// <summary>A small table by the door with cups and a loaf.</summary>
    Table,

    /// <summary>A bicycle leaning against the wall.</summary>
    Bicycle,

    /// <summary>A ring of greens and ribbon on the door.</summary>
    Wreath,

    /// <summary>Children's chalk drawings on the wall by the door.</summary>
    Drawings,
}

/// <summary>Pure rules of how the city fills again after the beacon is won: how far along it is, which buildings have people home, what they set out and what they do outside. Everything is derived from the seed, the day of the win and the day, so every machine draws the same.</summary>
public static class HomecomingRules
{
    /// <summary>The last stage: most houses are lived in.</summary>
    public static readonly int LastStage = 4;

    /// <summary>The hour people come out of doors.</summary>
    public static readonly float OutHour = 7f;

    /// <summary>The hour people go back in.</summary>
    public static readonly float InHour = 19.5f;

    /// <summary>How close the dead come before someone outside slips indoors.</summary>
    public static readonly float DangerRange = 240f;

    /// <summary>The seconds one thing is done before the next.</summary>
    public static readonly float PoseSeconds = 24f;

    private static readonly int[] shares = [0, 0, 30, 55, 75];

    private static readonly NpcIdlePose[] poses =
    [
        NpcIdlePose.Hammer, NpcIdlePose.Mend, NpcIdlePose.LookOut, NpcIdlePose.Lean, NpcIdlePose.Pace, NpcIdlePose.Stretch, NpcIdlePose.Stir, NpcIdlePose.Write, NpcIdlePose.Eat,
    ];

    /// <summary>Returns how far the homecoming is: zero before the win, one on the day of it (the streets are hung with bunting), two from the next day, three from the third and four from the seventh. A won game whose day of the win is not known yet counts as the day itself.</summary>
    public static int Stage(bool won, int day, int wonDay)
    {
        if (!won)
        {
            return 0;
        }

        int since = wonDay <= 0 ? 0 : Math.Max(0, day - wonDay);
        return since >= 7 ? 4 : since >= 3 ? 3 : since >= 1 ? 2 : 1;
    }

    /// <summary>Returns whether people have come home to a building at a stage. A house that is lived in at one stage stays so at the later ones.</summary>
    public static bool Home(int seed, int building, int stage)
        => stage > 0 && Roll(seed, building, 1) < shares[Math.Clamp(stage, 0, LastStage)];

    /// <summary>Returns whether bunting hangs across a front: on many in the first days of the win, on a few later.</summary>
    public static bool Bunting(int seed, int building, int stage)
        => stage > 0 && Roll(seed, building, 2) < (stage <= 2 ? 55 : 20);

    /// <summary>Returns what a lived-in front carries: two things, a third in a house that has been home for a while.</summary>
    public static IReadOnlyList<HomecomingPiece> Pieces(int seed, int building, int stage)
    {
        if (!Home(seed, building, stage))
        {
            return [];
        }

        SeededRandom random = SeededRandom.From(seed, 9021, building);
        List<HomecomingPiece> all = [.. Enum.GetValues<HomecomingPiece>()];
        List<HomecomingPiece> chosen = [];
        // Moving in comes first: a cart stands at a door only while the house is newly taken.
        int count = stage >= 3 ? 3 : 2;
        while (chosen.Count < count && all.Count > 0)
        {
            HomecomingPiece piece = all[random.Int(0, all.Count)];
            all.Remove(piece);
            if (piece == HomecomingPiece.MovingCart && stage > 3)
            {
                continue;
            }

            chosen.Add(piece);
        }

        return chosen;
    }

    /// <summary>Returns how many windows of a lived-in building have been mended and hung with curtains at a stage: more as the family settles.</summary>
    public static int Windows(int seed, int building, int stage)
        => !Home(seed, building, stage) ? 0 : stage <= 2 ? 3 : stage == 3 ? 6 : 12;

    /// <summary>Returns whether somebody of a lived-in building works outside it by day.</summary>
    public static bool Outdoors(int seed, int building, int stage)
        => Home(seed, building, stage) && Roll(seed, building, 3) < 45;

    /// <summary>Returns whether people are out at an hour.</summary>
    public static bool Daytime(float hour)
        => hour >= OutHour && hour < InHour;

    /// <summary>Returns what the person of a building does at a time, a new thing every <see cref="PoseSeconds"/>.</summary>
    public static NpcIdlePose PoseAt(int seed, int building, double seconds)
    {
        int slot = (int)Math.Floor((seconds + (Roll(seed, building, 4) * 0.37)) / PoseSeconds);
        return poses[(int)(((uint)Roll(seed, building, 5) + (uint)slot * 7u) % (uint)poses.Length)];
    }

    private static int Roll(int seed, int building, int salt)
        => SeededRandom.From(seed, 9020 + (salt * 7), building).Int(0, 100);
}
