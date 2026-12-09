namespace Markwardt.ZombieSurvival;

public sealed partial class ZombieActor
{
    /// <summary>Gets or sets an idle to hold whatever the clock says, for automated runs.</summary>
    public ZombieIdle? ForcedIdle { get; set; }

    /// <summary>Gets the animation frame now shown, for automated runs.</summary>
    public int FrameNow => sprite.Frame;

    /// <summary>Gets the seconds the animation of this zombie starts into its cycle, for automated runs.</summary>
    public float GaitPhase => sprite.Phase;

    /// <summary>Gets whether a heap of rubble covers this zombie, for automated runs.</summary>
    public bool BuriedNow => mound != null;

    /// <summary>Gets whether the nest of a hive mother is drawn under this zombie, for automated runs.</summary>
    public bool NestShown => nest != null;

    /// <summary>Holds the figure in its attack clip at a share of the swing, so a check can look at the wind-up or the strike as long as it likes.</summary>
    public void DebugHoldBlow(float share)
    {
        sprite.AttackDuration = 600f;
        sprite.Play(AnimClip.Attack, true);
        sprite.Step(share * 600f);
    }

    /// <summary>Puts the zombie on fire or out, for automated runs.</summary>
    public void DebugBurn(bool burning, bool charredBody = false)
    {
        burnLeft = burning ? 600f : 0f;
        charred = charredBody;
    }

    /// <summary>Starts the ring of a bell now, for automated runs.</summary>
    public void DebugRing()
    {
        sinceRing = 0f;
    }

    /// <summary>Turns the figure to face left or right, for automated runs.</summary>
    public void DebugFace(bool right)
        => sprite.Face(right);
}
