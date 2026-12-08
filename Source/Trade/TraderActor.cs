namespace Markwardt.ZombieSurvival;

/// <summary>The wandering trader at a stall: an immobile, friendly figure that idles, now and then rummages through the goods and turns toward a player who comes near. It cannot be hurt.</summary>
public sealed partial class TraderActor : Node2D
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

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
        sprite.Face(visit.Id % 2 == 0);
        sprite.Step(visit.Id * 0.41f);
        Sprite2D counter = new() { Texture = TraderArt.Counter(), Centered = false, Position = new Vector2(-TraderArt.CounterWidth / 2f, 3f - TraderArt.CounterHeight) };
        AddChild(counter);
        nextRummage = 3f + (visit.Id % 5);
        DressStall(true);
    }

    /// <summary>Gets the visit this stall shows.</summary>
    public TradeVisit Visit { get; }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        KeepDressing(dt);
        nextRummage -= dt;
        if (rummage > 0f)
        {
            rummage -= dt;
            if (rummage <= 0f)
            {
                sprite.Play(AnimClip.Idle);
            }
        }
        else if (nextRummage <= 0f)
        {
            nextRummage = 6f + ((Visit.Id * 7 % 5) * 1.3f) + (Visit.Id % 3);
            rummage = 1.4f;
            sprite.Play(AnimClip.Search);
        }

        checkTimer -= dt;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.4f;
            if (world.Local.Zone == Visit.Zone && world.Local.Position.DistanceTo(Position) < 160f)
            {
                sprite.Face(world.Local.Position.X >= Position.X);
            }
        }
    }
}
