namespace Markwardt.ZombieSurvival;

/// <summary>A few small flocks of birds crossing the daytime sky, drawn in front of the far skyline and behind the buildings. They stay on the screen like the backdrop, drift slowly, flap in three poses and fade out at dusk, at night and in storms or fog. Purely local decoration.</summary>
public sealed partial class SkyBirds : Node2D
{
    private static readonly float halfRange = 480f;

    private readonly List<(float X, float Y, float Speed, int Count, float Phase, float Bob)> flocks = [];

    private float time;

    private float strength;

    public SkyBirds(District district)
    {
        LightMask = 2;
        SeededRandom random = SeededRandom.From((int)district + 41, 77, 0);
        int count = SkyDetail.BirdFlocks(district);
        for (int i = 0; i < count; i++)
        {
            float direction = random.Chance(0.5f) ? 1f : -1f;
            flocks.Add((random.Range(-halfRange, halfRange), random.Range(26f, 78f), direction * random.Range(5f, 12f), random.Int(3, 8), random.Range(0f, 6f), random.Range(0f, 6.28f)));
        }

        Visible = false;
    }

    /// <summary>Sets how visible the birds are: the share of daylight times the share of fair weather, each from zero to one.</summary>
    public void Apply(float daylight, float fair)
    {
        strength = Math.Clamp(daylight * fair, 0f, 1f);
        Visible = strength > 0.03f && flocks.Count > 0;
        Modulate = new Color(1f, 1f, 1f, strength);
    }

    /// <summary>Keeps the birds on the screen for a camera centre x.</summary>
    public void Follow(float cameraX)
        => Position = new Vector2(MathF.Round(cameraX), 0f);

    public override void _Process(double delta)
    {
        if (!Visible)
        {
            return;
        }

        time += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        foreach ((float x0, float y0, float speed, int count, float phase, float bob) in flocks)
        {
            float lead = x0 + (speed * time);
            for (int i = 0; i < count; i++)
            {
                // A loose V trailing behind the leader.
                float side = (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2);
                float x = lead - (MathF.Sign(speed) * (((i + 1) / 2) * 9f)) + (i * 0.7f);
                x = ((((x + halfRange) % (halfRange * 2f)) + (halfRange * 2f)) % (halfRange * 2f)) - halfRange;
                float y = y0 + (side * 3.5f) + (MathF.Sin((time * 0.6f) + bob + i) * 2f);
                int pose = (int)MathF.Floor(((time * 4f) + phase + (i * 0.4f)) % 4f) switch { 0 => 0, 1 => 1, 2 => 2, _ => 1 };
                DrawTexture(SkyBirdArt.Texture(pose), new Vector2(MathF.Round(x) - 6f, MathF.Round(y) - 3f));
            }
        }
    }
}
