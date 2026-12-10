namespace Markwardt.ZombieSurvival;

public sealed partial class PlayerActor
{
    private static readonly int sitBit = 0x40;

    private float throwLeft;

    private FigureSwing swing;

    // Set once this player has swung with a swing of their own, so its frames are painted ahead from then on.
    private FigureSwing knownSwing;

    private bool sitting;

    private SearchStance searchStance;

    private int plainBlows;

    private Sprite2D? log;

    /// <summary>The seconds a throw takes; the hands are empty for it and the held weapon comes back after.</summary>
    public static readonly float ThrowSeconds = 0.4f;

    /// <summary>Gets whether the arm is going through a throw.</summary>
    public bool Throwing => throwLeft > 0f;

    /// <summary>Gets whether the figure sits down, as by a campfire.</summary>
    public bool Sitting => sitting && !Dead && !IsHiding;

    /// <summary>Throws overhand something from the bag. The other machines see it through the clip and the empty weapon of the snapshot.</summary>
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
        swing = FigureSwing.Throw;
        sprite.Play(AnimClip.Attack, true);
        ShowSwing();
    }

    // Puts the frames of the swing on the attack clip; while they are still being painted the plain swing shows.
    private void ShowSwing()
    {
        if (swing == FigureSwing.None || sprite.Clip != AnimClip.Attack)
        {
            return;
        }

        if (swing is FigureSwing.Heavy or FigureSwing.Whirl)
        {
            knownSwing = swing;
        }

        bool thrown = swing == FigureSwing.Throw;
        if (GestureArt.Frames(ShownLook, thrown ? WeaponStyle.None : Weapon, thrown ? 0 : WeaponCode, swing) is { } frames)
        {
            sprite.SetGesture(frames);
        }
    }

    // Stands the figure up to the search; while the frames are still being painted the crouch of the sheet shows.
    private void ShowStance(SearchStance stance)
    {
        // Asked every frame of a search, so frames already on the figure are not looked up again.
        if (stance == searchStance && sprite.Stancing)
        {
            return;
        }

        searchStance = stance;
        if (stance == SearchStance.Kneel)
        {
            sprite.SetStance(null);
        }
        else if (GestureArt.Search(ShownLook, Weapon, WeaponCode, stance) is { } frames)
        {
            sprite.SetStance(frames);
        }
    }

    // Paints the gestures of this look ahead, so the first throw or swing does not show a plain punch.
    private void PrepareGestures()
    {
        // Frames are only worth painting for a figure that is in the world.
        if (!IsInsideTree())
        {
            return;
        }

        SurvivorLook look = ShownLook;
        GestureArt.Prepare(look, WeaponStyle.None, 0, FigureSwing.None);
        GestureArt.Prepare(look, WeaponStyle.None, 0, FigureSwing.Throw);
        FigureSwing melee = IsLocal ? SwingRules.ForMelee(world.Skills.Level(SkillKind.Melee)) : knownSwing;
        if (IsLocal && !Throwing)
        {
            GestureArt.PrepareSearch(look, Weapon, WeaponCode, SearchStance.Stoop);
            GestureArt.PrepareSearch(look, Weapon, WeaponCode, SearchStance.Reach);
        }

        if (Throwing || HeldRanged != null || RangedStyle(Weapon))
        {
            return;
        }

        if (melee != FigureSwing.None)
        {
            GestureArt.Prepare(look, Weapon, WeaponCode, melee);
        }
        else
        {
            GestureArt.Prepare(look, Weapon, WeaponCode, FigureSwing.Backhand);
            GestureArt.Prepare(look, Weapon, WeaponCode, FigureSwing.Sweep);
        }
    }

    private static bool RangedStyle(WeaponStyle style)
        => style is WeaponStyle.Pistol or WeaponStyle.Rifle or WeaponStyle.Shotgun or WeaponStyle.Crossbow;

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
        if (sprite.Clip == AnimClip.Attack && !sprite.Gesturing && sprite.AttackProgress < 0.3f)
        {
            ShowSwing();
        }

        // A change of weapon, or frames still being painted, left the crouch showing.
        if (sprite.Clip == AnimClip.Search && searchStance != SearchStance.Kneel && !sprite.Stancing)
        {
            ShowStance(searchStance);
        }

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

        UpdateHandOver(dt);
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
        if (handing == null && IdleArt.Frames(ShownLook, NpcIdlePose.Sit) is { } frames)
        {
            sprite.SetPose(frames, NpcIdleRules.Rate(NpcIdlePose.Sit));
        }
    }
}
