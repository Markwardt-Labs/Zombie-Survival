namespace Markwardt.ZombieSurvival;

/// <summary>The words a district draws its shop and family names from, so a street of one district sounds like it.</summary>
internal sealed record FacadeNamePool(string[] Surnames, string[] FirstNames, string[] Streets, string[] Adjectives, string[] Nouns, string[] Saints)
{
    private static readonly string[] baseSurnames =
    [
        "Henderson", "Marlow", "Walker", "Brennan", "Kowalski", "Fischer", "Nakamura", "Rivera", "Okafor", "Doyle", "Whitfield",
        "Larkin", "Moretti", "Hawkins", "Sutton", "Delaney", "Prescott", "Novak", "Ellis", "Barrett", "Quinn", "Holloway",
        "Garza", "Lindqvist", "Ashford", "Pruitt", "Tanaka", "Mercer", "Castillo", "Fenwick", "Boyd", "Vance", "Reyes", "Gallagher",
    ];

    private static readonly string[] baseFirstNames = ["Joe", "Rosa", "Sam", "Mabel", "Gus", "Nina", "Hank", "Edna", "Lou", "Dolores", "Marty", "Ruth", "Vic", "Clara", "Abe", "Ida"];

    private static readonly string[] baseStreets = ["Elm", "Oak", "Maple", "Cedar", "Willow", "Birch", "Pine", "Lake", "Mill", "Union", "Park", "Station", "Harbor", "Ridge"];

    private static readonly string[] baseSaints = ["Brigid", "Jude", "Agnes", "Anselm", "Luke", "Martin", "Cecilia", "Francis", "Teresa", "Michael", "Clare", "Patrick"];

    private static readonly string[] baseAdjectives = ["Rusty", "Golden", "Lucky", "Silver", "Crooked", "Drunken", "Blue", "Red", "Old", "Last", "Happy", "Black"];

    private static readonly string[] baseNouns = ["Anchor", "Horse", "Barrel", "Lantern", "Crow", "Fiddle", "Boar", "Bell", "Stag", "Dice", "Pony", "Hound"];

    /// <summary>Gets the pool used when no district is known.</summary>
    public static FacadeNamePool Plain { get; } = new(baseSurnames, baseFirstNames, baseStreets, baseAdjectives, baseNouns, baseSaints);

    private static readonly Dictionary<District, FacadeNamePool> pools = Build();

    /// <summary>Returns the pool of a district, or the plain pool for none.</summary>
    public static FacadeNamePool For(District? district)
        => district is { } d ? pools[d] : Plain;

    private static Dictionary<District, FacadeNamePool> Build() => new()
    {
        [District.Suburbs] = Plain,
        [District.Midtown] = Plain with
        {
            Streets = ["Main", "Market", "Broad", "Central", "Church", "State", "Grand", "Liberty", "Court", "Center", "Franklin", "Jefferson"],
            Adjectives = ["Corner", "Busy", "Honest", "Bright", "Daily", "Big", "Little", "Friendly", "Fair", "Good", "Quick", "Plain"],
        },
        [District.Downtown] = new(
            ["Sterling", "Meridian", "Apex", "Summit", "Hargrove", "Whitmore", "Caldwell", "Pemberton", "Atlas", "Sovereign", "Vanguard", "Landmark", "Kensington", "Ashcroft"],
            ["Victor", "Maxine", "Preston", "Camille", "Dexter", "Vivian", "Julian", "Imogen", "Spencer", "Celeste", "Warren", "Odette", "Carter", "Blair"],
            ["Wall", "Capitol", "Exchange", "Commerce", "Federal", "Liberty", "Broad", "Madison", "Lexington", "Fulton", "Plaza", "Pinnacle"],
            ["Velvet", "Gilded", "Silver", "Midnight", "Crystal", "Rooftop", "Blue", "Iron", "Marble", "Neon", "Ivory", "Scarlet"],
            ["Martini", "Ledger", "Chandelier", "Ticker", "Bull", "Bear", "Cufflink", "Gavel", "Penthouse", "Skyline", "Vault", "Pinstripe"],
            baseSaints),
        [District.Medical] = new(
            ["Whitaker", "Okonkwo", "Patel", "Lindgren", "Abbott", "Nightingale", "Barton", "Hale", "Sato", "Greene", "Mendel", "Fleming", "Pasteur", "Osler"],
            ["Nurse", "Doctor", "Dr.", "Sister", "Mercy", "Grace", "Hope", "Faith", "Joy", "Patience", "Clara", "Edith", "Florence", "Luke"],
            ["Mercy", "Wellness", "Hope", "Grace", "Caduceus", "Providence", "Riverside", "Sunrise", "Evergreen", "Harmony", "Remedy", "Clinic"],
            ["Quiet", "Sleepy", "Tipsy", "Late", "Daily", "Gentle", "Steady", "Calm", "Healthy", "Lucky", "Third", "Night"],
            ["Remedy", "Tonic", "Orderly", "Intern", "Stitch", "Bandage", "Pulse", "Shift", "Ward", "Cure", "Breath", "Heart"],
            ["Luke", "Raphael", "Camillus", "Agatha", "Cosmas", "Damian", "Pantaleon", "Rita", "Jude", "Dymphna", "Blaise", "Gerard"]),
        [District.Military] = new(
            ["Pershing", "Patton", "Bradley", "Marshall", "Halsey", "Ridgway", "Sherman", "Grant", "Doolittle", "Nimitz", "Stilwell", "Wainwright", "Kearny", "Arnold"],
            ["Sarge", "Major", "Cap", "Gunny", "Doc", "Top", "Colonel", "Private", "Chief", "Corporal", "Ace", "Captain", "Mac", "Rusty"],
            ["Fort", "Camp", "Liberty", "Victory", "Valor", "Eagle", "Patriot", "Sentry", "Bastion", "Garrison", "Flag", "Ranger"],
            ["Rowdy", "Honest", "Steady", "Foxhole", "Last", "Proud", "Brave", "Hardtack", "Grunt", "Loyal", "Iron", "Rough"],
            ["Bugle", "Canteen", "Cannon", "Recruit", "Helmet", "Sergeant", "Mess", "Barracks", "Bunker", "Sabre", "Trench", "Reveille"],
            ["Barbara", "Sebastian", "George", "Joan", "Michael", "Maurice", "Martin", "Adrian", "Gabriel", "Hubert", "Longinus", "Victor"]),
        [District.Industrial] = new(
            ["Kowalski", "Brandt", "Hollis", "Kessler", "Ostrowski", "Dunmore", "Ironside", "Pratt", "Whitcomb", "Gruber", "Marek", "Stahl", "Roark", "Voss"],
            ["Big Al", "Mick", "Stan", "Walt", "Ike", "Chuck", "Bud", "Hal", "Gil", "Duke", "Ray", "Moe", "Pete", "Gus"],
            ["Rail", "Foundry", "Canal", "Mill", "Steel", "Furnace", "Coal", "Smelter", "Quarry", "Cinder", "Depot", "Freight"],
            ["Iron", "Rusty", "Smoky", "Steel", "Greasy", "Grimy", "Soot", "Heavy", "Honest", "Hard", "Cold", "Third"],
            ["Anvil", "Furnace", "Rivet", "Hammer", "Boiler", "Whistle", "Crane", "Piston", "Girder", "Ladle", "Forge", "Lathe"],
            ["Joseph", "Barbara", "Florian", "Eligius", "Dunstan", "Crispin", "Leonard", "Vulcan", "Aidan", "Hubert", "Peter", "Matthias"]),
        [District.Waterfront] = new(
            ["Calloway", "Dunmore", "Pike", "Trask", "Halloran", "Seward", "Brine", "Tidewell", "Sealy", "Gullick", "Marlowe", "Ketch", "Mariner", "Skerry"],
            ["Cap'n", "Salty", "Old Tom", "Mate", "Bosun", "Sailor", "Finn", "Marina", "Coral", "Pearl", "Shelly", "Kit", "Moby", "Barnaby"],
            ["Harbor", "Pier", "Wharf", "Dock", "Bay", "Lighthouse", "Cannery", "Tide", "Marina", "Jetty", "Breakwater", "Cove"],
            ["Salty", "Drowned", "Rusty", "Lucky", "Tipsy", "Weathered", "Briny", "Last", "Grey", "Lost", "Sunken", "Foggy"],
            ["Mermaid", "Anchor", "Compass", "Gull", "Harpoon", "Barnacle", "Net", "Lantern", "Kraken", "Mast", "Dory", "Squid"],
            ["Nicholas", "Elmo", "Brendan", "Peter", "Andrew", "Clement", "Christopher", "Erasmus", "Cuthbert", "Adjutor", "Phocas", "Raymond"]),
        [District.OldTown] = new(
            ["Ashworth", "Blackwood", "Thornbury", "Fairfax", "Cromwell", "Lancaster", "Hartley", "Pembroke", "Wren", "Stanhope", "Whitby", "Aldous", "Harcourt", "Tennant"],
            ["Ye", "Master", "Dame", "Goody", "Old", "Elder", "Squire", "Wat", "Tom", "Nell", "Bess", "Alys", "Hob", "Kit"],
            ["Cobble", "Chapel", "Abbey", "Bishop", "Guild", "Market", "Priory", "Crown", "Bridge", "Castle", "Gate", "Tower"],
            ["Crown", "Gilded", "Raven", "Silver", "Old", "Painted", "Hanging", "Merry", "Green", "Black", "Mitred", "King's"],
            ["Fox", "Raven", "Swan", "Plough", "Chequers", "Mitre", "Crown", "Hart", "Goat", "Candle", "Quill", "Tankard"],
            ["Dunstan", "Swithin", "Aldhelm", "Cuthbert", "Wulfstan", "Edmund", "Anselm", "Alban", "Bede", "Chad", "Oswald", "Hilda"]),
    };
}
