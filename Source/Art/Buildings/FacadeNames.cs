namespace Markwardt.ZombieSurvival;

/// <summary>Builds the business and family names shown on signs.</summary>
internal static class FacadeNames
{
    private static readonly string[] surnames =
    [
        "Henderson", "Marlow", "Walker", "Brennan", "Kowalski", "Fischer", "Nakamura", "Rivera", "Okafor", "Doyle", "Whitfield",
        "Larkin", "Moretti", "Hawkins", "Sutton", "Delaney", "Prescott", "Novak", "Ellis", "Barrett", "Quinn", "Holloway",
        "Garza", "Lindqvist", "Ashford", "Pruitt", "Tanaka", "Mercer", "Castillo", "Fenwick", "Boyd", "Vance", "Reyes", "Gallagher",
    ];

    private static readonly string[] firstNames =
    [
        "Joe", "Rosa", "Sam", "Mabel", "Gus", "Nina", "Hank", "Edna", "Lou", "Dolores", "Marty", "Ruth", "Vic", "Clara", "Abe", "Ida",
    ];

    private static readonly string[] streets = ["Elm", "Oak", "Maple", "Cedar", "Willow", "Birch", "Pine", "Lake", "Mill", "Union", "Park", "Station", "Harbor", "Ridge"];

    private static readonly string[] saints = ["Brigid", "Jude", "Agnes", "Anselm", "Luke", "Martin", "Cecilia", "Francis", "Teresa", "Michael", "Clare", "Patrick"];

    private static readonly string[] adjectives = ["Rusty", "Golden", "Lucky", "Silver", "Crooked", "Drunken", "Blue", "Red", "Old", "Last", "Happy", "Black"];

    private static readonly string[] nouns = ["Anchor", "Horse", "Barrel", "Lantern", "Crow", "Fiddle", "Boar", "Bell", "Stag", "Dice", "Pony", "Hound"];

    public static string Make(BuildingKind kind, int seed)
    {
        RandomNumberGenerator rng = new() { Seed = (ulong)(((long)seed * 31337L) + ((int)kind * 977L) + 5L) };
        rng.Randi();
        string surname = Pick(rng, surnames);
        string first = Pick(rng, firstNames);
        string street = Pick(rng, streets);
        int variant = (int)(rng.Randi() % 3);
        return kind switch
        {
            BuildingKind.House => $"{surname} House",
            BuildingKind.Cottage => $"{surname} Cottage",
            BuildingKind.Apartments => variant switch { 0 => $"{street} Street Apartments", 1 => $"{street} Court", _ => $"{surname} Towers" },
            BuildingKind.CornerShop => variant switch { 0 => $"{first}'s Corner Shop", 1 => $"{surname} Grocery", _ => $"{first}'s Mini Mart" },
            BuildingKind.Supermarket => variant switch { 0 => $"{surname} Market", 1 => $"Fresh Mart {(int)(rng.Randi() % 90) + 10}", _ => $"{street} Supermarket" },
            BuildingKind.Diner => variant switch { 0 => $"{first}'s Diner", 1 => $"{surname} Diner", _ => $"Route {(int)(rng.Randi() % 80) + 10} Diner" },
            BuildingKind.Bar => $"The {Pick(rng, adjectives)} {Pick(rng, nouns)}",
            BuildingKind.Office => variant switch { 0 => $"{surname} & {Pick(rng, surnames)} Law", 1 => $"{surname} Insurance", _ => $"{street} Realty" },
            BuildingKind.Clinic => variant switch { 0 => $"{street} Medical Clinic", 1 => $"{surname} Family Clinic", _ => $"{street} Health Center" },
            BuildingKind.Pharmacy => variant switch { 0 => $"{surname} Pharmacy", 1 => $"{street} Drugs", _ => $"{first}'s Pharmacy" },
            BuildingKind.Warehouse => variant switch { 0 => $"{surname} Freight", 1 => $"{street} Storage", _ => $"{surname} Supply Co." },
            BuildingKind.Garage => variant switch { 0 => $"{first}'s Auto", 1 => $"{surname} Garage", _ => $"{street} Tire & Lube" },
            BuildingKind.Church => $"St. {Pick(rng, saints)} Church",
            BuildingKind.School => variant switch { 0 => $"{street} Elementary", 1 => $"{surname} High School", _ => $"{street} Street School" },
            BuildingKind.Hotel => variant switch { 0 => $"{street} Hotel", 1 => $"Hotel {surname}", _ => $"{surname} Inn" },
            BuildingKind.PoliceStation => variant switch { 0 => $"{street} Street Police", 1 => "Police Station", _ => $"{street} Precinct" },
            BuildingKind.Bank => variant switch { 0 => $"{surname} Savings Bank", 1 => $"{street} Trust", _ => $"First {street} Bank" },
            BuildingKind.Bakery => variant switch { 0 => $"{surname}'s Bakery", 1 => $"{first}'s Bread", _ => $"{street} Bakery" },
            BuildingKind.Laundromat => variant switch { 0 => $"{street} Laundromat", 1 => $"{first}'s Wash", _ => "Suds & Duds" },
            BuildingKind.Tenement => variant switch { 0 => $"{surname} Flats", 1 => $"The {street} Arms", _ => $"{street} Lofts" },
            BuildingKind.Brownstone => variant switch { 0 => $"{surname} Townhouse", 1 => $"{street} Row {(int)(rng.Randi() % 40) + 2}", _ => $"{surname} Residence" },
            BuildingKind.Highrise => variant switch { 0 => $"{surname} Tower", 1 => $"{street} Plaza", _ => $"{surname} Financial" },
            BuildingKind.Theater => variant switch { 0 => $"{street} Cinema", 1 => $"{surname} Playhouse", _ => "Grand Picture House" },
            BuildingKind.Hardware => variant switch { 0 => $"{surname} Hardware", 1 => $"{first}'s Hardware", _ => $"{street} Tool & Supply" },
            BuildingKind.Library => variant switch { 0 => $"{street} Library", 1 => $"{surname} Library", _ => "Public Library" },
            _ when Landmarks.Is(kind) => Landmarks.Name(kind, surname, street, variant),
            _ => surname,
        };
    }

    private static string Pick(RandomNumberGenerator rng, string[] items)
        => items[(int)(rng.Randi() % (uint)items.Length)];
}
