namespace Markwardt.ZombieSurvival;

/// <summary>What every machine knows of a person who is fighting, running or dead: the host simulates it (<see cref="NpcBody"/>), the others receive it in snapshots. A person who is calm at their post has no state and their figure acts by itself.</summary>
public class NpcState
{
    /// <summary>Gets the key of the person.</summary>
    public int Key { get; set; }

    public int Zone { get; set; }

    public Vector2 Position { get; set; }

    public AnimClip Clip { get; set; } = AnimClip.Idle;

    public bool FacingRight { get; set; } = true;

    /// <summary>Gets or sets a number that changes with every swing and every blow, so a figure plays the clip again.</summary>
    public byte Serial { get; set; }

    /// <summary>Gets or sets the health as a share of the most.</summary>
    public float HealthFraction { get; set; } = 1f;

    /// <summary>Gets or sets whether the person is away from their post or in a fight, so the figure follows this state instead of idling.</summary>
    public bool Engaged { get; set; }

    /// <summary>Gets or sets whether the person lies knocked down and will get up again.</summary>
    public bool Down { get; set; }

    /// <summary>Gets or sets the seconds a knocked down person has lain.</summary>
    public float DownFor { get; set; }

    /// <summary>Gets or sets whether the person is dead; the body lies.</summary>
    public bool Dead { get; set; }
}
