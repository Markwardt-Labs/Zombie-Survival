namespace Markwardt.ZombieSurvival;

/// <summary>The numbers and pure rules of the bag gadgets: the whistle, firecrackers, flares and map fragments.</summary>
public static class GadgetRules
{
    /// <summary>How far a whistle blast carries, in pixels.</summary>
    public static readonly float WhistleRadius = 700f;

    /// <summary>How many seconds a lured zombie keeps walking toward a whistle.</summary>
    public static readonly float WhistleSeconds = 16f;

    /// <summary>How long the whistle needs before it can be blown again.</summary>
    public static readonly float WhistleCooldown = 2.5f;

    /// <summary>How far ahead of the thrower a firecracker lands.</summary>
    public static readonly float ThrowDistance = 160f;

    /// <summary>How long a thrown item is in the air.</summary>
    public static readonly float FlightSeconds = 0.5f;

    /// <summary>The kind of a thrown firecracker.</summary>
    public static readonly int ThrowFirecracker = 0;

    /// <summary>The kind of a thrown flare.</summary>
    public static readonly int ThrowFlare = 1;

    /// <summary>The kind of a thrown molotov.</summary>
    public static readonly int ThrowMolotov = 2;

    /// <summary>The kind of a thrown smoke bomb.</summary>
    public static readonly int ThrowSmoke = 3;

    /// <summary>The kind of a thrown flashbang.</summary>
    public static readonly int ThrowFlashbang = 4;

    /// <summary>The kind of a thrown pipe bomb.</summary>
    public static readonly int ThrowPipeBomb = 5;

    /// <summary>How far the flash of a flashbang dazes the dead.</summary>
    public static readonly float FlashRadius = 95f;

    /// <summary>How many seconds a flashbang leaves a zombie reeling; an elite shakes it off in a third of that.</summary>
    public static readonly float FlashStunSeconds = 4f;

    /// <summary>How far the bang of a flashbang carries to wandering zombies.</summary>
    public static readonly float FlashNoise = 360f;

    /// <summary>How many seconds a pipe bomb lies sputtering before it goes off.</summary>
    public static readonly float FuseSeconds = 2.8f;

    /// <summary>How far the hiss of a lit pipe bomb draws wanderers.</summary>
    public static readonly float FuseRadius = 240f;

    /// <summary>How far a pipe bomb blast hurts.</summary>
    public static readonly float BlastRadius = 85f;

    /// <summary>The damage of a pipe bomb at its middle and at the rim of the blast.</summary>
    public static readonly float BlastDamage = 120f;

    /// <summary>The damage of a pipe bomb at the rim of the blast.</summary>
    public static readonly float BlastRimDamage = 45f;

    /// <summary>How far the noise of a pipe bomb carries.</summary>
    public static readonly float BlastNoise = 600f;

    /// <summary>Returns the damage of a blast at a distance from it, or zero outside it.</summary>
    public static float BlastAt(float distance)
        => distance > BlastRadius ? 0f : BlastDamage + ((BlastRimDamage - BlastDamage) * Math.Clamp(distance / BlastRadius, 0f, 1f));

    /// <summary>Returns the seconds a flash leaves a zombie reeling: none for a hive mother, which has no eyes.</summary>
    public static float StunSeconds(ZombieKind kind, bool elite)
        => kind == ZombieKind.HiveMother ? 0f : elite ? FlashStunSeconds / 3f : FlashStunSeconds;

    /// <summary>Returns the seconds a flash leaves a hostile survivor reeling; a leader recovers as fast as an elite.</summary>
    public static float DazeSeconds(HostileKind kind)
        => kind == HostileKind.Leader ? FlashStunSeconds / 3f : FlashStunSeconds;

    /// <summary>Returns the bag item of a throw kind, the reverse of <see cref="ThrowKindOf"/>.</summary>
    public static string ItemOfThrow(int kind)
        => kind == ThrowFlare ? "flare" : kind == ThrowMolotov ? "molotov" : kind == ThrowSmoke ? "smokebomb" : kind == ThrowFlashbang ? "flashbang" : kind == ThrowPipeBomb ? "pipebomb" : "firecracker";

    /// <summary>Returns the throw kind of a bag item, or minus one when it is not thrown.</summary>
    public static int ThrowKindOf(string itemId)
        => itemId switch
        {
            "firecracker" => ThrowFirecracker,
            "flare" => ThrowFlare,
            "molotov" => ThrowMolotov,
            "smokebomb" => ThrowSmoke,
            "flashbang" => ThrowFlashbang,
            "pipebomb" => ThrowPipeBomb,
            _ => -1,
        };

    /// <summary>How far the flames of a molotov reach.</summary>
    public static readonly float FireRadius = 46f;

    /// <summary>How many seconds the flames of a molotov burn.</summary>
    public static readonly float FireSeconds = 7f;

    /// <summary>How much damage the flames do to each zombie in them every half second.</summary>
    public static readonly float FireDamage = 7f;

    /// <summary>How far a smoke cloud spreads.</summary>
    public static readonly float SmokeRadius = 110f;

    /// <summary>How many seconds a smoke cloud hangs in the air.</summary>
    public static readonly float SmokeSeconds = 14f;

    /// <summary>How many seconds pass between the effects of a ground patch.</summary>
    public static readonly float PatchPulse = 0.5f;

    /// <summary>How far a firecracker bang carries.</summary>
    public static readonly float FirecrackerRadius = 500f;

    /// <summary>How many seconds a lured zombie keeps walking toward a bang.</summary>
    public static readonly float FirecrackerSeconds = 14f;

    /// <summary>How long a flare burns.</summary>
    public static readonly float FlareSeconds = 25f;

    /// <summary>How close to a flare a zombie is dazzled and loses track of players.</summary>
    public static readonly float FlareGlare = 160f;

    /// <summary>How far away the stalkers are that come to a flare, since they are drawn to light.</summary>
    public static readonly float FlareStalkerRadius = 480f;

    /// <summary>How many unsearched containers make a building rich enough for a rumour of untouched rooms to name.</summary>
    public static readonly int RichContainers = 6;

    /// <summary>Gets the most flares that can burn at once in the whole world.</summary>
    public static readonly int MaxFlares = 12;

    /// <summary>Returns whether a zombie can be drawn off by a noise: an awake non elite zombie that is only wandering. One that is chasing keeps chasing.</summary>
    public static bool CanLure(LureCandidate zombie)
        => !zombie.Elite && zombie.State == ZombieState.Wander && zombie.Kind != ZombieKind.HiveMother;

    /// <summary>Picks the zombies a noise at a point draws in, as indices into the list.</summary>
    public static List<int> Lured(IReadOnlyList<LureCandidate> zombies, Vector2 source, float radius)
    {
        List<int> picked = [];
        for (int i = 0; i < zombies.Count; i++)
        {
            if (CanLure(zombies[i]) && zombies[i].Position.DistanceTo(source) <= radius)
            {
                picked.Add(i);
            }
        }

        return picked;
    }

    /// <summary>Returns whether a point is inside the smoke cloud set down at another.</summary>
    public static bool InSmoke(Vector2 point, Vector2 cloud)
        => point.DistanceTo(cloud) <= SmokeRadius;

    /// <summary>Returns whether a zombie is dazzled by a flare, so it loses track of players: any zombie but an elite or a stalker, which is drawn to the light instead.</summary>
    public static bool Dazzled(LureCandidate zombie, Vector2 flare)
        => !zombie.Elite && !DrawnToLight(zombie.Kind) && zombie.State is not (ZombieState.Dead or ZombieState.Dormant) && zombie.Position.DistanceTo(flare) <= FlareGlare;

    /// <summary>Returns whether a kind comes to a flare.</summary>
    public static bool DrawnToLight(ZombieKind kind)
        => kind == ZombieKind.Stalker;

    /// <summary>Returns whether a stalker, awake or lying in wait, comes to a flare at a point.</summary>
    public static bool StalkerComes(LureCandidate zombie, Vector2 flare)
        => !zombie.Elite && DrawnToLight(zombie.Kind) && zombie.State is ZombieState.Wander or ZombieState.Dormant && zombie.Position.DistanceTo(flare) <= FlareStalkerRadius;

    /// <summary>Finds where a throw lands: as far ahead as the distance allows along the thrower's row, backing off until the ground can be stood on.</summary>
    public static Vector2 Landing(Vector2 from, bool right, float distance, Func<Vector2, bool> canStand)
    {
        float sign = right ? 1f : -1f;
        for (float reach = distance; reach > 8f; reach -= 8f)
        {
            Vector2 point = from + new Vector2(sign * reach, 0f);
            if (canStand(point))
            {
                return point;
            }
        }

        return from;
    }

    /// <summary>Returns whether an item id is a gadget that can be used from the bag.</summary>
    public static bool IsBagGadget(string id)
        => id is "whistle" or "firecracker" or "flare" or "mapfragment" or "parchmentmap" or "molotov" or "smokebomb" or "caltrops" or "flashbang" or "pipebomb" or "oillantern";

    /// <summary>Picks the building a rumour of untouched rooms points at: the nearest with enough unsearched containers, or minus one when none qualifies. The distance of a candidate is made by the caller.</summary>
    public static int NearestRich(IEnumerable<MapCandidate> buildings)
    {
        MapCandidate? best = null;
        foreach (MapCandidate candidate in buildings)
        {
            if (candidate.Unsearched >= RichContainers && (best == null || candidate.Distance < best.Value.Distance))
            {
                best = candidate;
            }
        }

        return best?.Building ?? -1;
    }
}
