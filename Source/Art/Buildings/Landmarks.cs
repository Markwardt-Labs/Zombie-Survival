namespace Markwardt.ZombieSurvival;

/// <summary>Sizes, heights, names and the painter table of the landmark buildings of the later districts.</summary>
internal static class Landmarks
{
    /// <summary>Returns whether a kind is one of the landmark kinds, which are appended after the ordinary kinds.</summary>
    public static bool Is(BuildingKind kind)
        => kind >= BuildingKind.PowerPlant;

    /// <summary>Returns the allowed facade width range of a landmark kind.</summary>
    public static Vector2I WidthRange(BuildingKind kind) => kind switch
    {
        BuildingKind.PowerPlant => new Vector2I(300, 400),
        BuildingKind.RadioTower => new Vector2I(220, 300),
        BuildingKind.Hospital => new Vector2I(320, 420),
        BuildingKind.Armory => new Vector2I(240, 320),
        BuildingKind.Barracks => new Vector2I(300, 400),
        BuildingKind.Foundry => new Vector2I(320, 420),
        BuildingKind.ConstructionYard => new Vector2I(300, 400),
        BuildingKind.PumpStation => new Vector2I(240, 320),
        BuildingKind.GridHub => new Vector2I(240, 320),
        BuildingKind.CivilDefense => new Vector2I(240, 320),
        _ => new Vector2I(280, 380),
    };

    /// <summary>Returns the height a landmark painter uses.</summary>
    public static int Height(BuildingKind kind, int seed)
    {
        int roll = FacadeLayout.Roll(seed, 1, 3);
        return kind switch
        {
            BuildingKind.PowerPlant => 198 + (roll * 6),
            BuildingKind.RadioTower => 212 + (roll * 4),
            BuildingKind.Hospital => 192 + (roll * 6),
            BuildingKind.Armory => 146 + (roll * 4),
            BuildingKind.Barracks => 124 + (roll * 4),
            BuildingKind.Foundry => 172 + (roll * 6),
            BuildingKind.ConstructionYard => 204 + (roll * 4),
            BuildingKind.PumpStation => 184 + (roll * 4),
            BuildingKind.GridHub => 184 + (roll * 4),
            BuildingKind.CivilDefense => 160 + (roll * 4),
            _ => 214 + (roll * 4),
        };
    }

    /// <summary>Paints a landmark facade.</summary>
    public static void Paint(FacadeContext f)
    {
        switch (f.Kind)
        {
            case BuildingKind.PowerPlant:
                LandmarksDowntown.PowerPlant(f);
                break;
            case BuildingKind.RadioTower:
                LandmarksDowntown.RadioTower(f);
                break;
            case BuildingKind.Hospital:
                LandmarksMedical.Hospital(f);
                break;
            case BuildingKind.Armory:
                LandmarksMilitary.Armory(f);
                break;
            case BuildingKind.Barracks:
                LandmarksMilitary.Barracks(f);
                break;
            case BuildingKind.Foundry:
                LandmarksIndustrial.Foundry(f);
                break;
            case BuildingKind.ConstructionYard:
                LandmarksIndustrial.ConstructionYard(f);
                break;
            case BuildingKind.PumpStation:
                LandmarksWaterfront.PumpStation(f);
                break;
            case BuildingKind.GridHub:
                LandmarksWaterfront.GridHub(f);
                break;
            case BuildingKind.CivilDefense:
                LandmarksOldTown.CivilDefense(f);
                break;
            default:
                LandmarksOldTown.Cathedral(f);
                break;
        }
    }

    /// <summary>Returns a made up sign name for a landmark kind, used when its district has no fixed name left.</summary>
    public static string Name(BuildingKind kind, string surname, string street, int variant)
        => kind switch
        {
            BuildingKind.PowerPlant => variant switch { 0 => $"{street} Power Station", 1 => $"{surname} Generating Co.", _ => $"{street} Substation" },
            BuildingKind.RadioTower => variant switch { 0 => $"WK{street[0]}{surname[0]} Radio", 1 => $"{street} Broadcasting", _ => $"{surname} Radio Tower" },
            BuildingKind.Hospital => variant switch { 0 => $"{surname} General Hospital", 1 => $"St {surname} Hospital", _ => $"{street} Memorial Hospital" },
            BuildingKind.Armory => variant switch { 0 => $"{street} Armory", 1 => "National Guard Armory", _ => $"{surname} Ordnance Depot" },
            BuildingKind.Barracks => variant switch { 0 => $"{street} Barracks", 1 => "Enlisted Quarters", _ => $"{surname} Barracks" },
            BuildingKind.Foundry => variant switch { 0 => $"{surname} Foundry", 1 => $"{street} Ironworks", _ => $"{surname} Steel Works" },
            BuildingKind.ConstructionYard => variant switch { 0 => $"{surname} Construction", 1 => $"{street} Building Yard", _ => $"{surname} Steel & Crane" },
            BuildingKind.PumpStation => variant switch { 0 => $"{street} Pump Station", 1 => "Municipal Waterworks", _ => $"{surname} Water Works" },
            BuildingKind.GridHub => variant switch { 0 => $"{street} Grid Hub", 1 => $"{surname} Transformer Yard", _ => "Regional Switchyard" },
            BuildingKind.CivilDefense => variant switch { 0 => "Civil Defense Center", 1 => $"{street} Shelter Control", _ => "Emergency Operations" },
            _ => variant switch { 0 => $"St {surname} Cathedral", 1 => "Old Cathedral", _ => $"{street} Minster" },
        };
}
