namespace Markwardt.ZombieSurvival;

/// <summary>The scene's ambient light and clock: tints the whole world by the time of day outdoors and keeps buildings dark indoors.</summary>
public sealed partial class LightRig : Node2D
{
    private readonly CanvasModulate modulate = new();

    private int moonPhase;

    private Color weatherTint = Colors.White;

    private float weatherGloom;

    public LightRig()
    {
        AddToGroup(GroupName);
        AddChild(modulate);
        modulate.Color = Cycle.Ambient;
    }

    /// <summary>The group of the light rig, so a floating sign can undo the ambient tint.</summary>
    public static readonly string GroupName = "light_rig";

    /// <summary>Gets the clock of the city.</summary>
    public DayCycle Cycle { get; } = new();

    /// <summary>Gets or sets whether interiors are lit as brightly as day outdoors, so automated runs can inspect their painting.</summary>
    public bool DebugBrightInteriors { get; set; }

    /// <summary>Gets or sets whether the clock stands still, so a long automated tour keeps the hour it set.</summary>
    public bool DebugFreezeClock { get; set; }

    /// <summary>Gets the share of outdoor light the weather leaves, as a color; the sky multiplies by it because the scene ambient is divided out of it.</summary>
    public Color SkyWeather => new(weatherTint.R * (1f - weatherGloom), weatherTint.G * (1f - weatherGloom), weatherTint.B * (1f - weatherGloom));

    /// <summary>Gets how strong the lightning bolt in the sky is, from zero (none) to one.</summary>
    public float Bolt { get; private set; }

    /// <summary>Gets which bolt shape is shown.</summary>
    public int BoltVariant { get; private set; }

    /// <summary>Gets where across the sky the bolt strikes, from zero to one.</summary>
    public float BoltPlace { get; private set; }

    /// <summary>Gets how visible the rainbow is, from zero (none) to one.</summary>
    public float Rainbow { get; private set; }

    /// <summary>Gets how strongly the large bright moon shows in the night sky, from zero (none) to one.</summary>
    public float Moon { get; private set; }

    /// <summary>Gets the phase of the moon in the night sky, from the day number (see DayCycle.MoonlightOfPhase).</summary>
    public int MoonPhase
    {
        get => moonPhase;
        set
        {
            moonPhase = value;
            Cycle.Moonlight = DayCycle.MoonlightOfPhase(value);
        }
    }

    /// <summary>Sets how strongly the large bright moon shows.</summary>
    public void SetMoon(float strength)
        => Moon = strength;

    /// <summary>Sets the lightning bolt and the rainbow of the sky.</summary>
    public void SetSkyEffects(float bolt, int variant, float place, float rainbow)
    {
        Bolt = bolt;
        BoltVariant = variant;
        BoltPlace = place;
        Rainbow = rainbow;
    }

    /// <summary>Gets the ambient tint now applied to the world.</summary>
    public Color Ambient => modulate.Color;

    /// <summary>Advances the clock and eases the ambient tint toward the outdoor or indoor value; a boost lifts the indoor value toward warm lamp light and open ground catches the moon.</summary>
    public void Update(float dt, bool indoors, bool snap, float interiorBoost = 0f, bool underground = false, bool openGround = false)
    {
        if (!DebugFreezeClock)
        {
            Cycle.Advance(dt);
        }

        Color target = underground ? DayCycle.UndergroundAmbient : indoors ? (DebugBrightInteriors ? Cycle.Ambient : DayCycle.InteriorAmbientAt(Cycle.Hour).Lerp(new Color(0.9f, 0.84f, 0.66f), interiorBoost)) : Cycle.Ambient;
        if (!underground && (weatherGloom > 0f || weatherTint != Colors.White))
        {
            float keep = 1f - (weatherGloom * (indoors ? 0.5f : 1f));
            target = new Color(target.R * weatherTint.R * keep, target.G * weatherTint.G * keep, target.B * weatherTint.B * keep, target.A);
        }

        // The big moon of a bright moon night washes the open street silver blue, since the buildings often hide the moon itself.
        if (!underground && !indoors && Moon > 0f)
        {
            target = target.Lerp(DayCycle.BrightMoonAmbient, Moon * DayCycle.MoonWeight(Cycle.Hour));
        }

        // No front or lamp stands over the manor lawn, so the moon is what shows it.
        if (!underground && !indoors && openGround)
        {
            target = DayCycle.OpenGroundAmbient(target, Cycle.Hour, Cycle.Moonlight, weatherGloom);
        }

        modulate.Color = snap ? target : modulate.Color.Lerp(target, Math.Min(1f, dt * 5f));
        FigureLift.Update(modulate.Color, indoors && !underground);
    }

    public override void _ExitTree()
    {
        FigureLift.Reset();
        AudioBuses.SetEcho(0f, 0f);
    }

    /// <summary>Sets the tint and the share of light a world event's weather takes away.</summary>
    public void SetWeather(Color tint, float gloom)
    {
        weatherTint = tint;
        weatherGloom = gloom;
    }
}
