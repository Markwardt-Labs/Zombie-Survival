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
    public static IReadOnlyList<StatusLine> Statuses(bool sick, float sickLeft, float healthFraction)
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

        if (lines.Count == 0)
        {
            lines.Add(new StatusLine("In good shape", "No wounds and no illness.", StatusSeverity.Good, "healthy"));
        }

        return lines;
    }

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
