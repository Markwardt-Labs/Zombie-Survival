namespace Markwardt.ZombieSurvival;

/// <summary>Someone whose stay ended while they were watched, such as a stranger or the trader: they shoulder their things and walk off along the street until out of view, rather than vanishing. Purely a picture: nothing can talk to them or hurt them.</summary>
public sealed partial class LeavingFigure : Node2D
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly int zone;

    private readonly float direction;

    private readonly bool leaves;

    private float age;

    private bool gone;

    /// <summary>Creates the figure. The things left behind stay where they stood until out of view, the first drawn behind the figure and the rest before it.</summary>
    public LeavingFigure(GameWorld world, int zone, SurvivorLook look, Vector2 from, float direction, params Node2D[] leftBehind)
    {
        this.world = world;
        this.zone = zone;
        this.direction = direction;
        Position = from;
        leaves = leftBehind.Length > 0;
        // The walker is sorted by where they have got to, and what they leave by where it stands.
        YSortEnabled = true;
        Node2D behind = new();
        Node2D before = new();
        if (leaves)
        {
            behind.AddChild(leftBehind[0]);
        }

        foreach (Node2D thing in leftBehind.Skip(1))
        {
            before.AddChild(thing);
        }

        AddChild(behind);
        AddChild(sprite);
        AddChild(before);

        sprite.ShowSurvivor(look, WeaponStyle.None);
        sprite.FollowWeather(() => world.SkyOver(zone));
        sprite.Face(direction > 0f);
        sprite.Play(AnimClip.Walk);
        ZIndex = world.ActorLayer(zone, from);
    }

    /// <summary>Gets the zone the figure walks in.</summary>
    public int Zone => zone;

    /// <summary>Gets whether the walker is still on their way, rather than only what they left standing.</summary>
    public bool Walking => !gone;

    /// <summary>Gets where the walker has got to.</summary>
    public Vector2 Walker => Position + sprite.Position;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        bool here = world.Local.Zone == zone;
        if (!gone)
        {
            age += dt;
            sprite.Step(dt);
            sprite.Position = DepartureRules.Step(Walker, direction, CityMap.LaneY, dt) - Position;
            gone = DepartureRules.WalkerGone(age, here, world.InLocalSight(zone, Walker.X));
            sprite.Visible = !gone;
        }

        if (DepartureRules.Cleared(gone, leaves, here, world.InLocalSight(zone, Position.X)))
        {
            QueueFree();
        }
    }
}
