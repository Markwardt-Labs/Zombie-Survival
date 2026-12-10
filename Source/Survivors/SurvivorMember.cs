namespace Markwardt.ZombieSurvival;

/// <summary>A recruited survivor on the roster.</summary>
public sealed class SurvivorMember
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public SurvivorTrade Trade { get; set; }

    public string Personality { get; set; } = string.Empty;

    /// <summary>Gets or sets the look encoded with <see cref="SurvivorLook.Encode"/>.</summary>
    public string Look { get; set; } = string.Empty;

    public SurvivorRole Role { get; set; }

    /// <summary>Gets or sets the kind of specialist, or null for a regular survivor. A specialist has a fixed job and is not part of the capacity.</summary>
    public Specialist? Specialist { get; set; }

    /// <summary>Gets or sets the outpost building a survivor with the outpost role keeps, or minus one.</summary>
    public int Outpost { get; set; } = -1;

    /// <summary>Gets or sets the name of the player who leads the survivor while they have the party role.</summary>
    public string Leader { get; set; } = string.Empty;

    /// <summary>Gets or sets how many meals in a row the survivor went without.</summary>
    public int Missed { get; set; }

    /// <summary>Gets or sets whether the last missed meal was lost to foul water. It means nothing while <see cref="Missed"/> is zero.</summary>
    public bool Sick { get; set; }
}
