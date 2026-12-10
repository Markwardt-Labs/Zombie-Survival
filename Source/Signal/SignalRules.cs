namespace Markwardt.ZombieSurvival;

/// <summary>The numbers and pure rules of the signal pistol and of a crate coming down on a parachute.</summary>
public static class SignalRules
{
    /// <summary>The id of the signal pistol.</summary>
    public static readonly string Pistol = "signalpistol";

    /// <summary>The id of the cartridge it fires.</summary>
    public static readonly string Flare = "flare";

    /// <summary>The seconds between two flights of the supply plane: one in-game day.</summary>
    public static readonly float FlightGap = DayCycle.DayLength;

    /// <summary>The seconds from the shot to the plane coming over.</summary>
    public static readonly float AnswerSeconds = 7f;

    /// <summary>The seconds the plane takes to cross the sky over a drop.</summary>
    public static readonly float PlaneSeconds = 4.5f;

    /// <summary>The seconds into the pass at which the crate leaves the plane.</summary>
    public static readonly float ReleaseSeconds = 2f;

    /// <summary>The seconds from the plane appearing to the crate touching the ground.</summary>
    public static readonly float LandSeconds = 8f;

    /// <summary>How high above the ground the plane flies.</summary>
    public static readonly float PlaneHeight = 170f;

    /// <summary>The seconds the signal flare burns in the sky.</summary>
    public static readonly float FlareSeconds = 20f;

    /// <summary>How high above the shooter the flare bursts.</summary>
    public static readonly float FlareHeight = 165f;

    /// <summary>How far the dead see the flare from, along the ground.</summary>
    public static readonly float LureRadius = 800f;

    /// <summary>The seconds the dead that saw it walk toward the place it was fired from.</summary>
    public static readonly float LureSeconds = 20f;

    /// <summary>Returns whether a flare can be fired from a kind of zone: it needs open sky.</summary>
    public static bool CanFireIn(ZoneKind zone)
        => zone is ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof;

    /// <summary>Returns whether a crate of an event site comes down from the sky: the supplies dropped by a plane.</summary>
    public static bool Falls(EventSiteKind kind, int seed)
        => kind == EventSiteKind.Crate && seed >= EventSite.AirdropSeed && seed < EventSite.BagSeed;

    /// <summary>Returns how high above the ground a falling crate is at a moment after the plane appeared: aboard until it is released, then swinging down ever slower.</summary>
    public static float CrateHeight(float age)
    {
        if (age >= LandSeconds)
        {
            return 0f;
        }

        float share = Math.Clamp((age - ReleaseSeconds) / (LandSeconds - ReleaseSeconds), 0f, 1f);
        return (PlaneHeight - 14f) * (1f - share);
    }

    /// <summary>Returns the words said when the pistol cannot be used, or null when it can.</summary>
    public static string? Refusal(ZoneKind zone, int flares)
        => !CanFireIn(zone) ? "Not under a roof. The plane has to see it."
            : flares <= 0 ? "Nothing to fire. It takes a flare."
            : null;
}
