namespace Markwardt.ZombieSurvival;

/// <summary>The sky behind a street or the manor yard, blended between painted skies by the time of day and not affected by the scene lighting. Its layers scroll at different speeds: stars, sun and moon stay on the screen, clouds drift very slightly and the distant skyline slides faster the nearer its rank.</summary>
public sealed partial class SkyView : Node2D
{
    private readonly List<SkyBand> bands = [];

    private readonly District district;

    private readonly SkyBirds birds;

    private readonly SkyLandmarks landmarks;

    private readonly SkyHappeningView passing = new();

    private float daylightNow = 1f;

    private float fairNow = 1f;

    private readonly Sprite2D bolt = new() { Centered = false, Visible = false, ZIndex = 1 };

    private readonly Sprite2D rainbow = new() { Centered = false, Visible = false };

    private readonly Sprite2D brightMoon = new() { Visible = false, Position = new Vector2(188f, 42f) };

    private readonly Sprite2D moon = new() { Centered = false, Visible = false, Offset = new Vector2(-34f, -34f), Position = new Vector2(188f, 42f) };

    private readonly Sprite2D horizonGlow = new() { Centered = false, Visible = false, Offset = new Vector2(-960f, 0f), Scale = new Vector2(1920f, 1f), LightMask = 2, Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add } };

    private static Texture2D? horizonGlowTexture;

    private static readonly Dictionary<int, Texture2D> moonTextures = [];

    private static Texture2D? brightMoonTexture;

    private static readonly Dictionary<int, Texture2D> boltTextures = [];

    private static Texture2D? rainbowTexture;

    public SkyView(float width, District district)
    {
        this.district = district;
        ZIndex = -3;
        Add(new SkyBand(width, ParallaxFactors.Backdrop, layers => layers.Backdrop));
        AddChild(horizonGlow);
        AddChild(moon);
        AddChild(brightMoon);
        Add(new SkyBand(width, ParallaxFactors.Clouds, layers => layers.Clouds));
        Add(new SkyBand(width, ParallaxFactors.Horizon, layers => layers.Horizon));

        // The far shapes of the district stand over the middle rank and behind the nearest.
        landmarks = new SkyLandmarks(width, district, ParallaxFactors.Skyline[1]);
        for (int i = 0; i < ParallaxFactors.Skyline.Length; i++)
        {
            int rank = i;
            Add(new SkyBand(width, ParallaxFactors.Skyline[i], layers => layers.Skyline[rank]));
            if (i == 1)
            {
                AddChild(landmarks);
            }
        }

        AddChild(rainbow);
        AddChild(bolt);
        birds = new SkyBirds(district);
        AddChild(birds);
        AddChild(passing);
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

        landmarks.Tint(a, b, t);

        float daylight = (SkyDetail.BirdLight(a) * (1f - t)) + (SkyDetail.BirdLight(b) * t);
        float fair = Math.Clamp((((weather.R + weather.G + weather.B) / 3f) - 0.55f) / 0.35f, 0f, 1f);
        birds.Apply(daylight, fair);
        daylightNow = cycle.Daylight;
        fairNow = fair;
        Color glow = DayCycle.HorizonGlowAt(cycle.Hour);
        horizonGlow.Visible = glow.A > 0.01f;
        if (horizonGlow.Visible)
        {
            horizonGlowTexture ??= ImageTexture.CreateFromImage(HorizonGlowImage());
            horizonGlow.Texture = horizonGlowTexture;
            horizonGlow.Modulate = new Color(glow.R, glow.G, glow.B, glow.A * fair);
        }

        Modulate = new Color(weather.R / Math.Max(0.05f, ambient.R), weather.G / Math.Max(0.05f, ambient.G), weather.B / Math.Max(0.05f, ambient.B));
    }

    /// <summary>Draws the birds and what passes through the sky in front of towers added after this sky, for a roof, whose skyline is lifted until it fills the whole strip of sky.</summary>
    public void RaiseFliers()
    {
        birds.ZIndex = 1;
        passing.ZIndex = 1;
    }

    /// <summary>Gets the searchlight of what passes, or null when none shines.</summary>
    public SkyBeam? Searchlight => Visible ? passing.Beam : null;

    /// <summary>Leaves the searchlight beam to the view that owns this sky.</summary>
    public void TakeSearchlight()
        => passing.BeamTaken = true;

    /// <summary>Gets what is passing through this sky, or null when it is empty.</summary>
    public SkyHappeningKind? Passing => passing.Shown;

    /// <summary>Gets the fireflies out now, or null. They fly among the greenery of the view and not in the sky.</summary>
    public SkyHappening? Fireflies => passing.Shown == SkyHappeningKind.Fireflies ? passing.Happening : null;

    /// <summary>Shows what is in the sky of the district at a day and an hour (<see cref="SkyHappenings"/>), in the light and weather of the last <see cref="Apply"/>.</summary>
    public void ApplyHappening(int worldSeed, int day, float hour)
        => passing.Show(Visible ? SkyHappenings.At(worldSeed, day, hour, district) : null, daylightNow, fairNow);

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
        horizonGlow.Position = new Vector2(MathF.Round(cameraX), 0f);
        brightMoon.Position = new Vector2(MathF.Round(cameraX) + 188f, 42f);
        moon.Position = brightMoon.Position;
        foreach (SkyBand band in bands)
        {
            band.Follow(cameraX);
        }

        landmarks.Follow(cameraX);

        birds.Follow(cameraX);
        passing.Follow(cameraX);
    }

    // A one pixel wide ramp that is clear at the top and brightest low over the rooftops, stretched over the sky; no rows are banded because the ramp is smooth.
    private static Image HorizonGlowImage()
    {
        int h = 140;
        Image image = Image.CreateEmpty(1, h, false, Image.Format.Rgba8);
        for (int y = 0; y < h; y++)
        {
            float t = Math.Clamp((y - 20f) / 90f, 0f, 1f);
            image.SetPixel(0, y, new Color(1f, 1f, 1f, t * t * (3f - (2f * t))));
        }

        return image;
    }

    private void Add(SkyBand band)
    {
        bands.Add(band);
        AddChild(band);
    }
}
