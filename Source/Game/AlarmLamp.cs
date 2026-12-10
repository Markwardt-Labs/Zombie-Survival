namespace Markwardt.ZombieSurvival;

/// <summary>The pair of lamps over a ringing alarm trap, blinking twice a second. With reduced flashing they stay lit and dim. It lives as long as the alarm keeps being refreshed.</summary>
public sealed partial class AlarmLamp : Node2D
{
    /// <summary>The blinks a second, which stays under the comfort limit of three.</summary>
    public static readonly float BlinkHz = 2f;

    private float left;

    private float age;

    /// <summary>Creates the lamps at a ground point.</summary>
    public AlarmLamp(Vector2 position, float seconds)
    {
        Position = position;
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
        if (left <= 0f || !IsLit(age, reduce))
        {
            return;
        }

        Color glow = new(1f, 0.6f, 0.1f, reduce ? 0.25f : 0.5f);
        Color lamp = new(1f, 0.82f, 0.3f);
        DrawRect(new Rect2(new Vector2(-6f, -17f), new Vector2(12f, 6f)), glow);
        DrawRect(new Rect2(new Vector2(-4f, -15f), new Vector2(3f, 3f)), lamp);
        DrawRect(new Rect2(new Vector2(1f, -15f), new Vector2(3f, 3f)), lamp);
    }
}
