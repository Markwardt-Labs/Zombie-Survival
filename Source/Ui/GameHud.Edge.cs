namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private double lastEdgeFlash;

    /// <summary>Shows a faint muzzle flicker at the left or right edge of the picture for gunfire far off screen in that direction. At most about two a second, never with reduced flashing.</summary>
    /// <param name="right">Whether the shots came from the right.</param>
    /// <param name="height">The height in the picture from 0 at the top to 1 at the bottom.</param>
    public void EdgeFlicker(bool right, float height)
    {
        double now = Time.GetTicksMsec() / 1000.0;
        if (GameSettings.Current.ReduceFlashing || now - lastEdgeFlash < 0.5)
        {
            return;
        }

        lastEdgeFlash = now;
        ColorRect spark = new() { MouseFilter = Control.MouseFilterEnum.Ignore, Color = new Color(1f, 0.85f, 0.45f, 0.4f), Size = new Vector2(6f, 14f), Position = new Vector2(right ? 634f : 0f, 150f + (Math.Clamp(height, 0f, 1f) * 80f)) };
        picture.AddChild(spark);
        Tween tween = spark.CreateTween();
        tween.TweenProperty(spark, "modulate:a", 0f, 0.28f);
        tween.TweenCallback(Callable.From(spark.QueueFree));
    }
}
