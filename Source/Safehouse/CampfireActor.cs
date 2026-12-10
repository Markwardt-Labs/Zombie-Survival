namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a burning campfire: the pit with its log seats and a flickering fire that lights the street. As the wood runs out the flame sinks, the logs char and at last only embers glow.</summary>
public sealed partial class CampfireActor : Node2D
{
    private readonly GameWorld world;

    private readonly FireLight fire = new(CampfireRules.LightRadius, 1f, false, 7, 1.15f);

    private readonly Sprite2D pit = new() { Centered = false, Position = new Vector2(-CampfireArt.Width / 2f, -CampfireArt.Height + 5f) };

    private int stage = -1;

    public CampfireActor(GameWorld world, Campfire campfire)
    {
        this.world = world;
        Campfire = campfire;
        Name = $"Campfire{campfire.Id}";
        Position = campfire.Position;
        AddChild(pit);
        fire.Position = new Vector2(0f, 8f);
        AddChild(fire);
        Refresh();
    }

    /// <summary>Gets or sets the fire this picture shows; a new list from the host hands the picture its new entry.</summary>
    public Campfire Campfire { get; set; }

    /// <summary>Gets how far the shown fire has burned down, as <see cref="CampfireRules.Stage"/>.</summary>
    public int Stage => stage;

    public override void _Process(double delta)
    {
        Refresh();
        fire.Apply(world.Lighting);
    }

    private void Refresh()
    {
        int now = CampfireRules.Stage(Campfire.Left);
        if (now == stage)
        {
            return;
        }

        stage = now;
        pit.Texture = CampfireArt.Pit(stage);
        (fire.Strength, fire.Height) = CampfireRules.Burn(stage);
    }
}
