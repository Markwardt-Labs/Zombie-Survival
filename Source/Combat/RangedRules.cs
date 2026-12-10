namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of firearms and bows: the ballistics table, which targets a shot hits, damage falloff, ammunition math and noise.</summary>
public static class RangedRules
{
    /// <summary>How far off the player's lane a target can stand and still be hit by a single bullet.</summary>
    public static readonly float LaneTolerance = 22f;

    /// <summary>How far off the line of a pellet a target is still hit.</summary>
    public static readonly float PelletHalfWidth = 15f;

    /// <summary>How much of its damage a bullet keeps for each target it has already gone through.</summary>
    public static readonly float PierceKeep = 0.7f;

    /// <summary>The largest radius at which a gunshot draws wandering zombies to the shooter.</summary>
    public static readonly float MaxLureRadius = 600f;

    /// <summary>How many seconds zombies drawn by a shot keep walking toward it.</summary>
    public static readonly float LureSeconds = 12f;

    /// <summary>Gets the noise a suppressor brings a loud weapon down to.</summary>
    public static readonly float SuppressedNoise = 120f;

    /// <summary>Gets every firearm and bow.</summary>
    public static IReadOnlyList<RangedSpec> All { get; } =
    [
        new() { Id = "crossbow", Ammo = "bolt", Damage = 40f, Range = 300f, Cooldown = 1.2f, Magazine = 1, Reload = 1.6f, Noise = 0f, Sound = "shot_crossbow" },
        new() { Id = "pistol", Ammo = "ammo_9mm", Damage = 22f, Range = 240f, Cooldown = 0.32f, Magazine = 10, Reload = 1.4f, Noise = 320f, Sound = "shot_pistol" },
        new() { Id = "revolver", Ammo = "ammo_9mm", Damage = 38f, Range = 260f, Cooldown = 0.62f, Magazine = 6, Reload = 2.5f, Noise = 380f, Sound = "shot_revolver" },
        new() { Id = "huntingrifle", Ammo = "ammo_rifle", Damage = 60f, Range = 360f, Cooldown = 1.1f, Magazine = 5, Reload = 2.2f, Noise = 420f, Sound = "shot_rifle", Pierce = 1 },
        new() { Id = "shotgun", Ammo = "ammo_shell", Damage = 8f, Range = 150f, Cooldown = 0.9f, Magazine = 6, Reload = 2.4f, Noise = 400f, Sound = "shot_shotgun", Pellets = 6, Cone = 0.3f, MaxTargets = 3 },
        new() { Id = "assaultrifle", Ammo = "ammo_rifle", Damage = 20f, Range = 330f, Cooldown = 0.11f, Magazine = 30, Reload = 2.5f, Noise = 420f, Sound = "shot_assault" },
        new() { Id = "pistolcrossbow", Ammo = "bolt", Damage = 28f, Range = 220f, Cooldown = 0.7f, Magazine = 1, Reload = 1.2f, Noise = 0f, Sound = "shot_crossbow" },
        new() { Id = "sawedoff", Ammo = "ammo_shell", Damage = 9f, Range = 140f, Cooldown = 0.7f, Magazine = 2, Reload = 2.2f, Noise = 420f, Sound = "shot_sawedoff", Pellets = 5, Cone = 0.4f, MaxTargets = 3 },
        new() { Id = "marshalrevolver", Ammo = "ammo_9mm", Damage = 46f, Range = 280f, Cooldown = 0.5f, Magazine = 6, Reload = 2f, Noise = 360f, Sound = "shot_revolver" },
        new() { Id = "callowayrifle", Ammo = "ammo_rifle", Damage = 68f, Range = 360f, Cooldown = 1f, Magazine = 5, Reload = 2f, Noise = 400f, Sound = "shot_rifle", Pierce = 1 },
        new() { Id = "bow", Ammo = "arrow", Damage = 26f, Range = 280f, Cooldown = 0.8f, Magazine = 1, Reload = 0.9f, Noise = 0f, Sound = "shot_bow" },
        new() { Id = "compoundbow", Ammo = "arrow", Damage = 34f, Range = 330f, Cooldown = 0.95f, Magazine = 1, Reload = 1.1f, Noise = 0f, Sound = "shot_bow", Pierce = 1 },
        new() { Id = "slingshot", Ammo = "slingstone", Damage = 11f, Range = 190f, Cooldown = 0.5f, Magazine = 1, Reload = 0.6f, Noise = 0f, Sound = "shot_sling" },
        new() { Id = "smg", Ammo = "ammo_9mm", Damage = 13f, Range = 200f, Cooldown = 0.08f, Magazine = 25, Reload = 2f, Noise = 360f, Sound = "shot_smg" },
        new() { Id = "nailgun", Ammo = "nails", Damage = 12f, Range = 140f, Cooldown = 0.4f, Magazine = 20, Reload = 1.9f, Noise = 130f, Sound = "shot_nailgun", PinSeconds = 1.5f },
    ];

    /// <summary>Returns the spec of a weapon item, or null when it is not a firearm or bow.</summary>
    public static RangedSpec? Of(string itemId)
        => All.FirstOrDefault(s => s.Id == itemId);

    /// <summary>Returns whether an item is a firearm or bow.</summary>
    public static bool IsRanged(string itemId)
        => Of(itemId) != null;

    /// <summary>Returns the share of a shot's damage that is left at a distance: bullets lose a little past half the range, pellets lose most of it.</summary>
    public static float Falloff(RangedSpec spec, float distance, float range)
    {
        float reach = Math.Max(1f, range);
        float t = Math.Clamp(distance / reach, 0f, 1f);
        if (spec.Spread)
        {
            return t <= 0.25f ? 1f : 1f - ((t - 0.25f) / 0.75f * 0.7f);
        }

        return t <= 0.5f ? 1f : 1f - ((t - 0.5f) / 0.5f * 0.2f);
    }

    /// <summary>Works out who a shot hits. A single bullet hits the first target inside the lane and goes through as many more as it can pierce, losing a share of its damage for each. A spread shot throws its pellets in a widening cone, each pellet hitting the first target on its line, and hits at most the weapon's maximum of different targets.</summary>
    public static List<ShotHit> Resolve(RangedSpec spec, float range, float damageFactor, IReadOnlyList<ShotTarget> targets, SeededRandom random)
    {
        List<ShotTarget> ahead = targets.Where(t => t.Ahead >= -8f && t.Ahead <= range).OrderBy(t => t.Ahead).ToList();
        return spec.Spread ? Pellets(spec, range, damageFactor, ahead, random) : Bullet(spec, range, damageFactor, ahead);
    }

    private static List<ShotHit> Bullet(RangedSpec spec, float range, float damageFactor, List<ShotTarget> ahead)
    {
        List<ShotHit> hits = [];
        float keep = 1f;
        foreach (ShotTarget target in ahead.Where(t => Math.Abs(t.Off) <= LaneTolerance))
        {
            hits.Add(new ShotHit(target.Id, spec.Damage * damageFactor * keep * Falloff(spec, Math.Max(0f, target.Ahead), range), 1, target.Ahead));
            keep *= PierceKeep;
            if (hits.Count > spec.Pierce)
            {
                break;
            }
        }

        return hits;
    }

    private static List<ShotHit> Pellets(RangedSpec spec, float range, float damageFactor, List<ShotTarget> ahead, SeededRandom random)
    {
        Dictionary<int, int> landed = [];
        Dictionary<int, ShotTarget> byId = ahead.ToDictionary(t => t.Id);
        for (int i = 0; i < spec.Pellets; i++)
        {
            // Pellets leave in evenly spaced slots across the cone, each nudged a little at random.
            float slope = ((((i + random.Float()) / spec.Pellets) * 2f) - 1f) * spec.Cone;
            foreach (ShotTarget target in ahead)
            {
                if (!landed.ContainsKey(target.Id) && landed.Count >= spec.MaxTargets)
                {
                    continue;
                }

                if (Math.Abs(target.Off - (slope * Math.Max(0f, target.Ahead))) <= PelletHalfWidth)
                {
                    landed[target.Id] = landed.GetValueOrDefault(target.Id) + 1;
                    break;
                }
            }
        }

        return landed
            .Select(l => new ShotHit(l.Key, l.Value * spec.Damage * damageFactor * Falloff(spec, Math.Max(0f, byId[l.Key].Ahead), range), l.Value, byId[l.Key].Ahead))
            .OrderBy(h => h.Ahead)
            .ToList();
    }

    /// <summary>Returns the chance that the ammunition of a weapon that hit can be picked up again: arrows more often than bolts, and no cartridge ever.</summary>
    public static float RecoveryChance(string ammo)
        => ammo switch
        {
            "arrow" => 0.4f,
            "bolt" => 0.3f,
            "slingstone" => 0.5f,
            _ => 0f,
        };

    /// <summary>Returns whether the ammunition of a hit comes back, given the marksmanship bonus on the chance and a roll from 0 to 1.</summary>
    public static bool Recovered(string ammo, float bonus, float roll)
        => RecoveryChance(ammo) > 0f && roll < Math.Clamp(RecoveryChance(ammo) + bonus, 0f, 0.9f);

    /// <summary>Returns how many rounds a reload moves from the bag into the weapon: as many as fit, never more than the bag holds.</summary>
    public static int ReloadAmount(int loaded, int magazine, int reserve)
        => Math.Clamp(Math.Min(magazine - loaded, reserve), 0, Math.Max(0, magazine));

    /// <summary>Returns whether a reload would do anything.</summary>
    public static bool CanReload(int loaded, int magazine, int reserve)
        => ReloadAmount(loaded, magazine, reserve) > 0;

    /// <summary>Returns the radius in which wandering zombies are drawn to a shot of a noise, or zero for a silent one.</summary>
    public static float LureRadius(float noise)
        => noise <= 0f ? 0f : Math.Min(MaxLureRadius, noise * 1.5f);
}
