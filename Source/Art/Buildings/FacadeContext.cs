namespace Markwardt.ZombieSurvival;

/// <summary>The working state shared by every part while one facade is painted.</summary>
internal sealed class FacadeContext
{
    public FacadeContext(FacadeSpec spec, int width, int height)
    {
        Kind = spec.Kind;
        Seed = spec.Seed;
        Ruin = Math.Clamp(spec.Ruin, 0, 3);
        W = width;
        H = height;
        C = new FacadeCanvas(width, height);
        Rng = new RandomNumberGenerator { Seed = (ulong)(((long)spec.Seed * 7919L) + ((int)spec.Kind * 104729L) + 12345L) };
        Rng.Randi();
        Damage = new RandomNumberGenerator { Seed = (ulong)(((long)spec.Seed * 104729L) + ((int)spec.Kind * 7919L) + 99L) };
        Ink = new Color(0.14f, 0.1f, 0.15f);
        // No power: windows are never lit. The roll is kept so later random draws stay stable.
        Rng.Randf();
        LitChance = 0f;
        Name = FacadePainter.BusinessName(spec.Kind, spec.Seed);
        DoorW = 28;
    }

    public BuildingKind Kind { get; }

    public int Seed { get; }

    public int Ruin { get; }

    public int W { get; }

    public int H { get; }

    public FacadeCanvas C { get; }

    public RandomNumberGenerator Rng { get; }

    public RandomNumberGenerator Damage { get; }

    public Color Ink { get; }

    public float LitChance { get; }

    public string Name { get; }

    public int DoorX { get; set; }

    public int DoorW { get; set; }

    public int SignY { get; set; }

    /// <summary>Gets the rectangles taken by windows, doors and signs, which overlays avoid.</summary>
    public List<Rect2I> Used { get; } = [];

    public int Ground => H - 1;

    /// <summary>Resets the design stream after a part whose random use depends on the ruin level, so layout never depends on ruin.</summary>
    public void EndPart(ulong state)
    {
        Rng.State = state;
        Rng.Randi();
    }

    public bool Chance(float probability)
        => Rng.Randf() < probability;

    /// <summary>Returns true with a probability that grows with the ruin level.</summary>
    public bool Ruined(float perLevel)
        => Damage.Randf() < perLevel * Ruin;

    public int Int(int min, int maxExclusive)
        => maxExclusive <= min ? min : (int)(Rng.Randi() % (uint)(maxExclusive - min)) + min;

    public float Float(float min, float max)
        => min + (Rng.Randf() * (max - min));

    public T Pick<T>(params T[] options)
        => options[(int)(Rng.Randi() % (uint)options.Length)];

    public void Use(int x, int y, int width, int height)
        => Used.Add(new Rect2I(x, y, width, height));

    public bool IsFree(int x, int y, int width, int height)
    {
        Rect2I box = new(x - 1, y - 1, width + 2, height + 2);
        foreach (Rect2I used in Used)
        {
            if (used.Intersects(box))
            {
                return false;
            }
        }

        return true;
    }
}
