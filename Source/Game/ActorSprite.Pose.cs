namespace Markwardt.ZombieSurvival;

public sealed partial class ActorSprite
{
    private FigurePosture posture = FigurePosture.Plain;

    private float squash = 1f;

    private float lean;

    private float clock;

    private float kickLean;

    private Vector2 kickShift;

    private float kickLeft;

    private float shadowWidth = 1f;

    /// <summary>Gets or sets the color that multiplies the figure on top of the night lift: a pale green for a sick one, a darker blue for a soaked one.</summary>
    public Color Tint { get; set; } = Colors.White;

    /// <summary>Gets or sets the factor on the animation speed.</summary>
    public float TimeScale { get; set; } = 1f;

    /// <summary>Gets or sets whether the figure stoops once it is badly hurt (the last wound stage), as a living person does; the dead keep their own gait.</summary>
    public bool StoopsWhenHurt { get; set; }

    /// <summary>The lean in radians a badly hurt person adds.</summary>
    public static readonly float HurtLean = 0.12f;

    /// <summary>The height factor of a badly hurt person.</summary>
    public static readonly float HurtSquash = 0.95f;

    /// <summary>Gets whether the figure stoops now from its wounds.</summary>
    public bool Stooped => StoopsWhenHurt && woundStage >= WoundArt.MostMarks && Clip is not (AnimClip.Die or AnimClip.Rise);

    /// <summary>Gets the height of the figure's body in pixels, for placing tells at the head and the hands.</summary>
    public float BodyHeight
    {
        get
        {
            if (frames == null)
            {
                return 36f;
            }

            woundBody ??= WoundArt.BodyOf(frames.Idle[0].GetImage());
            return Math.Clamp(frames.Feet.Y - woundBody.Value.Top, 12f, 80f);
        }
    }

    /// <summary>Gets where the eye of a prowler is in the frame now shown, from the feet and facing right, or zero when none shows.</summary>
    public Vector2 EyeSpot => frames?.Eyes.At(Clip, Frame) ?? Vector2.Zero;

    /// <summary>Sets the posture the figure moves toward: squashed for a crouch, leaning for a slump, shaking for a shiver. It eases in over a fraction of a second.</summary>
    public void SetPosture(FigurePosture value)
    {
        posture = value;
        Tint = value.Tint;
        TimeScale = value.Rate;
    }

    /// <summary>Gets the posture the figure is moving toward.</summary>
    public FigurePosture Posture => posture;

    /// <summary>Gives the figure a quick jerk that settles: a head snap back and a small hop, as when a zombie notices someone.</summary>
    /// <param name="leanBack">The lean in radians toward the facing; negative snaps the head back.</param>
    /// <param name="shift">The shift in pixels toward the facing (x) and down (y).</param>
    public void Kick(float leanBack, Vector2 shift)
    {
        kickLean = leanBack;
        kickShift = shift;
        kickLeft = 1f;
    }

    private void ApplyPose(float delta)
    {
        clock += delta;
        float ease = Math.Min(1f, delta * 9f);
        squash = Mathf.Lerp(squash, Stooped ? Math.Min(posture.Squash, HurtSquash) : posture.Squash, ease);
        lean = Mathf.Lerp(lean, Stooped ? Math.Max(posture.Lean, HurtLean) : posture.Lean, ease);
        kickLeft = Math.Max(0f, kickLeft - (delta * 5f));
        float direction = FacingRight ? 1f : -1f;
        Vector2 shake = posture.Shake <= 0f ? Vector2.Zero : new Vector2(MathF.Round(MathF.Sin(clock * 41f) * posture.Shake), MathF.Round(MathF.Sin((clock * 53f) + 1f) * posture.Shake * 0.5f));
        Vector2 kick = kickShift * kickLeft * kickLeft;
        pose.Scale = new Vector2(1f, squash);
        pose.Rotation = (lean + (kickLean * kickLeft * kickLeft)) * direction;
        pose.Position = new Vector2(MathF.Round((kick.X * direction) + shake.X), MathF.Round(kick.Y + shake.Y));
        float width = squash < 0.9f ? 1.3f : 1f;
        if (!Mathf.IsEqualApprox(width, shadowWidth))
        {
            shadowWidth = width;
            shadow.Scale = new Vector2(width, width * 0.9f);
        }
    }
}
