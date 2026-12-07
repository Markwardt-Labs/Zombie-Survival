namespace Markwardt.ZombieSurvival;

/// <summary>The illness of the local player: an infection until cured and sickness for a while. It belongs to the machine of the player.</summary>
public sealed class IllnessState
{
    private float drain;

    /// <summary>Gets whether the player is infected.</summary>
    public bool Infected { get; private set; }

    /// <summary>Gets the seconds of sickness left.</summary>
    public float SickLeft { get; private set; }

    /// <summary>Gets whether the player is sick from dirty water.</summary>
    public bool Sick => SickLeft > 0f;

    /// <summary>Gets the stamina recovery factor now.</summary>
    public float StaminaFactor => IllnessRules.StaminaFactor(Infected, Sick);

    /// <summary>Gets the walking speed factor now.</summary>
    public float SpeedFactor => IllnessRules.SpeedFactor(Sick);

    /// <summary>Gets the factor on healing from items now.</summary>
    public float HealFactor => IllnessRules.HealFactor(Sick);

    /// <summary>Infects the player. Returns false when already infected.</summary>
    public bool Infect()
    {
        if (Infected)
        {
            return false;
        }

        Infected = true;
        drain = 0f;
        return true;
    }

    /// <summary>Cures an infection. Returns false when there was none.</summary>
    public bool Cure()
    {
        bool was = Infected;
        Infected = false;
        drain = 0f;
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
    public void Load(bool infected, float sickLeft)
    {
        Infected = infected;
        SickLeft = Math.Max(0f, sickLeft);
        drain = 0f;
    }

    /// <summary>Passes time and returns the health the infection takes now, never taking the player under the floor.</summary>
    public float Tick(float seconds, float health)
    {
        SickLeft = Math.Max(0f, SickLeft - seconds);
        if (!Infected)
        {
            return 0f;
        }

        drain += seconds;
        float taken = 0f;
        while (drain >= IllnessRules.DrainInterval)
        {
            drain -= IllnessRules.DrainInterval;
            taken += 1f;
        }

        return Math.Min(taken, Math.Max(0f, health - IllnessRules.HealthFloor));
    }
}
