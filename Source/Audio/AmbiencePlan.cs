namespace Markwardt.ZombieSurvival;

/// <summary>Works out how loud each ambience loop should be for a scene. The levels are targets between zero and one that the loops fade toward.</summary>
public static class AmbiencePlan
{
    /// <summary>The number of ambience layers.</summary>
    public static readonly int LayerCount = Enum.GetValues<AmbienceLayer>().Length;

    /// <summary>Returns the name of the loop that a layer plays.</summary>
    public static string Bed(AmbienceLayer layer)
        => layer switch
        {
            AmbienceLayer.Wind => "bed_wind",
            AmbienceLayer.Hum => "bed_hum",
            AmbienceLayer.Rain => "bed_rain",
            AmbienceLayer.Subway => "bed_subway",
            AmbienceLayer.Sewer => "bed_sewer",
            AmbienceLayer.Catacomb => "bed_catacomb",
            AmbienceLayer.Engine => "bed_engine",
            AmbienceLayer.Handcar => "bed_handcar",
            AmbienceLayer.RoofRain => "bed_roof",
            AmbienceLayer.Harbor => "bed_harbor",
            AmbienceLayer.Murmur => "bed_murmur",
            AmbienceLayer.HallAir => "bed_hall",
            AmbienceLayer.Works => "bed_works",
            AmbienceLayer.Ward => "bed_ward",
            AmbienceLayer.Cistern => "bed_cistern",
            AmbienceLayer.Hearth => "bed_hearth",
            AmbienceLayer.Larder => "bed_larder",
            AmbienceLayer.NightPane => "bed_nightpane",
            AmbienceLayer.DawnPane => "bed_dawnpane",
            _ => "bed_boat",
        };

    /// <summary>Returns how loud a layer is at most, before the music volume, kept low so the loops sit under the sound effects and the music.</summary>
    public static float Gain(AmbienceLayer layer)
        => layer switch
        {
            AmbienceLayer.Wind => 0.4f,
            AmbienceLayer.Hum => 0.3f,
            AmbienceLayer.Rain => 0.45f,
            AmbienceLayer.Subway or AmbienceLayer.Sewer or AmbienceLayer.Catacomb => 0.5f,
            AmbienceLayer.Murmur => 0.4f,
            AmbienceLayer.HallAir or AmbienceLayer.Works => 0.35f,
            AmbienceLayer.Ward => 0.25f,
            AmbienceLayer.Cistern => 0.45f,
            AmbienceLayer.Hearth => 0.3f,
            AmbienceLayer.Larder => 0.28f,
            AmbienceLayer.NightPane or AmbienceLayer.DawnPane => 0.3f,
            _ => 0.45f,
        };

    /// <summary>Returns how many seconds a layer takes to fade fully in or out.</summary>
    public static float FadeSeconds(AmbienceLayer layer)
        => layer switch
        {
            AmbienceLayer.Rain => 3f,
            AmbienceLayer.NightPane or AmbienceLayer.DawnPane => 4f,
            AmbienceLayer.Murmur => 3.5f,
            AmbienceLayer.Engine or AmbienceLayer.Handcar or AmbienceLayer.Boat => 0.8f,
            _ => 2f,
        };

    /// <summary>How far from the player the dead are counted for the murmur of a crowd, in pixels.</summary>
    public static readonly float CrowdRadius = 600f;

    /// <summary>Returns how loud the murmur of a crowd of the dead is for how many are awake within <see cref="CrowdRadius"/>: nothing below four, then a steady swell up to a full murmur at about twenty four.</summary>
    public static float CrowdLevel(int count)
        => count < 4 ? 0f : Math.Clamp((count - 3) / 21f, 0.12f, 1f);

    /// <summary>Fills the target level and the pitch of every layer for a scene. Both arrays must hold <see cref="LayerCount"/> values.</summary>
    public static void Fill(in AmbienceScene scene, float[] levels, float[] pitches)
    {
        Array.Clear(levels);
        Array.Fill(pitches, 1f);
        (float wind, float windPitch, float hum, float humPitch) = Street(scene.District);
        switch (scene.Kind)
        {
            case ZoneKind.Street:
                levels[(int)AmbienceLayer.Wind] = wind;
                levels[(int)AmbienceLayer.Hum] = hum;
                levels[(int)AmbienceLayer.Rain] = scene.Storm ? 1f : 0f;
                levels[(int)AmbienceLayer.Harbor] = scene.District == District.Waterfront ? 0.8f : 0f;
                break;
            case ZoneKind.Yard:
                levels[(int)AmbienceLayer.Wind] = wind * 0.8f;
                levels[(int)AmbienceLayer.Hum] = hum * 0.4f;
                levels[(int)AmbienceLayer.Rain] = scene.Storm ? 1f : 0f;
                break;
            case ZoneKind.Roof:
                levels[(int)AmbienceLayer.Wind] = Math.Min(1f, wind * 1.35f);
                levels[(int)AmbienceLayer.Hum] = hum * 0.25f;
                levels[(int)AmbienceLayer.Rain] = scene.Storm ? 1f : 0f;
                break;
            case ZoneKind.Room:
                levels[(int)AmbienceLayer.Wind] = 0.12f;
                levels[(int)AmbienceLayer.Hum] = hum > 0f ? 0.1f : 0f;
                levels[(int)AmbienceLayer.Rain] = scene.Storm ? 0.12f : 0f;
                levels[(int)AmbienceLayer.RoofRain] = scene.Storm ? 0.8f : 0f;
                Indoors(scene.Building, levels);
                Panes(scene, levels);
                break;
            case ZoneKind.Tunnel:
                Tunnel(scene.Access, levels, pitches);
                break;
        }

        if (scene.Kind is ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof)
        {
            levels[(int)AmbienceLayer.Murmur] = CrowdLevel(scene.Crowd);
            pitches[(int)AmbienceLayer.Murmur] = 1f - Math.Min(0.12f, scene.Crowd * 0.004f);
        }

        pitches[(int)AmbienceLayer.Wind] = windPitch;
        pitches[(int)AmbienceLayer.Hum] = humPitch;
        Weather(scene, levels, pitches);
        Ride(scene, levels, pitches);
    }

    /// <summary>Shapes the wind and the rain loops by the weather outdoors: a windstorm and a dust storm howl, a cold snap sighs low, a fog muffles the wind and the hum, a heatwave is still and hail patters high on the rain loop.</summary>
    private static void Weather(in AmbienceScene scene, float[] levels, float[] pitches)
    {
        if (scene.Weather == WorldEventKind.None || scene.Kind is not (ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof))
        {
            return;
        }

        int wind = (int)AmbienceLayer.Wind;
        switch (scene.Weather)
        {
            case WorldEventKind.Windstorm:
                levels[wind] = Math.Min(1f, (levels[wind] * 0.5f) + 0.6f);
                pitches[wind] *= 1.3f;
                break;
            case WorldEventKind.DustStorm:
                levels[wind] = Math.Min(1f, (levels[wind] * 0.5f) + 0.5f);
                pitches[wind] *= 1.12f;
                break;
            case WorldEventKind.ColdSnap:
                levels[wind] = Math.Min(1f, levels[wind] + 0.2f);
                pitches[wind] *= 0.82f;
                break;
            case WorldEventKind.Fog:
                levels[wind] *= 0.6f;
                levels[(int)AmbienceLayer.Hum] *= 0.5f;
                break;
            case WorldEventKind.Heatwave:
                levels[wind] *= 0.45f;
                break;
            case WorldEventKind.Hail:
                pitches[(int)AmbienceLayer.Rain] = 1.35f;
                break;
        }
    }

    private static void Tunnel(AccessType access, float[] levels, float[] pitches)
    {
        switch (access)
        {
            case AccessType.Subway:
                levels[(int)AmbienceLayer.Subway] = 1f;
                break;
            case AccessType.Sewer:
                levels[(int)AmbienceLayer.Sewer] = 1f;
                break;
            case AccessType.LargeSewer:
                levels[(int)AmbienceLayer.Cistern] = 1f;
                break;
            case AccessType.Catacomb:
                levels[(int)AmbienceLayer.Catacomb] = 1f;
                break;
        }
    }

    // Big halls, sheds and wards each have air of their own; homes, shops and offices stay quiet.
    private static void Indoors(BuildingType building, float[] levels)
    {
        switch (BuildingTypes.InteriorOf(building))
        {
            case BuildingType.Church or BuildingType.Theater or BuildingType.Library or BuildingType.School or BuildingType.Bank:
                levels[(int)AmbienceLayer.HallAir] = 1f;
                break;
            case BuildingType.Warehouse or BuildingType.Garage:
                levels[(int)AmbienceLayer.Works] = 1f;
                break;
            case BuildingType.Clinic or BuildingType.Pharmacy or BuildingType.PoliceStation:
                levels[(int)AmbienceLayer.Ward] = 1f;
                break;
            case BuildingType.House or BuildingType.Cottage or BuildingType.Apartments or BuildingType.Tenement or BuildingType.Brownstone or BuildingType.Highrise or BuildingType.Hotel:
                levels[(int)AmbienceLayer.Hearth] = 1f;
                break;
            case BuildingType.Diner or BuildingType.Bar or BuildingType.Bakery or BuildingType.CornerShop or BuildingType.Supermarket:
                levels[(int)AmbienceLayer.Larder] = 1f;
                break;
        }
    }

    /// <summary>Returns whether crickets are about at an hour.</summary>
    public static bool NightHours(float hour)
        => hour >= 20.5f || hour < 5f;

    /// <summary>Returns whether the dawn chorus is on at an hour.</summary>
    public static bool DawnHours(float hour)
        => hour is >= 5f and < 9f;

    // What comes through the windows of a room: crickets at night and birds in the morning, neither in a storm or the cold.
    private static void Panes(in AmbienceScene scene, float[] levels)
    {
        if (scene.Storm || scene.Weather is WorldEventKind.ColdSnap or WorldEventKind.Hail or WorldEventKind.DustStorm)
        {
            return;
        }

        float city = scene.District is District.Downtown or District.Medical or District.Industrial ? 0.45f : 1f;
        if (NightHours(scene.Hour))
        {
            levels[(int)AmbienceLayer.NightPane] = city;
        }
        else if (DawnHours(scene.Hour))
        {
            levels[(int)AmbienceLayer.DawnPane] = city;
        }
    }

    private static void Ride(in AmbienceScene scene, float[] levels, float[] pitches)
    {
        switch (scene.Ride)
        {
            case RideKind.Car or RideKind.UpgradedCar:
                float speed = scene.Ride == RideKind.UpgradedCar ? 1.22f : 1f;
                levels[(int)AmbienceLayer.Engine] = scene.Moving ? 1f : 0.4f;
                pitches[(int)AmbienceLayer.Engine] = scene.Moving ? speed : 0.8f * speed;
                break;
            case RideKind.Handcar:
                levels[(int)AmbienceLayer.Handcar] = scene.Moving ? 1f : 0f;
                break;
            case RideKind.Boat:
                levels[(int)AmbienceLayer.Boat] = scene.Moving ? 1f : 0.35f;
                break;
        }
    }

    /// <summary>Returns the wind level, wind pitch, hum level and hum pitch of the streets of a district: open suburbs and the old town are windy, the city centre and the factories hum.</summary>
    private static (float Wind, float WindPitch, float Hum, float HumPitch) Street(District district)
        => district switch
        {
            District.Suburbs => (0.55f, 1f, 0f, 1f),
            District.Midtown => (0.35f, 0.9f, 0.25f, 1f),
            District.Downtown => (0.25f, 0.85f, 0.4f, 1.1f),
            District.Medical => (0.2f, 1f, 0.35f, 1.25f),
            District.Military => (0.45f, 1.15f, 0.2f, 0.9f),
            District.Industrial => (0.3f, 0.8f, 0.5f, 0.8f),
            District.Waterfront => (0.6f, 0.8f, 0.1f, 1f),
            _ => (0.5f, 1.1f, 0f, 1f),
        };
}
