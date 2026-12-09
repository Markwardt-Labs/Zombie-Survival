namespace Markwardt.ZombieSurvival;

/// <summary>A lit bulb with a warm light around it that comes on at dusk (or always, underground) and stays bright against the dark tint of the scene.</summary>
public sealed partial class MarkerGlow : Node2D
{
    private readonly PointLight2D light = new();

    private readonly Sprite2D bulb = new();

    private readonly float energy;


    public MarkerGlow(Texture2D bulbTexture, Color color, float radius, float energy, bool always)
    {
        this.energy = energy;
        Always = always;
        light.Texture = LightTextures.Radial;
        light.TextureScale = radius / 64f;
        light.Color = color;
        light.Energy = 0f;
        AddChild(light);
        bulb.Texture = bulbTexture;
        bulb.LightMask = 2;
        AddChild(bulb);
    }

    /// <summary>Gets or sets whether the light burns by day as well, as underground.</summary>
    public bool Always { get; set; }

    /// <summary>Keeps the bulb bright against the scene tint and switches the light on in the dark.</summary>
    public void Apply(LightRig rig)
    {
        Color ambient = rig.Ambient;
        bulb.Modulate = new Color(Math.Min(7f, 1f / Math.Max(0.14f, ambient.R)), Math.Min(7f, 1f / Math.Max(0.14f, ambient.G)), Math.Min(7f, 1f / Math.Max(0.14f, ambient.B)));
        float dark = Always ? 1f : 1f - Math.Clamp(rig.Cycle.Daylight * 1.6f, 0f, 1f);
        light.Energy = energy * dark;
        light.Enabled = dark > 0.02f;
    }
}
