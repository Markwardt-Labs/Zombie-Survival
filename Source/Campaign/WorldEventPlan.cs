namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of world events: which one comes next, how long it lasts, how long to wait for the next and what it does to the world.</summary>
public static class WorldEventPlan
{
    public static readonly float FirstDelay = 200f;

    public static readonly float MinCooldown = 240f;

    public static readonly float MaxCooldown = 540f;

    public static readonly float StormSeconds = 180f;

    public static readonly float MigrationSeconds = 60f;

    public static readonly float BlackoutSeconds = 300f;

    public static readonly float ColdSnapSeconds = 240f;

    public static readonly float FogSeconds = 200f;

    public static readonly float HeatwaveSeconds = 240f;

    public static readonly float ThunderstormSeconds = 150f;

    public static readonly float PowerOutageSeconds = 270f;

    public static readonly float HailSeconds = 120f;

    public static readonly float BrightMoonSeconds = 240f;

    /// <summary>The seconds a smoke pall hangs over the streets.</summary>
    public static readonly float SmokePallSeconds = 200f;

    /// <summary>The seconds a windstorm blows.</summary>
    public static readonly float WindstormSeconds = 150f;

    /// <summary>The seconds a bell tolls, with a toll every few seconds.</summary>
    public static readonly float BellSeconds = 30f;

    /// <summary>The seconds a generator hums.</summary>
    public static readonly float HumSeconds = 40f;

    /// <summary>The seconds a car alarm keeps ringing, and how often it rings.</summary>
    public static readonly float AlarmSeconds = 24f;

    public static readonly float AlarmPulse = 4f;

    /// <summary>How far a car alarm carries, in pixels.</summary>
    public static readonly float AlarmRadius = 700f;

    /// <summary>How far distant gunfire carries and how long the dead stay drawn to it.</summary>
    public static readonly float GunfireRadius = 900f;

    public static readonly float GunfireSeconds = 14f;

    /// <summary>The most strays a dog pack leaves in the streets at once.</summary>
    public static readonly int MaxPackDogs = 3;

    /// <summary>The seconds the strays of a dog pack stay before they wander off.</summary>
    public static readonly float PackSeconds = 600f;

    /// <summary>Returns the seconds to wait after an event, between four and nine minutes, from a roll between zero and one.</summary>
    public static float Cooldown(float roll)
        => Mathf.Lerp(MinCooldown, MaxCooldown, Math.Clamp(roll, 0f, 1f));

    /// <summary>Returns how long a timed event lasts, or zero for one that happens at once and leaves things behind.</summary>
    public static float Duration(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Storm => StormSeconds,
            WorldEventKind.Migration => MigrationSeconds,
            WorldEventKind.Blackout => BlackoutSeconds,
            WorldEventKind.ColdSnap => ColdSnapSeconds,
            WorldEventKind.Fog => FogSeconds,
            WorldEventKind.Heatwave => HeatwaveSeconds,
            WorldEventKind.Thunderstorm => ThunderstormSeconds,
            WorldEventKind.PowerOutage => PowerOutageSeconds,
            WorldEventKind.Hail => HailSeconds,
            WorldEventKind.BrightMoon => BrightMoonSeconds,
            WorldEventKind.SmokePall => SmokePallSeconds,
            WorldEventKind.Windstorm => WindstormSeconds,
            WorldEventKind.DustStorm => WorldCues.DustSeconds,
            _ => 0f,
        };

    /// <summary>Returns whether an event runs for a while instead of leaving things behind.</summary>
    public static bool IsTimed(WorldEventKind kind)
        => Duration(kind) > 0f;

    /// <summary>Returns whether a horde, a raid or the final raid keeps events away.</summary>
    public static bool Blocked(bool raid, bool finalRaid, DirectorPhase phase)
        => raid || finalRaid || phase is DirectorPhase.Warning or DirectorPhase.Horde;

    /// <summary>Returns the events that may happen now with their weights, from the group the campaign has revealed, the district of the nearest player and whether it is night.</summary>
    public static IReadOnlyList<(WorldEventKind Kind, float Weight)> Weights(int group, District district, bool night, bool hot = false)
    {
        List<(WorldEventKind, float)> list =
        [
            (WorldEventKind.SupplyDrop, 3f * (district == District.Military ? 1.6f : 1f)),
            (WorldEventKind.Storm, 2f),
            (WorldEventKind.ColdSnap, 1.4f),
        ];
        if (group >= 2)
        {
            list.Add((WorldEventKind.Distress, 2f * (district is District.Medical or District.OldTown or District.Downtown ? 1.8f : 1f)));
            list.Add((WorldEventKind.Migration, 1.6f));
        }

        if (group >= 3 && district >= District.Downtown)
        {
            list.Add((WorldEventKind.Convoy, 1.8f * (district is District.Military or District.Industrial or District.Downtown ? 1.8f : 1f)));
        }

        if (group >= 2 && night)
        {
            list.Add((WorldEventKind.Blackout, 2.4f));
        }

        list.Add((WorldEventKind.Fog, district is District.Waterfront or District.OldTown ? 2.2f : 1.2f));
        if (!night)
        {
            list.Add((WorldEventKind.Heatwave, hot ? 2.2f : 1.2f));
        }

        if (group >= 2)
        {
            list.Add((WorldEventKind.Thunderstorm, 1.4f));
            list.Add((WorldEventKind.Airdrop, 1.6f * (district == District.Military ? 1.8f : 1f)));
            list.Add((WorldEventKind.Refugees, district <= District.Midtown ? 1.8f : 0.9f));
            list.Add((WorldEventKind.DogPack, district >= District.Midtown ? 1.5f : 0.7f));
            list.Add((WorldEventKind.PowerOutage, district >= District.Downtown ? 1.6f : 1f));
        }

        if (group >= 3 && !night)
        {
            list.Add((WorldEventKind.TradersCaravan, 1.2f));
        }

        if (group >= 2)
        {
            list.Add((WorldEventKind.LightningStrike, 1.1f));
        }

        if (!night)
        {
            list.Add((WorldEventKind.Strangers, 1.6f));
        }

        if (group >= 3 && district >= District.Midtown)
        {
            list.Add((WorldEventKind.LooterBand, 1.3f));
        }

        AddFourth(list, group, district, night);
        AddFifth(list, group, district, night);
        WorldCues.AddWeights(list, group, district, night);
        WorldCues.AddSeventhWeights(list, group, district, night);
        WorldCues.AddNinthWeights(list, group, district, night);
        WorldCues.AddTenthWeights(list, group, district, night);
        WorldCues.AddTwelfthWeights(list, group, district, night);
        WorldCues.AddRound17Weights(list, group, district, night);
        return list;
    }

    private static void AddFourth(List<(WorldEventKind, float)> list, int group, District district, bool night)
    {
        if (group < 2)
        {
            return;
        }

        if (!night)
        {
            list.Add((WorldEventKind.Hail, 1.1f));
        }
        else
        {
            list.Add((WorldEventKind.BrightMoon, 1.6f));
        }

        if (district >= District.Midtown)
        {
            list.Add((WorldEventKind.CarAlarm, 1.2f));
        }

        list.Add((WorldEventKind.GunfireAfar, (night ? 1f : 0.6f) * (district == District.Military ? 2f : 1f)));
        list.Add((WorldEventKind.RoadsideStash, 1f));
        if (district >= District.Downtown)
        {
            list.Add((WorldEventKind.HowlerCall, night ? 1.6f : 0.9f));
        }
    }

    private static void AddFifth(List<(WorldEventKind, float)> list, int group, District district, bool night)
    {
        if (group < 2)
        {
            return;
        }

        list.Add((WorldEventKind.SmokePall, 0.9f));
        list.Add((WorldEventKind.Windstorm, night ? 0.6f : 1f));
        list.Add((WorldEventKind.BellsToll, district is District.OldTown or District.Downtown ? 1.6f : 0.8f));
        list.Add((WorldEventKind.WallCollapse, district is District.Industrial or District.OldTown or District.Midtown ? 1.4f : 0.6f));
        list.Add((WorldEventKind.CarrionCrows, 1f));
        if (group >= 3)
        {
            list.Add((WorldEventKind.GeneratorHum, night ? 1.4f : 0.6f));
        }
    }

    /// <summary>Picks an event from a list of weights with a roll between zero and one.</summary>
    public static WorldEventKind Pick(IReadOnlyList<(WorldEventKind Kind, float Weight)> weights, float roll)
    {
        float total = weights.Sum(w => w.Weight);
        if (total <= 0f)
        {
            return WorldEventKind.None;
        }

        float at = Math.Clamp(roll, 0f, 0.9999f) * total;
        foreach ((WorldEventKind kind, float weight) in weights)
        {
            at -= weight;
            if (at < 0f)
            {
                return kind;
            }
        }

        return weights[^1].Kind;
    }

    /// <summary>Returns how far the detect range of zombies shrinks: the rain muffles sound and hides movement.</summary>
    public static float DetectMultiplier(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Storm => 0.7f,
            WorldEventKind.Thunderstorm => 0.6f,
            WorldEventKind.Fog => 0.75f,
            WorldEventKind.Hail => 0.65f,
            WorldEventKind.BrightMoon => 1.15f,
            WorldEventKind.SmokePall => 0.8f,
            WorldEventKind.Windstorm => 0.85f,
            WorldEventKind.DustStorm => 0.82f,
            _ => 1f,
        };

    /// <summary>Returns how fast stamina comes back: a cold snap slows it down.</summary>
    public static float StaminaMultiplier(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.ColdSnap => 0.5f,
            WorldEventKind.Heatwave => 0.7f,
            WorldEventKind.Thunderstorm => 0.8f,
            _ => 1f,
        };

    /// <summary>Returns how much of the light a kind of weather takes away, from zero up to one.</summary>
    public static float Gloom(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Storm => 0.28f,
            WorldEventKind.Blackout => 0.55f,
            WorldEventKind.ColdSnap => 0.08f,
            WorldEventKind.Fog => 0.14f,
            WorldEventKind.Thunderstorm => 0.4f,
            WorldEventKind.PowerOutage => 0.2f,
            WorldEventKind.Hail => 0.2f,
            WorldEventKind.SmokePall => 0.14f,
            WorldEventKind.Windstorm => 0.05f,
            WorldEventKind.DustStorm => 0.1f,
            _ => 0f,
        };

    /// <summary>Returns the multiplier on the color of the light for a kind of weather.</summary>
    public static Color Tint(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Storm => new Color(0.78f, 0.84f, 0.95f),
            WorldEventKind.Blackout => new Color(0.7f, 0.76f, 1f),
            WorldEventKind.ColdSnap => new Color(0.86f, 0.94f, 1f),
            WorldEventKind.Fog => new Color(0.84f, 0.87f, 0.9f),
            WorldEventKind.Heatwave => new Color(1f, 0.92f, 0.8f),
            WorldEventKind.Thunderstorm => new Color(0.68f, 0.74f, 0.9f),
            WorldEventKind.PowerOutage => new Color(0.84f, 0.86f, 0.96f),
            WorldEventKind.Hail => new Color(0.8f, 0.86f, 0.94f),
            WorldEventKind.BrightMoon => new Color(0.88f, 0.94f, 1f),
            WorldEventKind.SmokePall => new Color(0.88f, 0.8f, 0.7f),
            WorldEventKind.Windstorm => new Color(0.93f, 0.93f, 0.9f),
            WorldEventKind.DustStorm => new Color(0.95f, 0.86f, 0.7f),
            _ => Colors.White,
        };

    /// <summary>Returns whether a kind of weather rains.</summary>
    public static bool Rains(WorldEventKind kind)
        => kind is WorldEventKind.Storm or WorldEventKind.Thunderstorm or WorldEventKind.Hail;

    /// <summary>Returns whether a kind is weather that tints and darkens the light.</summary>
    public static bool IsWeather(WorldEventKind kind)
        => kind is WorldEventKind.Storm or WorldEventKind.Blackout or WorldEventKind.ColdSnap or WorldEventKind.Fog or WorldEventKind.Heatwave or WorldEventKind.Thunderstorm or WorldEventKind.PowerOutage or WorldEventKind.Hail or WorldEventKind.BrightMoon or WorldEventKind.SmokePall or WorldEventKind.Windstorm or WorldEventKind.DustStorm;

    /// <summary>Returns whether the electric fence has power: always, but during a power outage only with a generator at the base.</summary>
    public static bool FencePowered(WorldEventKind kind, bool generator)
        => kind != WorldEventKind.PowerOutage || generator;

    /// <summary>Returns the seconds a trader stays: a caravan stays half as long again.</summary>
    public static float TraderStay(bool caravan)
        => TradeRules.VisitSeconds * (caravan ? 1.5f : 1f);

    /// <summary>Returns how the stuff an airdrop holds depends on its variant: 0 medicine, 1 arms, 2 food and water, 3 tools and parts.</summary>
    public static string AirdropName(int variant)
        => variant switch
        {
            0 => "medical",
            1 => "arms",
            2 => "food",
            _ => "tools",
        };

    /// <summary>Returns the id an event is saved under.</summary>
    public static string Id(WorldEventKind kind)
        => kind == WorldEventKind.None ? string.Empty : kind.ToString();

    /// <summary>Returns the event saved under an id, or none.</summary>
    public static WorldEventKind FromId(string id)
        => Enum.TryParse(id, out WorldEventKind kind) && IsTimed(kind) ? kind : WorldEventKind.None;

    /// <summary>Returns the street props that make up a wrecked convoy in a district, from the head of the column to its tail.</summary>
    public static IReadOnlyList<string> ConvoyProps(District district)
        => district switch
        {
            District.Military => ["army_truck", "army_jeep", "army_truck"],
            District.Medical => ["ambulance_wreck", "ambulance_wreck", "army_jeep"],
            District.Industrial => ["generator_trailer", "forklift_st", "army_truck"],
            District.Waterfront => ["boat_trailer", "army_jeep", "generator_trailer"],
            _ => ["army_truck", "ambulance_wreck", "army_jeep"],
        };
}
