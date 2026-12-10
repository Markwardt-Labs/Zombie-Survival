namespace Markwardt.ZombieSurvival;

/// <summary>The still that stands before the lab bench while a zombie power is researched and fills as the work goes on. The campaign state it reads is the same on every machine.</summary>
public sealed partial class ResearchStill : Node2D
{
    private readonly GameWorld world;

    private readonly Sprite2D sprite = new() { Centered = false, Position = new Vector2(-10f, -30f), TextureFilter = TextureFilterEnum.Nearest, Visible = false };

    private int level = -1;

    /// <summary>Creates the still, with its origin at the foot of the glass.</summary>
    public ResearchStill(GameWorld world)
    {
        this.world = world;
        AddChild(sprite);
    }

    /// <summary>Gets the fill level shown, or minus one while nothing is researched.</summary>
    public int LevelNow => level;

    public override void _Process(double delta)
    {
        int wanted = world.Campaign.Researching is { } power ? AmountShowRules.StillLevel(world.Campaign.ResearchProgress, ZombiePowers.Of(power).Seconds) : -1;
        if (wanted == level)
        {
            return;
        }

        level = wanted;
        sprite.Visible = level >= 0;
        if (level >= 0)
        {
            sprite.Texture = AmountArt.Still(level);
        }
    }
}
