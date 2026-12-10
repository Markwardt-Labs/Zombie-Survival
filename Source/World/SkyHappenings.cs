namespace Markwardt.ZombieSurvival;

/// <summary>The things that now and then cross the sky above the streets.</summary>
public enum SkyHappeningKind
{
    /// <summary>A long skein of geese in a V, mostly at the ends of the day.</summary>
    Geese,

    /// <summary>A far helicopter that crosses the city; at night its searchlight sweeps below it.</summary>
    Helicopter,

    /// <summary>A patched hot air balloon that somebody keeps aloft.</summary>
    Balloon,

    /// <summary>A kite that has broken its string and tumbles on the wind.</summary>
    Kite,

    /// <summary>A jet very high up that draws a white trail.</summary>
    Jet,

    /// <summary>A swarm of bats pouring out of the roofs at dusk.</summary>
    Bats,

    /// <summary>A few shooting stars on a clear night.</summary>
    ShootingStars,

    /// <summary>A rocket some other survivors send up: a red streak that bursts into falling sparks.</summary>
    Rocket,

    /// <summary>Paper lanterns let go over the city for the people it lost.</summary>
    Lanterns,

    /// <summary>A murmuration of starlings that swells and folds over the roofs before they roost.</summary>
    Starlings,

    /// <summary>A far signal fire sending puffs of smoke in threes.</summary>
    SmokeSignal,

    /// <summary>A crate under a parachute that comes down far off; it can only be watched.</summary>
    CrateDrop,

    /// <summary>The searchlight of a far holdout that feels about the night sky.</summary>
    Searchlight,

    /// <summary>Fireflies that rise around the greenery at dusk.</summary>
    Fireflies,

    /// <summary>Lightning in a cloud bank very far off on a dry night.</summary>
    HeatLightning,

    /// <summary>A weather balloon that climbs with its instrument box blinking.</summary>
    WeatherBalloon,

    /// <summary>Vultures circling over a place where the dead lie.</summary>
    Vultures,
}

/// <summary>A happening in the sky as it is at one moment.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Key">The number of its slot, the same on every machine and different for every happening.</param>
/// <param name="Elapsed">Seconds since it began.</param>
/// <param name="Duration">Seconds it lasts.</param>
/// <param name="Rightward">Whether it crosses to the right.</param>
/// <param name="Height">How far down from the top of the picture it flies.</param>
/// <param name="Seed">A number its details are drawn from.</param>
public readonly record struct SkyHappening(SkyHappeningKind Kind, int Key, float Elapsed, float Duration, bool Rightward, float Height, int Seed)
{
    /// <summary>Gets how far through it is, from 0 to 1.</summary>
    public float Progress => Math.Clamp(Elapsed / Duration, 0f, 1f);
}

/// <summary>Decides what is in the sky. A pure function of the world seed, the day, the hour and the district, so every machine looking at the same street sees the same thing without anything being sent or saved.</summary>
public static class SkyHappenings
{
    /// <summary>The seconds of one slot; at most one happening starts in each.</summary>
    public static readonly float SlotSeconds = 45f;

    /// <summary>The share of slots that have a happening.</summary>
    public static readonly float Share = 0.6f;

    private static readonly int stream = 9750;

    /// <summary>Gets the number of slots in a day.</summary>
    public static int SlotsPerDay => (int)(DayCycle.DayLength / SlotSeconds);

    /// <summary>Returns how many seconds a kind takes to cross or to play out.</summary>
    public static float DurationOf(SkyHappeningKind kind)
        => kind switch
        {
            SkyHappeningKind.Geese => 36f,
            SkyHappeningKind.Helicopter => 28f,
            SkyHappeningKind.Balloon => 44f,
            SkyHappeningKind.Kite => 30f,
            SkyHappeningKind.Jet => 34f,
            SkyHappeningKind.Bats => 24f,
            SkyHappeningKind.ShootingStars => 20f,
            SkyHappeningKind.Rocket => 14f,
            SkyHappeningKind.Starlings => 34f,
            SkyHappeningKind.SmokeSignal => 42f,
            SkyHappeningKind.CrateDrop => 40f,
            SkyHappeningKind.Searchlight => 38f,
            SkyHappeningKind.Fireflies => 44f,
            SkyHappeningKind.HeatLightning => 30f,
            SkyHappeningKind.WeatherBalloon => 40f,
            SkyHappeningKind.Vultures => 44f,
            _ => 40f,
        };

    /// <summary>Returns the sound a kind is announced by, or null for a silent one.</summary>
    public static string? SoundOf(SkyHappeningKind kind)
        => kind switch
        {
            SkyHappeningKind.Geese => "geesehonk",
            SkyHappeningKind.Helicopter => "heli_far",
            SkyHappeningKind.Balloon => "burnerroar",
            SkyHappeningKind.Jet => "jetfar",
            SkyHappeningKind.Bats => "batchitter",
            SkyHappeningKind.Rocket => "rocketpop",
            SkyHappeningKind.Starlings => "starlingrush",
            SkyHappeningKind.CrateDrop => "farplane",
            SkyHappeningKind.HeatLightning => "farrumble",
            SkyHappeningKind.WeatherBalloon => "sondebeep",
            SkyHappeningKind.Vultures => "vulturecry",
            _ => null,
        };

    /// <summary>Returns how likely a kind is at an hour over a district; zero when it never happens then.</summary>
    public static float Weight(SkyHappeningKind kind, float hour, District district)
    {
        bool dawnOrDusk = hour is (>= 5.5f and < 10f) or (>= 16f and < 19.5f);
        bool day = hour is >= 6.5f and < 18.5f;
        bool dark = hour >= 20f || hour < 4.5f;
        return kind switch
        {
            SkyHappeningKind.Geese => (dawnOrDusk ? 4f : day ? 1f : 0f) * (district == District.Waterfront ? 1.5f : 1f),
            SkyHappeningKind.Helicopter => district == District.Military ? 4f : 1.5f,
            SkyHappeningKind.Balloon => hour is >= 7f and < 17f ? (district == District.Suburbs ? 3f : 2f) : 0f,
            SkyHappeningKind.Kite => hour is >= 9f and < 18f ? (district == District.Suburbs ? 2.5f : 1.2f) : 0f,
            SkyHappeningKind.Jet => day ? (district == District.Military ? 2.5f : 1.2f) : 0f,
            SkyHappeningKind.Bats => hour is >= 18f and < 21.5f ? 5f : dark ? 1f : 0f,
            SkyHappeningKind.ShootingStars => dark ? 3f : 0f,
            SkyHappeningKind.Rocket => dark ? 2f : 0f,
            SkyHappeningKind.Lanterns => hour >= 20f || hour < 1.5f ? (district == District.OldTown ? 4f : 2f) : 0f,
            SkyHappeningKind.Starlings => (hour is >= 16f and < 20f ? 4f : hour is >= 6f and < 8.5f ? 2f : 0f) * (district is District.Midtown or District.Downtown or District.OldTown ? 1.4f : 1f),
            SkyHappeningKind.SmokeSignal => hour is >= 7f and < 18f ? (district is District.Industrial or District.Suburbs ? 2.5f : 1.5f) : 0f,
            SkyHappeningKind.CrateDrop => district == District.Military ? 2.5f : 0.8f,
            SkyHappeningKind.Searchlight => hour >= 19.5f || hour < 4.5f ? (district == District.Military ? 3.5f : 2f) : 0f,
            SkyHappeningKind.Fireflies => hour is >= 18.5f and < 23f ? (district is District.Suburbs or District.OldTown or District.Waterfront ? 4f : 0f) : 0f,
            SkyHappeningKind.HeatLightning => hour >= 19.5f || hour < 5f ? 2f : 0f,
            SkyHappeningKind.WeatherBalloon => hour is >= 7.5f and < 17f ? (district is District.Medical or District.Military ? 2f : 1f) : 0f,
            SkyHappeningKind.Vultures => hour is >= 8.5f and < 18f ? (district == District.Medical ? 4f : district == District.Downtown ? 3f : 1.5f) : 0f,
            _ => 0f,
        };
    }

    /// <summary>Returns the happening of a slot as it is <paramref name="seconds"/> into it, or null when the slot is quiet or its happening has not begun or is over.</summary>
    public static SkyHappening? InSlot(int worldSeed, int day, int slot, float seconds, District district)
    {
        SeededRandom random = SeededRandom.From(worldSeed, stream, day, slot);
        if (!random.Chance(Share))
        {
            return null;
        }

        float startHour = slot * SlotSeconds * 24f / DayCycle.DayLength;
        SkyHappeningKind[] kinds = Enum.GetValues<SkyHappeningKind>();
        float total = kinds.Sum(k => Weight(k, startHour, district));
        float pick = random.Range(0f, total);
        SkyHappeningKind kind = kinds.Last(k => Weight(k, startHour, district) > 0f);
        foreach (SkyHappeningKind candidate in kinds)
        {
            pick -= Weight(candidate, startHour, district);
            if (pick < 0f)
            {
                kind = candidate;
                break;
            }
        }

        float duration = DurationOf(kind);
        float elapsed = seconds - random.Range(0f, Math.Max(0f, SlotSeconds - duration));
        bool rightward = random.Chance(0.5f);
        float height = random.Range(22f, 62f);
        int detail = random.Int(0, 1 << 20);
        return elapsed < 0f || elapsed > duration ? null : new SkyHappening(kind, (day * SlotsPerDay) + slot, elapsed, duration, rightward, height, detail);
    }

    /// <summary>Returns what is in the sky at an hour of a day, or null for an empty sky.</summary>
    public static SkyHappening? At(int worldSeed, int day, float hour, District district)
    {
        float seconds = hour / 24f * DayCycle.DayLength;
        int slot = Math.Clamp((int)(seconds / SlotSeconds), 0, SlotsPerDay - 1);
        return InSlot(worldSeed, day, slot, seconds - (slot * SlotSeconds), district);
    }
}
