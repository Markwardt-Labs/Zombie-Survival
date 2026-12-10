namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the fifth round zombie behaviours, each a small change to what an awake zombie does that the host applies through the hooks that were already there: wandering packs follow a noise together, the dead shamble more at night and doze by day, they shy from open fire, a hammered door calls its neighbours and a badly hurt player is smelt from further away.</summary>
public static class ZombieBehaviorRules
{
    /// <summary>The distance within which a wanderer follows a neighbour that was drawn to a noise.</summary>
    public static readonly float PackRadius = 110f;

    /// <summary>The chance that a wanderer near a lured one follows it.</summary>
    public static readonly float PackChance = 0.55f;

    /// <summary>The factor on wandering pace outdoors at night.</summary>
    public static readonly float NightPace = 1.3f;

    /// <summary>The chance a wanderer stands still when it picks a new heading: more in the daylight, when the streets are quiet.</summary>
    public static float IdleChance(bool night, bool outdoors)
        => outdoors && !night ? 0.55f : 0.4f;

    /// <summary>Returns the factor on the pace of a wandering zombie.</summary>
    public static float WanderPace(bool night, bool outdoors)
        => night && outdoors ? NightPace : 1f;

    /// <summary>The distance at which a wanderer turns from open fire.</summary>
    public static readonly float FireShyRadius = 90f;

    /// <summary>The distance within which a hammered door draws wanderers.</summary>
    public static readonly float BashAlertRadius = 240f;

    /// <summary>The seconds the wanderers drawn by a hammered door keep walking to it.</summary>
    public static readonly float BashAlertSeconds = 6f;

    /// <summary>The seconds before the same door calls again.</summary>
    public static readonly float BashAlertCooldown = 4f;

    /// <summary>The share of health below which a player is smelt from further away.</summary>
    public static readonly float ScentBelow = 0.4f;

    /// <summary>The most the notice range grows for a player on the edge of death.</summary>
    public static readonly float ScentMost = 0.35f;

    /// <summary>Returns the wanderers that follow the zombies a noise drew: any that can still be lured, within <see cref="PackRadius"/> of one that was picked and not picked itself, when its roll (0 to 1, one per candidate) is under <see cref="PackChance"/>.</summary>
    public static List<int> PackFollowers(IReadOnlyList<LureCandidate> zombies, IReadOnlyCollection<int> picked, Func<float> roll)
    {
        List<int> followers = [];
        for (int i = 0; i < zombies.Count; i++)
        {
            if (picked.Contains(i) || !GadgetRules.CanLure(zombies[i]))
            {
                continue;
            }

            bool near = picked.Any(p => zombies[p].Position.DistanceTo(zombies[i].Position) <= PackRadius);
            if (near && roll() < PackChance)
            {
                followers.Add(i);
            }
        }

        return followers;
    }

    /// <summary>The distance within which a zombie at ease huddles round a fire. A campfire keeps wanderers out of its ring, so this reaches well past the ring or no zombie would ever be seen standing round one.</summary>
    public static readonly float HuddleRadius = 200f;

    /// <summary>Returns the fire a zombie at a position huddles round, the first within <see cref="HuddleRadius"/>, or null.</summary>
    public static Vector2? HuddleAt(Vector2 position, IEnumerable<Vector2> fires)
    {
        foreach (Vector2 fire in fires)
        {
            if (fire.DistanceTo(position) < HuddleRadius)
            {
                return fire;
            }
        }

        return null;
    }

    /// <summary>Turns a wandering heading away from the nearest open fire within <see cref="FireShyRadius"/>; with no fire near it is unchanged.</summary>
    public static Vector2 FireShy(Vector2 position, Vector2 direction, IEnumerable<Vector2> fires)
    {
        Vector2? nearest = null;
        float best = FireShyRadius;
        foreach (Vector2 fire in fires)
        {
            float distance = fire.DistanceTo(position);
            if (distance < best)
            {
                best = distance;
                nearest = fire;
            }
        }

        if (nearest is not { } at)
        {
            return direction;
        }

        Vector2 away = (position - at).Normalized();
        if (away == Vector2.Zero)
        {
            away = Vector2.Right;
        }

        return direction.Dot(away) >= 0f ? direction : away;
    }

    /// <summary>Returns the factor on how far a zombie notices a player of a given health: a player below <see cref="ScentBelow"/> of their health smells of blood, up to <see cref="ScentMost"/> more at the edge of death.</summary>
    public static float WoundScent(float health, float maxHealth)
    {
        float share = maxHealth <= 0f ? 1f : Math.Clamp(health / maxHealth, 0f, 1f);
        return share >= ScentBelow ? 1f : 1f + (ScentMost * (1f - (share / ScentBelow)));
    }

    /// <summary>The seconds a zombie goes on sniffing after it caught the smell of a badly hurt player.</summary>
    public static readonly float SniffSeconds = 1.6f;

    /// <summary>Returns whether a zombie smells a player: hurt enough to carry (<see cref="WoundScent"/>) and no further than just past its notice.</summary>
    public static bool Smells(float health, float maxHealth, float distance, float range)
        => WoundScent(health, maxHealth) > 1f && distance <= range * ZombieAlertRules.EdgeBand;

    /// <summary>Returns whether a door that was hammered may call the dead again, given the seconds since it last did.</summary>
    public static bool MayCall(float sinceLastCall)
        => sinceLastCall >= BashAlertCooldown;

    /// <summary>Returns the factor on the notice range of a kind: a prowler sees nearly half as far again by night and is dull by day.</summary>
    public static float KindNotice(ZombieKind kind, bool night)
        => kind == ZombieKind.Prowler ? (night ? 1.45f : 0.75f) : 1f;
}
