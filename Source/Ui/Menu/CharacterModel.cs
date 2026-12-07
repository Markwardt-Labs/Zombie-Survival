namespace Markwardt.ZombieSurvival;

/// <summary>How serious a status is, which picks its color.</summary>
public enum StatusSeverity
{
    Good,
    Warning,
    Serious,
}

/// <summary>One status of the survivor with a plain description.</summary>
public sealed record StatusLine(string Name, string Text, StatusSeverity Severity);

/// <summary>Pure text and numbers of the character page.</summary>
public static class CharacterModel
{
    /// <summary>Returns the statuses the survivor has, with what each does, or a single healthy line when there is none.</summary>
    public static IReadOnlyList<StatusLine> Statuses(bool infected, bool sick, float sickLeft, float healthFraction)
    {
        List<StatusLine> lines = [];
        if (infected)
        {
            lines.Add(new StatusLine("Infected", "Health drains slowly and stamina comes back 40 percent slower. Antiseptic, a medkit or antibiotics cure it.", StatusSeverity.Serious));
        }

        if (sick)
        {
            lines.Add(new StatusLine("Sick", $"Slower walking, half healing and slower stamina for {Math.Ceiling(sickLeft):0} more seconds. It passes with time.", StatusSeverity.Warning));
        }

        if (healthFraction < 0.25f)
        {
            lines.Add(new StatusLine("Badly hurt", "Blood fills the edge of your sight. Use a bandage or a medkit and find cover.", StatusSeverity.Serious));
        }
        else if (healthFraction < 0.6f)
        {
            lines.Add(new StatusLine("Wounded", "Not in danger yet, but another bad fight could be the last.", StatusSeverity.Warning));
        }

        if (lines.Count == 0)
        {
            lines.Add(new StatusLine("In good shape", "No wounds and no illness.", StatusSeverity.Good));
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
        => $"{(look.Female ? "Female" : "Male")}, {SurvivorLook.HairStyleNames[look.HairStyle].ToLowerInvariant()} hair{(look.Headwear > 0 ? $", {SurvivorLook.HeadwearNames[look.Headwear].ToLowerInvariant()}" : string.Empty)}";
}
