namespace Markwardt.ZombieSurvival;

/// <summary>Every special source of the game, in groups. Only sources whose district exists in the city are placed.</summary>
public static class SourceCatalog
{
    public static readonly int GroupCount = 5;

    public static IReadOnlyList<SourceDef> All { get; } =
    [
        new() { Kind = SourceKind.Food, Name = "Food", Group = 1, District = District.Suburbs, Buildings = [BuildingType.Supermarket, BuildingType.Warehouse, BuildingType.CornerShop], Unlocks = "Feeds survivors and sets how many can be supported. Kitchen and garden." },
        new() { Kind = SourceKind.Fuel, Name = "Fuel", Group = 1, District = District.Suburbs, Buildings = [BuildingType.Garage, BuildingType.Warehouse], Unlocks = "Powers vehicles and generators. Vehicle travel and fuel storage." },
        new() { Kind = SourceKind.Materials, Name = "Building materials", Group = 1, District = District.Suburbs, Buildings = [BuildingType.Hardware, BuildingType.Warehouse], Unlocks = "Walls, barricades and the first tier of outpost fortification." },
        new() { Kind = SourceKind.LightWeapons, Name = "Light weapons and armor", Group = 2, District = District.Midtown, Buildings = [BuildingType.PoliceStation], Unlocks = "Equips guards and the party. Armory and guard gear." },
        new() { Kind = SourceKind.Water, Name = "Clean water", Group = 2, District = District.Midtown, Buildings = [BuildingType.Laundromat, BuildingType.Warehouse], Unlocks = "Safe drinking water. Water purification." },
        new() { Kind = SourceKind.Parts, Name = "Parts and tools", Group = 2, District = District.Midtown, Buildings = [BuildingType.Garage, BuildingType.Warehouse, BuildingType.Hardware], Unlocks = "Advanced workbench, repairs, vehicle upgrades and handcars." },
        new() { Kind = SourceKind.Power, Name = "Power", Group = 3, District = District.Downtown, Buildings = [BuildingType.Office], Unlocks = "Lights, pumps, electric fences and powered turrets. Needed for labs." },
        new() { Kind = SourceKind.Medicine, Name = "Medicine", Group = 3, District = District.Downtown, Buildings = [BuildingType.Pharmacy, BuildingType.Clinic], Unlocks = "Medic role, infirmary and reviving downed party members." },
        new() { Kind = SourceKind.Communications, Name = "Communications", Group = 3, District = District.Downtown, Buildings = [BuildingType.Highrise, BuildingType.Office], Unlocks = "Finds specialists: scientist, engineer, demolitions expert and scout." },
        new() { Kind = SourceKind.Labs, Name = "Labs", Group = 4, District = District.Medical, Buildings = [BuildingType.Clinic], Unlocks = "Zombie power research." },
        new() { Kind = SourceKind.HeavyWeapons, Name = "Heavy weapons", Group = 4, District = District.Military, Buildings = [BuildingType.Warehouse], Unlocks = "Heavy weapons, ammunition and heavy turrets." },
        new() { Kind = SourceKind.HeavyIndustry, Name = "Heavy industry", Group = 4, District = District.Industrial, Buildings = [BuildingType.Warehouse], Unlocks = "Sewer boats and large structures." },
        new() { Kind = SourceKind.AlarmHardware, Name = "Alarm hardware", Group = 5, District = District.OldTown, Buildings = [BuildingType.Library], Unlocks = "The siren and signal parts of the beacon." },
        new() { Kind = SourceKind.BeaconPower, Name = "Beacon power", Group = 5, District = District.Waterfront, Buildings = [BuildingType.Office], Unlocks = "The power the beacon needs." },
        new() { Kind = SourceKind.HeavyConstruction, Name = "Heavy construction", Group = 5, District = District.Industrial, Buildings = [BuildingType.Warehouse], Unlocks = "Structural materials for the beacon tower." },
    ];

    /// <summary>Returns the definition of a source.</summary>
    public static SourceDef Of(SourceKind kind)
        => All.First(s => s.Kind == kind);

    /// <summary>Returns the sources of a group, from 1.</summary>
    public static IEnumerable<SourceDef> InGroup(int group)
        => All.Where(s => s.Group == group);

    /// <summary>Returns the district a street of the city belongs to, or null for streets outside the planned districts. The two lower streets are the suburbs and the two upper ones midtown.</summary>
    public static District DistrictOfStreet(int street)
        => street >= CityMap.StreetCount / 2 ? District.Suburbs : District.Midtown;

    /// <summary>Returns the streets a district covers in this city, or none when the district is not built yet.</summary>
    public static IEnumerable<int> StreetsOf(District district)
        => Enumerable.Range(0, CityMap.StreetCount).Where(s => DistrictOfStreet(s) == district);
}
