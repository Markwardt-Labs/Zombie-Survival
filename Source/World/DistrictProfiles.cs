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
                [BuildingType.Highrise] = 5,
                [BuildingType.Office] = 6,
                [BuildingType.Bank] = 2,
                [BuildingType.Hotel] = 2,
                [BuildingType.Pharmacy] = 2.5f,
                [BuildingType.Apartments] = 3,
                [BuildingType.Diner] = 2,
                [BuildingType.Theater] = 1.5f,
                [BuildingType.Clinic] = 1.5f,
                [BuildingType.Hardware] = 1,
            },
            Required = [BuildingType.Office, BuildingType.Office, BuildingType.Highrise, BuildingType.Pharmacy],
            Names = new()
            {
                [BuildingType.Office] = ["Cityline Substation", "Meridian Exchange", "Harlan Financial", "Cityline Power & Light"],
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
                [BuildingType.Clinic] = 6,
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
            Required = [BuildingType.Clinic, BuildingType.Clinic, BuildingType.Pharmacy],
            Names = new()
            {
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
                [BuildingType.Warehouse] = 6,
                [BuildingType.PoliceStation] = 3,
                [BuildingType.Garage] = 3,
                [BuildingType.Hardware] = 2,
                [BuildingType.Office] = 2,
                [BuildingType.School] = 1,
                [BuildingType.Bank] = 1,
                [BuildingType.Diner] = 1.5f,
                [BuildingType.Tenement] = 1.5f,
            },
            Required = [BuildingType.Warehouse, BuildingType.Warehouse, BuildingType.PoliceStation],
            Names = new()
            {
                [BuildingType.Warehouse] = ["Fort Harrow Armory", "Harrow Ordnance Depot", "Harrow Supply Depot"],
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
                [BuildingType.Warehouse] = 8,
                [BuildingType.Garage] = 4,
                [BuildingType.Hardware] = 2.5f,
                [BuildingType.Office] = 2,
                [BuildingType.Diner] = 1.5f,
                [BuildingType.Supermarket] = 1,
                [BuildingType.Tenement] = 2,
                [BuildingType.Bar] = 1.5f,
            },
            Required = [BuildingType.Warehouse, BuildingType.Warehouse, BuildingType.Warehouse, BuildingType.Garage],
            Names = new()
            {
                [BuildingType.Warehouse] = ["Greywater Foundry", "Ironside Fabrication", "Greywater Cement Works", "Greywater Steelworks", "Ironside Rolling Mill"],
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
                [BuildingType.Office] = 5,
                [BuildingType.Warehouse] = 4,
                [BuildingType.Bar] = 3,
                [BuildingType.Diner] = 3,
                [BuildingType.Hotel] = 2,
                [BuildingType.Laundromat] = 1.5f,
                [BuildingType.Garage] = 2,
                [BuildingType.Tenement] = 2,
                [BuildingType.CornerShop] = 2,
            },
            Required = [BuildingType.Office, BuildingType.Office, BuildingType.Warehouse],
            Names = new()
            {
                [BuildingType.Office] = ["Basin Grid Hub", "Basin Harbor Control", "Basin Power Station"],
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
                [BuildingType.Library] = 5,
                [BuildingType.Church] = 3,
                [BuildingType.Theater] = 2.5f,
                [BuildingType.Bank] = 2,
                [BuildingType.Brownstone] = 5,
                [BuildingType.Tenement] = 4,
                [BuildingType.School] = 2,
                [BuildingType.Hotel] = 2,
                [BuildingType.Bar] = 2,
                [BuildingType.Bakery] = 2,
            },
            Required = [BuildingType.Library, BuildingType.Library, BuildingType.Church],
            Names = new()
            {
                [BuildingType.Library] = ["Civil Defense Center", "Old Town Archive", "Guildhall Library"],
                [BuildingType.Church] = ["St Anselm Cathedral", "St Brigid Chapel"],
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
