namespace Markwardt.ZombieSurvival;

/// <summary>The building profiles of the six planned districts.</summary>
public static class DistrictProfiles
{
    private static readonly Dictionary<District, DistrictProfile> profiles = new()
    {
        [District.Downtown] = new()
        {
            District = District.Downtown,
            Weights = new()
            {
                [BuildingType.PowerPlant] = 3,
                [BuildingType.RadioTower] = 2.5f,
                [BuildingType.Highrise] = 5,
                [BuildingType.Office] = 5,
                [BuildingType.Bank] = 2,
                [BuildingType.Hotel] = 2,
                [BuildingType.Pharmacy] = 2.5f,
                [BuildingType.Apartments] = 3,
                [BuildingType.Diner] = 2,
                [BuildingType.Theater] = 1.5f,
                [BuildingType.Clinic] = 1.5f,
                [BuildingType.Hardware] = 1,
            },
            Required = [BuildingType.PowerPlant, BuildingType.RadioTower, BuildingType.Office, BuildingType.Highrise, BuildingType.Pharmacy],
            Names = new()
            {
                [BuildingType.PowerPlant] = ["Cityline Power Station", "Cityline Power & Light"],
                [BuildingType.RadioTower] = ["WCTY Radio Tower", "Cityline Broadcasting"],
                [BuildingType.Office] = ["Cityline Substation", "Meridian Exchange", "Harlan Financial"],
                [BuildingType.Highrise] = ["Meridian Tower", "Cityline Telecom", "Union Plaza"],
                [BuildingType.Pharmacy] = ["Central Pharmacy", "Cityline Drugs"],
                [BuildingType.Bank] = ["Cityline Savings Bank"],
                [BuildingType.Hotel] = ["Grand Meridian Hotel"],
            },
        },
        [District.Medical] = new()
        {
            District = District.Medical,
            Weights = new()
            {
                [BuildingType.Hospital] = 4,
                [BuildingType.Clinic] = 5,
                [BuildingType.Pharmacy] = 3,
                [BuildingType.Apartments] = 3,
                [BuildingType.Tenement] = 3,
                [BuildingType.School] = 1.5f,
                [BuildingType.Church] = 1.2f,
                [BuildingType.Hotel] = 1.5f,
                [BuildingType.CornerShop] = 1.5f,
                [BuildingType.Office] = 2,
                [BuildingType.Brownstone] = 2,
            },
            Required = [BuildingType.Hospital, BuildingType.Clinic, BuildingType.Clinic, BuildingType.Pharmacy],
            Names = new()
            {
                [BuildingType.Hospital] = ["St Brendan Hospital", "Mercy General Hospital"],
                [BuildingType.Clinic] = ["St Brendan Hospital Labs", "Mercy Research Labs", "Hollis Biolab", "Greene Genetics Lab"],
                [BuildingType.Pharmacy] = ["Mercy Pharmacy", "Hospital Dispensary"],
                [BuildingType.School] = ["Nursing College"],
                [BuildingType.Church] = ["Hospital Chapel"],
            },
        },
        [District.Military] = new()
        {
            District = District.Military,
            Weights = new()
            {
                [BuildingType.Armory] = 3,
                [BuildingType.Barracks] = 3,
                [BuildingType.Warehouse] = 5,
                [BuildingType.PoliceStation] = 3,
                [BuildingType.Garage] = 3,
                [BuildingType.Hardware] = 2,
                [BuildingType.Office] = 2,
                [BuildingType.School] = 1,
                [BuildingType.Bank] = 1,
                [BuildingType.Diner] = 1.5f,
                [BuildingType.Tenement] = 1.5f,
            },
            Required = [BuildingType.Armory, BuildingType.Barracks, BuildingType.Warehouse, BuildingType.Warehouse, BuildingType.PoliceStation],
            Names = new()
            {
                [BuildingType.Armory] = ["Fort Harrow Armory", "Harrow Ordnance Depot"],
                [BuildingType.Barracks] = ["Harrow Barracks", "Enlisted Quarters"],
                [BuildingType.Warehouse] = ["Harrow Supply Depot", "Harrow Ordnance Store", "Harrow Fuel Depot"],
                [BuildingType.PoliceStation] = ["Harrow Guard Post", "Military Police"],
                [BuildingType.Garage] = ["Harrow Motor Pool"],
                [BuildingType.Hardware] = ["Quartermaster Store"],
                [BuildingType.Office] = ["Harrow Command"],
            },
        },
        [District.Industrial] = new()
        {
            District = District.Industrial,
            Weights = new()
            {
                [BuildingType.Foundry] = 3,
                [BuildingType.ConstructionYard] = 3,
                [BuildingType.Warehouse] = 6,
                [BuildingType.Garage] = 4,
                [BuildingType.Hardware] = 2.5f,
                [BuildingType.Office] = 2,
                [BuildingType.Diner] = 1.5f,
                [BuildingType.Supermarket] = 1,
                [BuildingType.Tenement] = 2,
                [BuildingType.Bar] = 1.5f,
            },
            Required = [BuildingType.Foundry, BuildingType.ConstructionYard, BuildingType.Warehouse, BuildingType.Warehouse, BuildingType.Garage],
            Names = new()
            {
                [BuildingType.Foundry] = ["Greywater Foundry", "Ironside Foundry"],
                [BuildingType.ConstructionYard] = ["Greywater Construction Yard", "Ironside Crane & Steel"],
                [BuildingType.Warehouse] = ["Ironside Fabrication", "Greywater Cement Works", "Greywater Steelworks", "Ironside Rolling Mill"],
                [BuildingType.Garage] = ["Greywater Tool & Die"],
                [BuildingType.Hardware] = ["Ironside Supply"],
                [BuildingType.Office] = ["Greywater Works Office"],
                [BuildingType.Diner] = ["Shift Change Diner"],
            },
        },
        [District.Waterfront] = new()
        {
            District = District.Waterfront,
            Weights = new()
            {
                [BuildingType.GridHub] = 3,
                [BuildingType.PumpStation] = 3,
                [BuildingType.Office] = 4,
                [BuildingType.Warehouse] = 4,
                [BuildingType.Bar] = 3,
                [BuildingType.Diner] = 3,
                [BuildingType.Hotel] = 2,
                [BuildingType.Laundromat] = 1.5f,
                [BuildingType.Garage] = 2,
                [BuildingType.Tenement] = 2,
                [BuildingType.CornerShop] = 2,
            },
            Required = [BuildingType.GridHub, BuildingType.PumpStation, BuildingType.Office, BuildingType.Warehouse],
            Names = new()
            {
                [BuildingType.GridHub] = ["Basin Grid Hub", "Basin Switchyard"],
                [BuildingType.PumpStation] = ["Basin Pump Station", "Basin Waterworks"],
                [BuildingType.Office] = ["Basin Harbor Control", "Basin Port Authority", "Basin Customs House"],
                [BuildingType.Warehouse] = ["Basin Cold Storage", "Basin Freight"],
                [BuildingType.Bar] = ["The Drowned Rat", "The Anchor Light"],
                [BuildingType.Hotel] = ["Seamen's Inn"],
            },
        },
        [District.OldTown] = new()
        {
            District = District.OldTown,
            Weights = new()
            {
                [BuildingType.CivilDefense] = 3,
                [BuildingType.Cathedral] = 3,
                [BuildingType.Library] = 4,
                [BuildingType.Church] = 2,
                [BuildingType.Theater] = 2.5f,
                [BuildingType.Bank] = 2,
                [BuildingType.Brownstone] = 5,
                [BuildingType.Tenement] = 4,
                [BuildingType.School] = 2,
                [BuildingType.Hotel] = 2,
                [BuildingType.Bar] = 2,
                [BuildingType.Bakery] = 2,
            },
            Required = [BuildingType.CivilDefense, BuildingType.Cathedral, BuildingType.Library, BuildingType.Church],
            Names = new()
            {
                [BuildingType.CivilDefense] = ["Civil Defense Center", "Emergency Operations"],
                [BuildingType.Cathedral] = ["St Anselm Cathedral", "Old Town Cathedral"],
                [BuildingType.Library] = ["Old Town Archive", "Guildhall Library"],
                [BuildingType.Church] = ["St Brigid Chapel", "St Jude Chapel"],
                [BuildingType.Theater] = ["Old Opera House"],
                [BuildingType.Bank] = ["Old Town Savings"],
                [BuildingType.School] = ["Old Town Academy"],
            },
        },
    };

    /// <summary>Returns the profile of a planned district, or null for the suburbs and midtown.</summary>
    public static DistrictProfile? Of(District district)
        => profiles.GetValueOrDefault(district);
}
