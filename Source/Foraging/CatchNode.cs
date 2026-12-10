namespace Markwardt.ZombieSurvival;

/// <summary>What a cast brought up, lying on the bank of the pond for a few seconds: a fish or crayfish flops about, junk just lies there. Then it is gone into the bag.</summary>
public sealed partial class CatchNode : Node2D
{
    /// <summary>The seconds the catch lies on the bank.</summary>
    public static readonly float Seconds = 4f;

    private readonly Sprite2D sprite = new() { Centered = false };

    private float age;

    public CatchNode(CatchLook look, Vector2 position)
    {
        Look = look;
        Position = position;
        sprite.Texture = ForageArt.Catch(look, false);
        sprite.Position = new Vector2(-ForageArt.CatchWidth / 2f, 1f - ForageArt.CatchHeight);
        AddChild(sprite);
    }

    /// <summary>Gets what lies here.</summary>
    public CatchLook Look { get; }

    /// <summary>Returns whether a catch is alive and flops about.</summary>
    public static bool Flops(CatchLook look)
        => look <= CatchLook.Eel;

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (age >= Seconds)
        {
            QueueFree();
            return;
        }

        if (Flops(Look))
        {
            // Two flops a second that tire toward the end: the body arches and lifts off the ground.
            float phase = (age * 2f) - MathF.Floor(age * 2f);
            bool up = phase < 0.4f && age < Seconds * 0.75f;
            sprite.Texture = ForageArt.Catch(Look, up);
            sprite.Position = new Vector2(-ForageArt.CatchWidth / 2f, 1f - ForageArt.CatchHeight - (up ? 3f : 0f));
        }

        Modulate = new Color(1f, 1f, 1f, Math.Clamp((Seconds - age) * 2f, 0f, 1f));
    }
}
