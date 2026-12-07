namespace Markwardt.ZombieSurvival;

/// <summary>Five tones of one material from dark shadow to bright highlight.</summary>
internal readonly record struct Ramp(Color Dark, Color Shade, Color Base, Color Light, Color High)
{
    public static Ramp Of(Color color)
        => new(color.Shadowed(0.46f), color.Shadowed(0.23f), color, color.Highlighted(0.14f), color.Highlighted(0.3f));

    public Ramp Mixed(Color other, float amount)
        => new(Dark.Mixed(other, amount), Shade.Mixed(other, amount), Base.Mixed(other, amount), Light.Mixed(other, amount), High.Mixed(other, amount));

    public static Ramp Hex(string hex)
        => Of(Color.FromHtml(hex));
}
