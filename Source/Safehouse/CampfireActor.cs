namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a burning campfire: the pit with its log seats and a flickering fire that lights the street.</summary>
public sealed partial class CampfireActor : Node2D
{
    private readonly GameWorld world;

    private readonly FireLight fire = new(CampfireRules.LightRadius, 1f, false, 7, 1.15f);

    public CampfireActor(GameWorld world, Campfire campfire)
    {
        this.world = world;
        Campfire = campfire;
        Name = $"Campfire{campfire.Id}";
        Position = campfire.Position;
        AddChild(new Sprite2D { Texture = CampfireArt.Pit(), Centered = false, Position = new Vector2(-CampfireArt.Width / 2f, -CampfireArt.Height + 5f) });
        fire.Position = new Vector2(0f, 8f);
        AddChild(fire);
    }

    /// <summary>Gets the fire this picture shows.</summary>
    public Campfire Campfire { get; }

    public override void _Process(double delta)
        => fire.Apply(world.Lighting);
}
