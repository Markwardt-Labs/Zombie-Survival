namespace Markwardt.ZombieSurvival;

/// <summary>How much a chasing zombie doubts the chase. Losing sight, distance, new places and barricaded doors raise it, being close lowers it, and a zombie gives up when it passes a limit that stronger zombies set higher.</summary>
public sealed class PursuitMeter
{
    /// <summary>Doubt per second without line of sight.</summary>
    public static readonly float UnseenRate = 0.02f;

    /// <summary>Doubt per second while the target is too far to notice.</summary>
    public static readonly float FarRate = 0.015f;

    /// <summary>Doubt gained the first time the chase enters a zone it has not been in.</summary>
    public static readonly float NewZoneDoubt = 0.12f;

    /// <summary>Doubt per second regained while the target is close.</summary>
    public static readonly float CloseRelief = 0.4f;

    /// <summary>Doubt per second lost while the chase goes well but the target is not close.</summary>
    public static readonly float SteadyRelief = 0.05f;

    /// <summary>Doubt that makes a zombie of average tenacity give up.</summary>
    public static readonly float Limit = 1f;

    /// <summary>The share of a group of chasers, at its largest, that never gives up.</summary>
    public static readonly float MinimumPursuing = 0.25f;

    private readonly HashSet<int> zones = [];

    /// <summary>Gets the current doubt.</summary>
    public float Doubt { get; private set; }

    /// <summary>Returns whether a zombie may give up, given how many of its group are chasing now and the most that ever were.</summary>
    public static bool GroupAllowsGivingUp(int chasing, int peak)
        => chasing - 1 >= (int)MathF.Ceiling(peak * MinimumPursuing);

    /// <summary>Starts a fresh chase in a zone.</summary>
    public void Begin(int zone)
    {
        Doubt = 0f;
        zones.Clear();
        zones.Add(zone);
    }

    /// <summary>Notes that the chase is now in a zone; a new one adds doubt and a zone already visited adds none.</summary>
    public void Enter(int zone)
    {
        if (zones.Add(zone))
        {
            Doubt += NewZoneDoubt;
        }
    }

    /// <summary>Adds the doubt of one swing at a shut door, which grows with its barricades.</summary>
    public void Bash(int barricade)
        => Doubt += 0.01f + (0.03f * barricade);

    /// <summary>Moves the doubt on by some seconds.</summary>
    public void Update(float seconds, PursuitSituation situation)
    {
        if (situation.Close && situation.LineOfSight)
        {
            Doubt = Math.Max(0f, Doubt - (CloseRelief * seconds));
            return;
        }

        float rate = 0f;
        if (!situation.LineOfSight)
        {
            rate += UnseenRate;
        }

        if (situation.BeyondReach)
        {
            rate += FarRate;
        }

        Doubt = rate > 0f ? Doubt + (rate * seconds) : Math.Max(0f, Doubt - (SteadyRelief * seconds));
    }

    /// <summary>Returns whether the doubt has passed the limit of a zombie with the given tenacity and personal temper.</summary>
    public bool Exceeds(float tenacity, float temper)
        => Doubt >= Limit * tenacity * temper;
}
