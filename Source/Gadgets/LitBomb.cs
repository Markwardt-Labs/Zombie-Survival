namespace Markwardt.ZombieSurvival;

/// <summary>A pipe bomb lying on the ground with its fuse spitting, shorter by the moment, until the host sets it off.</summary>
public sealed partial class LitBomb : Node2D
{
    private readonly float seconds;

    private readonly PointLight2D light = new() { Texture = LightTextures.Radial, TextureScale = 40f / 64f, Color = new Color(1f, 0.65f, 0.25f), Position = new Vector2(7f, -8f) };

    private float age;

    /// <summary>Creates the bomb at a ground point with its fuse already burned for a while.</summary>
    public LitBomb(Vector2 position, float seconds, float age = 0f)
    {
        this.seconds = seconds;
        this.age = age;
        Position = position;
        AddChild(light);
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        light.Energy = 0.7f + (0.4f * MathF.Abs(MathF.Sin(age * 27f)));
        QueueRedraw();
        if (age >= seconds)
        {
            QueueFree();
        }
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(-7f, -6f, 13f, 6f), new Color(0.12f, 0.11f, 0.13f));
        DrawRect(new Rect2(-6f, -5f, 11f, 4f), new Color(0.46f, 0.49f, 0.55f));
        DrawRect(new Rect2(-6f, -5f, 11f, 1f), new Color(0.7f, 0.73f, 0.8f));
        DrawRect(new Rect2(-2f, -5f, 3f, 4f), new Color(0.72f, 0.25f, 0.22f));
        DrawRect(new Rect2(-7f, -6f, 2f, 6f), new Color(0.28f, 0.29f, 0.34f));
        DrawRect(new Rect2(4f, -6f, 2f, 6f), new Color(0.28f, 0.29f, 0.34f));

        // The cord burns down toward the cap, so how long is left can be read off it.
        float left = Math.Clamp(1f - (age / seconds), 0f, 1f);
        Vector2 cap = new(5f, -5f);
        Vector2 tip = cap + (new Vector2(6f, -6f) * (0.2f + (0.8f * left)));
        DrawLine(cap, tip, new Color(0.85f, 0.77f, 0.56f), 1f);
        int flicker = (int)(age * 20f);
        DrawRect(new Rect2(tip - new Vector2(1f, 1f), new Vector2(2f, 2f)), new Color(1f, 0.95f, 0.7f));
        for (int i = 0; i < 4; i++)
        {
            float angle = (((flicker * 3) + (i * 5)) % 16) * MathF.Tau / 16f;
            float reach = 3f + ((flicker + i) % 3);
            DrawRect(new Rect2(tip + (new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * reach), Vector2.One), new Color(1f, 0.6f, 0.15f));
        }
    }
}
