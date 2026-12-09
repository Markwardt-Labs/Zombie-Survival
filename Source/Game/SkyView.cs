namespace Markwardt.ZombieSurvival;

/// <summary>The sky behind a street or the manor yard, blended between painted skies by the time of day and not affected by the scene lighting. Its layers scroll at different speeds: stars, sun and moon stay on the screen, clouds drift very slightly and the distant skyline slides faster the nearer its rank.</summary>
public sealed partial class SkyView : Node2D
{
    private readonly List<SkyBand> bands = [];

    private readonly District district;

    private readonly SkyBirds birds;

    private readonly Sprite2D bolt = new() { Centered = false, Visible = false, ZIndex = 1 };

    private readonly Sprite2D rainbow = new() { Centered = false, Visible = false };

    private readonly Sprite2D brightMoon = new() { Visible = false, Position = new Vector2(188f, 42f) };

    private readonly Sprite2D moon = new() { Centered = false, Visible = false, Offset = new Vector2(-34f, -34f), Position = new Vector2(188f, 42f) };

    private static readonly Dictionary<int, Texture2D> moonTextures = [];

    private static Texture2D? brightMoonTexture;

    private static readonly Dictionary<int, Texture2D> boltTextures = [];

    private static Texture2D? rainbowTexture;

    public SkyView(float width, District district = District.Downtown)
    {
        this.district = district;
        ZIndex = -3;
        Add(new SkyBand(width, ParallaxFactors.Backdrop, layers => layers.Backdrop));
        AddChild(moon);
        AddChild(brightMoon);
        Add(new SkyBand(width, ParallaxFactors.Clouds, layers => layers.Clouds));
        Add(new SkyBand(width, ParallaxFactors.Horizon, layers => layers.Horizon));
        for (int i = 0; i < ParallaxFactors.Skyline.Length; i++)
        {
            int rank = i;
            Add(new SkyBand(width, ParallaxFactors.Skyline[i], layers => layers.Skyline[rank]));
        }

        AddChild(rainbow);
        AddChild(bolt);
        birds = new SkyBirds(district);
        AddChild(birds);
        ArtLibrary.PrepareSkies(district);
    }

    /// <summary>Shows the sky of a time of day (the sky stays hidden until its background paint is done, so a district entered cold never stalls a frame); the ambient color is divided out so the scene tint does not dim the sky, and the weather (<see cref="LightRig.SkyWeather"/>) is applied on top so a storm or fog greys it.</summary>
    public void Apply(DayCycle cycle, Color ambient, Color weather)
    {
        (SkyPhase a, SkyPhase b, float t) = cycle.Sky;
        if (!ArtLibrary.SkiesReady(district))
        {
            Visible = false;
            return;
        }

        Visible = true;
        SkyLayers[] skies = ArtLibrary.Skies(district);
        foreach (SkyBand band in bands)
        {
            band.Show(skies[(int)a], skies[(int)b], t);
        }

        float daylight = (SkyDetail.BirdLight(a) * (1f - t)) + (SkyDetail.BirdLight(b) * t);
        float fair = Math.Clamp((((weather.R + weather.G + weather.B) / 3f) - 0.55f) / 0.35f, 0f, 1f);
        birds.Apply(daylight, fair);
        Modulate = new Color(weather.R / Math.Max(0.05f, ambient.R), weather.G / Math.Max(0.05f, ambient.G), weather.B / Math.Max(0.05f, ambient.B));
    }

    /// <summary>Shows the lightning bolt for the strength of the flash and the rainbow after rain. Both stay fixed on the screen like the sun. The bolt is one steady picture for the length of the flash (which comes at most every few seconds), and with reduced flashing it is drawn at a quarter of its strength.</summary>
    public void ApplyEffects(float flash, int variant, float place, float rainbowStrength, bool reduce)
    {
        bolt.Visible = flash > 0.01f;
        if (bolt.Visible)
        {
            int shape = ((variant % SkyBoltArt.Variants) + SkyBoltArt.Variants) % SkyBoltArt.Variants;
            if (!boltTextures.TryGetValue(shape, out Texture2D? texture))
            {
                texture = ImageTexture.CreateFromImage(SkyBoltArt.Bolt(shape));
                boltTextures[shape] = texture;
            }

            bolt.Texture = texture;
            bolt.Position = new Vector2(MathF.Round(-320f + (place * 560f)), 0f);
            bolt.Modulate = new Color(1f, 1f, 1f, Math.Clamp(flash, 0f, 1f) * (reduce ? Accessibility.ReducedLightning : 1f));
        }

        rainbow.Visible = rainbowStrength > 0.01f;
        if (rainbow.Visible)
        {
            rainbowTexture ??= ImageTexture.CreateFromImage(SkyBoltArt.Rainbow());
            rainbow.Texture = rainbowTexture;
            rainbow.Position = new Vector2(-180f, 36f);
            rainbow.Modulate = new Color(1f, 1f, 1f, Math.Clamp(rainbowStrength, 0f, 1f) * 0.32f);
        }
    }

    /// <summary>Shows the large full moon of a bright moon night over the ordinary moon of the backdrop, fading in with the night sky and out toward dawn. It stays on the screen like the backdrop and is drawn under the clouds and the skyline.</summary>
    public void ApplyMoon(float strength, DayCycle cycle, int phase = 0)
    {
        (SkyPhase a, SkyPhase b, float t) = cycle.Sky;
        float night = (a == SkyPhase.Night ? 1f - t : 0f) + (b == SkyPhase.Night ? t : 0f);
        moon.Visible = night > 0.01f;
        if (moon.Visible)
        {
            if (!moonTextures.TryGetValue(phase, out Texture2D? picture))
            {
                picture = ImageTexture.CreateFromImage(GroundSky.MoonImage(phase));
                moonTextures[phase] = picture;
            }

            moon.Texture = picture;
            moon.Modulate = new Color(1f, 1f, 1f, Math.Clamp(night, 0f, 1f));
        }

        float alpha = Math.Clamp(strength, 0f, 1f) * Math.Clamp(night, 0f, 1f);
        brightMoon.Visible = alpha > 0.01f;
        if (brightMoon.Visible)
        {
            brightMoonTexture ??= ImageTexture.CreateFromImage(SkyMoonArt.Paint());
            brightMoon.Texture = brightMoonTexture;
            brightMoon.Modulate = new Color(1f, 1f, 1f, alpha);
        }
    }

    /// <summary>Scrolls every layer for the camera's centre x.</summary>
    public void Follow(float cameraX)
    {
        brightMoon.Position = new Vector2(MathF.Round(cameraX) + 188f, 42f);
        moon.Position = brightMoon.Position;
        foreach (SkyBand band in bands)
        {
            band.Follow(cameraX);
        }

        birds.Follow(cameraX);
    }

    private void Add(SkyBand band)
    {
        bands.Add(band);
        AddChild(band);
    }
}
