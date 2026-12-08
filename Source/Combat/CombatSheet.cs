namespace Markwardt.ZombieSurvival;

/// <summary>One weapon on the balance sheet.</summary>
/// <param name="Id">The item id.</param>
/// <param name="Ranged">Whether it is a firearm or bow.</param>
/// <param name="Dps">The damage a second while it keeps hitting, with a cut counted as its total bleed spread over the swings; a gun counts its reloads.</param>
/// <param name="Range">The reach of a swing or the range of a shot, in pixels.</param>
/// <param name="Noise">How far the dead hear it, in pixels.</param>
/// <param name="Lifetime">The damage it deals before it breaks, or for a gun per magazine of its ammunition.</param>
public sealed record WeaponRow(string Id, bool Ranged, float Dps, float Range, float Noise, float Lifetime);

/// <summary>One piece of armor or clothing on the balance sheet.</summary>
/// <param name="Id">The item id.</param>
/// <param name="Slot">Where it is worn.</param>
/// <param name="Protection">The share of damage it stops.</param>
/// <param name="Noise">The factor on footstep noise.</param>
/// <param name="Warmth">The warmth it gives back in a cold snap, less what heat takes away in a heat wave.</param>
/// <param name="Absorbs">The damage it stops in its life: each hit wears it by four fifths of the share it stops.</param>
public sealed record ArmorRow(string Id, ArmorSlot Slot, float Protection, float Noise, float Warmth, float Absorbs);

/// <summary>One kind of zombie on the balance sheet, at a group.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="Health">Its health at the group.</param>
/// <param name="Dps">The damage a second it deals while it is at the player.</param>
/// <param name="Speed">Its speed at the group.</param>
/// <param name="Notice">How far it notices a player.</param>
/// <param name="Value">A single number for how hard it is to put down and live: health over resistance times its damage a second.</param>
public sealed record ZombieRow(ZombieKind Kind, float Health, float Dps, float Speed, float Notice, float Value);

/// <summary>The balance sheets of combat, built from the same tables the game reads, so a new weapon, armor piece or kind of zombie shows up in them and the tests can hold it to sane bounds.</summary>
public static class CombatSheet
{
    /// <summary>Returns a row for every melee weapon in the catalog, every firearm and bow, and the thrown weapons, in id order.</summary>
    public static List<WeaponRow> Weapons()
    {
        List<WeaponRow> rows = [];
        foreach (ItemDef def in ItemCatalog.All.Where(i => i.IsWeapon && !RangedRules.IsRanged(i.Id) && i.Cooldown > 0f))
        {
            float swings = 1f / def.Cooldown;
            float bleed = WeaponEffectRules.Of(def.Id) is { Cuts: true } cut ? cut.BleedRate * cut.BleedSeconds * cut.BleedChance * swings : 0f;
            float dps = (def.Damage * swings) + (Math.Min(bleed, WeaponEffectRules.MaxBleedRate * 3f) * 0.5f);
            rows.Add(new WeaponRow(def.Id, false, dps, def.Reach, ModRules.AttackNoise(new ItemStack { Id = def.Id }), def.Damage * Math.Max(1, def.Durability)));
        }

        foreach (RangedSpec spec in RangedRules.All)
        {
            float perShot = spec.Damage * spec.Pellets * (spec.Pellets > 1 ? 0.55f : 1f);
            float cycle = (spec.Magazine * spec.Cooldown) + spec.Reload;
            rows.Add(new WeaponRow(spec.Id, true, perShot * spec.Magazine / cycle, spec.Range, spec.Noise, spec.Damage * spec.Pellets * spec.Magazine));
        }

        return rows.OrderBy(r => r.Id, StringComparer.Ordinal).ToList();
    }

    /// <summary>Returns a row for every worn piece: its protection, how loud it is and how it copes with the cold and the heat.</summary>
    public static List<ArmorRow> Armor()
        => ArmorRules.All.Select(a =>
        {
            ClothingTrait trait = ClothingRules.Of(a.Id);
            return new ArmorRow(a.Id, a.Slot, a.Reduction, trait.Noise, trait.Warm - trait.Hot + trait.Cool, a.Durability / 0.8f);
        }).OrderBy(r => r.Id, StringComparer.Ordinal).ToList();

    /// <summary>Returns a row for every kind of zombie at a group, with the health and speed the group adds.</summary>
    public static List<ZombieRow> Zombies(int group)
        => Enum.GetValues<ZombieKind>().Where(k => k != ZombieKind.Warden).Select(kind =>
        {
            ZombieStats stats = ZombieStats.For(kind);
            float health = stats.Health * ZombieRoster.HealthFactor(group);
            float dps = stats.Damage / stats.Cooldown;
            float speed = stats.Speed * ZombieRoster.SpeedFactor(group);
            return new ZombieRow(kind, health, dps, speed, stats.Detect, health / Math.Max(0.1f, 1f - stats.Resist) * dps);
        }).ToList();
}

/// <summary>Checks that no weapon makes the late waves a walk: it plays one player with one weapon against a horde of a group with the real zombie numbers, a few zombies in reach at a time, and reports how much of the player's health the horde takes before it is down. A weapon that clears a late horde for a small part of a life, with no armor and no help, would make the rest of the campaign pointless.</summary>
public static class ThreatModel
{
    /// <summary>The zombies of a horde that are at the player at once in the lane.</summary>
    public static readonly int InReach = 3;

    /// <summary>The share of swings that land on a moving crowd.</summary>
    public static readonly float HitRate = 0.8f;

    /// <summary>The seconds to turn to the next zombie after one falls.</summary>
    public static readonly float Retarget = 0.35f;

    /// <summary>How much of what the crowd could deal a player takes, since zombies arrive in a stream, stagger, are shoved and are dodged. Set so that a bat against a horde of 12 at group 2 costs about half a life.</summary>
    public static readonly float Exposure = 0.04f;

    /// <summary>The health of a player without armor.</summary>
    public static readonly float PlayerHealth = 100f;

    /// <summary>Returns the zombies of a horde of a size at a group, as the kinds the roster rolls for it, spread evenly over the rolls.</summary>
    public static List<ZombieKind> Horde(int group, int size)
        => Enumerable.Range(0, size).Select(i => ZombieRoster.Roll(ZombieSetting.Horde, group, (i + 0.5f) / size)).ToList();

    /// <summary>Returns the share of a player's health a horde takes while one weapon puts it down, never less than zero. A shot or a swing hits one target, a shotgun and a crowd pierce, so the model counts what a gun does to the first zombies at range for free: the first <c>range / speed</c> seconds are hits the horde cannot return.</summary>
    public static float HealthLost(WeaponRow weapon, int group, int size, float armor = 0f)
    {
        List<ZombieKind> horde = Horde(group, size);
        float clearSeconds = 0f;
        float taken = 0f;
        float free = weapon.Ranged ? Math.Max(0f, (weapon.Range - 60f) / 80f) : 0f;
        List<float> remaining = [];
        foreach (ZombieKind kind in horde)
        {
            ZombieStats stats = ZombieStats.For(kind);
            float health = stats.Health * ZombieRoster.HealthFactor(group) / Math.Max(0.1f, 1f - stats.Resist);
            remaining.Add(health);
        }

        float dps = weapon.Dps * HitRate;
        for (int i = 0; i < horde.Count; i++)
        {
            float time = (remaining[i] / dps) + Retarget;
            if (free > 0f)
            {
                float spent = Math.Min(free, time);
                free -= spent;
                time -= spent;
            }

            clearSeconds += time;
            int near = Math.Min(InReach, horde.Count - i);
            float incoming = horde.Skip(i).Take(near).Average(k => ZombieStats.For(k).Damage / ZombieStats.For(k).Cooldown);
            taken += time * near * incoming * Exposure;
        }

        return Math.Max(0f, taken * (1f - armor) / PlayerHealth);
    }
}
