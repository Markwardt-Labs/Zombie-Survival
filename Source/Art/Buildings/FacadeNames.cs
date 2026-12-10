namespace Markwardt.ZombieSurvival;

/// <summary>Builds the business and family names shown on signs.</summary>
internal static class FacadeNames
{
    private static readonly string[] shortened = ["Street", "St.", "Supermarket", "Market", "Apartments", "Apts.", "Elementary", "Elem.", "Medical", "Med.", "Insurance", "Ins.", "Financial", "Fin.", "Laundromat", "Laundry", "Hardware", "Hdwe.", "Restaurant", "Cafe"];

    [ThreadStatic]
    private static int clipped;

    /// <summary>Gets how many names this thread had to cut in the middle of a word to fit a sign, so the boards can be checked for it.</summary>
    public static int Clipped => clipped;

    /// <summary>Makes the name of a building. With a district its words come from that district. With a slot (the count of earlier buildings of the same kind on the street) and a rotation (the same for the whole street) the words step along their lists in order, so buildings of one kind on one street never share a name; the seed then only picks the template.</summary>
    public static string Make(BuildingKind kind, int seed, District? district = null, int rotation = 0, int slot = -1, FacadeStyle style = FacadeStyle.Plain)
    {
        RandomNumberGenerator rng = new() { Seed = (ulong)(((long)seed * 31337L) + ((int)kind * 977L) + 5L) };
        rng.Randi();
        FacadeNamePool pool = FacadeNamePool.For(district);
        string surname = Pick(rng, pool.Surnames, slot, rotation, kind, 1);
        string first = Pick(rng, pool.FirstNames, slot, rotation, kind, 2);
        string street = Pick(rng, pool.Streets, slot, rotation, kind, 3);
        string adjective = Pick(rng, pool.Adjectives, slot, rotation, kind, 4);
        string noun = Pick(rng, pool.Nouns, slot, rotation, kind, 5);
        string saint = Pick(rng, pool.Saints, slot, rotation, kind, 6);
        string other = pool.Surnames[(int)(rng.Randi() % (uint)pool.Surnames.Length)];
        int number = (int)(rng.Randi() % 90) + 10;
        int variant = (int)(rng.Randi() % 3);
        string? styled = FacadeStyles.NameOf(style, variant, surname, first, street);
        if (styled != null)
        {
            return styled;
        }

        string? local = district is { } d ? Flavoured(d, kind, variant, surname, first, street, adjective, noun) : null;
        if (local != null)
        {
            return local;
        }

        return kind switch
        {
            BuildingKind.House => $"{surname} House",
            BuildingKind.Cottage => $"{surname} Cottage",
            BuildingKind.Apartments => variant switch { 0 => $"{street} Street Apartments", 1 => $"{street} Court", _ => $"{surname} Towers" },
            BuildingKind.CornerShop => variant switch { 0 => $"{first}'s Corner Shop", 1 => $"{surname} Grocery", _ => $"{first}'s Mini Mart" },
            BuildingKind.Supermarket => variant switch { 0 => $"{surname} Market", 1 => $"Fresh Mart {number}", _ => $"{street} Supermarket" },
            BuildingKind.Diner => variant switch { 0 => $"{first}'s Diner", 1 => $"{surname} Diner", _ => $"Route {number} Diner" },
            BuildingKind.Bar => $"The {adjective} {noun}",
            BuildingKind.Office => variant switch { 0 => $"{surname} & {other} Law", 1 => $"{surname} Insurance", _ => $"{street} Realty" },
            BuildingKind.Clinic => variant switch { 0 => $"{street} Medical Clinic", 1 => $"{surname} Family Clinic", _ => $"{street} Health Center" },
            BuildingKind.Pharmacy => variant switch { 0 => $"{surname} Pharmacy", 1 => $"{street} Drugs", _ => $"{first}'s Pharmacy" },
            BuildingKind.Warehouse => variant switch { 0 => $"{surname} Freight", 1 => $"{street} Storage", _ => $"{surname} Supply Co." },
            BuildingKind.Garage => variant switch { 0 => $"{first}'s Auto", 1 => $"{surname} Garage", _ => $"{street} Tire & Lube" },
            BuildingKind.Church => $"St. {saint} Church",
            BuildingKind.School => variant switch { 0 => $"{street} Elementary", 1 => $"{surname} High School", _ => $"{street} Street School" },
            BuildingKind.Hotel => variant switch { 0 => $"{street} Hotel", 1 => $"Hotel {surname}", _ => $"{surname} Inn" },
            BuildingKind.PoliceStation => variant switch { 0 => $"{street} Street Police", 1 => $"{surname} Police Station", _ => $"{street} Precinct" },
            BuildingKind.Bank => variant switch { 0 => $"{surname} Savings Bank", 1 => $"{street} Trust", _ => $"First {street} Bank" },
            BuildingKind.Bakery => variant switch { 0 => $"{surname}'s Bakery", 1 => $"{first}'s Bread", _ => $"{street} Bakery" },
            BuildingKind.Laundromat => variant switch { 0 => $"{street} Laundromat", 1 => $"{first}'s Wash", _ => $"{street} Suds & Duds" },
            BuildingKind.Tenement => variant switch { 0 => $"{surname} Flats", 1 => $"The {street} Arms", _ => $"{street} Lofts" },
            BuildingKind.Brownstone => variant switch { 0 => $"{surname} Townhouse", 1 => $"{street} Row {(number % 40) + 2}", _ => $"{surname} Residence" },
            BuildingKind.Highrise => variant switch { 0 => $"{surname} Tower", 1 => $"{street} Plaza", _ => $"{surname} Financial" },
            BuildingKind.Theater => variant switch { 0 => $"{street} Cinema", 1 => $"{surname} Playhouse", _ => $"{surname} Picture House" },
            BuildingKind.Hardware => variant switch { 0 => $"{surname} Hardware", 1 => $"{first}'s Hardware", _ => $"{street} Tool & Supply" },
            BuildingKind.Library => variant switch { 0 => $"{street} Library", 1 => $"{surname} Library", _ => $"{street} Public Library" },
            _ when Landmarks.Is(kind) => Landmarks.Name(kind, surname, street, variant),
            _ => surname,
        };
    }

    /// <summary>Returns a name that fits on one line of the given width at the smallest size of the sign font: the name itself when it fits, else it with its long words abbreviated, else its last words, else its start. A sign never needs two lines or letters running off the board, so a fresh sign is always legible.</summary>
    public static string Fit(string name, int width)
    {
        if (PixelFont.Measure(name) <= width)
        {
            return name;
        }

        string text = name;
        for (int i = 0; i + 1 < shortened.Length; i += 2)
        {
            text = text.Replace(shortened[i], shortened[i + 1], StringComparison.Ordinal);
        }

        if (PixelFont.Measure(text) <= width)
        {
            return text;
        }

        string[] words = text.Split(' ');
        for (int start = 1; start < words.Length; start++)
        {
            // "& Sons" alone says nothing, so a tail never starts at the ampersand.
            string tail = string.Join(' ', words[start..]);
            if (words[start] != "&" && PixelFont.Measure(tail) <= width)
            {
                return tail;
            }
        }

        string cut = words[^1];
        clipped++;
        while (cut.Length > 1 && PixelFont.Measure(cut) > width)
        {
            cut = cut[..^1];
        }

        return cut;
    }

    /// <summary>Returns a name only a district would have for a kind of shop (a chowder house on the waterfront, a commissary on a base), or null to use the general templates with the words of the district.</summary>
    private static string? Flavoured(District district, BuildingKind kind, int variant, string surname, string first, string street, string adjective, string noun)
        => (district, kind, variant) switch
        {
            (District.Downtown, BuildingKind.Bank, 0) => $"{surname} Capital",
            (District.Downtown, BuildingKind.Office, 2) => $"{surname} Partners",
            (District.Downtown, BuildingKind.Hotel, 2) => $"The {surname} Grand",
            (District.Downtown, BuildingKind.Diner, 2) => $"{street} Street Cafe",
            (District.Medical, BuildingKind.Pharmacy, 1) => $"{street} Apothecary",
            (District.Medical, BuildingKind.CornerShop, 2) => $"{first}'s Get Well Gifts",
            (District.Medical, BuildingKind.Diner, 2) => $"{street} Bedside Cafe",
            (District.Medical, BuildingKind.Hotel, 0) => $"{street} Guest House",
            (District.Military, BuildingKind.CornerShop, 0) => $"{street} Base Exchange",
            (District.Military, BuildingKind.Supermarket, 2) => $"{street} Commissary",
            (District.Military, BuildingKind.Diner, 1) => $"{surname} Mess Hall",
            (District.Military, BuildingKind.Bar, _) => $"{surname}'s Canteen",
            (District.Industrial, BuildingKind.Warehouse, 1) => $"{surname} Steel",
            (District.Industrial, BuildingKind.Garage, 0) => $"{first}'s Truck Repair",
            (District.Industrial, BuildingKind.CornerShop, 1) => $"{surname} Lunch Pail",
            (District.Industrial, BuildingKind.Diner, 0) => $"{first}'s Shift Diner",
            (District.Waterfront, BuildingKind.Diner, 0) => $"{first}'s Chowder House",
            (District.Waterfront, BuildingKind.CornerShop, 1) => $"{surname} Bait & Tackle",
            (District.Waterfront, BuildingKind.Warehouse, 1) => $"{street} Cannery",
            (District.Waterfront, BuildingKind.Warehouse, 2) => $"{surname} Shipping",
            (District.Waterfront, BuildingKind.Hotel, 1) => $"The {street} Lodge",
            (District.OldTown, BuildingKind.Bakery, 2) => $"The {surname} Bakehouse",
            (District.OldTown, BuildingKind.Hardware, 0) => $"{surname} Ironmonger",
            (District.OldTown, BuildingKind.CornerShop, 1) => $"{surname} Provisions",
            (District.OldTown, BuildingKind.Hotel, 2) => $"The {noun} Arms",
            (District.OldTown, BuildingKind.Bar, _) => $"The {adjective} {noun} Inn",
            _ => null,
        };

    private static string Pick(RandomNumberGenerator rng, string[] items, int slot, int rotation, BuildingKind kind, int token)
    {
        int index = (int)(rng.Randi() % (uint)items.Length);
        if (slot >= 0)
        {
            int start = (int)((uint)((rotation * 7919) + ((int)kind * 131) + (token * 4001)) % (uint)items.Length);
            index = (start + slot) % items.Length;
        }

        return items[index];
    }
}
