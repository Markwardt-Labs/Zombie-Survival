namespace Markwardt.ZombieSurvival;

/// <summary>Food thrown to a pack: it flies from the hand in an arc, lies where it lands and is gone once eaten.</summary>
public sealed partial class FeralBaitNode : Node2D
{
    private static readonly float flight = 0.45f;

    private readonly Sprite2D scrap = new() { Texture = FeralDenArt.Food() };

    private readonly Vector2 from;

    private readonly Vector2 to;

    private readonly float lasts;

    private readonly Func<double> clock;

    private readonly double born;

    private float age;

    /// <summary>Makes the thrown food, already some seconds old for a player who has only now seen it. It ages by the clock it is given, so it also ages while its street is out of view and asleep.</summary>
    public FeralBaitNode(Func<double> clock, Vector2 from, Vector2 to, float lasts, float age)
    {
        this.clock = clock;
        born = clock() - age;
        this.from = from;
        this.to = to;
        this.lasts = lasts;
        this.age = age;
        Position = to;
        AddChild(scrap);
        Place();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        age = (float)(clock() - born);
        Place();
        if (age >= lasts)
        {
            QueueFree();
        }
    }

    private void Place()
    {
        float along = Math.Clamp(age / flight, 0f, 1f);
        scrap.Position = ((from - to) * (1f - along)) + new Vector2(0f, -4f - (MathF.Sin(along * MathF.PI) * 20f) - (20f * (1f - along)));
        scrap.Rotation = along < 1f ? along * MathF.Tau : 0f;
    }
}
