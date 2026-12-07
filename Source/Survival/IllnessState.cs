namespace Markwardt.ZombieSurvival;

/// <summary>The water sickness of the local player. It belongs to the machine of the player.</summary>
public sealed class IllnessState
{
    /// <summary>Gets the seconds of sickness left.</summary>
    public float SickLeft { get; private set; }

    /// <summary>Gets whether the player is sick from dirty water.</summary>
    public bool Sick => SickLeft > 0f;

    /// <summary>Gets the stamina recovery factor now.</summary>
    public float StaminaFactor => IllnessRules.StaminaFactor(Sick);

    /// <summary>Gets the walking speed factor now.</summary>
    public float SpeedFactor => IllnessRules.SpeedFactor(Sick);

    /// <summary>Gets the factor on healing from items now.</summary>
    public float HealFactor => IllnessRules.HealFactor(Sick);

    /// <summary>Cures the sickness. Returns false when the player was not sick.</summary>
    public bool Cure()
    {
        bool was = Sick;
        SickLeft = 0f;
        return was;
    }

    /// <summary>Makes the player sick for the time, or longer if sicker already. Returns false when already sick for at least as long.</summary>
    public bool Sicken(float seconds)
    {
        if (SickLeft >= seconds)
        {
            return false;
        }

        SickLeft = seconds;
        return true;
    }

    /// <summary>Sets the state from a save.</summary>
    public void Load(float sickLeft)
        => SickLeft = Math.Max(0f, sickLeft);

    /// <summary>Passes time.</summary>
    public void Tick(float seconds)
        => SickLeft = Math.Max(0f, SickLeft - seconds);
}
