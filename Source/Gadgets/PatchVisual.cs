namespace Markwardt.ZombieSurvival;

/// <summary>Draws a patch of flames (with a warm light) or a drifting smoke cloud on the ground for a few seconds, then frees itself.</summary>
public sealed partial class PatchVisual : Node2D
{
    private readonly bool fire;

    private readonly float seconds;

    private static readonly float fadeSeconds = 0.6f;

    private readonly FireLight? flames;

    private float age;

    /// <summary>Creates the patch at a ground point.</summary>
    public PatchVisual(Vector2 position, bool fire, float seconds, float age = 0f)
    {
        this.age = age;
        Position = position;
        this.fire = fire;
        this.seconds = seconds;
        ZIndex = 20;
        if (fire)
        {
            flames = new FireLight(70f, 0.8f, false, (int)position.X, 0.9f);
            AddChild(flames);
        }
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (age >= seconds)
        {
            QueueFree();
            return;
        }

        if (flames != null)
        {
            flames.Strength = Math.Clamp((seconds - age) / fadeSeconds, 0f, 1f);
        }

        QueueRedraw();
    }

    /// <summary>Returns how opaque a smoke cloud is: it thickens over its first moments and thins out over the whole time.</summary>
    public static float SmokeFade(float age, float seconds)
        => Math.Clamp(Math.Min(age / 0.4f, 1f - (age / Math.Max(0.01f, seconds))), 0f, 1f);

    public override void _Draw()
    {
        if (fire)
        {
            return;
        }

        float fade = SmokeFade(age, seconds);
        float grow = Math.Min(age / 1.2f, 1f);
        for (int i = 0; i < 9; i++)
        {
            float angle = (i * 0.9f) + (age * 0.3f);
            float spread = GadgetRules.SmokeRadius * 0.5f * grow;
            Vector2 center = new(MathF.Cos(angle) * spread * (0.4f + ((i % 3) * 0.3f)), (MathF.Sin(angle) * spread * 0.25f) - 8f - (age * 3f % 14f));
            DrawCircle(center, 14f + ((i % 4) * 5f), new Color(0.78f, 0.78f, 0.8f, 0.34f * fade));
        }
    }
}
