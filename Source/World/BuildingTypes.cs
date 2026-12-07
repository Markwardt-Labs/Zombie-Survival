namespace Markwardt.ZombieSurvival;

/// <summary>Facts about kinds of building that are not about their size: which are district landmarks and which ordinary kind their inside follows.</summary>
public static class BuildingTypes
{
    /// <summary>Returns whether a kind is a landmark of a planned district; landmarks are appended after the ordinary kinds.</summary>
    public static bool IsLandmark(BuildingType type)
        => type >= BuildingType.PowerPlant;

    /// <summary>Returns the ordinary kind whose room programs, window habits and loot a landmark follows, or the kind itself.</summary>
    public static BuildingType InteriorOf(BuildingType type)
        => type switch
        {
            BuildingType.PowerPlant or BuildingType.Armory or BuildingType.Foundry or BuildingType.ConstructionYard or BuildingType.PumpStation => BuildingType.Warehouse,
            BuildingType.RadioTower or BuildingType.GridHub => BuildingType.Office,
            BuildingType.Hospital => BuildingType.Clinic,
            BuildingType.Barracks => BuildingType.Hotel,
            BuildingType.CivilDefense => BuildingType.Library,
            BuildingType.Cathedral => BuildingType.Church,
            _ => type,
        };
}
