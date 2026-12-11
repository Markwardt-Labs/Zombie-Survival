namespace Markwardt.ZombieSurvival;

/// <summary>
/// A light burning inside a building: the flame, screen, shade or tube that shows it (drawn at full brightness against the dark) and the pool of light it throws. Its origin is the top left of the furniture it belongs to, or the floor under a fixture of its own.
/// It dims by day, goes out with the power when it is electric, and wavers slowly the way its kind does; nothing changes faster than three times a second, and with reduced flashing it burns steadily.
/// </summary>
public sealed partial class RoomLamp : Node2D
{
    private static readonly Color[] neonColors = [new(1f, 0.35f, 0.62f), new(0.35f, 0.85f, 1f), new(1f, 0.72f, 0.28f), new(0.55f, 1f, 0.5f)];

    private readonly PointLight2D light = new();

    private readonly List<Sprite2D> glows = [];

    private readonly int seed;

    private readonly float energy;

    public RoomLamp(RoomLightKind kind, int seed, bool medical = false, float reach = 1f)
    {
        Kind = kind;
        this.seed = seed;
        (Color color, float radius, float strength) = kind switch
        {
            RoomLightKind.Candle => (new Color(1f, 0.66f, 0.34f), 84f, 0.85f),
            RoomLightKind.Lantern => (new Color(1f, 0.72f, 0.42f), 100f, 0.9f),
            RoomLightKind.Lamp => (new Color(1f, 0.83f, 0.58f), 112f, 0.95f),
            RoomLightKind.Tube => (medical ? new Color(0.76f, 1f, 0.9f) : new Color(0.8f, 0.9f, 1f), 140f, 0.8f),
            RoomLightKind.Screen => (new Color(0.42f, 0.95f, 0.62f), 62f, 0.75f),
            RoomLightKind.Television => (new Color(0.5f, 0.66f, 1f), 92f, 0.85f),
            RoomLightKind.Neon => (NeonColor(seed), 86f, 0.8f),
            _ => (new Color(1f, 0.24f, 0.18f), 90f, 0.85f),
        };
        energy = strength;
        light.Texture = LightTextures.Radial;
        light.TextureScale = radius * reach / 64f;
        light.Color = color;
        light.Energy = 0f;
        AddChild(light);
    }

    /// <summary>Gets what burns.</summary>
    public RoomLightKind Kind { get; }

    /// <summary>Gets how strongly it burned when last updated, from zero to one, for automated runs.</summary>
    public float Strength { get; private set; }

    /// <summary>Returns the colour of the neon tubes of a seed.</summary>
    public static Color NeonColor(int seed)
        => neonColors[Math.Abs(seed % neonColors.Length)];

    /// <summary>Gets the point the light comes from, in the world.</summary>
    public Vector2 SourcePoint => light.GlobalPosition;

    /// <summary>Gets the seed of its colour and flicker.</summary>
    public int Seed => seed;

    /// <summary>Colours the light like the thing it comes from.</summary>
    public void Tint(Color color)
        => light.Color = color;

    /// <summary>Adds a picture that always shows, lit or not, with its top left at a point.</summary>
    public void AddBody(Texture2D texture, Vector2 at)
        => AddChild(new Sprite2D { Texture = texture, Centered = false, Position = at });

    /// <summary>Adds a bright part with its top left at a point.</summary>
    public void AddGlow(Texture2D texture, Vector2 at, bool flip = false)
    {
        Sprite2D sprite = new() { Texture = texture, Centered = false, Position = at, FlipH = flip, LightMask = 2, Visible = false };
        AddChild(sprite);
        glows.Add(sprite);
    }

    /// <summary>Puts the pool of light around a point.</summary>
    public void SetSource(Vector2 at)
        => light.Position = at;

    /// <summary>Returns how strongly a light of a kind burns at a time, from zero to one.</summary>
    public static float Level(RoomLightKind kind, float time, int seed, bool reduceFlashing)
        => kind switch
        {
            RoomLightKind.Candle => reduceFlashing ? 0.85f : WindowLights.Level(WindowLightKind.Candle, time, seed),
            RoomLightKind.Lantern => reduceFlashing ? 0.9f : 0.9f + (0.07f * MathF.Sin((time * 3.1f) + seed)),
            RoomLightKind.Tube => reduceFlashing || seed % 3 != 0 ? 1f : LampPlan.Level(LampKind.Failing, time, seed),
            RoomLightKind.Television => reduceFlashing ? 0.7f : WindowLights.Level(WindowLightKind.Tv, time, seed),
            RoomLightKind.Neon => reduceFlashing ? 0.9f : 0.92f + (0.08f * MathF.Sin((time * 1.7f) + seed)),
            RoomLightKind.Emergency => NightLights.EmergencyLevel(time, seed, reduceFlashing),
            _ => 1f,
        };

    /// <summary>Sets the strength for the time of day (dim by day), whether the power is on, the clock and the colour that cancels the scene ambient.</summary>
    public void Apply(float daylight, bool power, float time, bool reduceFlashing, Color counter)
    {
        bool on = power || !RoomLights.Electric(Kind);
        Strength = on ? Level(Kind, time, seed, reduceFlashing) * (1f - (0.6f * Math.Clamp(daylight, 0f, 1f))) : 0f;
        light.Energy = Strength * energy;
        light.Visible = Strength > 0.01f;
        foreach (Sprite2D glow in glows)
        {
            glow.Visible = on;
            if (on)
            {
                float level = Level(Kind, time, seed, reduceFlashing);
                glow.Modulate = new Color(counter.R, counter.G, counter.B, 0.45f + (0.55f * level));
            }
        }
    }
}
