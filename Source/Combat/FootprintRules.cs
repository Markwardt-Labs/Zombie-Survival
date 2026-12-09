namespace Markwardt.ZombieSurvival;

/// <summary>What the ground under a foot holds, so the foot leaves a print of it.</summary>
public enum PrintSurface : byte
{
    /// <summary>Nothing worth a print.</summary>
    None,

    /// <summary>Snow of a cold snap: soft bluish pressed prints in the dusting on the road.</summary>
    Snow,

    /// <summary>Rain soaked earth: dark brown prints that dry slowly.</summary>
    Mud,

    /// <summary>Wet paving: dark prints that dry within seconds.</summary>
    Wet,

    /// <summary>A blood stain stepped in: red prints that fade over a few steps.</summary>
    Blood,

    /// <summary>Settled dust of a dust storm: pale prints.</summary>
    Dust,
}

/// <summary>The pure rules of the footprints of the player: which surface a step lands on, the color and how long the print lasts, how many a trail keeps, and how a foot carries blood for a few steps. Prints are ground marks drawn flat on the floor, never a glow.</summary>
public static class FootprintRules
{
    /// <summary>The most prints a trail keeps; the oldest goes first.</summary>
    public static readonly int MaxPrints = 28;

    /// <summary>The steps a foot keeps leaving blood after stepping in a stain.</summary>
    public static readonly int BloodSteps = 6;

    /// <summary>The snow cover under which a step leaves no snow print: bare asphalt shows nothing until the dusting has settled.</summary>
    public static readonly float MinSnowCover = 0.35f;

    /// <summary>Returns the surface of a step. Blood on the boots wins anywhere; outdoors the weather decides: snow in a cold snap once the road is dusted (<paramref name="snowCover"/> from zero to one), mud or wet paving in rain (earth districts get mud) and dust in a dust storm. Indoors without blood a step leaves nothing.</summary>
    public static PrintSurface Choose(bool outdoors, WorldEventKind weather, District district, int bloodLeft, float snowCover = 1f)
    {
        if (bloodLeft > 0)
        {
            return PrintSurface.Blood;
        }

        if (!outdoors)
        {
            return PrintSurface.None;
        }

        if (weather == WorldEventKind.ColdSnap)
        {
            return snowCover >= MinSnowCover ? PrintSurface.Snow : PrintSurface.None;
        }

        if (WorldEventPlan.Rains(weather))
        {
            return district is District.Suburbs or District.Industrial or District.Waterfront or District.OldTown ? PrintSurface.Mud : PrintSurface.Wet;
        }

        return weather == WorldEventKind.DustStorm ? PrintSurface.Dust : PrintSurface.None;
    }

    /// <summary>Returns the blood left on the boots after a step: refilled to <see cref="BloodSteps"/> on a stain, one less on any other step.</summary>
    public static int Carry(int bloodLeft, bool onStain)
        => onStain ? BloodSteps : Math.Max(0, bloodLeft - 1);

    /// <summary>Returns the seconds a print of a surface lasts.</summary>
    public static float Life(PrintSurface surface)
        => surface switch
        {
            PrintSurface.Snow => 30f,
            PrintSurface.Mud => 30f,
            PrintSurface.Wet => 10f,
            PrintSurface.Blood => 20f,
            PrintSurface.Dust => 12f,
            _ => 0f,
        };

    /// <summary>Returns the color of a print of a surface.</summary>
    public static Color ColorOf(PrintSurface surface)
        => surface switch
        {
            PrintSurface.Snow => new Color(0.36f, 0.46f, 0.66f),
            PrintSurface.Mud => new Color(0.11f, 0.06f, 0.03f),
            PrintSurface.Wet => new Color(0.04f, 0.06f, 0.1f),
            PrintSurface.Blood => new Color(0.5f, 0.05f, 0.06f),
            PrintSurface.Dust => new Color(0.72f, 0.62f, 0.44f),
            _ => Colors.Transparent,
        };

    /// <summary>Returns the thin lighter edge around a print, whose alpha is its strength: snow pushed up around a boot, the wet sheen of a mud print and a faint glint on wet paving, none for blood and dust. It makes a dark print read on any road.</summary>
    public static Color RimOf(PrintSurface surface)
        => surface switch
        {
            PrintSurface.Snow => new Color(0.97f, 0.99f, 1f, 0.7f),
            PrintSurface.Mud => new Color(0.46f, 0.34f, 0.22f, 0.45f),
            PrintSurface.Wet => new Color(0.5f, 0.6f, 0.78f, 0.35f),
            PrintSurface.Dust => new Color(0.3f, 0.25f, 0.17f, 0.3f),
            _ => Colors.Transparent,
        };

    /// <summary>Returns how opaque a print is at an age: it holds its strength for the first half of its life and then fades to nothing at the end; a blood print starts lighter the further it is from the stain (<paramref name="bloodLeft"/> of <see cref="BloodSteps"/>).</summary>
    public static float Alpha(PrintSurface surface, float age, int bloodLeft)
    {
        float life = Life(surface);
        if (life <= 0f || age >= life)
        {
            return 0f;
        }

        float start = surface == PrintSurface.Snow ? 0.7f : surface == PrintSurface.Blood ? 0.25f + (0.5f * Math.Clamp(bloodLeft / (float)BloodSteps, 0f, 1f)) : surface == PrintSurface.Wet ? 0.6f : 0.85f;
        return start * Math.Min(1f, (1f - (age / life)) / 0.5f);
    }
}
