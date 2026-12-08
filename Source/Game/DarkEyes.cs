namespace Markwardt.ZombieSurvival;

/// <summary>A pair of pale eyes that glint now and then where a stalker lies hidden in the dark, so a careful player can see the ambush before the lunge. It shows only close to the player and blinks slower than once in two seconds.</summary>
public sealed partial class DarkEyes : Node2D
{
    /// <summary>The distance in pixels within which the eyes can be seen.</summary>
    public static readonly float ShowRange = 260f;

    /// <summary>The seconds of one blink cycle, so the glint never goes over the comfort limit of three a second.</summary>
    public static readonly float CycleSeconds = 2.6f;

    private readonly GameWorld world;

    private float age;

    /// <summary>Creates the eyes for a world; the seed keeps neighbours from blinking together.</summary>
    public DarkEyes(GameWorld world, int seed)
    {
        this.world = world;
        age = seed % 7 * 0.37f;
    }

    /// <summary>Returns whether the eyes are open at a moment of the cycle: open for the first part, or always open when flashing is reduced.</summary>
    public static bool IsOpen(float time, bool reduceFlashing)
        => reduceFlashing || (time % CycleSeconds) < 0.9f;

    public override void _Process(double delta)
    {
        age += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        bool reduce = GameSettings.Current.ReduceFlashing;
        if (!IsOpen(age, reduce))
        {
            return;
        }

        float phase = reduce ? 1f : MathF.Sin(Math.Clamp((age % CycleSeconds) / 0.9f, 0f, 1f) * MathF.PI);
        Color ambient = world.Lighting.Ambient;
        float lift = Math.Min(5f, 1f / Math.Max(0.14f, ambient.R));
        Color eye = new(Math.Min(1f, 0.82f * lift), Math.Min(1f, 0.95f * lift), Math.Min(1f, 0.85f * lift), phase);
        Color halo = new(eye.R, eye.G, eye.B, 0.22f * phase);
        DrawRect(new Rect2(new Vector2(-6f, -22f), new Vector2(12f, 4f)), halo);
        DrawRect(new Rect2(new Vector2(-4f, -21f), new Vector2(2f, 2f)), eye);
        DrawRect(new Rect2(new Vector2(2f, -21f), new Vector2(2f, 2f)), eye);
    }
}
