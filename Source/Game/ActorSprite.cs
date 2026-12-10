namespace Markwardt.ZombieSurvival;

/// <summary>Draws one animated figure standing on its origin, with a contact shadow, and can flip to face left.</summary>
public sealed partial class ActorSprite : Node2D
{
    private readonly Node2D pose = new();

    private readonly Sprite2D body = new() { Centered = false };

    private readonly Sprite2D shadow = new() { Centered = true };

    private FigureFrames? frames;

    private (Func<bool> Ready, Func<FigureFrames> Frames, int Shadow)? pending;

    private float time;

    private Texture2D[]? poseFrames;

    private Texture2D[]? carryFrames;

    private float poseRate = 3f;

    private GestureFrames? gesture;

    private GestureFrames? stance;

    // Whether the picture now shown is one painted apart from the sheet, on a whole frame.
    private bool wholeFrame;

    private bool hitReported;

    private readonly List<Sprite2D> wounds = [];

    private int woundStage;

    private int woundSeed;

    private (float Left, float Span, float Top, float Bottom)? woundBody;

    private Texture2D? woundFrame;

    private bool woundsShown = true;

    private readonly List<Sprite2D> growths = [];

    private int hardening;

    private int growthSeed;

    private bool woundsRight = true;

    public ActorSprite()
    {
        SetProcess(false);
        AddChild(shadow);
        AddChild(pose);
        pose.AddChild(body);
        shadow.Texture = ArtLibrary.Shadow(22);
        shadow.Position = new Vector2(0, 0);
    }

    /// <summary>Gets or sets whether the figure takes the faint night lift of the world (off for previews and menus that have no scene ambient).</summary>
    public bool NightLift { get; set; } = true;

    /// <summary>Gets the clip now playing.</summary>
    public AnimClip Clip { get; private set; } = AnimClip.Idle;

    /// <summary>Gets or sets how long an attack clip takes in seconds.</summary>
    public float AttackDuration { get; set; } = 0.5f;

    /// <summary>Returns how far to the left and right of its origin the figure reaches once it lies dead, or null while its sheet is not painted yet.</summary>
    public (float Left, float Right)? LyingSpan()
    {
        if (frames == null || frames.Die.Length == 0)
        {
            return null;
        }

        (float left, float span, float _, float _) = WoundArt.BodyOfFrame(frames.Die[^1]);
        float from = left - frames.Feet.X;
        return FacingRight ? (from, from + span) : (-(from + span), -from);
    }

    /// <summary>Gets whether the figure faces right.</summary>
    public bool FacingRight { get; private set; } = true;

    /// <summary>Gets or sets the seconds a looping clip (idle, walk, sprint, search) starts into its cycle, so a crowd of figures never steps in time.</summary>
    public float Phase { get; set; }

    /// <summary>Gets how far through the attack clip the figure is, from zero to one, or zero while another clip plays.</summary>
    public float AttackProgress => Clip == AnimClip.Attack ? Math.Clamp(time / Math.Max(0.05f, AttackDuration), 0f, 1f) : 0f;

    /// <summary>Gets whether the clip is still held at its first frame by a pause (<see cref="PlayAfter"/>).</summary>
    public bool Waiting => time < 0f;

    /// <summary>Gets whether a non looping clip has played to its end.</summary>
    public bool Finished { get; private set; }

    /// <summary>Gets the frame number now shown.</summary>
    public int Frame { get; private set; }

    /// <summary>Raised once per attack when the blow lands.</summary>
    public event Action? Hit;

    private int propped = -1;

    private int heave;

    /// <summary>Gets how many frames up from lying flat a fallen figure holds itself, or zero when it lies flat or stands.</summary>
    public int Propped => Math.Max(0, propped);

    /// <summary>Holds a fallen figure part way up and lifts its body for a breath. Only the die clip heeds it.</summary>
    /// <param name="up">How many frames up from lying flat; zero lies flat.</param>
    /// <param name="breath">The pixels the body is lifted by the breath.</param>
    public void Sprawl(int up, int breath)
    {
        if (up == Propped && breath == heave)
        {
            return;
        }

        propped = up;
        heave = breath;
        Show(Clip, time);
    }

    /// <summary>Gets how many blood marks the figure shows now, from none to three.</summary>
    public int WoundStage => woundStage;

    /// <summary>Sets how wounded the figure looks from its share of health left: blood marks over the body that grow from none to three, placed from the seed. It does nothing until the stage changes.</summary>
    public void SetWounds(float healthFraction, int seed)
    {
        int stage = WoundArt.Stage(healthFraction);
        if (stage == woundStage && seed == woundSeed)
        {
            return;
        }

        woundStage = stage;
        woundSeed = seed;
        LayoutWounds();
    }

    /// <summary>Gets how many growths of thickened hide and dark veins the figure carries.</summary>
    public int Hardening => hardening;

    /// <summary>Puts the growths of the dead of a later campaign group on the figure (<see cref="CampaignHideRules"/>), placed from the seed.</summary>
    public void SetHardening(int stage, int seed)
    {
        if (stage == hardening && seed == growthSeed)
        {
            return;
        }

        hardening = stage;
        growthSeed = seed;
        LayoutWounds();
    }

    /// <summary>Sets the figure frames to use.</summary>
    public void SetFrames(FigureFrames set, int shadowWidth = 22)
    {
        frames = set;
        poseFrames = null;
        stance = null;
        woundBody = null;
        shadow.Texture = ArtLibrary.Shadow(shadowWidth);
        Show(Clip, time);
        PlaceBand();
    }

    /// <summary>Shows a survivor. If its frames are not painted yet they are painted in the background and the figure keeps what it shows until they are ready (nothing, for a new figure), so a look nobody has seen yet never costs a frame.</summary>
    public void ShowSurvivor(SurvivorLook look, WeaponStyle weapon, int shadowWidth = 22, int weaponCode = 0)
    {
        person = (look, weapon, shadowWidth, weaponCode);
        SetUmbrella(look, weapon);
        look = WeatherWearRules.Dress(look, wornFor, weapon == WeaponStyle.None);
        source = GestureSource.Of(look, weapon, weaponCode);
        ShowWhenReady(() => ArtLibrary.PrepareSurvivor(look, weapon, weaponCode), () => ArtLibrary.SurvivorReady(look, weapon, weaponCode), () => ArtLibrary.Survivor(look, weapon, weaponCode), shadowWidth);
    }

    /// <summary>Shows a zombie of a kind and variant, like <see cref="ShowSurvivor"/>.</summary>
    public void ShowZombie(ZombieKind kind, int variant, int shadowWidth = 22, int style = 0)
    {
        source = null;
        person = null;
        // A style still being painted borrows the plain sheet of its variant, so the zombie is never missing.
        if (style > 0 && !ArtLibrary.ZombieReady(kind, variant, style) && ArtLibrary.ZombieReady(kind, variant))
        {
            SetFrames(ArtLibrary.Zombie(kind, variant), shadowWidth);
        }

        ShowWhenReady(() => ArtLibrary.PrepareZombie(kind, variant, style), () => ArtLibrary.ZombieReady(kind, variant, style), () => ArtLibrary.Zombie(kind, variant, style), shadowWidth);
    }

    /// <summary>Shows an enemy survivor, like <see cref="ShowSurvivor"/>.</summary>
    public void ShowHostile(HostileKind kind, int variant, int shadowWidth = 22, District? district = null, int worn = 0)
    {
        person = null;
        source = HostileArt.Gestures(kind, variant, district, worn);
        ShowWhenReady(() => ArtLibrary.PrepareHostile(kind, variant, district, worn), () => ArtLibrary.HostileReady(kind, variant, district, worn), () => ArtLibrary.Hostile(kind, variant, district, worn), shadowWidth);
    }

    // Entering the tree turns processing on again, though it is only wanted while frames are being painted.
    public override void _Ready()
        => SetProcess(pending != null);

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

    /// <summary>Gets whether a calm idle pose replaces the standing idle.</summary>
    public bool Posing => poseFrames != null;

    /// <summary>Shows frames of a calm idle pose in place of the standing idle frames, or the standing idle again for null. Any other clip ends the pose by itself.</summary>
    public void SetPose(Texture2D[]? list, float rate = 3f)
    {
        if (ReferenceEquals(list, poseFrames) && rate == poseRate)
        {
            return;
        }

        poseFrames = list is { Length: > 0 } ? list : null;
        poseRate = rate;
        Show(Clip, time);
    }

    /// <summary>Gets whether the hands are on a load, so standing and walking show their own frames.</summary>
    public bool Carrying => carryFrames != null;

    /// <summary>Shows frames of a figure working a load (the first stands, the rest stride) in place of the idle, walk and sprint, or those again for null.</summary>
    public void SetCarry(Texture2D[]? list)
    {
        if (ReferenceEquals(list, carryFrames))
        {
            return;
        }

        carryFrames = list is { Length: > 1 } ? list : null;
        Show(Clip, time);
    }

    /// <summary>Gets whether the attack clip now playing shows frames of its own instead of the sheet's.</summary>
    public bool Gesturing => gesture != null;

    /// <summary>Shows the frames of a gesture for the attack clip now playing; the next clip ends it by itself.</summary>
    public void SetGesture(GestureFrames? value)
    {
        gesture = Clip == AnimClip.Attack ? value : null;
        Show(Clip, time);
    }

    /// <summary>Gets whether the search clip now playing shows a search on the feet instead of the crouch of the sheet.</summary>
    public bool Stancing => stance != null;

    /// <summary>Shows the frames of a search on the feet for the search clip now playing, or the crouch again for null; any other clip ends it by itself.</summary>
    public void SetStance(GestureFrames? value)
    {
        GestureFrames? next = Clip == AnimClip.Search ? value : null;
        if (ReferenceEquals(next, stance))
        {
            return;
        }

        stance = next;
        Show(Clip, time);
    }

    /// <summary>Starts a clip; asking for the one already playing does nothing unless restarting.</summary>
    public void Play(AnimClip clip, bool restart = false)
    {
        if (clip != AnimClip.Idle)
        {
            poseFrames = null;
        }

        if (clip == Clip && !restart)
        {
            return;
        }

        gesture = null;
        stance = null;
        wantedSwing = FigureSwing.None;
        wantedStance = SearchStance.Kneel;
        if (clip != AnimClip.Idle)
        {
            work = null;
        }

        // A figure already propped up gets to its feet from there instead of dropping flat first.
        float start = clip == AnimClip.Rise && Clip == AnimClip.Die ? Propped / 7f : 0f;
        if (clip != AnimClip.Die)
        {
            propped = -1;
            heave = 0;
        }

        Clip = clip;
        time = start;
        Finished = false;
        hitReported = false;
        Show(clip, time);
    }

    /// <summary>Starts a clip after a pause, holding its first frame until then: a dying figure sags before it falls.</summary>
    public void PlayAfter(AnimClip clip, float delay)
    {
        Play(clip, true);
        time = -Math.Max(0f, delay);
        Show(clip, time);
    }

    /// <summary>Advances the animation.</summary>
    public void Step(float delta)
    {
        if (frames == null)
        {
            return;
        }

        time += delta * TimeScale;
        KeepWeather(delta);
        KeepBand();
        ApplyPose(delta);
        Show(Clip, time);
        ShowWanted();
    }

    private void Show(AnimClip clip, float at)
    {
        if (frames == null)
        {
            return;
        }

        Texture2D[] list;
        int frame;
        bool turned = false;
        wholeFrame = false;
        switch (clip)
        {
            case AnimClip.Idle or AnimClip.Walk or AnimClip.Run when carryFrames != null:
                list = carryFrames;
                frame = clip == AnimClip.Idle ? 0 : 1 + ((int)((at + Phase) * 8f) % (list.Length - 1));
                wholeFrame = true;
                break;
            case AnimClip.Walk:
                list = frames.Walk;
                frame = (int)((at + Phase) * 9f * Gait) % list.Length;
                break;
            case AnimClip.Run:
                list = frames.Sprint;
                frame = (int)((at + Phase) * 12f) % list.Length;
                break;
            case AnimClip.Search:
                list = stance?.Frames ?? frames.Search;
                wholeFrame = stance != null;
                frame = (int)((at + Phase) * 6.5f) % list.Length;
                break;
            case AnimClip.Attack:
                list = gesture?.Frames ?? frames.Attack;
                float progress = Math.Clamp(at / Math.Max(0.05f, AttackDuration), 0f, 0.999f);
                frame = (int)(progress * list.Length);
                if (at >= AttackDuration)
                {
                    Finished = true;
                }

                if (gesture != null)
                {
                    wholeFrame = true;
                    turned = gesture.Turned[frame];
                }

                if (!hitReported && frame >= (gesture?.HitFrame ?? frames.HitFrame))
                {
                    hitReported = true;
                    Hit?.Invoke();
                }

                break;
            case AnimClip.Hurt:
                list = frames.Hurt;
                frame = Math.Clamp((int)(at * 8f), 0, list.Length - 1);
                Finished = at > 0.28f;
                break;
            case AnimClip.Die:
                list = frames.Die;
                frame = Math.Clamp((int)(at * 9f), 0, list.Length - 1);
                Finished = at > 0f && frame >= list.Length - 1;
                if (Finished)
                {
                    frame -= Math.Clamp(Propped, 0, list.Length - 1);
                }

                break;
            case AnimClip.Rise:
                list = frames.Die;
                frame = Math.Max(0, list.Length - 1 - (int)(at * 7f));
                Finished = frame <= 0;
                break;
            default:
                list = work?.Frames ?? poseFrames ?? frames.Idle;
                wholeFrame = work != null || poseFrames != null;
                frame = (int)((at + Phase) * (work != null ? workRate : poseFrames != null ? poseRate : 3.5f)) % list.Length;
                break;
        }

        Frame = frame;
        bool shown = clip is not (AnimClip.Die or AnimClip.Rise);
        ShowBandOn(shown);
        ShowUmbrella();
        body.Texture = list[frame];
        if ((woundStage > 0 || hardening > 0) && (shown != woundsShown || FacingRight != woundsRight || list[frame] != woundFrame))
        {
            LayoutWounds();
        }

        body.SelfModulate = (NightLift ? FigureLift.At(GlobalPosition + new Vector2(0f, -20f)) : Colors.White) * Tint * (Alight ? fireTint : Colors.White);
        bool right = FacingRight != turned;
        body.FlipH = !right;
        Vector2 stand = FeetOfShown();
        float feetX = right ? stand.X : list[frame].GetWidth() - stand.X;
        body.Position = new Vector2(-feetX, -stand.Y - (clip == AnimClip.Die && Finished ? heave : 0));
    }

    // The calm idle poses and the gestures are painted apart from the sheet, on whole frames, while the sheet's textures are cut to size.
    private Vector2 FeetOfShown()
        => wholeFrame ? FigureSheet.Feet : frames?.Feet ?? Vector2.Zero;

    private void LayoutWounds()
    {
        woundsShown = Clip is not (AnimClip.Die or AnimClip.Rise);
        woundsRight = FacingRight;
        woundFrame = body.Texture;
        LayMarks(CampaignHideRules.Marks(growthSeed, hardening), growths, ArtLibrary.HideGrowth, CampaignHideRules.Protrudes);
        LayMarks(WoundArt.Marks(woundSeed, woundStage), wounds, ArtLibrary.Wound, _ => false);
    }

    private void LayMarks(IReadOnlyList<(int Variant, float X, float Y)> marks, List<Sprite2D> sprites, Func<int, Texture2D> texture, Func<int, bool> juts)
    {
        float direction = FacingRight ? 1f : -1f;
        (float left, float span, float top, float bottom) = woundBody ??= frames == null ? (0f, 12f, 0f, 20f) : WoundArt.BodyOf(frames.Idle[0].GetImage());
        Vector2 feet = frames == null ? new Vector2(left + (span / 2f), bottom) : new Vector2(frames.Feet.X, frames.Feet.Y);
        Vector2 stand = FeetOfShown();
        Vector2 shift = Vector2.Zero;
        if (woundFrame != null && frames != null)
        {
            (float frameLeft, float frameSpan, float frameTop, float frameBottom) = WoundArt.BodyOfFrame(woundFrame);
            shift = new Vector2(
                Math.Clamp((frameLeft + (frameSpan / 2f) - stand.X) - (left + (span / 2f) - feet.X), -WoundArt.MaxDrift, WoundArt.MaxDrift),
                Math.Clamp((((frameTop + frameBottom) / 2f) - stand.Y) - (((top + bottom) / 2f) - feet.Y), -WoundArt.MaxDrift, WoundArt.MaxDrift));
        }

        for (int i = 0; i < Math.Max(marks.Count, sprites.Count); i++)
        {
            if (i >= marks.Count)
            {
                sprites[i].Visible = false;
                continue;
            }

            if (i >= sprites.Count)
            {
                Sprite2D mark = new() { Centered = true };
                sprites.Add(mark);
                pose.AddChild(mark);
            }

            Sprite2D sprite = sprites[i];
            sprite.Texture = texture(marks[i].Variant);
            float markX = left + (marks[i].X * span) - feet.X;
            float markY = bottom - (marks[i].Y * (bottom - top)) - feet.Y;
            Vector2 at = new(MathF.Round(markX + shift.X), MathF.Round(markY + shift.Y));
            if (woundFrame != null && frames != null)
            {
                // The mark is laid out on the idle pose, so it is moved onto the body the frame shows now.
                at = WoundArt.Snap(woundFrame, at + stand) - stand;
            }

            // Snapping pulls a point inside the outline; a gnarl is set back out past it.
            if (juts(marks[i].Variant))
            {
                at.X -= 2f;
            }

            sprite.Position = new Vector2(at.X * direction, at.Y);
            sprite.FlipH = !FacingRight;
            sprite.Visible = woundsShown;
        }
    }
}
