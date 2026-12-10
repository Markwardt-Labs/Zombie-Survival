namespace Markwardt.ZombieSurvival;

public sealed partial class ActorSprite
{
    private GestureSource? source;

    private FigureSwing wantedSwing;

    private SearchStance wantedStance;

    private GestureFrames? work;

    private float workRate;

    /// <summary>Gets or sets the factor on the steps of the walk: under one for a stroll, so the feet keep to the ground.</summary>
    public float Gait { get; set; } = 1f;

    /// <summary>Gets what the gestures of the person shown are painted from, or null for a figure that is not a person.</summary>
    public GestureSource? Person => source;

    /// <summary>Gets the swing asked for the attack clip now playing.</summary>
    public FigureSwing AskedSwing => wantedSwing;

    /// <summary>Gets the stance asked for the search clip now playing.</summary>
    public SearchStance AskedStance => wantedStance;

    /// <summary>Gets whether the standing figure goes through the frames of its work.</summary>
    public bool Labouring => work != null && Clip == AnimClip.Idle;

    /// <summary>Swings the weapon in hand, going through the plain ways of striking one after another as a player does.</summary>
    /// <param name="blow">How many blows came before this one.</param>
    public void Strike(int blow)
    {
        Play(AnimClip.Attack, true);
        Swing(SwingRules.Plain(blow));
    }

    /// <summary>Gives the attack clip now playing a swing of its own. While its frames are still being painted the plain swing shows.</summary>
    public void Swing(FigureSwing value)
    {
        if (Clip != AnimClip.Attack)
        {
            return;
        }

        wantedSwing = value;
        ShowWanted();
    }

    /// <summary>Plays the search clip in a stance: crouched, bent over something or reaching up.</summary>
    public void Rummage(SearchStance value)
    {
        Play(AnimClip.Search);
        wantedStance = value;
        ShowWanted();
    }

    /// <summary>Paints the swings of the person shown ahead, so the first fight does not open with plain blows only.</summary>
    public void PrepareSwings()
    {
        if (source is { Ranged: false })
        {
            GestureArt.Prepare(source, FigureSwing.Backhand);
            GestureArt.Prepare(source, FigureSwing.Sweep);
        }
    }

    /// <summary>Shows the frames of a piece of work in place of the standing idle, at so many frames a second, or the idle again for null. Any other clip ends it by itself.</summary>
    public void SetWork(GestureFrames? value, float rate)
    {
        if (Clip != AnimClip.Idle)
        {
            value = null;
        }

        if (ReferenceEquals(value, work) && rate == workRate)
        {
            return;
        }

        work = value;
        workRate = rate;
        Show(Clip, time);
    }

    /// <summary>Returns where a point on the standing figure is drawn, in the space of the owner of this sprite: the slump or lean of the body carries it along.</summary>
    public Vector2 OnBody(Vector2 point)
        => Position + (pose.Transform * point);

    private void ShowWanted()
    {
        if (source == null)
        {
            return;
        }

        if (Clip == AnimClip.Attack && gesture == null && wantedSwing != FigureSwing.None && !source.Ranged && AttackProgress < 0.3f && GestureArt.Frames(source, wantedSwing) is { } swung)
        {
            SetGesture(swung);
        }
        else if (Clip == AnimClip.Search && stance == null && wantedStance != SearchStance.Kneel && GestureArt.Search(source, wantedStance) is { } stood)
        {
            SetStance(stood);
        }
    }
}
