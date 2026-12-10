namespace Markwardt.ZombieSurvival;

/// <summary>What a street animal calls and how often: the sound, a volume and the gap in seconds between two calls. The calls are heard only by the player and are never noise that zombies follow.</summary>
/// <param name="Sound">The name of the sound.</param>
/// <param name="Volume">How loud it is, before it fades with the distance.</param>
/// <param name="MinGap">The fewest seconds between two calls.</param>
/// <param name="MaxGap">The most seconds between two calls.</param>
public sealed record CritterCall(string Sound, float Volume, float MinGap, float MaxGap);

public static partial class CritterRules
{
    /// <summary>The sound a cat makes as it arches its back at the dead.</summary>
    public static readonly string HissSound = "cathiss";

    /// <summary>How dark the night must be, from zero to one, before eyes shine back at a flashlight.</summary>
    public static readonly float EyeNight = 0.5f;

    /// <summary>How far past the edge of the pool of a flashlight, as a share of its radius, eyes still catch it.</summary>
    public static readonly float EyeReach = 1.8f;

    /// <summary>The sound a bird makes as it bursts into the air: a flurry of wingbeats.</summary>
    public static readonly string FlushSound = "wingflap";

    /// <summary>Returns the call of an animal, or null for the ones that make no sound a passer-by hears: the cat mews, the pigeon coos, the crow caws, the gull cries, the rat squeaks, the hen clucks, the sparrow chirps, the cormorant croaks, the rooster crows and a roach skitters.</summary>
    public static CritterCall? Call(CritterKind kind)
        => kind switch
        {
            CritterKind.Cat => new CritterCall("pet_mew", 0.3f, 14f, 40f),
            CritterKind.Pigeon => new CritterCall("pet_coo", 0.28f, 9f, 24f),
            CritterKind.Crow => new CritterCall("pet_caw", 0.32f, 10f, 30f),
            CritterKind.Gull => new CritterCall("gull_cry", 0.28f, 12f, 34f),
            CritterKind.Rat => new CritterCall("pet_squeak", 0.25f, 12f, 36f),
            CritterKind.Hen => new CritterCall("pet_cluck", 0.28f, 8f, 22f),
            CritterKind.Sparrow => new CritterCall("pet_chirp", 0.26f, 6f, 18f),
            CritterKind.Cormorant => new CritterCall("cormorant_croak", 0.32f, 16f, 44f),
            CritterKind.Rooster => new CritterCall("rooster_crow", 0.4f, 18f, 50f),
            CritterKind.Roach => new CritterCall("skitter", 0.22f, 6f, 16f),
            _ => null,
        };

    /// <summary>Returns the hours a rooster crows: first light and the early morning, which are also the hours it is about.</summary>
    public static bool Crows(float hour)
        => hour is >= 4.5f and <= 10f;

    /// <summary>The farthest from a shot, in pixels, that the birds of the street still break cover: a gun is heard along the whole street, but a bird far off does not mind.</summary>
    public static readonly float FlushRange = 520f;

    /// <summary>Returns whether a shot at a distance sends a bird into the air: every kind that flies but the owl, which sits out the day, when the shot is within <see cref="FlushRange"/>.</summary>
    public static bool Flushes(CritterKind kind, float distance)
        => Flies(kind) && kind != CritterKind.Owl && distance <= FlushRange;
}

public static partial class AmbientCritters
{
    // The round sixteen animals come last from a stream of their own: cormorants on the waterfront, a rooster among the hens of the yards and the old streets, and cockroaches round the bins.
    private static void PlanSixteenth(CityMap city, ZoneInfo street, List<CritterSpot> spots, List<float> bins, Action<CritterKind, float, float, float> add)
    {
        SeededRandom own = SeededRandom.From(city.Seed, 9716, street.Id, 1);
        District district = street.District;
        float AnyX()
            => MathF.Round(own.Range(180f, Math.Max(200f, street.Width - 180f)));

        float Ground()
            => MathF.Round(own.Range(CityMap.FloorTop + 10f, CityMap.FloorBottom - 8f));

        if (district == District.Waterfront)
        {
            float x = AnyX();
            int size = own.Int(1, 4);
            for (int i = 0; i < size; i++)
            {
                add(CritterKind.Cormorant, MathF.Round(x + own.Range(-30f, 30f)), Ground(), 24f);
            }
        }

        if (district is District.Suburbs or District.OldTown && own.Chance(0.8f))
        {
            add(CritterKind.Rooster, AnyX(), Ground(), 44f);
        }

        int roaches = district is District.Industrial or District.Downtown or District.Medical ? 3 : 2;
        for (int i = 0; i < roaches; i++)
        {
            float x = bins.Count > 0 ? MathF.Round(own.Pick(bins) + own.Range(-22f, 22f)) : AnyX();
            add(CritterKind.Roach, x, MathF.Round(own.Range(CityMap.FloorBottom - 22f, CityMap.FloorBottom - 5f)), 30f);
        }
    }
}
