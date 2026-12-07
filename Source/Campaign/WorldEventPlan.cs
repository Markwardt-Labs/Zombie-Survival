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
            _ => 0f,
        };

    /// <summary>Returns whether an event runs for a while instead of leaving things behind.</summary>
    public static bool IsTimed(WorldEventKind kind)
        => Duration(kind) > 0f;

    /// <summary>Returns whether a horde, a raid or the final raid keeps events away.</summary>
    public static bool Blocked(bool raid, bool finalRaid, DirectorPhase phase)
        => raid || finalRaid || phase is DirectorPhase.Warning or DirectorPhase.Horde;

    /// <summary>Returns the events that may happen now with their weights, from the group the campaign has revealed, the district of the nearest player and whether it is night.</summary>
    public static IReadOnlyList<(WorldEventKind Kind, float Weight)> Weights(int group, District district, bool night)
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

        return list;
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
        => kind == WorldEventKind.Storm ? 0.7f : 1f;

    /// <summary>Returns how fast stamina comes back: a cold snap slows it down.</summary>
    public static float StaminaMultiplier(WorldEventKind kind)
        => kind == WorldEventKind.ColdSnap ? 0.5f : 1f;

    /// <summary>Returns how much of the light a kind of weather takes away, from zero up to one.</summary>
    public static float Gloom(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Storm => 0.28f,
            WorldEventKind.Blackout => 0.55f,
            WorldEventKind.ColdSnap => 0.08f,
            _ => 0f,
        };

    /// <summary>Returns the multiplier on the color of the light for a kind of weather.</summary>
    public static Color Tint(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Storm => new Color(0.78f, 0.84f, 0.95f),
            WorldEventKind.Blackout => new Color(0.7f, 0.76f, 1f),
            WorldEventKind.ColdSnap => new Color(0.86f, 0.94f, 1f),
            _ => Colors.White,
        };

    /// <summary>Returns the banner text of an event, with the name of a place for the ones that have one.</summary>
    public static string Banner(WorldEventKind kind, string place = "")
        => kind switch
        {
            WorldEventKind.SupplyDrop => "A supply crate dropped nearby",
            WorldEventKind.Distress => $"You hear a distress signal from {place}",
            WorldEventKind.Convoy => "A wrecked convoy blocks the street ahead",
            WorldEventKind.Migration => "A column of the dead is shuffling through the streets",
            WorldEventKind.Storm => "A storm is rolling in",
            WorldEventKind.Blackout => "A blackout falls over the city",
            WorldEventKind.ColdSnap => "A cold snap grips the city",
            _ => string.Empty,
        };

    /// <summary>Returns the banner text for when a timed event ends.</summary>
    public static string EndBanner(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Storm => "The storm passes",
            WorldEventKind.Blackout => "The lights return",
            WorldEventKind.ColdSnap => "The cold eases",
            _ => string.Empty,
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
