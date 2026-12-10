namespace Markwardt.ZombieSurvival;

/// <summary>The person of a special location: a friendly, immobile figure that stays beside their counter, works now and then, and turns toward a player who comes near. Calm, it only idles; zombies hunt them like any survivor, and then the host decides (<see cref="NpcBody"/>) and the figure follows. Every machine builds its own copy from the plan, which is the same everywhere.</summary>
public sealed partial class SpecialActor : Node2D, IPostedFigure
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly NpcLink link;

    private readonly NpcIdle idle;

    private float checkTimer;

    private float work;

    private float nextWork;

    /// <summary>Creates the figure of a place.</summary>
    public SpecialActor(GameWorld world, SpecialPlan plan)
        : this(world, plan, null)
    {
    }

    /// <summary>Creates the figure of the keeper of a place, or of one of the extra residents when a plan of one is given.</summary>
    public SpecialActor(GameWorld world, SpecialPlan plan, HandPlan? hand)
    {
        this.world = world;
        Plan = plan;
        Hand = hand;
        int number = hand?.Hand.Index ?? 0;
        Name = number == 0 ? $"Place{plan.Location.Id}" : $"Place{plan.Location.Id}x{number}";
        Position = hand?.Position ?? plan.Position;
        AddChild(sprite);
        SurvivorLook look = hand?.Hand.Look ?? plan.Location.Character.Look;
        sprite.ShowSurvivor(look, hand?.Hand.Weapon ?? WeaponStyle.None);
        sprite.FollowWeather(() => world.SkyOver(plan.Zone));
        sprite.Face((plan.Location.Id + number) % 2 == 0);
        sprite.Step((plan.Location.Id + number) * 0.43f);
        nextWork = 2f + ((plan.Location.Id + (number * 3)) % 6);
        int npcKey = hand?.Hand.NpcKey ?? NpcKeys.Of(NpcKind.Resident, plan.Location.Id);
        link = new NpcLink(world, this, sprite, npcKey);
        WeaponStyle held = hand?.Hand.Weapon ?? WeaponStyle.None;
        bool guard = hand?.Hand.Pose == HandPose.Guard;
        idle = new NpcIdle(world, sprite, look, npcKey, plan.Zone, Position, new NpcIdleContext(world.City.Zones[plan.Zone].IsRoom, guard, held is WeaponStyle.Crowbar or WeaponStyle.Pipe, held is WeaponStyle.FryingPan or WeaponStyle.Cleaver, hand is null || (held == WeaponStyle.None && !guard), Habit: hand is null ? PlaceHabits.Of(plan.Location.Key) : NpcIdlePose.None));
        ZIndex = world.ActorLayer(plan.Zone, Position);
    }

    /// <summary>Gets the calm idle pose the figure shows now, for checks.</summary>
    public NpcIdlePose IdlePose => idle.Current;

    /// <summary>Holds one idle pose whatever the rules say, or lets the rules choose again with null, for automated runs.</summary>
    public void DebugForceIdle(NpcIdlePose? pose)
        => idle.Forced = pose;

    /// <inheritdoc />
    public Vector2 FigureOffset => sprite.Position;

    /// <inheritdoc />
    public Vector2 FigureSpot => Position + link.Offset;

    /// <summary>Gets the plan of the extra resident this figure is, or null for the keeper.</summary>
    public HandPlan? Hand { get; }

    /// <summary>Gets the plan of the place this figure stands in.</summary>
    public SpecialPlan Plan { get; }

    /// <summary>Gets the clip the figure plays.</summary>
    public AnimClip Clip => sprite.Clip;

    /// <summary>Gets how the figure stands to the work it is bent over now.</summary>
    public SearchStance WorkingStance => sprite.AskedStance;

    /// <summary>Gets whether the person was killed.</summary>
    public bool Dead => link.Dead;

    // The keeper bends over the counter of their trade, a hand over their work piece or whatever it is as tall as, and one with nothing to do picks something off the floor.
    private SearchStance WorkStance()
        => SearchStanceRules.Beside(world.City.Zones[Plan.Zone], Position, sprite.FacingRight, Hand?.Hand.Pose == HandPose.Idle ? SearchStance.Kneel : SearchStance.Stoop);

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        if (link.Follow(dt))
        {
            idle.Update(dt, true);
            return;
        }

        nextWork -= dt;
        if (work > 0f)
        {
            work -= dt;
            if (work <= 0f)
            {
                sprite.Play(AnimClip.Idle);
            }
        }
        else if (nextWork <= 0f && !world.Talking && !idle.Strolling && Hand?.Hand.Pose != HandPose.Guard)
        {
            nextWork = 7f + ((Plan.Location.Id * 5 % 7) * 1.1f);
            work = 1.4f;
            sprite.Rummage(WorkStance());
        }

        idle.Update(dt, work > 0f);
        checkTimer -= dt;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.35f;
            if (world.Local.Zone == Plan.Zone && world.Local.Position.DistanceTo(Position) < 200f && idle.Current != NpcIdlePose.Lean && !idle.AtWork && !idle.Strolling)
            {
                sprite.Face(world.Local.Position.X >= Position.X);
            }
        }
    }
}
