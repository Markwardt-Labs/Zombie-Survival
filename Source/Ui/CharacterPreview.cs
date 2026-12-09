namespace Markwardt.ZombieSurvival;

/// <summary>A framed, enlarged and animated view of a survivor, used wherever the player picks or sees their character.</summary>
public sealed partial class CharacterPreview : Control
{
    private readonly ActorSprite actor = new() { NightLift = false };

    private readonly float zoom;

    private AnimClip resting = AnimClip.Idle;

    private float turnClock;

    private SurvivorLook look;

    public CharacterPreview(SurvivorLook look, float zoom, WeaponStyle weapon = WeaponStyle.None)
    {
        this.look = look;
        this.zoom = zoom;
        Weapon = weapon;
        CustomMinimumSize = new Vector2(64f * zoom * 0.82f, 64f * zoom * 0.96f);
        ClipContents = true;
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        actor.Scale = new Vector2(zoom, zoom);
        AddChild(actor);
        actor.SetFrames(ArtLibrary.Survivor(look, weapon), 22);
        actor.Play(AnimClip.Idle);
    }

    /// <summary>Gets or sets whether the figure turns about by itself every few seconds so the whole outfit can be seen; the Turn button stops it.</summary>
    public bool AutoTurn { get; set; } = true;

    /// <summary>Gets the weapon held in the preview.</summary>
    public WeaponStyle Weapon { get; }

    /// <summary>Gets the look shown.</summary>
    public SurvivorLook Look => look;

    /// <summary>Gets whether the figure faces right.</summary>
    public bool FacingRight => actor.FacingRight;

    /// <summary>Changes the survivor shown.</summary>
    public void SetLook(SurvivorLook newLook)
    {
        look = newLook;
        actor.SetFrames(ArtLibrary.Survivor(look, Weapon), 22);
    }

    /// <summary>Loops a clip, such as idle or walk.</summary>
    public void Loop(AnimClip clip)
    {
        resting = clip;
        actor.Play(clip, true);
    }

    /// <summary>Plays the attack once, then goes back to the looping clip.</summary>
    public void Swing()
        => actor.Play(AnimClip.Attack, true);

    /// <summary>Turns the figure around.</summary>
    public void Turn()
        => actor.Face(!actor.FacingRight);

    public override void _Process(double delta)
    {
        actor.Step((float)delta);
        turnClock += (float)delta;
        if (AutoTurn && turnClock > 3.2f)
        {
            turnClock = 0f;
            actor.Face(!actor.FacingRight);
        }

        if (actor.Clip == AnimClip.Attack && actor.Finished)
        {
            actor.Play(resting, true);
        }

        actor.Position = new Vector2(Size.X / 2f, Size.Y - (6f * zoom));
    }

    public override void _Draw()
    {
        Rect2 area = new(Vector2.Zero, Size);
        DrawRect(area, new Color(0.1f, 0.09f, 0.13f));
        DrawRect(new Rect2(0, Size.Y * 0.62f, Size.X, Size.Y * 0.38f), new Color(0.16f, 0.14f, 0.17f));
        DrawRect(new Rect2(0, Size.Y * 0.62f, Size.X, 2), new Color(0.3f, 0.24f, 0.2f));
        DrawRect(area, new Color(0.5f, 0.34f, 0.2f), false, 2f);
    }
}
