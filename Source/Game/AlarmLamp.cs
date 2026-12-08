namespace Markwardt.ZombieSurvival;

/// <summary>The flashing lamps of a ringing alarm: a parked car that blinks its lights twice a second and shudders while its alarm sounds, or only a pair of lamps for an alarm trap. With reduced flashing the lamps stay lit and dim. It lives as long as the alarm keeps being refreshed.</summary>
public sealed partial class AlarmLamp : Node2D
{
    /// <summary>The blinks a second, which stays under the comfort limit of three.</summary>
    public static readonly float BlinkHz = 2f;

    private readonly bool car;

    private float left;

    private float age;

    /// <summary>Creates the lamps at a ground point; a car also draws its body.</summary>
    public AlarmLamp(Vector2 position, bool car, float seconds)
    {
        Position = position;
        this.car = car;
        left = seconds;
    }

    /// <summary>Gets whether the lamps are lit at a moment: half of every cycle, or all the time when flashing is reduced.</summary>
    public static bool IsLit(float time, bool reduceFlashing)
        => reduceFlashing || (time * BlinkHz % 1f) < 0.5f;

    /// <summary>Keeps the alarm going for some more seconds.</summary>
    public void Refresh(float seconds)
        => left = Math.Max(left, seconds);

    /// <summary>Gets whether the alarm is still ringing.</summary>
    public bool Ringing => left > 0f;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        age += dt;
        left -= dt;
        if (left <= -0.3f)
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        bool reduce = GameSettings.Current.ReduceFlashing;
        bool lit = left > 0f && IsLit(age, reduce);
        float fade = left > 0f ? 1f : Math.Clamp((left + 0.3f) / 0.3f, 0f, 1f);
        float shudder = car && left > 0f && !reduce ? MathF.Round(MathF.Sin(age * 38f)) : 0f;
        Color glow = new(1f, 0.6f, 0.1f, (reduce ? 0.25f : 0.5f) * fade);
        Color lamp = new(1f, 0.82f, 0.3f, fade);
        if (car)
        {
            Vector2 o = new(shudder, 0f);
            DrawRect(new Rect2(o + new Vector2(-20f, -13f), new Vector2(40f, 9f)), new Color(0.25f, 0.28f, 0.34f));
            DrawRect(new Rect2(o + new Vector2(-12f, -19f), new Vector2(22f, 6f)), new Color(0.2f, 0.23f, 0.29f));
            DrawRect(new Rect2(o + new Vector2(-9f, -18f), new Vector2(7f, 4f)), new Color(0.5f, 0.62f, 0.7f));
            DrawRect(new Rect2(o + new Vector2(0f, -18f), new Vector2(8f, 4f)), new Color(0.5f, 0.62f, 0.7f));
            DrawRect(new Rect2(o + new Vector2(-16f, -5f), new Vector2(7f, 5f)), new Color(0.08f, 0.08f, 0.1f));
            DrawRect(new Rect2(o + new Vector2(9f, -5f), new Vector2(7f, 5f)), new Color(0.08f, 0.08f, 0.1f));
            if (lit)
            {
                DrawRect(new Rect2(o + new Vector2(-24f, -15f), new Vector2(8f, 6f)), glow);
                DrawRect(new Rect2(o + new Vector2(16f, -15f), new Vector2(8f, 6f)), glow);
                DrawRect(new Rect2(o + new Vector2(-21f, -13f), new Vector2(3f, 3f)), lamp);
                DrawRect(new Rect2(o + new Vector2(18f, -13f), new Vector2(3f, 3f)), lamp);
            }

            return;
        }

        if (lit)
        {
            DrawRect(new Rect2(new Vector2(-6f, -17f), new Vector2(12f, 6f)), glow);
            DrawRect(new Rect2(new Vector2(-4f, -15f), new Vector2(3f, 3f)), lamp);
            DrawRect(new Rect2(new Vector2(1f, -15f), new Vector2(3f, 3f)), lamp);
        }
    }
}
