namespace Markwardt.ZombieSurvival;

/// <summary>The wandering trader at a stall: an immobile, friendly figure that idles, now and then rummages through the goods and turns toward a player who comes near. Zombies can kill them.</summary>
public sealed partial class TraderActor : Node2D, IPostedFigure
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly NpcLink link;

    private readonly NpcIdle idle;

    private float checkTimer;

    private float rummage;

    private float nextRummage;

    public TraderActor(GameWorld world, TradeVisit visit)
    {
        this.world = world;
        Visit = visit;
        Name = $"Trader{visit.Id}";
        Position = visit.Position;
        Sprite2D stall = new() { Texture = TraderArt.Stall(), Centered = false, Position = new Vector2(-TraderArt.StallWidth / 2f, -TraderArt.StallHeight - 3f) };
        stall.SelfModulate = SocialVisualRules.StallTint(visit.District);
        AddChild(stall);
        AddChild(sprite);
        sprite.ShowSurvivor(visit.Look, WeaponStyle.None);
        sprite.FollowWeather(() => world.SkyOver(visit.Zone));
        sprite.Face(visit.Id % 2 == 0);
        sprite.Step(visit.Id * 0.41f);
        Sprite2D counter = new() { Texture = TraderArt.Counter(), Centered = false, Position = new Vector2(-TraderArt.CounterWidth / 2f, 3f - TraderArt.CounterHeight) };
        AddChild(counter);
        nextRummage = 3f + (visit.Id % 5);
        link = new NpcLink(world, this, sprite, NpcKeys.Of(NpcKind.Trader, visit.Id));
        idle = new NpcIdle(world, sprite, visit.Look, link.Key, visit.Zone, visit.Position, new NpcIdleContext(world.City.Zones[visit.Zone].IsRoom, false, false, false, true));
        DressStall(true);
    }

    /// <summary>Gets the visit this stall shows.</summary>
    public TradeVisit Visit { get; }

    /// <summary>Gets the clip the figure plays.</summary>
    public AnimClip Clip => sprite.Clip;

    /// <summary>Gets how the trader stands to the goods now.</summary>
    public SearchStance WorkingStance => sprite.AskedStance;

    /// <summary>Gets whether the trader was killed.</summary>
    public bool Dead => link.Dead;

    /// <inheritdoc />
    public Vector2 FigureOffset => sprite.Position;

    /// <inheritdoc />
    public Vector2 FigureSpot => Position + link.Offset;

    /// <summary>Returns the stall and counter as they stand once the trader has gone, placed about the spot the trader leaves from.</summary>
    public Node2D[] BareStall(Vector2 from)
    {
        Sprite2D stall = new() { Texture = TraderArt.Stall(), Centered = false, Position = Position - from + new Vector2(-TraderArt.StallWidth / 2f, -TraderArt.StallHeight - 3f) };
        stall.SelfModulate = SocialVisualRules.StallTint(Visit.District);
        Sprite2D counter = new() { Texture = TraderArt.Counter(), Centered = false, Position = Position - from + new Vector2(-TraderArt.CounterWidth / 2f, 3f - TraderArt.CounterHeight) };
        return [stall, counter];
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        KeepDressing(dt);
        if (link.Follow(dt))
        {
            idle.Update(dt, true);
            return;
        }

        idle.Update(dt, rummage > 0f);
        nextRummage -= dt;
        if (rummage > 0f)
        {
            rummage -= dt;
            if (rummage <= 0f)
            {
                sprite.Play(AnimClip.Idle);
            }
        }
        else if (nextRummage <= 0f && !idle.Strolling)
        {
            // A trader about to leave hardly straightens up from the packing.
            nextRummage = Packing ? 0.5f : 6f + ((Visit.Id * 7 % 5) * 1.3f) + (Visit.Id % 3);
            rummage = 1.4f;

            // Bent over the goods on the counter.
            sprite.Rummage(SearchStance.Stoop);
        }

        checkTimer -= dt;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.4f;
            if (world.Local.Zone == Visit.Zone && world.Local.Position.DistanceTo(Position) < 160f && idle.Current != NpcIdlePose.Lean && !idle.AtWork && !idle.Strolling)
            {
                sprite.Face(world.Local.Position.X >= Position.X);
            }
        }
    }
}
