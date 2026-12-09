namespace Markwardt.ZombieSurvival;

/// <summary>The person of a special location: a friendly, immobile figure that stays beside their counter, works now and then, and turns toward a player who comes near. Calm, it only idles; zombies hunt them like any survivor, and then the host decides (<see cref="NpcBody"/>) and the figure follows. Every machine builds its own copy from the plan, which is the same everywhere.</summary>
public sealed partial class SpecialActor : Node2D
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly NpcLink link;

    private float checkTimer;

    private float work;

    private float nextWork;

    /// <summary>Creates the figure of a place.</summary>
    public SpecialActor(GameWorld world, SpecialPlan plan)
    {
        this.world = world;
        Plan = plan;
        Name = $"Place{plan.Location.Id}";
        Position = plan.Position;
        AddChild(sprite);
        sprite.ShowSurvivor(plan.Location.Character.Look, WeaponStyle.None);
        sprite.Face(plan.Location.Id % 2 == 0);
        sprite.Step(plan.Location.Id * 0.43f);
        nextWork = 2f + (plan.Location.Id % 6);
        link = new NpcLink(world, this, sprite, NpcKeys.Of(NpcKind.Resident, plan.Location.Id));
        ZIndex = world.ActorLayer(plan.Zone, Position);
    }

    /// <summary>Gets the plan of the place this figure stands in.</summary>
    public SpecialPlan Plan { get; }

    /// <summary>Gets whether the person was killed.</summary>
    public bool Dead => link.Dead;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        if (link.Follow(dt))
        {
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
        else if (nextWork <= 0f && !world.Talking)
        {
            nextWork = 7f + ((Plan.Location.Id * 5 % 7) * 1.1f);
            work = 1.4f;
            sprite.Play(AnimClip.Search);
        }

        checkTimer -= dt;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.35f;
            if (world.Local.Zone == Plan.Zone && world.Local.Position.DistanceTo(Position) < 200f)
            {
                sprite.Face(world.Local.Position.X >= Position.X);
            }
        }
    }
}
