namespace Markwardt.ZombieSurvival;

/// <summary>A stranger shown in a street: stands, turns toward a player who comes near and, in a party, now and then searches. Zombies can kill them; only a living one can be talked to.</summary>
public sealed partial class StrangerActor : Node2D, IPostedFigure
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly NpcLink link;

    private readonly NpcIdle idle;

    private float checkTimer;

    private float actionTimer;

    private float actionLeft;

    /// <summary>Creates the figure of a stranger.</summary>
    public StrangerActor(GameWorld world, StrangerSpot spot)
    {
        this.world = world;
        Spot = spot;
        Position = spot.Position;
        Name = $"Stranger{spot.Id}";
        AddChild(sprite);
        SurvivorLook look = SurvivorLook.Decode(spot.LookCode);
        sprite.ShowSurvivor(look, WeaponStyle.None);
        sprite.FollowWeather(() => world.SkyOver(spot.Zone));
        sprite.Face(spot.Id % 2 == 0);
        sprite.Step(spot.Id * 0.31f);
        actionTimer = 3f + (spot.Id % 5);
        link = new NpcLink(world, this, sprite, NpcKeys.Of(NpcKind.Stranger, spot.Id));
        idle = new NpcIdle(world, sprite, look, link.Key, spot.Zone, spot.Position, new NpcIdleContext(world.City.Zones[spot.Zone].IsRoom, false, false, false, false));
        ZIndex = world.ActorLayer(spot.Zone, spot.Position);
    }

    /// <summary>Gets who they are.</summary>
    public StrangerSpot Spot { get; }

    /// <summary>Gets whether the stranger was killed.</summary>
    public bool Dead => link.Dead;

    /// <inheritdoc />
    /// <inheritdoc />
    public Vector2 FigureOffset => sprite.Position;

    /// <inheritdoc />
    public Vector2 FigureSpot => Position + link.Offset;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        if (link.Follow(dt))
        {
            idle.Update(dt, true);
            return;
        }

        idle.Update(dt, actionLeft > 0f);

        if (actionLeft > 0f)
        {
            actionLeft -= dt;
            if (actionLeft <= 0f)
            {
                sprite.Play(AnimClip.Idle);
            }
        }
        else if (Spot.Party)
        {
            actionTimer -= dt;
            if (actionTimer <= 0f && !idle.Strolling)
            {
                actionTimer = 6f + (Spot.Id % 4);
                actionLeft = 1.6f;
                sprite.Play(AnimClip.Search);
            }
        }

        checkTimer -= dt;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.4f;
            if (world.Local.Zone == Spot.Zone && world.Local.Position.DistanceTo(Position) < 160f && idle.Current != NpcIdlePose.Lean && !idle.Strolling)
            {
                sprite.Face(world.Local.Position.X >= Position.X);
            }
        }
    }
}
