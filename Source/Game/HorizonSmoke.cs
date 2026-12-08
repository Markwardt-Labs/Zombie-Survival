namespace Markwardt.ZombieSurvival;

/// <summary>Two slow columns of grey smoke far behind the street, where the dead gather before an aftermath raid. A handful of soft squares that rise, widen and fade; it follows the camera at a quarter of its speed like the far skyline and fades in and out instead of switching.</summary>
public sealed partial class HorizonSmoke : Node2D
{
    private static readonly int puffsPerColumn = 6;

    private static readonly float riseSeconds = 9f;

    private readonly float[] anchors;

    private float age;

    private float strength;

    private float cameraX;

    private bool wanted;

    /// <summary>Creates the smoke for a street of a width, with its columns at fixed shares of it.</summary>
    public HorizonSmoke(float width)
    {
        anchors = [width * 0.22f, width * 0.74f];
        Visible = false;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    /// <summary>Gets whether the smoke is meant to show.</summary>
    public bool Wanted => wanted;

    /// <summary>Gets how visible the smoke is now, from 0 to 1.</summary>
    public float Strength => strength;

    /// <summary>Switches the smoke on or off; it fades over a couple of seconds.</summary>
    public void Set(bool on)
        => wanted = on;

    /// <summary>Remembers the camera so the columns drift at a quarter of its speed.</summary>
    public void Follow(float centerX)
        => cameraX = centerX;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        strength = Math.Clamp(strength + ((wanted ? 1f : -1f) * dt * 0.5f), 0f, 1f);
        Visible = strength > 0.01f;
        if (!Visible)
        {
            return;
        }

        age += dt;
        QueueRedraw();
    }

    public override void _Draw()
    {
        for (int column = 0; column < anchors.Length; column++)
        {
            float x = cameraX + ((anchors[column] - cameraX) * 0.25f);
            for (int i = 0; i < puffsPerColumn; i++)
            {
                float phase = ((age / riseSeconds) + (i / (float)puffsPerColumn) + (column * 0.37f)) % 1f;
                float size = 6f + (phase * 22f);
                float drift = MathF.Sin((phase * 5f) + i + column) * 5f * phase;
                float alpha = strength * 0.34f * MathF.Sin(phase * MathF.PI);
                Vector2 at = new(MathF.Round(x + drift - (size / 2f)), MathF.Round(74f - (phase * 92f)));
                DrawRect(new Rect2(at, new Vector2(MathF.Round(size), MathF.Round(size * 0.75f))), new Color(0.28f, 0.27f, 0.27f, alpha));
                DrawRect(new Rect2(at + new Vector2(2f, 2f), new Vector2(MathF.Round(size * 0.6f), MathF.Round(size * 0.4f))), new Color(0.42f, 0.4f, 0.38f, alpha * 0.7f));
            }
        }
    }
}
