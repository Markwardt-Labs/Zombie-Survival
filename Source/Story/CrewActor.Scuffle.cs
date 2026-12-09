namespace Markwardt.ZombieSurvival;

public sealed partial class CrewActor
{
    private static readonly float secondsPerHour = DayCycle.DayLength / 24f;

    private CrewActor? rival;

    private bool firstRival;

    private float homeX;

    private float homeY;

    private int lastBlow = -1;

    private ScufflePhase lastPhase;

    private float departLeft;

    private Vector2 departTo;

    /// <summary>Gets the stage of the scuffle the survivor is in.</summary>
    public ScufflePhase Scuffle => rival == null ? ScufflePhase.None : lastPhase;

    /// <summary>Gets whether the survivor is walking out of the base for good.</summary>
    public bool Departing => departLeft > 0f;

    /// <summary>Picks the other rival of a scuffle on a fight day: in the morning the two close in, trade blows and part again.</summary>
    public void SetRival(CrewActor other, bool first)
    {
        rival = other;
        firstRival = first;
        homeX = Position.X;
        homeY = Position.Y;
    }

    /// <summary>Sends the survivor out of the base: they walk to a door or gate of the room and fade away, as one who left after too many missed meals or was sent off.</summary>
    public void Depart(Vector2 to)
    {
        departLeft = 7f;
        departTo = to;
        sprite.Face(to.X >= Position.X);
        sprite.Play(AnimClip.Walk);
        sprite.SetPosture(new FigurePosture(1f, 0.1f, 0f, 1f, Colors.White));
        if (toolPivot != null)
        {
            toolPivot.Visible = false;
        }
    }

    // The slow walk of a leaver toward the way out; they fade over the last seconds and then the figure is freed.
    private bool UpdateDeparture(float dt)
    {
        if (departLeft <= 0f)
        {
            return false;
        }

        departLeft -= dt;
        Vector2 step = departTo - Position;
        float move = 46f * dt;
        Position = step.Length() <= move ? departTo : Position + (step.Normalized() * move);
        sprite.Step(dt);
        Modulate = new Color(1f, 1f, 1f, Math.Clamp(departLeft / 1.5f, 0f, 1f));
        if (departLeft <= 0f || Position.DistanceTo(departTo) < 1f)
        {
            QueueFree();
        }

        return true;
    }

    // Two rivals walk together, trade blows by turns and part again while the scuffle of the day runs.
    private bool UpdateScuffle()
    {
        if (rival == null || !IsInstanceValid(rival))
        {
            return false;
        }

        float hour = world.BaseHour;
        ScufflePhase phase = ScuffleRules.PhaseAt(hour, secondsPerHour);
        if (phase == ScufflePhase.None && lastPhase == ScufflePhase.None)
        {
            return false;
        }

        float closeness = ScuffleRules.Closeness(hour, secondsPerHour);
        Position = new Vector2(MathF.Round(ScuffleRules.StandX(homeX, rival.homeX, closeness)), MathF.Round(Mathf.Lerp(homeY, ((homeY + rival.homeY) / 2f) + (firstRival ? -1f : 1f), closeness)));
        ZIndex = world.ActorLayer(Zone, Position);
        if (phase != lastPhase)
        {
            lastPhase = phase;
            bool fighting = phase == ScufflePhase.Fight;
            sprite.SetPosture(fighting ? new FigurePosture(0.97f, 0.12f, 0f, 1f, Colors.White) : FigurePosture.Plain);
            sprite.Face(rival.homeX >= homeX);
            if (!fighting)
            {
                sprite.Play(phase == ScufflePhase.None ? AnimClip.Idle : AnimClip.Walk);
            }
        }

        if (phase == ScufflePhase.Fight)
        {
            float into = ((hour - ScuffleRules.StartHour) * secondsPerHour) - ScuffleRules.CloseSeconds;
            int blow = ScuffleRules.Blow(into);
            if (blow != lastBlow)
            {
                lastBlow = blow;
                if (blow % 2 == (firstRival ? 0 : 1))
                {
                    sprite.AttackDuration = 0.4f;
                    sprite.Play(AnimClip.Attack, true);
                    if (world.Local.Zone == Zone && world.Local.Position.DistanceTo(Position) < 300f)
                    {
                        world.PlaySound("thud", Position, Zone, 0.4f);
                    }
                }
                else
                {
                    sprite.Play(AnimClip.Hurt, true);
                }
            }
            else if (sprite.Finished && sprite.Clip is AnimClip.Attack or AnimClip.Hurt)
            {
                sprite.Play(AnimClip.Idle);
            }
        }

        return true;
    }
}
