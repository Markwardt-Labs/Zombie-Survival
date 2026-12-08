namespace Markwardt.ZombieSurvival;

/// <summary>Draws one animated figure standing on its origin, with a contact shadow, and can flip to face left.</summary>
public sealed partial class ActorSprite : Node2D
{
    private readonly Sprite2D body = new() { Centered = false };

    private readonly Sprite2D shadow = new() { Centered = true };

    private FigureFrames? frames;

    private (Func<bool> Ready, Func<FigureFrames> Frames, int Shadow)? pending;

    private float time;

    private bool hitReported;

    public ActorSprite()
    {
        SetProcess(false);
        AddChild(shadow);
        AddChild(body);
        shadow.Texture = ArtLibrary.Shadow(22);
        shadow.Position = new Vector2(0, 0);
    }

    /// <summary>Gets the clip now playing.</summary>
    public AnimClip Clip { get; private set; } = AnimClip.Idle;

    /// <summary>Gets or sets how long an attack clip takes in seconds.</summary>
    public float AttackDuration { get; set; } = 0.5f;

    /// <summary>Gets whether the figure faces right.</summary>
    public bool FacingRight { get; private set; } = true;

    /// <summary>Gets whether a non looping clip has played to its end.</summary>
    public bool Finished { get; private set; }

    /// <summary>Gets the frame number now shown.</summary>
    public int Frame { get; private set; }

    /// <summary>Raised once per attack when the blow lands.</summary>
    public event Action? Hit;

    /// <summary>Sets the figure frames to use.</summary>
    public void SetFrames(FigureFrames set, int shadowWidth = 22)
    {
        frames = set;
        shadow.Texture = ArtLibrary.Shadow(shadowWidth);
        Show(Clip, time);
    }

    /// <summary>Shows a survivor. If its frames are not painted yet they are painted in the background and the figure keeps what it shows until they are ready (nothing, for a new figure), so a look nobody has seen yet never costs a frame.</summary>
    public void ShowSurvivor(SurvivorLook look, WeaponStyle weapon, int shadowWidth = 22)
        => ShowWhenReady(() => ArtLibrary.PrepareSurvivor(look, weapon), () => ArtLibrary.SurvivorReady(look, weapon), () => ArtLibrary.Survivor(look, weapon), shadowWidth);

    /// <summary>Shows a zombie of a kind and variant, like <see cref="ShowSurvivor"/>.</summary>
    public void ShowZombie(ZombieKind kind, int variant, int shadowWidth = 22)
        => ShowWhenReady(() => ArtLibrary.PrepareZombie(kind, variant), () => ArtLibrary.ZombieReady(kind, variant), () => ArtLibrary.Zombie(kind, variant), shadowWidth);

    /// <summary>Shows an enemy survivor, like <see cref="ShowSurvivor"/>.</summary>
    public void ShowHostile(HostileKind kind, int variant, int shadowWidth = 22, District? district = null)
        => ShowWhenReady(() => ArtLibrary.PrepareHostile(kind, variant, district), () => ArtLibrary.HostileReady(kind, variant, district), () => ArtLibrary.Hostile(kind, variant, district), shadowWidth);

    public override void _Process(double delta)
    {
        if (pending is { } wait && wait.Ready())
        {
            pending = null;
            SetProcess(false);
            SetFrames(wait.Frames(), wait.Shadow);
        }
    }

    private void ShowWhenReady(Action prepare, Func<bool> ready, Func<FigureFrames> get, int shadowWidth)
    {
        if (ready())
        {
            pending = null;
            SetProcess(false);
            SetFrames(get(), shadowWidth);
            return;
        }

        prepare();
        pending = (ready, get, shadowWidth);
        SetProcess(true);
    }

    /// <summary>Turns the figure to face left or right.</summary>
    public void Face(bool right)
    {
        if (FacingRight == right)
        {
            return;
        }

        FacingRight = right;
        Show(Clip, time);
    }

    /// <summary>Starts a clip; asking for the one already playing does nothing unless restarting.</summary>
    public void Play(AnimClip clip, bool restart = false)
    {
        if (clip == Clip && !restart)
        {
            return;
        }

        Clip = clip;
        time = 0;
        Finished = false;
        hitReported = false;
        Show(clip, 0);
    }

    /// <summary>Advances the animation.</summary>
    public void Step(float delta)
    {
        if (frames == null)
        {
            return;
        }

        time += delta;
        Show(Clip, time);
    }

    private void Show(AnimClip clip, float at)
    {
        if (frames == null)
        {
            return;
        }

        Texture2D[] list;
        int frame;
        switch (clip)
        {
            case AnimClip.Walk:
                list = frames.Walk;
                frame = (int)(at * 9f) % list.Length;
                break;
            case AnimClip.Run:
                list = frames.Sprint;
                frame = (int)(at * 12f) % list.Length;
                break;
            case AnimClip.Search:
                list = frames.Search;
                frame = (int)(at * 6.5f) % list.Length;
                break;
            case AnimClip.Attack:
                list = frames.Attack;
                float progress = Math.Clamp(at / Math.Max(0.05f, AttackDuration), 0f, 0.999f);
                frame = (int)(progress * list.Length);
                if (at >= AttackDuration)
                {
                    Finished = true;
                }

                if (!hitReported && frame >= frames.HitFrame)
                {
                    hitReported = true;
                    Hit?.Invoke();
                }

                break;
            case AnimClip.Hurt:
                list = frames.Hurt;
                frame = Math.Min(list.Length - 1, (int)(at * 8f));
                Finished = at > 0.28f;
                break;
            case AnimClip.Die:
                list = frames.Die;
                frame = Math.Min(list.Length - 1, (int)(at * 9f));
                Finished = frame >= list.Length - 1;
                break;
            case AnimClip.Rise:
                list = frames.Die;
                frame = Math.Max(0, list.Length - 1 - (int)(at * 7f));
                Finished = frame <= 0;
                break;
            default:
                list = frames.Idle;
                frame = (int)(at * 3.5f) % list.Length;
                break;
        }

        Frame = frame;
        body.Texture = list[frame];
        body.FlipH = !FacingRight;
        float feetX = FacingRight ? frames.Feet.X : list[frame].GetWidth() - frames.Feet.X;
        body.Position = new Vector2(-feetX, -frames.Feet.Y);
    }
}
