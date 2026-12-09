namespace Markwardt.ZombieSurvival;

/// <summary>Decides whether a player may sprint. Running dry makes the player winded: sprinting stays off until some stamina has come back, so holding the key gives repeated bursts instead of a permanent stall.</summary>
public sealed class SprintGate
{
    /// <summary>Gets the stamina at or below which the player is out of breath.</summary>
    public static readonly float ExhaustedAt = 2f;

    /// <summary>Gets the stamina a winded player needs before sprinting again, about a second of sprint.</summary>
    public static readonly float ResumeAt = 28f;

    /// <summary>Gets whether the player is winded.</summary>
    public bool Winded { get; private set; }

    /// <summary>Returns whether sprinting is allowed at a stamina, updating whether the player is winded.</summary>
    public bool Allows(float stamina)
    {
        if (stamina <= ExhaustedAt)
        {
            Winded = true;
        }
        else if (stamina >= ResumeAt)
        {
            Winded = false;
        }

        return !Winded;
    }

    /// <summary>Lets the breath come back while the sprint key is up, so the figure straightens once there is stamina for another burst.</summary>
    public void Recover(float stamina)
    {
        if (stamina >= ResumeAt)
        {
            Winded = false;
        }
    }

    /// <summary>Clears being winded, such as after a revive.</summary>
    public void Reset()
        => Winded = false;
}
