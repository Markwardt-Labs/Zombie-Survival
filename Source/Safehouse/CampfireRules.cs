namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the campfire: where and when it can be lit, how long it burns, who it heals and how it turns the dead aside.</summary>
public static class CampfireRules
{
    /// <summary>How long a campfire burns.</summary>
    public static readonly float BurnSeconds = 360f;

    /// <summary>The seconds of burning left under which a campfire burns low.</summary>
    public static readonly float LowSeconds = 90f;

    /// <summary>The seconds of burning left under which a campfire is down to its embers.</summary>
    public static readonly float EmberSeconds = 30f;

    /// <summary>Returns how far a campfire has burned down from the seconds it has left: 0 burning well, 1 low and 2 down to embers.</summary>
    public static int Stage(float left)
        => left > LowSeconds ? 0 : left > EmberSeconds ? 1 : 2;

    /// <summary>Returns the share of full light and flame height of a campfire at a stage.</summary>
    public static (float Light, float Flame) Burn(int stage)
        => stage switch { 1 => (0.7f, 0.65f), 2 => (0.4f, 0.28f), _ => (1f, 1f) };

    /// <summary>The distance within which a campfire heals players.</summary>
    public static readonly float HealRadius = 80f;

    /// <summary>The seconds between one health point of healing and the next.</summary>
    public static readonly float HealInterval = 2f;

    /// <summary>The distance within which wandering zombies stay away from a campfire.</summary>
    public static readonly float KeepOutRadius = 140f;

    /// <summary>The radius of the light a campfire casts.</summary>
    public static readonly float LightRadius = 190f;

    /// <summary>The least distance between two campfires.</summary>
    public static readonly float Spacing = 120f;

    /// <summary>The most campfires burning in the city at once.</summary>
    public static readonly int MaxFires = 8;

    /// <summary>The distance within which a player can sit by a fire.</summary>
    public static readonly float SitRadius = 60f;

    /// <summary>How far in front of the player a new campfire is put.</summary>
    public static readonly float PlaceDistance = 34f;

    /// <summary>Returns whether an hour of the day is night: from dusk to just before dawn.</summary>
    public static bool IsNight(float hour)
        => hour >= 19.5f || hour < 6f;

    /// <summary>Returns why a campfire cannot be lit at a place, or null when it can. Only open streets work: not rooms, tunnels or the yard.</summary>
    public static string? PlaceBlocker(ZoneKind zone, float hour, Vector2 point, IEnumerable<Vector2> others, int burning)
    {
        if (zone != ZoneKind.Street)
        {
            return "A campfire needs an open street";
        }

        if (!IsNight(hour))
        {
            return "It is too bright to light a campfire";
        }

        if (others.Any(o => o.DistanceTo(point) < Spacing))
        {
            return "There is a fire here already";
        }

        return burning >= MaxFires ? "Too many fires burn in the city" : null;
    }

    /// <summary>Returns whether a player at a place is near enough to be healed by a fire.</summary>
    public static bool Heals(Vector2 player, Vector2 fire)
        => player.DistanceTo(fire) <= HealRadius;

    /// <summary>Returns whether a player at a place can sit by a fire.</summary>
    public static bool CanSit(Vector2 player, Vector2 fire)
        => player.DistanceTo(fire) <= SitRadius;

    /// <summary>Returns the direction a wandering zombie should walk: inside the glare it walks out, and near the edge it slides along it instead of going in. Zombies that chase are not affected, so this is only used by wanderers.</summary>
    public static Vector2 Deflect(Vector2 position, Vector2 direction, IEnumerable<Vector2> fires)
    {
        foreach (Vector2 fire in fires)
        {
            Vector2 offset = position - fire;
            float distance = offset.Length();
            if (distance >= KeepOutRadius + 18f)
            {
                continue;
            }

            Vector2 away = distance < 0.01f ? Vector2.Right : offset / distance;
            if (distance < KeepOutRadius)
            {
                return away;
            }

            float inward = direction.Dot(away);
            if (inward < 0f)
            {
                Vector2 along = direction - (away * inward);
                return along.LengthSquared() < 0.05f ? Vector2.Zero : along.Normalized();
            }
        }

        return direction;
    }
}
