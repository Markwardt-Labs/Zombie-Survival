namespace Markwardt.ZombieSurvival;

/// <summary>What the ground holds of what has happened: how wet, snowed over and strewn by the weather the streets are, the blood stains and the footprints. It is kept with the save and sent to a joining player. Saves without it load with clean, dry ground.</summary>
public sealed record GroundData
{
    /// <summary>Gets how wet the streets are, from zero to one.</summary>
    public float Wet { get; init; }

    /// <summary>Gets how much snow lies on the streets, from zero to one.</summary>
    public float Snow { get; init; }

    /// <summary>Gets how much of each <see cref="WeatherMark"/> lies on the streets, in the order of the kinds.</summary>
    public List<float> Marks { get; init; } = [];

    /// <summary>Gets the blood stains still showing, oldest first.</summary>
    public List<StainSave> Stains { get; init; } = [];

    /// <summary>Gets the footprints and tyre tracks still showing.</summary>
    public List<PrintSave> Prints { get; init; } = [];

    /// <summary>Gets the spilled packs of those who died, still lying.</summary>
    public List<LostPackSave> LostPacks { get; init; } = [];
}

/// <summary>One spilled pack as it is kept in a save.</summary>
public sealed record LostPackSave
{
    /// <summary>Gets the zone it lies in.</summary>
    public int Zone { get; init; }

    /// <summary>Gets its x.</summary>
    public float X { get; init; }

    /// <summary>Gets its y.</summary>
    public float Y { get; init; }

    /// <summary>Gets the <see cref="LostKinds"/> bits of what lies there.</summary>
    public int Kinds { get; init; }

    /// <summary>Gets which look it has.</summary>
    public int Look { get; init; }

    /// <summary>Gets the seconds it has lain.</summary>
    public float Age { get; init; }
}

/// <summary>The stains of one blow as they are kept in a save.</summary>
public sealed record StainSave
{
    /// <summary>Gets the zone they lie in.</summary>
    public int Zone { get; init; }

    /// <summary>Gets the x of the wound they fell from.</summary>
    public float X { get; init; }

    /// <summary>Gets the y of the wound they fell from.</summary>
    public float Y { get; init; }

    /// <summary>Gets the seconds the stains have lain.</summary>
    public float Age { get; init; }

    /// <summary>Gets the drops as triples of x and y from the wound and size.</summary>
    public List<int> Drops { get; init; } = [];
}

/// <summary>One footprint or length of tyre track as it is kept in a save.</summary>
public sealed record PrintSave
{
    /// <summary>Gets the zone it lies in.</summary>
    public int Zone { get; init; }

    /// <summary>Gets its x.</summary>
    public float X { get; init; }

    /// <summary>Gets its y.</summary>
    public float Y { get; init; }

    /// <summary>Gets whether it points right.</summary>
    public bool Right { get; init; }

    /// <summary>Gets the number of the <see cref="PrintSurface"/>.</summary>
    public int Surface { get; init; }

    /// <summary>Gets the steps of blood that were left on the boots.</summary>
    public int Blood { get; init; }

    /// <summary>Gets the seconds it has lain.</summary>
    public float Age { get; init; }

    /// <summary>Gets whether it is a tyre track.</summary>
    public bool Tire { get; init; }
}

/// <summary>One body as it is kept in a save. Its pool, what fell from it and the way it fell all follow from its id.</summary>
public sealed record CorpseSave
{
    /// <summary>Gets whether it is a hostile survivor rather than a zombie.</summary>
    public bool Hostile { get; init; }

    /// <summary>Gets the id of the zombie or hostile.</summary>
    public int Id { get; init; }

    /// <summary>Gets the number of the <see cref="ZombieKind"/> or <see cref="HostileKind"/>.</summary>
    public int Kind { get; init; }

    /// <summary>Gets the picture variant, which holds the outfit.</summary>
    public int Variant { get; init; }

    /// <summary>Gets the zone it lies in.</summary>
    public int Zone { get; init; }

    /// <summary>Gets its x.</summary>
    public float X { get; init; }

    /// <summary>Gets its y.</summary>
    public float Y { get; init; }

    /// <summary>Gets whether it faced right as it fell.</summary>
    public bool Right { get; init; }

    /// <summary>Gets whether it burned.</summary>
    public bool Charred { get; init; }

    /// <summary>Gets the seconds it has lain.</summary>
    public float Age { get; init; }
}
