namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what a zombie is up to before it chases: whether it senses someone just outside its notice, follows a noise, or is giving up. The stage is synced in the snapshot and drawn as a sway, a slow sweep of the head or a slump, and it grows more restless the poorer the weather makes its sight.</summary>
public static class ZombieAlertRules
{
    /// <summary>The stage of a zombie that has nothing on its mind.</summary>
    public static readonly int Calm = 0;

    /// <summary>The stage of a zombie that senses someone just outside its notice: it halts, turns and sways.</summary>
    public static readonly int Wary = 1;

    /// <summary>The stage of a zombie that follows a noise: its head sweeps from side to side.</summary>
    public static readonly int Searching = 2;

    /// <summary>The stage of a zombie that lost its quarry: it slumps and shuffles.</summary>
    public static readonly int GivingUp = 3;

    /// <summary>The share of its notice range, beyond that range, within which a zombie is wary.</summary>
    public static readonly float EdgeBand = 1.5f;

    /// <summary>The seconds a wary zombie stands before it goes on its way.</summary>
    public static readonly float WaryHold = 1.5f;

    /// <summary>Returns the bits of an alert stage in a zombie's synced tells, above the bits of the tells themselves.</summary>
    public static int Pack(int stage)
        => (stage & 3) << 8;

    /// <summary>Returns the alert stage held in a zombie's synced tells.</summary>
    public static int Unpack(int bits)
        => (bits >> 8) & 3;

    /// <summary>Returns the stage: chasing zombies are not alert (the doubt tells show them), a followed noise is searching, a lost quarry is giving up, someone at the edge is wary.</summary>
    public static int Stage(bool chasing, bool lured, bool givingUp, bool edge)
        => chasing ? Calm : lured ? Searching : givingUp ? GivingUp : edge ? Wary : Calm;

    /// <summary>Returns whether a wary zombie stands still: only for the first seconds, so a person can slip by but never freezes a zombie for good.</summary>
    public static bool Halts(int stage, float waryTime)
        => stage == Wary && waryTime < WaryHold;

    /// <summary>Returns how much more a sway shows in bad weather: a detect factor of 1 is clear sight, lower is rain, fog or storm.</summary>
    public static float Restlessness(float detect)
        => 1f + (Math.Clamp(1f - detect, 0f, 0.5f) * 3f);

    /// <summary>Returns the posture of an alert zombie at a moment, or the posture it already has when it is doing something else.</summary>
    public static FigurePosture Adjust(FigurePosture posture, int stage, float time, float detect)
    {
        if (stage == Calm || posture.Lean != 0f || posture.Squash != 1f || posture.Shake != 0f)
        {
            return posture;
        }

        float restless = Restlessness(detect);
        return stage switch
        {
            1 => posture with { Lean = 0.03f + (MathF.Sin(time * 2.6f) * 0.07f * restless) },
            2 => posture with { Lean = MathF.Sin(time * 1.5f) * 0.1f },
            _ => posture with { Lean = 0.11f, Squash = 0.96f, Rate = 0.7f },
        };
    }

    /// <summary>Returns the scale of the dust a sprinting step kicks up: rain, fog and storm muffle it.</summary>
    public static float PuffScale(float noiseFactor)
        => Math.Clamp(noiseFactor, 0.5f, 1f);
}
