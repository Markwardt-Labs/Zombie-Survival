namespace Markwardt.ZombieSurvival;

/// <summary>How serious a status is, which picks its color.</summary>
public enum StatusSeverity
{
    Good,
    Warning,
    Serious,
}

/// <summary>One status of the survivor with a plain description.</summary>
public sealed record StatusLine(string Name, string Text, StatusSeverity Severity, string Icon = "");

/// <summary>Pure text and numbers of the character page.</summary>
public static class CharacterModel
{
    /// <summary>Returns the statuses the survivor has, with what each does, or a single healthy line when there is none.</summary>
    public static IReadOnlyList<StatusLine> Statuses(bool sick, float sickLeft, float healthFraction, SurvivalSigns signs = SurvivalSigns.None)
    {
        List<StatusLine> lines = [];
        if (sick)
        {
            lines.Add(new StatusLine("Sick", $"Slower walking, half healing and slower stamina for {Math.Ceiling(sickLeft):0} more seconds. It passes with time, or sooner with a cure such as antiseptic, a medkit or antibiotics.", StatusSeverity.Warning, "sick"));
        }

        if (healthFraction < 0.25f)
        {
            lines.Add(new StatusLine("Badly hurt", "Blood fills the edge of your sight. Use a bandage or a medkit and find cover.", StatusSeverity.Serious, "badlyhurt"));
        }
        else if (healthFraction < 0.6f)
        {
            lines.Add(new StatusLine("Wounded", "Not in danger yet, but another bad fight could be the last.", StatusSeverity.Warning, "wounded"));
        }

        if (lines.Count == 0 && signs == SurvivalSigns.None)
        {
            lines.Add(new StatusLine("In good shape", "No wounds and no illness.", StatusSeverity.Good, "healthy"));
        }

        return lines;
    }

    /// <summary>Returns what the body lacks or suffers from, each with what it costs and what helps, the ailments first. Only the worst of a pair shows.</summary>
    public static IReadOnlyList<StatusLine> Needs(SurvivalState body)
    {
        SurvivalSigns signs = body.Signs;
        List<StatusLine> lines = [];
        void Add(string name, string text, StatusSeverity severity, string icon)
            => lines.Add(new StatusLine(name, text, severity, icon));

        if (signs.HasFlag(SurvivalSigns.Fever))
        {
            Add("Fever", $"A bad chill. Breath comes back slowly and you thirst more for {Math.Ceiling(body.FeverLeft):0} more seconds. Fever brew, willow bark tea, chicken soup, aspirin or antibiotics break it, and rest by a fire shortens it.", StatusSeverity.Serious, "fever");
        }

        if (signs.HasFlag(SurvivalSigns.Festering))
        {
            Add("Festering wound", $"An open cut has turned bad. It drains your health slowly for {Math.Ceiling(body.FesterLeft):0} more seconds. Antiseptic, iodine, a salve, honey or a medkit cleans it.", StatusSeverity.Serious, "festering");
        }

        if (signs.HasFlag(SurvivalSigns.Starving))
        {
            Add("Starving", "Nothing in your stomach. Health wastes away and breath comes back slowly. Eat.", StatusSeverity.Serious, "hungry");
        }
        else if (signs.HasFlag(SurvivalSigns.Hungry))
        {
            Add("Hungry", "Breath comes back a little slower. Eat something.", StatusSeverity.Warning, "hungry");
        }

        if (signs.HasFlag(SurvivalSigns.Parched))
        {
            Add("Parched", "You are dried out. Health wastes away and you walk slower. Drink.", StatusSeverity.Serious, "thirsty");
        }
        else if (signs.HasFlag(SurvivalSigns.Thirsty))
        {
            Add("Thirsty", "Breath comes back slower. Drink something.", StatusSeverity.Warning, "thirsty");
        }

        if (signs.HasFlag(SurvivalSigns.Exhausted))
        {
            Add("Exhausted", "You can hardly stand. Sleep in a safe bed, on a cot or a bedroll, or sit by a fire.", StatusSeverity.Serious, "tired");
        }
        else if (signs.HasFlag(SurvivalSigns.Tired))
        {
            Add("Tired", "Breath comes back slower. Rest soon, or have something that keeps you up.", StatusSeverity.Warning, "tired");
        }

        if (signs.HasFlag(SurvivalSigns.Freezing))
        {
            Add("Freezing", "The cold slows you and a fever is coming on. Get to a fire or indoors and put something warm on.", StatusSeverity.Serious, "cold");
        }
        else if (signs.HasFlag(SurvivalSigns.Cold))
        {
            Add("Cold", "Breath comes back slower. Warm clothes, a hot meal, a fire or a roof help.", StatusSeverity.Warning, "cold");
        }

        if (signs.HasFlag(SurvivalSigns.Overheating))
        {
            Add("Overheating", "The heat drains you and your water with it. Get into the shade, take off heavy plate and drink.", StatusSeverity.Serious, "hot");
        }
        else if (signs.HasFlag(SurvivalSigns.Hot))
        {
            Add("Hot", "You thirst faster. A sun hat, a canteen or a roof help.", StatusSeverity.Warning, "hot");
        }

        if (signs.HasFlag(SurvivalSigns.Wet))
        {
            Add("Soaked", "Wet clothes let the cold in. They dry indoors and quickly by a fire.", StatusSeverity.Warning, "wet");
        }

        return lines;
    }

    /// <summary>Returns a word for a body temperature, from freezing to overheating.</summary>
    public static string WarmthWord(float temperature)
        => temperature <= SurvivalRules.FreezingAt ? "Freezing" : temperature <= SurvivalRules.ColdAt ? "Cold" : temperature >= SurvivalRules.OverheatingAt ? "Overheating" : temperature >= SurvivalRules.HotAt ? "Hot" : "Comfortable";

    /// <summary>Returns the short conditions that are on, each with its own icon and what it does, bleeding first. Nothing is listed for a condition that is not on, so the page tells nothing the player has not met.</summary>
    public static IReadOnlyList<StatusLine> Conditions(VitalState vitals)
    {
        List<StatusLine> lines = [];
        foreach (VitalKind kind in new[] { VitalKind.Bleeding, VitalKind.Mending, VitalKind.Clotted, VitalKind.Rested, VitalKind.Warm, VitalKind.Steady, VitalKind.Numb, VitalKind.Jittery, VitalKind.Drowsy })
        {
            if (!vitals.Has(kind))
            {
                continue;
            }

            string seconds = $"{Math.Ceiling(vitals.Left(kind)):0}";
            (string name, string text, StatusSeverity severity) = kind switch
            {
                VitalKind.Bleeding => ("Bleeding", $"You lose blood for {seconds} more seconds. A bandage stops it.", StatusSeverity.Serious),
                VitalKind.Mending => ("Mending", $"Health comes back slowly for {seconds} more seconds.", StatusSeverity.Good),
                VitalKind.Clotted => ("Clotted", $"The wound has closed and will not bleed again for {seconds} seconds.", StatusSeverity.Good),
                VitalKind.Rested => ("Rested", $"Breath comes back faster for {seconds} more seconds.", StatusSeverity.Good),
                VitalKind.Warm => ("Warm", $"The cold bites less for {seconds} more seconds.", StatusSeverity.Good),
                VitalKind.Steady => ("Steady", $"Hits hurt a little less for {seconds} more seconds.", StatusSeverity.Good),
                VitalKind.Numb => ("Numb", $"Pain is dulled and hits hurt less for {seconds} more seconds.", StatusSeverity.Good),
                VitalKind.Jittery => ("Jittery", $"Breath comes back faster for {seconds} more seconds, then a crash follows.", StatusSeverity.Warning),
                _ => ("Drowsy", $"Breath comes back slower for {seconds} more seconds.", StatusSeverity.Warning),
            };
            lines.Add(new StatusLine(name, text, severity, kind.ToString().ToLowerInvariant()));
        }

        return lines;
    }

    /// <summary>Returns a word for how healthy a share of full health is.</summary>
    public static string HealthWord(float fraction)
        => fraction >= 0.9f ? "Healthy" : fraction >= 0.6f ? "Bruised" : fraction >= 0.25f ? "Wounded" : "Critical";

    /// <summary>Returns how many of a number of bar segments are lit for a share of the whole; any amount above zero lights at least one.</summary>
    public static int Segments(float fraction, int total)
        => fraction <= 0f ? 0 : Math.Clamp((int)Math.Ceiling(Math.Clamp(fraction, 0f, 1f) * total - 0.0001f), 1, total);

    /// <summary>Returns the appearance summary line, such as "Female, long hair".</summary>
    public static string LookSummary(SurvivorLook look)
        => $"{(look.Female ? "Female" : "Male")}, {SurvivorLook.HairStyleNames[look.HairStyle].ToLowerInvariant()} hair{(SurvivorLook.HatIndex(look) > 0 ? $", {SurvivorLook.HatChoices[SurvivorLook.HatIndex(look)].Name.ToLowerInvariant()}" : string.Empty)}";
}
