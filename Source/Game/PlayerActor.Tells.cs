namespace Markwardt.ZombieSurvival;

public sealed partial class PlayerActor
{
    /// <summary>Gets whether the player is crouching: slower, quieter and harder to notice, with a lowered body and flashlight. Remote players follow what their machine sends.</summary>
    public bool Crouched => crouched && !Dead && !IsHiding;

    /// <summary>Gets whether the player is walking or running now.</summary>
    public bool Moving => moving;

    /// <summary>Gets whether the player is out of breath and cannot sprint yet.</summary>
    public bool Winded => sprintGate.Winded;

    /// <summary>Gets whether a grip holds the player's feet.</summary>
    public bool Slowed => slowTime > 0f;

    /// <summary>Gets the tells of the player now showing, from conditions and the crouch.</summary>
    public FigureTell ShownTells => Dead || IsHiding ? FigureTell.None : conditionTells | (crouched ? FigureTell.Crouched : FigureTell.None);

    /// <summary>Gets the figure tells that sit on this player.</summary>
    public FigureTells Tells => tells;

    /// <summary>Sets the condition tells of the local player: bleeding, a bandage, a chill, soaked clothes. They are computed on this machine from its own conditions and never sent.</summary>
    public void SetConditionTells(FigureTell value)
    {
        conditionTells = value;
    }

    /// <summary>Gets or sets the seconds of charge the flashlight has left; the beam dims and flickers in the last twenty.</summary>
    public float BeamSeconds
    {
        get => beamSeconds;
        set => beamSeconds = value;
    }

    /// <summary>Plays a one off tell on the figure, such as the ring of a level up.</summary>
    public void Pulse(TellPulse pulse, int amount = 1)
    {
        tells.Height = sprite.BodyHeight;
        tells.Pulse(pulse, amount);
    }

    /// <summary>Shows a skill level in the color of its skill, with a second ring when it unlocked a perk.</summary>
    public void SkillRing(SkillKind kind, bool perk)
    {
        tells.Height = sprite.BodyHeight;
        tells.SkillRing(SkillBadgeRules.ColorOf((int)kind), perk);
    }

    /// <summary>Shows the zombie powers the base has researched as dots round the feet.</summary>
    public void SetPowers(int mask)
        => tells.SetPowers(mask);

    private void UpdateTells()
    {
        FigureTell shown = ShownTells;
        if (IsLocal)
        {
            if (Slowed)
            {
                shown |= FigureTell.Slowed;
            }

            if (Winded && !Dead)
            {
                shown |= FigureTell.Winded;
            }
        }

        if (crouched && !Dead && !IsHiding && FigureTellRules.InShade(true, world.StealthFactor(this)))
        {
            shown |= FigureTell.Shadowed;
        }

        tells.Facing = sprite.FacingRight ? 1f : -1f;
        tells.Height = sprite.BodyHeight;

        tells.Set(shown);
        sprite.SetPosture(FigureTellRules.Posture(shown));
    }
}
