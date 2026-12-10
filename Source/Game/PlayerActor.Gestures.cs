namespace Markwardt.ZombieSurvival;

public sealed partial class PlayerActor
{
    private static readonly int sitBit = 0x40;

    private float throwLeft;

    private bool sitting;

    private Sprite2D? log;

    /// <summary>The seconds a throw takes; the hands are empty for it and the held weapon comes back after.</summary>
    public static readonly float ThrowSeconds = 0.34f;

    /// <summary>Gets whether the arm is going through a throw.</summary>
    public bool Throwing => throwLeft > 0f;

    /// <summary>Gets whether the figure sits down, as by a campfire.</summary>
    public bool Sitting => sitting && !Dead && !IsHiding;

    /// <summary>Swings an empty arm for something thrown from the bag. The other machines see it through the clip and the empty weapon of the snapshot.</summary>
    public void Throw()
    {
        if (Dead || IsHiding)
        {
            return;
        }

        throwLeft = ThrowSeconds;
        attackCooldown = Math.Max(attackCooldown, ThrowSeconds);
        SetWeapon(WeaponStyle.None);
        sprite.AttackDuration = ThrowSeconds;
        sprite.Play(AnimClip.Attack, true);
    }

    /// <summary>Sits the figure down on a log, or gets it up again.</summary>
    public void SetSitting(bool value)
    {
        if (value == sitting)
        {
            return;
        }

        sitting = value;
        if (!sitting)
        {
            sprite.SetPose(null);
        }
    }

    private void UpdateGestures(float dt)
    {
        if (throwLeft > 0f)
        {
            throwLeft -= dt;
            if (throwLeft <= 0f && IsLocal)
            {
                RefreshFrames();
            }
        }

        if (log != null)
        {
            log.Visible = Sitting;
        }

        if (!Sitting || sprite.Clip != AnimClip.Idle)
        {
            return;
        }

        if (log == null)
        {
            log = new Sprite2D { Texture = SeatArt.Log(), Centered = false };
            AddChild(log);
            MoveChild(log, 0);
        }

        log.Visible = true;
        log.Position = new Vector2(sprite.FacingRight ? -16f : -2f, -SeatArt.LogHeight);
        // The pose is painted in the background the first time, so ask until it is there.
        if (IdleArt.Frames(ShownLook, NpcIdlePose.Sit) is { } frames)
        {
            sprite.SetPose(frames, NpcIdleRules.Rate(NpcIdlePose.Sit));
        }
    }
}
