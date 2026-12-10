namespace Markwardt.ZombieSurvival;

/// <summary>The numbers and pure rules of a waiting survivor defending themselves: when zombies can go after them, fight or flee, and how hard they are to kill.</summary>
public static class SurvivorDefenseRules
{
    /// <summary>The health of a waiting survivor, well above a party member's.</summary>
    public static readonly float MaxHealth = 150f;

    /// <summary>The share of each blow that gets through to a survivor.</summary>
    public static readonly float DamageTaken = 0.6f;

    /// <summary>The seconds a survivor cannot be hurt again after a blow.</summary>
    public static readonly float HitProtection = 0.8f;

    /// <summary>The health regained per second once no zombie has been near for <see cref="RegenDelay"/> seconds.</summary>
    public static readonly float RegenPerSecond = 0.8f;

    public static readonly float RegenDelay = 5f;

    /// <summary>The seconds a knocked down specialist lies before getting up, and the share of their health they get up with.</summary>
    public static readonly float DownSeconds = 20f;

    public static readonly float RiseShare = 0.5f;

    /// <summary>How far to each side and up and down from a player a survivor counts as in view (a little under the screen).</summary>
    public static readonly float ViewHalfWidth = 300f;

    public static readonly float ViewHalfHeight = 170f;

    /// <summary>The distance from every player beyond which a discovered survivor starts to be lost, and the seconds it must last.</summary>
    public static readonly float LoseDistance = 560f;

    public static readonly float LoseSeconds = 8f;

    /// <summary>How far away a zombie counts as a threat, measured with the vertical distance doubled.</summary>
    public static readonly float ThreatRadius = 260f;

    /// <summary>How far a survivor steps toward a zombie to hit it; beyond this they stand and wait.</summary>
    public static readonly float EngageRadius = 90f;

    /// <summary>The share of their strength the threat must fall below before a fleeing survivor stops running.</summary>
    public static readonly float CalmShare = 0.7f;

    /// <summary>The seconds a survivor who cannot get any further away must be stuck before they turn and fight.</summary>
    public static readonly float CorneredSeconds = 0.5f;

    /// <summary>The seconds one who turned to fight in a corner stands their ground before they try to run again.</summary>
    public static readonly float StandSeconds = 3f;

    /// <summary>Returns how much longer a runner stands their ground, given what was left and how long they have been unable to get further away.</summary>
    public static float Cornered(float standing, float stuck)
        => stuck >= CorneredSeconds ? StandSeconds : standing;

    /// <summary>Returns whether one first seen knocked down has lain too long to be falling still, so their figure only lies there, as for someone who joins later.</summary>
    public static bool LiesAlready(bool down, float lain)
        => down && lain >= 2f;

    /// <summary>The least seconds a runner keeps one way before they may turn round.</summary>
    public static readonly float FleeTurnSeconds = 1f;

    /// <summary>The least and most damage of one hit, the seconds between swings and how far a swing reaches.</summary>
    public static readonly float DamageMin = 7f;

    public static readonly float DamageMax = 12f;

    public static readonly float AttackCooldown = 1.1f;

    public static readonly float Reach = 28f;

    /// <summary>The walking speeds of a survivor running away, stepping up to a zombie and returning to their post.</summary>
    public static readonly float FleeSpeed = 100f;

    public static readonly float EngageSpeed = 70f;

    public static readonly float HomeSpeed = 45f;

    /// <summary>The seconds a dead survivor's body lies before it is gone.</summary>
    public static readonly float BodySeconds = 8f;

    /// <summary>Returns whether a player at an offset from a survivor can see them.</summary>
    public static bool Sees(float dx, float dy)
        => Math.Abs(dx) <= ViewHalfWidth && Math.Abs(dy) <= ViewHalfHeight;

    /// <summary>Returns the discovery after a tick. A survivor in view is discovered; a discovered one is lost after <see cref="LoseSeconds"/> with every player beyond <see cref="LoseDistance"/> (infinite when no player is in the zone). An undiscovered survivor stays so until seen.</summary>
    public static SurvivorDiscovery Discover(SurvivorDiscovery state, bool seen, float nearestDistance, float dt)
    {
        if (seen)
        {
            return new SurvivorDiscovery(true, 0f);
        }

        if (!state.Active)
        {
            return new SurvivorDiscovery(false, 0f);
        }

        if (nearestDistance <= LoseDistance)
        {
            return new SurvivorDiscovery(true, 0f);
        }

        float lost = state.LostSeconds + dt;
        return lost >= LoseSeconds ? new SurvivorDiscovery(false, 0f) : new SurvivorDiscovery(true, lost);
    }

    /// <summary>Returns how dangerous a zombie is to a survivor from its health and the damage it deals per second.</summary>
    public static float ThreatOf(float health, float damage, float cooldown)
        => (health / 60f) + (damage / Math.Max(0.1f, cooldown) / 8f);

    /// <summary>Returns the total threat a survivor can stand against: a soldier is braver than the rest.</summary>
    public static float Strength(SurvivorTrade trade)
        => trade == SurvivorTrade.Soldier ? 3.6f : 3f;

    /// <summary>Returns what a survivor does: fight any threat they can take, run from one that is too big. A fleeing survivor keeps running until the threat is well below their strength, and one with nowhere left to run fights.</summary>
    public static SurvivorStance Decide(float threat, float strength, bool fleeing, bool cornered)
    {
        if (threat <= 0f)
        {
            return SurvivorStance.Calm;
        }

        bool tooBig = threat > (fleeing ? strength * CalmShare : strength);
        return tooBig && !cornered ? SurvivorStance.Flee : SurvivorStance.Fight;
    }

    /// <summary>Returns the damage that gets through to a survivor from a blow.</summary>
    public static float Reduce(float damage)
        => Math.Max(1f, damage * DamageTaken);

    /// <summary>Returns the damage of a hit for a roll from zero to one.</summary>
    public static float Damage(float roll)
        => DamageMin + ((DamageMax - DamageMin) * Math.Clamp(roll, 0f, 1f));

    /// <summary>Returns the way a runner heads, -1 or 1, away from the middle of the threat. A runner already under way (a heading that is not zero) keeps it for <see cref="FleeTurnSeconds"/>, so zombies on both sides do not make them turn about again and again.</summary>
    public static float FleeHeading(float heading, float heldSeconds, float x, float threatX, bool facingRight)
    {
        if (heading != 0f && (heldSeconds < FleeTurnSeconds || Math.Abs(x - threatX) < 4f))
        {
            return heading;
        }

        if (Math.Abs(x - threatX) < 4f)
        {
            return facingRight ? 1f : -1f;
        }

        return x >= threatX ? 1f : -1f;
    }

    /// <summary>Returns what a blow did given the health left. A specialist is only knocked down, so a campaign can never lose the one it needs.</summary>
    public static SurvivorFall Fall(float healthLeft, bool specialist)
        => healthLeft > 0f ? SurvivorFall.Stands : specialist ? SurvivorFall.Down : SurvivorFall.Dead;

    /// <summary>Returns the health regained in a tick given the seconds without a threat.</summary>
    public static float Regen(float calmSeconds, float dt)
        => calmSeconds >= RegenDelay ? RegenPerSecond * dt : 0f;

    /// <summary>Returns how far a survivor's noise carries, which is what draws zombies once they are discovered.</summary>
    public static float Noise(bool attacking, bool moving)
        => attacking ? 240f : moving ? 110f : 70f;
}
