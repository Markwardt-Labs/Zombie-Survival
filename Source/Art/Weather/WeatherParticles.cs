namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of small sprite the weather draws over the picture.</summary>
public enum WeatherSprite
{
    /// <summary>A tumbling leaf, in three colors.</summary>
    Leaf,

    /// <summary>A scrap of paper blown along.</summary>
    Paper,

    /// <summary>A snow flake.</summary>
    Flake,

    /// <summary>A grain of blown dust.</summary>
    Mote,

    /// <summary>A fleck of ash drifting down.</summary>
    Ash,

    /// <summary>A faint wavering wisp of rising heat.</summary>
    Wisp,

    /// <summary>A long soft bank of fog.</summary>
    Bank,
}

/// <summary>One weather sprite: what it is, where it starts and how it moves. It lives in the world, in a field that repeats across the zone, and its place on screen is a pure function of the clock and the camera (<see cref="WeatherParticles.PositionAt"/>), so nothing is stored per frame and every peer sees the same air.</summary>
/// <param name="Sprite">The sprite kind.</param>
/// <param name="Variant">Which look of the kind (leaf color, paper, flake size or bank shape).</param>
/// <param name="Origin">The start inside the world field.</param>
/// <param name="Velocity">The drift in pixels a second.</param>
/// <param name="Phase">The phase of its sway.</param>
/// <param name="Sway">How far it wavers across its path, in pixels.</param>
/// <param name="Rate">How fast it wavers, in radians a second (never above about 1.6 turns a second).</param>
public readonly record struct ParticleSpec(WeatherSprite Sprite, int Variant, Vector2 Origin, Vector2 Velocity, float Phase, float Sway, float Rate);

/// <summary>How the falling water of a weather looks right now: how many streaks, how fast, how slanted and long, and whether it splashes or falls as hail pellets.</summary>
/// <param name="Count">The most streaks drawn.</param>
/// <param name="MinSpeed">The slowest fall, in pixels a second.</param>
/// <param name="MaxSpeed">The fastest fall.</param>
/// <param name="Slant">The sideways share of the fall.</param>
/// <param name="Length">The streak length scale.</param>
/// <param name="Alpha">The streak opacity.</param>
/// <param name="Splash">How many splashes show on the ground, from zero to one.</param>
/// <param name="Pellets">Whether the drops are short white hail pellets.</param>
/// <param name="Wash">The opacity of the dark wash over the picture.</param>
public readonly record struct RainStyle(int Count, float MinSpeed, float MaxSpeed, float Slant, float Length, float Alpha, float Splash, bool Pellets, float Wash)
{
    /// <summary>The most streaks any style draws, which sizes the arrays of the overlay.</summary>
    public static readonly int MostDrops = 260;

    private static readonly RainStyle drizzle = new(70, 190f, 260f, 0.1f, 0.7f, 0.36f, 0f, false, 0.08f);

    private static readonly RainStyle steady = new(150, 260f, 380f, 0.22f, 1f, 0.5f, 0.35f, false, 0.16f);

    private static readonly RainStyle downpour = new(MostDrops, 380f, 520f, 0.34f, 1.55f, 0.56f, 1f, false, 0.22f);

    private static readonly RainStyle hail = new(140, 430f, 560f, 0.05f, 1f, 0.8f, 0.6f, true, 0.1f);

    /// <summary>Returns the style of the rain of a weather. A storm swells between a drizzle and steady rain as its swell (zero to one) rises and falls; a thunderstorm is a downpour of long steep streaks with splashes; hail falls as short white pellets.</summary>
    public static RainStyle For(WorldEventKind kind, float swell)
        => kind switch
        {
            WorldEventKind.Thunderstorm => downpour,
            WorldEventKind.Hail => hail,
            _ => Lerp(drizzle, steady, Math.Clamp(swell, 0f, 1f)),
        };

    /// <summary>Returns how heavy a storm is at a time, from zero (drizzle) to one (steady rain): a slow wave with a period of 70 seconds that never changes faster than a quarter of the range a second.</summary>
    public static float Swell(float seconds)
        => 0.5f + (0.5f * MathF.Sin(seconds * MathF.Tau / 70f));

    private static RainStyle Lerp(RainStyle a, RainStyle b, float t)
        => new((int)MathF.Round(Mathf.Lerp(a.Count, b.Count, t)), Mathf.Lerp(a.MinSpeed, b.MinSpeed, t), Mathf.Lerp(a.MaxSpeed, b.MaxSpeed, t), Mathf.Lerp(a.Slant, b.Slant, t), Mathf.Lerp(a.Length, b.Length, t), Mathf.Lerp(a.Alpha, b.Alpha, t), Mathf.Lerp(a.Splash, b.Splash, t), false, Mathf.Lerp(a.Wash, b.Wash, t));
}

/// <summary>A whirl of dust crossing the world: where it stands, how strong it is and where each of its grains is. It stands in the world, repeating every <see cref="Span"/> pixels along the zone, so the camera passes it as it passes the ground.</summary>
public static class DustDevil
{
    /// <summary>The seconds from one dust devil to the next.</summary>
    public static readonly float Period = 26f;

    /// <summary>The seconds one dust devil lasts.</summary>
    public static readonly float Life = 17f;

    /// <summary>The grains of a dust devil.</summary>
    public static readonly int Grains = 22;

    /// <summary>Returns the strength of the dust devil at a time, from zero (none) to one: it fades in and out over its life.</summary>
    public static float Strength(float time)
    {
        float u = (time % Period) / Life;
        return u is < 0f or > 1f ? 0f : MathF.Sin(u * MathF.PI);
    }

    /// <summary>The distance in pixels after which the dust devils repeat along the zone, wider than the picture with room for the column, so at most one is on screen.</summary>
    public static readonly float Span = 800f;

    /// <summary>Returns where the foot of the dust devil is on screen for a camera whose top left is at <paramref name="view"/> in the zone: it crosses the world left to right or right to left (every other one) by its own motion and wanders a little in depth.</summary>
    public static Vector2 Foot(float time, Vector2 view)
    {
        int index = (int)(time / Period);
        float u = Math.Clamp((time % Period) / Life, 0f, 1f);
        float direction = index % 2 == 0 ? 1f : -1f;
        float x = (index * 397 % (int)Span) + (direction * Mathf.Lerp(-350f, 350f, u));
        float y = 262f + (((index * 37) % 5) * 12f) + (MathF.Sin(u * 5f) * 6f);
        return new Vector2(WeatherParticles.WrapInto(MathF.Round(x) - view.X, Span, 60f), MathF.Round(y) - view.Y);
    }

    /// <summary>Returns where one grain is on screen: it turns around the axis and rises with the column, which widens toward the top.</summary>
    public static Vector2 Grain(int index, float time, Vector2 view)
    {
        Vector2 foot = Foot(time, view);
        float h = (index + 0.5f) / Grains;
        float radius = 3f + (22f * h * h) + (index % 3);
        float angle = (time * (3.4f - (h * 1.6f))) + (index * 2.399f);
        return new Vector2(MathF.Round(foot.X + (MathF.Cos(angle) * radius) + (MathF.Sin(time * 0.9f) * h * 6f)), MathF.Round(foot.Y - (h * 74f) + (MathF.Sin(angle) * radius * 0.25f)));
    }
}

/// <summary>How far the falling rain has fallen and been blown by the weather so far. The drops of a storm speed up and slow down as it swells, so where a drop is comes from the whole history of the speed, which this keeps as four running sums; each drop adds its own share of the spread between the slowest and fastest fall.</summary>
/// <param name="Down">The distance the slowest drops have fallen.</param>
/// <param name="DownSpread">The extra distance the fastest drops have fallen over the slowest.</param>
/// <param name="Side">The distance the slowest drops have been blown to the left.</param>
/// <param name="SideSpread">The extra distance the fastest drops have been blown over the slowest.</param>
public readonly record struct RainFall(double Down, double DownSpread, double Side, double SideSpread)
{
    /// <summary>Returns the fall after a step of seconds in a style.</summary>
    public RainFall Advance(RainStyle style, float seconds)
    {
        double spread = style.MaxSpeed - style.MinSpeed;
        return new RainFall(Down + (style.MinSpeed * seconds), DownSpread + (spread * seconds), Side + (style.MinSpeed * style.Slant * seconds), SideSpread + (spread * style.Slant * seconds));
    }
}

/// <summary>The streaks of rain as a field in the world. Each drop has a place in a field that repeats across the zone and falls with the weather, so a walking camera passes the rain as it passes the ground, and the field wraps off screen so the density is the same everywhere.</summary>
public static class RainField
{
    /// <summary>The size of the world field the drops repeat in: the picture with room for the longest streak on every side.</summary>
    public static readonly Vector2 Field = new(700f, 400f);

    /// <summary>The width after which the splashes on the ground repeat.</summary>
    public static readonly float SplashSpan = 720f;

    private static readonly Vector2[] origins = new Vector2[RainStyle.MostDrops];

    private static readonly float[] shares = new float[RainStyle.MostDrops];

    static RainField()
    {
        SeededRandom random = new(77);
        for (int i = 0; i < RainStyle.MostDrops; i++)
        {
            origins[i] = new Vector2(random.Range(0f, Field.X), random.Range(0f, Field.Y));
            shares[i] = random.Float();
        }
    }

    /// <summary>Returns where a drop between the slowest (zero) and fastest (one) is on its fall: its share of the speed spread.</summary>
    public static float Share(int index)
        => shares[index];

    /// <summary>Returns the top of a drop on screen for a camera whose top left is at <paramref name="view"/> in the zone, from 30 pixels left of and above the picture.</summary>
    public static Vector2 PositionAt(int index, RainFall fall, Vector2 view)
    {
        float x = origins[index].X - (float)(fall.Side + (shares[index] * fall.SideSpread));
        float y = origins[index].Y + (float)(fall.Down + (shares[index] * fall.DownSpread));
        return new Vector2(WeatherParticles.WrapInto(x - view.X, Field.X, 30f), WeatherParticles.WrapInto(y - view.Y, Field.Y, 30f));
    }

    /// <summary>Returns where a splash spot is on screen at a cycle of its bounce: it stays on the ground at one place of the world for a cycle and hops to the next place with the next, and repeats across the zone.</summary>
    public static Vector2 SplashAt(int spot, int cycle, Vector2 view)
    {
        float x = ((spot * 97f) % 700f) + 10f + ((cycle * 53f) % 40f);
        float y = 214f + ((spot * 53f) % 130f);
        return new Vector2(MathF.Round(WeatherParticles.WrapInto(x - view.X, SplashSpan, 20f)), MathF.Round(WeatherParticles.WrapInto(y - view.Y, Field.Y, 20f)));
    }
}

/// <summary>The pure plan of the small things the weather blows through the world, which the picture looks at through the camera: leaves and paper in a windstorm, dust in a dust storm, ash under a smoke pall, snow in a cold snap, rising heat in a heatwave and banks of fog. Seeded streams of their own, so nothing else moves; the counts are small and fixed so drawing them is cheap.</summary>
public static class WeatherParticles
{
    /// <summary>The size of the world field the sprites repeat in: the 640 x 360 picture with room on every side, so they enter and leave off screen.</summary>
    public static readonly Vector2 Field = new(720f, 400f);

    private static readonly float bankField = 1120f;

    private static readonly float bankHeight = 480f;

    private static readonly Lock gate = new();

    private static readonly Dictionary<WorldEventKind, ParticleSpec[]> plans = [];

    /// <summary>Returns the sprites of a weather, empty for weather with none.</summary>
    public static IReadOnlyList<ParticleSpec> Of(WorldEventKind kind)
    {
        lock (gate)
        {
            if (!plans.TryGetValue(kind, out ParticleSpec[]? plan))
            {
                plan = Plan(kind);
                plans[kind] = plan;
            }

            return plan;
        }
    }

    /// <summary>Returns where a sprite is on screen at a time for a camera whose top left is at <paramref name="view"/> in the zone, in picture pixels. The sprite has a place in the world that repeats every <see cref="Field"/> (fog banks use a wider one) and moves by its own drift and sway, so a walking camera passes it exactly as it passes the ground: moving the view by some distance moves the sprite by the opposite distance. Of the repeats the one inside the picture and its margin (40 pixels left and right and 20 above and below the picture; banks more) is shown, so a sprite wraps off screen and the density never changes with the camera.</summary>
    public static Vector2 PositionAt(ParticleSpec spec, float time, Vector2 view)
    {
        // Banks of fog are wider than the picture's margin, so they wrap around a wider field and are wholly off screen when they jump.
        bool bank = spec.Sprite == WeatherSprite.Bank;
        float x = spec.Origin.X + (spec.Velocity.X * time);
        float y = spec.Origin.Y + (spec.Velocity.Y * time);
        float wave = MathF.Sin((time * spec.Rate) + spec.Phase) * spec.Sway;
        if (MathF.Abs(spec.Velocity.X) >= MathF.Abs(spec.Velocity.Y))
        {
            y += wave;
        }
        else
        {
            x += wave;
        }

        // The world place is rounded before the camera is taken off, so a whole pixel walk is a whole pixel shift.
        return new Vector2(WrapInto(MathF.Round(x) - view.X, bank ? bankField : Field.X, bank ? 240f : 40f), WrapInto(MathF.Round(y) - view.Y, bank ? bankHeight : Field.Y, bank ? 60f : 20f));
    }

    /// <summary>Returns a value wrapped into the range from minus <paramref name="margin"/> up to <paramref name="size"/> minus the margin.</summary>
    public static float WrapInto(float value, float size, float margin)
        => Wrap(value + margin, size) - margin;

    /// <summary>Returns how many frames a sprite kind cycles through, which a leaf or paper scrap shows as it tumbles (at most six changes a second).</summary>
    public static int Frames(WeatherSprite sprite)
        => sprite is WeatherSprite.Leaf or WeatherSprite.Paper ? 2 : 1;

    private static float Wrap(float value, float size)
        => ((value % size) + size) % size;

    private static ParticleSpec[] Plan(WorldEventKind kind)
    {
        SeededRandom random = SeededRandom.From(8801, (int)kind);
        List<ParticleSpec> list = [];
        switch (kind)
        {
            case WorldEventKind.Windstorm:
                for (int i = 0; i < 22; i++)
                {
                    bool leaf = i < 16;
                    list.Add(new ParticleSpec(leaf ? WeatherSprite.Leaf : WeatherSprite.Paper, leaf ? i % 3 : i % 2, Spot(random), new Vector2(random.Range(130f, 230f), random.Range(-10f, 22f)), random.Range(0f, 6.28f), random.Range(4f, 14f), random.Range(1.2f, 3.2f)));
                }

                break;
            case WorldEventKind.DustStorm:
                for (int i = 0; i < 44; i++)
                {
                    list.Add(new ParticleSpec(WeatherSprite.Mote, i % 2, Spot(random), new Vector2(random.Range(190f, 330f), random.Range(-6f, 14f)), random.Range(0f, 6.28f), random.Range(1f, 4f), random.Range(1f, 3f)));
                }

                break;
            case WorldEventKind.SmokePall:
                for (int i = 0; i < 26; i++)
                {
                    list.Add(new ParticleSpec(WeatherSprite.Ash, i % 2, Spot(random), new Vector2(random.Range(-4f, 10f), random.Range(8f, 22f)), random.Range(0f, 6.28f), random.Range(3f, 9f), random.Range(0.6f, 1.6f)));
                }

                break;
            case WorldEventKind.ColdSnap:
                for (int i = 0; i < 38; i++)
                {
                    list.Add(new ParticleSpec(WeatherSprite.Flake, i % 3 == 0 ? 1 : 0, Spot(random), new Vector2(random.Range(-8f, 6f), random.Range(22f, 52f)), random.Range(0f, 6.28f), random.Range(3f, 9f), random.Range(0.8f, 1.8f)));
                }

                break;
            case WorldEventKind.Heatwave:
                for (int i = 0; i < 12; i++)
                {
                    list.Add(new ParticleSpec(WeatherSprite.Wisp, i % 3, new Vector2(random.Range(0f, Field.X), random.Range(170f, 400f)), new Vector2(random.Range(-3f, 3f), -random.Range(5f, 12f)), random.Range(0f, 6.28f), random.Range(2f, 5f), random.Range(0.6f, 1.3f)));
                }

                break;
            case WorldEventKind.Fog:
                for (int i = 0; i < 6; i++)
                {
                    list.Add(new ParticleSpec(WeatherSprite.Bank, i % 2, new Vector2(i * 130f, 150f + ((i * 41f) % 150f)), new Vector2(3f + ((i % 3) * 2.5f), 0f), random.Range(0f, 6.28f), random.Range(2f, 6f), random.Range(0.1f, 0.3f)));
                }

                break;
        }

        return [.. list];
    }

    private static Vector2 Spot(SeededRandom random)
        => new(random.Range(0f, Field.X), random.Range(0f, Field.Y));
}
