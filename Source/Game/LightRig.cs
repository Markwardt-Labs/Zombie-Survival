namespace Markwardt.ZombieSurvival;

/// <summary>The scene's ambient light and clock: tints the whole world by the time of day outdoors and keeps buildings dark indoors.</summary>
public sealed partial class LightRig : Node2D
{
    private readonly CanvasModulate modulate = new();

    public LightRig()
    {
        AddChild(modulate);
        modulate.Color = Cycle.Ambient;
    }

    /// <summary>Gets the clock of the city.</summary>
    public DayCycle Cycle { get; } = new();

    /// <summary>Gets the ambient tint now applied to the world.</summary>
    public Color Ambient => modulate.Color;

    /// <summary>Advances the clock and eases the ambient tint toward the outdoor or indoor value.</summary>
    public void Update(float dt, bool indoors, bool snap)
    {
        Cycle.Advance(dt);
        Color target = indoors ? DayCycle.InteriorAmbientAt(Cycle.Hour) : Cycle.Ambient;
        modulate.Color = snap ? target : modulate.Color.Lerp(target, Math.Min(1f, dt * 5f));
    }
}
