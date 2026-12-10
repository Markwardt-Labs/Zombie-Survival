namespace Markwardt.ZombieSurvival;

/// <summary>Shows what ails one person of the crew or the party on their figure: the painted pose, the bowl or the pail, the bandage, the retching, its sounds and what they say about it. The owner applies <see cref="AilmentRules.Posture"/> to the posture it sets.</summary>
/// <param name="world">The world.</param>
/// <param name="owner">The node of the figure.</param>
/// <param name="sprite">The body drawn.</param>
/// <param name="id">The roster id of the person.</param>
/// <param name="pail">Whether a sick one has a pail standing by, as someone who stays in one place does.</param>
public sealed class AilmentShow(GameWorld world, Node2D owner, ActorSprite sprite, int id, bool pail)
{
    private FigureTells? tells;

    private Sprite2D? bowl;

    private Sprite2D? bucket;

    private bool posed;

    private bool retched;

    private float talk;

    private float noise = 2f + (Math.Abs(id) % 7);

    private int said;

    /// <summary>Gets what shows now.</summary>
    public PersonAilment Shown { get; private set; }

    /// <summary>Gets whether the person is being sick now.</summary>
    public bool Retches { get; private set; }

    /// <summary>Gets the pose the person is in now, or null when the figure stands as ever.</summary>
    public AilmentStance? Stance { get; private set; }

    /// <summary>Gets whether a pail stands by.</summary>
    public bool PailShown => bucket is { Visible: true };

    /// <summary>Gets whether an empty bowl is held out.</summary>
    public bool BowlShown => bowl is { Visible: true };

    /// <summary>Runs one frame. Returns whether what ails them changed, so the owner sets the posture again.</summary>
    /// <param name="dt">Seconds since the last frame.</param>
    /// <param name="zone">The zone the person is in.</param>
    /// <param name="ailment">What ails them.</param>
    /// <param name="missed">How many meals they have missed.</param>
    /// <param name="calm">Whether they stand with nothing else to do, so they may take a pose.</param>
    public bool Update(float dt, int zone, PersonAilment ailment, int missed, bool calm)
    {
        bool changed = ailment != Shown;
        Shown = ailment;
        talk -= dt;
        noise -= dt;
        bool here = world.Local.Zone == zone;
        Vector2 at = owner.Position + sprite.Position;
        float distance = here ? world.Local.Position.DistanceTo(at) : float.MaxValue;
        Retches = ailment.HasFlag(PersonAilment.Sick) && AilmentRules.Retching(id, NpcIdleRules.ClockSeconds(world.BaseHour));
        if (Retches && !retched && distance < 360f)
        {
            world.PlaySound("retch", at, zone, 0.55f);
        }

        Mouth(dt, Retches && !retched);
        retched = Retches;
        if (distance < 130f && noise <= 0f && AilmentRules.SoundOf(ailment) is { } sound)
        {
            noise = AilmentRules.SoundEvery;
            world.PlaySound(sound, at, zone, 0.4f);
        }

        if (distance < 180f && talk <= 0f && !Retches && AilmentRules.Line(ailment, missed, said) is { } line)
        {
            bool spoke = world.Say(id, owner, line);
            said += spoke ? 1 : 0;
            talk = spoke ? AilmentRules.TalkEvery : 3f;
        }

        Pose(calm);
        Pail(ailment);
        return changed;
    }

    /// <summary>Puts every sign away, for one who lies, fights or is gone.</summary>
    public void Hide()
    {
        Release();
        retched = false;
        Retches = false;
        tells?.Set(FigureTell.None);
        if (bucket != null)
        {
            bucket.Visible = false;
        }
    }

    // The drops of a bout and the bandage of a wound are the tells of a figure.
    private void Mouth(float dt, bool bout)
    {
        bool hurt = Shown.HasFlag(PersonAilment.Hurt);
        if (tells == null)
        {
            if (!hurt && !bout)
            {
                return;
            }

            tells = new FigureTells((id * 53) + 11) { ZIndex = 1 };
            owner.AddChild(tells);
        }

        tells.Position = sprite.Position;
        tells.Height = sprite.BodyHeight;
        tells.Facing = sprite.FacingRight ? 1f : -1f;
        tells.Set(hurt ? FigureTell.Clotted : FigureTell.None);
        if (bout)
        {
            tells.Pulse(TellPulse.Retch);
        }
    }

    // A walker keeps the walk of the sheet and only the posture shows; one standing about takes the painted pose.
    private void Pose(bool calm)
    {
        AilmentStance? wanted = Retches ? AilmentStance.Retch : AilmentRules.StanceOf(Shown);
        if (!calm || wanted is not { } stance || sprite.Clip != AnimClip.Idle || sprite.Person is not { } person || GestureArt.Ailment(person, stance) is not { } frames)
        {
            Release();
            return;
        }

        sprite.SetWork(frames, stance switch { AilmentStance.Retch => 5f, AilmentStance.Peer => 2f, _ => 3f });
        posed = true;
        Stance = stance;
        if (stance != AilmentStance.Peer)
        {
            if (bowl != null)
            {
                bowl.Visible = false;
            }

            return;
        }

        if (bowl == null)
        {
            bowl = new Sprite2D { Texture = BaseDetailArt.Texture(BaseDetailArt.Tool(CrewTool.EmptyBowl)), Centered = false, ZIndex = 1 };
            owner.AddChild(bowl);
        }

        Vector2 hand = frames.Hands[sprite.Frame % frames.Hands.Length];
        float side = sprite.FacingRight ? 1f : -1f;
        bowl.Visible = true;
        bowl.Position = (sprite.OnBody(new Vector2(side * hand.X, hand.Y)) - BaseDetailArt.Grip(CrewTool.EmptyBowl)).Round();
    }

    private void Release()
    {
        Stance = null;
        if (bowl != null)
        {
            bowl.Visible = false;
        }

        if (posed)
        {
            posed = false;
            sprite.SetWork(null, 0f);
        }
    }

    private void Pail(PersonAilment ailment)
    {
        bool show = pail && ailment.HasFlag(PersonAilment.Sick);
        if (bucket == null)
        {
            if (!show)
            {
                return;
            }

            bucket = new Sprite2D { Texture = AmountArt.SickPail(), Centered = false, ZIndex = 1 };
            owner.AddChild(bucket);
        }

        bucket.Visible = show;
        float side = sprite.FacingRight ? 1f : -1f;
        bucket.Position = sprite.Position + new Vector2(MathF.Round((side * 15f) - 6f), -8f);
    }
}
