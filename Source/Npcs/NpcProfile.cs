namespace Markwardt.ZombieSurvival;

/// <summary>How tough a person is and how they fight.</summary>
/// <param name="MaxHealth">The health of the person.</param>
/// <param name="DamageTaken">The share of each blow that gets through.</param>
/// <param name="DamageMin">The least damage of one hit.</param>
/// <param name="DamageMax">The most damage of one hit.</param>
/// <param name="Cooldown">The seconds between two swings.</param>
/// <param name="Weapon">What the figure holds.</param>
public sealed record NpcProfile(float MaxHealth, float DamageTaken, float DamageMin, float DamageMax, float Cooldown, WeaponStyle Weapon)
{
    /// <summary>Gets the combat power: what the person is worth against zombies, from health, armor and weapon (see <see cref="NpcRules.PowerOf"/>).</summary>
    public float Power => NpcRules.PowerOf(MaxHealth, DamageTaken, (DamageMin + DamageMax) / 2f, Cooldown);

    /// <summary>Returns the damage of a hit for a roll from zero to one.</summary>
    public float Damage(float roll)
        => DamageMin + ((DamageMax - DamageMin) * Math.Clamp(roll, 0f, 1f));
}
