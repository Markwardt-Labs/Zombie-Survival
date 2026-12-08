namespace Markwardt.ZombieSurvival;

/// <summary>One building of the city: where it stands, what it is and how infested it is.</summary>
public sealed class BuildingInfo
{
    public required int Id { get; init; }

    public required BuildingType Type { get; init; }

    public required int Seed { get; init; }

    public required int Width { get; init; }

    /// <summary>Gets the width of the wall itself, which is what touches the neighbouring building or alley, without the empty sides of the facade image.</summary>
    public int WallWidth => Width - (2 * BuildingSizes.Inset(Type));

    public required int Ruin { get; init; }

    public required float CenterX { get; init; }

    public required Infestation Infestation { get; init; }

    /// <summary>Gets the zone id of the street the building stands on.</summary>
    public required int Street { get; init; }

    /// <summary>Gets or sets the x of the front door in the street.</summary>
    public float DoorX { get; set; }

    public int DoorWidth { get; set; } = 28;

    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets a name the facade sign shows instead of a made up business name, used by the planned districts.</summary>
    public string? CustomName { get; set; }

    /// <summary>Gets or sets the district of the street, whose words the made up sign name uses, or null for the general ones.</summary>
    public District? District { get; set; }

    /// <summary>Gets or sets a number shared by the buildings of a street that sets where their names start in the word lists.</summary>
    public int NameRotation { get; set; }

    /// <summary>Gets or sets how many buildings of the same kind stand before this one on its street, so neighbours of a kind get different names, or minus one for a name from the seed alone.</summary>
    public int NameSlot { get; set; } = -1;

    public int Height { get; set; } = 150;

    /// <summary>Gets or sets the measured roof line of the facade picture, set when the facade is painted, which roof loops and perching birds stand on. Null before that.</summary>
    public RoofLine? RoofProfile { get; set; }

    /// <summary>Gets the x in the street of the left edge of the facade picture.</summary>
    public float PictureLeft => CenterX - ((RoofProfile?.Width ?? Width) / 2);

    /// <summary>Returns the y in the street of the top edge of the highest solid row of the facade at an x, or null where the building has no roof (or its roof line is not known yet). A sprite whose feet row stands on this y sits on the roof.</summary>
    public float? RoofYAt(float x)
    {
        if (RoofProfile == null)
        {
            return null;
        }

        int column = (int)MathF.Floor(x - PictureLeft);
        return RoofProfile.Has(column) ? CityMap.BaseY - RoofProfile.Height + RoofProfile.TopAt(column) : null;
    }

    /// <summary>Gets or sets the number of floors, which matches the storeys of the facade.</summary>
    public int Floors { get; set; } = 1;

    /// <summary>Gets the id of the front door gate in the street, or minus one before it exists.</summary>
    public int FrontGate { get; set; } = -1;

    /// <summary>Gets the zone ids of the rooms, the first being the one the front door leads to.</summary>
    public List<int> Rooms { get; } = [];

    /// <summary>Gets or sets the zone id of the roof, or minus one for a building without one. The roof is not in <see cref="Rooms"/>, which only holds furnished floors.</summary>
    public int Roof { get; set; } = -1;

    /// <summary>Gets or sets how the roof is reached.</summary>
    public RoofAccess RoofAccess { get; set; } = RoofAccess.None;

    public bool HasRoof => Roof >= 0;

    public bool IsManor => Type == BuildingType.Manor;
}
