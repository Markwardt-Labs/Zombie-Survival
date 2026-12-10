namespace Markwardt.ZombieSurvival;

/// <summary>A recruited survivor shown at work inside the base: idles, turns toward a player who comes near and now and then searches or rests. While a zombie threatens them the host simulates them (<see cref="NpcBody"/>) and the figure follows.</summary>
public sealed partial class CrewActor : Node2D, IPostedFigure
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly NpcLink link;

    private readonly NpcIdle idle;

    private readonly bool atStation;

    private float checkTimer;

    private float actionTimer;

    private float actionLeft;

    private int beat;

    private CrewMood mood;

    private int missed;

    private readonly bool foul;

    private readonly AilmentShow ailment;

    private bool stanceRight;

    private float gazeLeft;

    private float gazeX;

    public CrewActor(GameWorld world, SurvivorMember member, int zone, Vector2 position, RoutineActivity activity = RoutineActivity.Chatting, bool keeper = false, bool atStation = true)
    {
        this.atStation = atStation;
        Activity = activity;
        Keeper = keeper;
        Trade = member.Trade;
        this.world = world;
        MemberId = member.Id;
        Zone = zone;
        Role = member.Role;
        Specialist = member.Specialist;
        missed = member.Missed;
        Position = position;
        Name = $"Crew{member.Id}";
        AddChild(sprite);
        request = new RequestDisplay(world, this, member.Id);
        SurvivorLook look = world.WorkLook(member);
        Loyal = world.Requests.Bonus(member.Id) > 0f;
        sprite.ShowSurvivor(look, keeper ? WeaponStyle.Rifle : WeaponOf(activity, world.BaseHour, member.Specialist));
        sprite.FollowWeather(() => world.SkyOver(zone));
        sprite.Face(member.Id % 2 == 0);
        sprite.Step(member.Id * 0.29f);
        actionTimer = 4f + (member.Id % 7);
        link = new NpcLink(world, this, sprite, NpcKeys.Of(NpcKind.Crew, member.Id));
        idle = new NpcIdle(world, sprite, look, link.Key, zone, position, new NpcIdleContext(world.City.Zones[zone].IsRoom, member.Role == SurvivorRole.Guard, false, false, false, Bed: false, Pace: false));
        ZIndex = world.ActorLayer(zone, position);
        foul = member.Sick;
        ailment = new AilmentShow(world, this, sprite, member.Id, true);
        DressSocial(member);
        DressWork(member);
    }

    /// <summary>Gets whether the figure is the keeper standing watch at an outpost.</summary>
    public bool Keeper { get; }

    /// <inheritdoc />
    public Vector2 FigureOffset => sprite.Position;

    /// <inheritdoc />
    public Vector2 FigureSpot => Position + link.Offset;

    /// <summary>Gets the calm idle pose the figure shows now, for checks.</summary>
    public NpcIdlePose IdlePose => idle.Current;

    /// <summary>Gets whether the survivor is loyal and puts their back into the work.</summary>
    public bool Loyal { get; }

    /// <summary>Gets what the survivor was doing when the figure was made.</summary>
    public RoutineActivity Activity { get; }

    /// <summary>Gets the trade of the survivor.</summary>
    public SurvivorTrade Trade { get; }

    /// <summary>Gets the roster id of the survivor.</summary>
    public int MemberId { get; }

    /// <summary>Gets the zone the survivor stands in.</summary>
    public int Zone { get; }

    /// <summary>Gets the role the survivor had when the figure was made.</summary>
    public SurvivorRole Role { get; }

    /// <summary>Gets whether the survivor was killed.</summary>
    public bool IsDead => link.Dead;

    /// <summary>Gets the specialist the survivor is, if any.</summary>
    public Specialist? Specialist { get; }

    /// <summary>Gets how many meals in a row the survivor has missed.</summary>
    public int Missed => missed;

    /// <summary>Gets how the survivor holds themselves toward the others.</summary>
    public CrewMood Mood => mood;

    /// <summary>Sets the body language of the survivor: a friend leans toward and faces the other, a rival or a loner leans back and faces away. Sitting down for a rest squats the figure.</summary>
    public void SetStance(CrewMood value, float otherX)
    {
        mood = value;
        if (value != CrewMood.Plain)
        {
            stanceRight = SocialStanceRules.FacesRight(value, Position.X, otherX);
            sprite.Face(stanceRight);
        }

        Settle();
    }

    private void Settle()
    {
        bool sits = SocialStanceRules.Sits(Activity) || Pose == CrewPose.Eat;
        FigurePosture stance = new((sits ? FigureTellRules.CrouchSquash : 1f) * BaseCrewRules.HungerSquash(missed), SocialStanceRules.Lean(mood) + (sits ? 0.05f : 0f) + BaseCrewRules.HungerLean(missed), 0f, 1f, Colors.White);
        sprite.SetPosture(AilmentRules.Posture(stance, ailment.Shown));
    }

    /// <summary>Gets what shows of what ails the survivor.</summary>
    public AilmentShow Ailment => ailment;

    /// <summary>Turns the survivor to look at a point for some seconds, as when they speak of what stands there.</summary>
    public void LookAt(float x, float seconds)
    {
        if (Math.Abs(x - Position.X) < 2f || Pose == CrewPose.Patrol)
        {
            return;
        }

        gazeX = x;
        gazeLeft = seconds;
        sprite.Face(x >= Position.X);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (UpdateDeparture(dt))
        {
            return;
        }

        sprite.Step(dt);
        bool driven = link.Follow(dt);
        HideTool(driven);
        if (driven)
        {
            ailment.Hide();
            sprite.Gait = 1f;
            sprite.SetWork(null, 0f);
            request.Hide(link.Dead);
            return;
        }

        if (UpdateScuffle())
        {
            ailment.Hide();
            sprite.SetWork(null, 0f);
            HideTool(true);
            return;
        }

        UpdateRequestSpeech(dt);
        request.Update(dt);
        UpdateWork(dt);
        PersonAilment ailing = AilmentRules.Of(missed, foul, world.NpcHealthOf(link.Key));
        if (ailment.Update(dt, Zone, ailing, missed, Pose == CrewPose.Stand && actionLeft <= 0f && Activity != RoutineActivity.Sleeping))
        {
            Settle();
        }

        idle.Update(dt, ailment.Stance != null || Pose != CrewPose.Stand || actionLeft > 0f || RoutinePlan.IsWork(Activity) || mood != CrewMood.Plain || SocialStanceRules.Sits(Activity) || Activity is RoutineActivity.Eating or RoutineActivity.Sleeping);
        if (actionLeft > 0f)
        {
            actionLeft -= dt;
            if (actionLeft <= 0f)
            {
                sprite.Play(AnimClip.Idle);
            }
        }
        else
        {
            actionTimer -= dt;
            if (actionTimer <= 0f && Pose == CrewPose.Stand && ailment.Stance == null && (RoutinePlan.IsWork(Activity) || Role is SurvivorRole.Crafter or SurvivorRole.Engineer or SurvivorRole.Farmer))
            {
                actionTimer = RoutinePlan.IsWork(Activity) ? 4f + (MemberId % 3) : 7f + (MemberId % 5);
                actionLeft = 1.6f;
                sprite.Rummage(SearchStanceRules.Beside(world.City.Zones[Zone], Position, sprite.FacingRight, SearchStance.Kneel));
                string? sound = RoutinePlan.WorkSound(Activity, Role, Trade, beat++);
                if (sound != null && world.Local.Zone == Zone && world.Local.Position.DistanceTo(Position) < 360f)
                {
                    world.PlaySound(sound, Position, Zone, 0.35f);
                }
            }
            else if (actionTimer <= 0f)
            {
                actionTimer = 9f;
            }
        }

        if (gazeLeft > 0f)
        {
            gazeLeft -= dt;
            sprite.Face(gazeX >= Position.X);

            // The tool goes over to the other side with the hands.
            UpdateTool();
            return;
        }

        checkTimer -= dt;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.4f;
            // One at their work keeps facing it unless they are being spoken to.
            if (Pose == CrewPose.Patrol || (BaseCrewRules.Labours(Pose) && stationX != null && !world.Talking))
            {
                return;
            }

            if (world.Local.Zone == Zone && world.Local.Position.DistanceTo(Position) < 140f)
            {
                sprite.Face(world.Local.Position.X >= Position.X);
            }
            else if (mood != CrewMood.Plain)
            {
                sprite.Face(stanceRight);
            }
        }
    }
}
