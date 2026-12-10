namespace Markwardt.ZombieSurvival;

/// <summary>Writes the epilogue of the game from how it went. The same input always gives the same text.</summary>
public static class EpilogueBuilder
{
    /// <summary>The credits, as a plain list.</summary>
    public static IReadOnlyList<string> Credits { get; } =
    [
        "Zombie Survival",
        "Procedural art and sound, built with Godot",
        "Radio voice of Harbor Watch, tired but never off the air",
        "Thank you for playing",
    ];

    /// <summary>Builds the epilogue.</summary>
    public static Epilogue Build(EpilogueInput input)
    {
        List<string> lines =
        [
            Pick(input, 1, "The siren faded at dawn, and for the first time in a long while the city was quiet.", "The last horn rolled over the rooftops and died, and the morning came up gray and still.", "When the siren finally stopped, the whole city seemed to hold its breath."),
            "The last broadcast had called every zombie home, and home turned out to be the end of the road.",
            PlayersLine(input),
            DaysLine(input),
            CrewLine(input),
            SpecialistLine(input),
            CampsLine(input),
            OutpostLine(input),
            DefenseLine(input),
            DeathsLine(input),
            $"{input.Kills} of the dead were put down along the way.",
            DifficultyLine(input),
            TimeLine(input),
            "A few of them still wander the old streets, but the hordes are done.",
            Pick(input, 2, "Tomorrow there will be smoke from the chimneys and seeds in the beds.", "Tomorrow somebody will open a window just to feel the air.", "Tomorrow the children, if there are any, will be allowed to play outside."),
            "On the radio a tired voice said goodnight, and for once nobody answered with a scream.",
        ];
        return new Epilogue
        {
            Lines = lines,
            Survivors = SurvivorsLine(input),
            Stats = Stats(input),
            Achievements = $"Achievements unlocked: {input.Achievements}",
            Credits = Credits,
            Scene = MenuScenes.Ending(input),
            SceneSeed = input.Seed,
        };
    }

    /// <summary>Joins names with commas and an and: "A", "A and B", "A, B and C".</summary>
    public static string JoinNames(IReadOnlyList<string> names)
        => names.Count switch
        {
            0 => string.Empty,
            1 => names[0],
            _ => $"{string.Join(", ", names.Take(names.Count - 1))} and {names[^1]}",
        };

    /// <summary>Returns the play time as hours and minutes, such as "2 hours 5 minutes".</summary>
    public static string FormatTime(double seconds)
    {
        int minutes = (int)(seconds / 60.0);
        int hours = minutes / 60;
        minutes %= 60;
        string rest = $"{minutes} minute{(minutes == 1 ? string.Empty : "s")}";
        return hours == 0 ? rest : $"{hours} hour{(hours == 1 ? string.Empty : "s")} {rest}";
    }

    private static string Pick(EpilogueInput input, int salt, params string[] options)
        => options[(int)((uint)((input.Seed * 31) + (salt * 7919)) % (uint)options.Length)];

    private static string PlayersLine(EpilogueInput input)
        => input.Players.Count switch
        {
            0 => "Nobody was left to stand at the door, yet the door held.",
            1 => $"{input.Players[0]} stood at the door as the last of them fell.",
            2 => $"{input.Players[0]} and {input.Players[1]} stood shoulder to shoulder as the last of them fell.",
            _ => $"{input.Players[0]}, {input.Players[1]} and {input.Players.Count - 2} more stood together as the last of them fell.",
        };

    private static string DaysLine(EpilogueInput input)
        => input.Days switch
        {
            <= 0 => "It all happened before the first dawn, so fast that nobody believed it.",
            <= 3 => $"It took only {input.Days} night{(input.Days == 1 ? string.Empty : "s")}, which felt like a lifetime.",
            <= 12 => $"{input.Days} nights. That is how long the city took to turn.",
            _ => $"{input.Days} long nights, each one counted on a wall somewhere.",
        };

    private static string CrewLine(EpilogueInput input)
        => input.Survivors.Count switch
        {
            0 => "No one else came home with them, but the lamp was lit all the same.",
            <= 2 => "A small crew gathered at the base, but a crew all the same.",
            <= 6 => "A real household had formed around the base, with names and chores and arguments.",
            _ => "A whole town had gathered behind the walls, and it was loud with life.",
        };

    private static string SpecialistLine(EpilogueInput input)
        => input.Specialists.Count switch
        {
            0 => "No specialist ever answered the radio, so the hard work was done by hand.",
            >= 4 => "All four specialists answered the call, and every one of them was needed.",
            _ => "The specialists who answered the radio kept the machines and the labs alive.",
        };

    private static string CampsLine(EpilogueInput input)
    {
        if (input.CampsFreed <= 0)
        {
            return "The Ashen still held their ground, and Warden Voss never answered the quiet.";
        }

        return input.CampsFreed >= input.CampsTotal
            ? "Every camp of the Ashen was broken, and Warden Voss spoke no more on his band."
            : input.CampsFreed == 1 ? "One camp of the Ashen was broken, and the voice of Warden Voss grew thin." : $"{input.CampsFreed} camps of the Ashen were broken, and the voice of Warden Voss grew thin.";
    }

    private static string OutpostLine(EpilogueInput input)
        => input.Outposts >= 6
            ? "A string of outposts glowed from the harbor to the hill, each with a keeper at the window."
            : input.Outposts > 0
                ? "A few outposts stood as lamps in the dark, and every one of them was manned."
                : "There were no outposts at the end, only one stubborn base and the people in it.";

    private static string DefenseLine(EpilogueInput input)
        => input.Raids + input.Hordes == 0
            ? "Not one raid or horde was beaten off before the end. The beacon did the rest."
            : $"{input.Raids} raid{(input.Raids == 1 ? string.Empty : "s")} repelled and {input.Hordes} horde{(input.Hordes == 1 ? string.Empty : "s")} survived before the final night.";

    private static string DeathsLine(EpilogueInput input)
        => input.Deaths switch
        {
            0 => "Nobody fell. Not once, from the first night to the last.",
            1 => "One death marked the road, and it was not forgotten.",
            _ => $"{input.Deaths} deaths marked the road, and each time somebody got back up and fought on.",
        };

    private static string DifficultyLine(EpilogueInput input)
        => input.Difficulty switch
        {
            "Easy" => "It was kinder than it could have been, and nobody complained.",
            "Hard" => "It was harder than most would have dared.",
            "Nightmare" => "Nobody should have survived that. They did.",
            _ => "It was hard enough, and it was theirs.",
        };

    private static string TimeLine(EpilogueInput input)
        => $"They had given it {FormatTime(input.PlaySeconds)} of their lives, and they would keep the rest.";

    private static string SurvivorsLine(EpilogueInput input)
    {
        List<string> names = [.. input.Players, .. input.Survivors, .. input.Specialists];
        return $"They lived to see the morning: {JoinNames(names)}.";
    }

    private static List<(string Label, string Value)> Stats(EpilogueInput input)
        =>
        [
            ("Play time", FormatTime(input.PlaySeconds)),
            ("Days survived", input.Days.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Deaths", input.Deaths.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Zombies put down", input.Kills.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Survivors at the base", $"{input.Survivors.Count + input.Specialists.Count}"),
            ("Enemy camps freed", input.CampsFreed.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Districts visited", input.DistrictsVisited.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Raids repelled", input.Raids.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Difficulty", input.Difficulty),
        ];
}
