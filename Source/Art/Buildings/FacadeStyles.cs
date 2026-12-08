namespace Markwardt.ZombieSurvival;

/// <summary>A look a kind of building can take on besides its ordinary painter: the building keeps its kind (so its collider, door, rooms and loot are those of the kind) and only its front changes.</summary>
internal enum FacadeStyle
{
    Plain,

    /// <summary>A garage that is a gas station: a kiosk, a canopy over pumps and a price sign.</summary>
    GasStation,

    /// <summary>A garage that is a row of numbered bays with a small office door.</summary>
    GarageRow,

    /// <summary>A diner that is a drive through: a service window under a canopy, a menu board and a pole sign.</summary>
    DriveThrough,

    /// <summary>A hotel that is a motel: two storeys of numbered room doors on a walkway, an office and a tall pole sign.</summary>
    Motel,

    /// <summary>A church that is a white clapboard chapel with a steeple at the front and a notice board.</summary>
    Chapel,

    /// <summary>A bakery that is a patisserie with a tiered cake on the roofline.</summary>
    Patisserie,

    /// <summary>A corner shop that is a pawn shop with a grille and three gold balls.</summary>
    PawnShop,

    /// <summary>A laundromat with a long window of machines and drums painted on the wall.</summary>
    LaundryFront,

    /// <summary>A corner shop that is a tattoo parlor with a neon sign and flash sheets in the window.</summary>
    TattooParlor,

    /// <summary>A bank that is a low branch with slim columns and a cash machine.</summary>
    BankBranch,

    /// <summary>An office that is a post office with a flag, a blue collection box and a pediment.</summary>
    PostOffice,

    /// <summary>A garage that is a fire station with a hose tower and two red bay doors.</summary>
    FireStation,

    /// <summary>A school that is a gymnasium with high windows and a team stripe.</summary>
    SchoolGym,

    /// <summary>A corner shop that is a hardware store with a yellow roof board, green frames and tools leaning by the door.</summary>
    HardwareStore,

    /// <summary>A corner shop that is a thrift shop with a hand lettered banner and a rack of clothes at the door.</summary>
    ThriftShop,

    /// <summary>A bakery that is a florist with a flowered trellis on the roof, window boxes and buckets of blooms.</summary>
    Florist,

    /// <summary>A laundromat that is a barber with a striped pole and a pair of scissors on the roof.</summary>
    BarberShop,

    /// <summary>A bakery that is a butcher with white tile, a pig on a board and hooks of meat in the window.</summary>
    Butcher,

    /// <summary>A bar that is a timbered tavern with a hanging sign, shutters, a chimney and a barrel.</summary>
    Tavern,

    /// <summary>A diner that is an internet cafe with a lit globe on the roof, a dish and rows of monitors.</summary>
    InternetCafe,

    /// <summary>A church that is a funeral home with a columned porch, a pediment and a cupola.</summary>
    FuneralHome,

    /// <summary>A laundromat that is a gym with a barbell on the roof and machines in the windows.</summary>
    Gym,

    /// <summary>A church that is a brick hall with a steep gable, a cross and a notice board.</summary>
    ChurchHall,

    /// <summary>A garage that is an auto repair shop with a roll up bay, stacked tyres and a tyre sign.</summary>
    AutoRepair,

    /// <summary>A corner shop that is a tailor with gilt trim and a spool and needle on the roof.</summary>
    Tailor,
}

/// <summary>Plans which facade style a building has, from its kind, seed and district only, with a stream of its own so nothing else about the city changes. The styles are weighted by district, and the same plan picks the rooms behind the front.</summary>
internal static class FacadeStyles
{
    /// <summary>Returns the styles that appear in the game, which tests and galleries walk through.</summary>
    public static readonly FacadeStyle[] All = [FacadeStyle.GasStation, FacadeStyle.GarageRow, FacadeStyle.DriveThrough, FacadeStyle.Motel, FacadeStyle.Chapel, FacadeStyle.Patisserie, FacadeStyle.PawnShop, FacadeStyle.LaundryFront, FacadeStyle.TattooParlor, FacadeStyle.BankBranch, FacadeStyle.PostOffice, FacadeStyle.FireStation, FacadeStyle.SchoolGym, FacadeStyle.HardwareStore, FacadeStyle.ThriftShop, FacadeStyle.Florist, FacadeStyle.BarberShop, FacadeStyle.Butcher, FacadeStyle.Tavern, FacadeStyle.InternetCafe, FacadeStyle.FuneralHome, FacadeStyle.Gym, FacadeStyle.ChurchHall, FacadeStyle.AutoRepair, FacadeStyle.Tailor];

    /// <summary>Returns the style of a building kind for a seed and district.</summary>
    public static FacadeStyle Of(BuildingKind kind, int seed, District? district)
    {
        float roll = SeededRandom.From(seed, 6101, (int)kind).Float();
        switch (kind)
        {
            case BuildingKind.Garage:
                float gas = Weight(district, 0.4f, 0.4f, 0.3f, 0.3f, 0.15f, 0.2f, 0.3f, 0.1f);
                float row = Weight(district, 0.15f, 0.15f, 0.15f, 0.15f, 0.35f, 0.35f, 0.2f, 0.1f);
                float fire = Weight(district, 0.1f, 0.25f, 0.3f, 0.25f, 0.2f, 0.2f, 0.25f, 0.2f);
                float repair = Weight(district, 0.15f, 0.15f, 0.1f, 0.1f, 0.1f, 0.1f, 0.15f, 0.1f);
                return roll < gas ? FacadeStyle.GasStation : roll < gas + row ? FacadeStyle.GarageRow : roll < gas + row + fire ? FacadeStyle.FireStation : roll < gas + row + fire + repair ? FacadeStyle.AutoRepair : FacadeStyle.Plain;
            case BuildingKind.CornerShop:
                float pawn = Weight(district, 0.15f, 0.25f, 0.25f, 0.1f, 0.2f, 0.3f, 0.25f, 0.2f);
                float tattoo = Weight(district, 0.1f, 0.3f, 0.3f, 0f, 0f, 0.2f, 0.25f, 0.15f);
                float hardware = Weight(district, 0.1f, 0.15f, 0.1f, 0.05f, 0.1f, 0.2f, 0.15f, 0.15f);
                float thrift = Weight(district, 0.15f, 0.15f, 0.1f, 0.1f, 0.05f, 0.1f, 0.1f, 0.15f);
                float tailor = Weight(district, 0.05f, 0.1f, 0.15f, 0.05f, 0f, 0f, 0.05f, 0.2f);
                float after = pawn + tattoo;
                return roll < pawn ? FacadeStyle.PawnShop : roll < after ? FacadeStyle.TattooParlor : roll < after + hardware ? FacadeStyle.HardwareStore : roll < after + hardware + thrift ? FacadeStyle.ThriftShop : roll < after + hardware + thrift + tailor ? FacadeStyle.Tailor : FacadeStyle.Plain;
            case BuildingKind.Bakery:
                float patisserie = Weight(district, 0.5f, 0.5f, 0.4f, 0.3f, 0.2f, 0.3f, 0.4f, 0.5f);
                float butcher = Weight(district, 0.1f, 0.15f, 0.15f, 0.05f, 0.1f, 0.2f, 0.2f, 0.2f);
                float florist = Weight(district, 0.2f, 0.1f, 0.1f, 0.1f, 0f, 0f, 0.1f, 0.15f);
                return roll < patisserie ? FacadeStyle.Patisserie : roll < patisserie + butcher ? FacadeStyle.Butcher : roll < patisserie + butcher + florist ? FacadeStyle.Florist : FacadeStyle.Plain;
            case BuildingKind.Laundromat:
                float gym = Weight(district, 0.15f, 0.2f, 0.2f, 0.1f, 0.1f, 0.1f, 0.1f, 0.05f);
                float barber = Weight(district, 0.12f, 0.15f, 0.1f, 0.08f, 0.05f, 0.1f, 0.12f, 0.2f);
                return roll < 0.55f ? FacadeStyle.LaundryFront : roll < 0.55f + (gym * 0.8f) ? FacadeStyle.Gym : roll < 0.55f + (gym * 0.8f) + (barber * 0.8f) ? FacadeStyle.BarberShop : FacadeStyle.Plain;
            case BuildingKind.Bar:
                return roll < Weight(district, 0.2f, 0.3f, 0.2f, 0.1f, 0.2f, 0.25f, 0.4f, 0.5f) ? FacadeStyle.Tavern : FacadeStyle.Plain;
            case BuildingKind.Bank:
                return roll < Weight(district, 0.5f, 0.5f, 0.35f, 0.5f, 0.4f, 0.5f, 0.5f, 0.35f) ? FacadeStyle.BankBranch : FacadeStyle.Plain;
            case BuildingKind.Office:
                return roll < Weight(district, 0.2f, 0.25f, 0.1f, 0.2f, 0.25f, 0.2f, 0.2f, 0.2f) ? FacadeStyle.PostOffice : FacadeStyle.Plain;
            case BuildingKind.School:
                return roll < Weight(district, 0.4f, 0.35f, 0.25f, 0.35f, 0.4f, 0.3f, 0.35f, 0.3f) ? FacadeStyle.SchoolGym : FacadeStyle.Plain;
            case BuildingKind.Diner:
                float drive = Weight(district, 0.45f, 0.4f, 0.2f, 0.3f, 0.25f, 0.35f, 0.3f, 0.05f);
                return roll < drive ? FacadeStyle.DriveThrough : roll < drive + Weight(district, 0.05f, 0.25f, 0.3f, 0.1f, 0f, 0.1f, 0.1f, 0.1f) ? FacadeStyle.InternetCafe : FacadeStyle.Plain;
            case BuildingKind.Hotel:
                return roll < Weight(district, 0.5f, 0.4f, 0.15f, 0.3f, 0.25f, 0.35f, 0.45f, 0.1f) ? FacadeStyle.Motel : FacadeStyle.Plain;
            case BuildingKind.Church:
                float chapel = Weight(district, 0.5f, 0.3f, 0.2f, 0.3f, 0.2f, 0.25f, 0.4f, 0.35f);
                float funeral = Weight(district, 0.1f, 0.15f, 0.2f, 0.1f, 0f, 0.1f, 0.15f, 0.25f);
                float hall = Weight(district, 0.2f, 0.15f, 0.1f, 0.1f, 0.05f, 0.1f, 0.15f, 0.2f);
                return roll < chapel ? FacadeStyle.Chapel : roll < chapel + funeral ? FacadeStyle.FuneralHome : roll < chapel + funeral + hall ? FacadeStyle.ChurchHall : FacadeStyle.Plain;
            default:
                return FacadeStyle.Plain;
        }
    }

    /// <summary>Returns the style of a building of a game type, or plain for types that have no styles.</summary>
    public static FacadeStyle Of(BuildingType type, int seed, District? district)
        => Enum.TryParse(type.ToString(), out BuildingKind kind) ? Of(kind, seed, district) : FacadeStyle.Plain;

    /// <summary>Returns the room programs of a style, drawn from the room recipes that already exist, or null for the programs of the kind.</summary>
    public static RoomType[][]? Programs(FacadeStyle style)
        => style switch
        {
            FacadeStyle.GasStation => [[RoomType.Shop, RoomType.Garage, RoomType.Storage], [RoomType.Shop, RoomType.Garage, RoomType.Office]],
            FacadeStyle.GarageRow => [[RoomType.Garage, RoomType.Garage, RoomType.Workshop], [RoomType.Garage, RoomType.Garage, RoomType.Garage]],
            FacadeStyle.DriveThrough => [[RoomType.Dining, RoomType.Kitchen, RoomType.Kitchen], [RoomType.Dining, RoomType.Kitchen, RoomType.Storage]],
            FacadeStyle.Motel => [[RoomType.Lobby, RoomType.Hall, RoomType.Bedroom, RoomType.Bedroom, RoomType.Bathroom], [RoomType.Lobby, RoomType.Bedroom, RoomType.Bedroom, RoomType.Hall, RoomType.Laundry]],
            FacadeStyle.Chapel => [[RoomType.Sanctuary, RoomType.Hall, RoomType.Library], [RoomType.Sanctuary, RoomType.Sanctuary, RoomType.Hall, RoomType.Dining]],
            FacadeStyle.Patisserie => [[RoomType.Shop, RoomType.Kitchen, RoomType.Kitchen, RoomType.Storage], [RoomType.Shop, RoomType.Dining, RoomType.Kitchen]],
            FacadeStyle.PawnShop => [[RoomType.Shop, RoomType.Storage, RoomType.Office], [RoomType.Shop, RoomType.Shop, RoomType.Storage]],
            FacadeStyle.LaundryFront => [[RoomType.Laundry, RoomType.Laundry, RoomType.Storage], [RoomType.Laundry, RoomType.Shop, RoomType.Office]],
            FacadeStyle.TattooParlor => [[RoomType.Shop, RoomType.Shop, RoomType.Storage], [RoomType.Shop, RoomType.Medical, RoomType.Storage]],
            FacadeStyle.BankBranch => [[RoomType.Lobby, RoomType.Office, RoomType.Vault], [RoomType.Lobby, RoomType.Office, RoomType.Office, RoomType.Vault]],
            FacadeStyle.PostOffice => [[RoomType.Lobby, RoomType.Office, RoomType.Storage], [RoomType.Lobby, RoomType.Storage, RoomType.Office, RoomType.Office]],
            FacadeStyle.FireStation => [[RoomType.Garage, RoomType.Garage, RoomType.Hall, RoomType.Bedroom], [RoomType.Garage, RoomType.Garage, RoomType.Office, RoomType.Storage]],
            FacadeStyle.SchoolGym => [[RoomType.Hall, RoomType.Hall, RoomType.Storage], [RoomType.Hall, RoomType.Classroom, RoomType.Storage, RoomType.Medical]],
            FacadeStyle.HardwareStore => [[RoomType.Shop, RoomType.Storage, RoomType.Workshop], [RoomType.Shop, RoomType.Shop, RoomType.Storage]],
            FacadeStyle.ThriftShop => [[RoomType.Shop, RoomType.Shop, RoomType.Storage], [RoomType.Shop, RoomType.Storage, RoomType.Office]],
            FacadeStyle.Florist => [[RoomType.Shop, RoomType.Storage, RoomType.Workshop], [RoomType.Shop, RoomType.Shop, RoomType.Storage]],
            FacadeStyle.BarberShop => [[RoomType.Shop, RoomType.Shop, RoomType.Storage], [RoomType.Shop, RoomType.Bathroom, RoomType.Storage]],
            FacadeStyle.Butcher => [[RoomType.Shop, RoomType.Kitchen, RoomType.Storage], [RoomType.Shop, RoomType.Kitchen, RoomType.Kitchen]],
            FacadeStyle.Tavern => [[RoomType.Bar, RoomType.Kitchen, RoomType.Storage], [RoomType.Bar, RoomType.Dining, RoomType.Kitchen, RoomType.Storage]],
            FacadeStyle.InternetCafe => [[RoomType.Shop, RoomType.Office, RoomType.Storage], [RoomType.Shop, RoomType.Dining, RoomType.Storage]],
            FacadeStyle.FuneralHome => [[RoomType.Lobby, RoomType.Sanctuary, RoomType.Medical, RoomType.Office], [RoomType.Lobby, RoomType.Hall, RoomType.Sanctuary, RoomType.Storage]],
            FacadeStyle.Gym => [[RoomType.Hall, RoomType.Storage, RoomType.Bathroom], [RoomType.Hall, RoomType.Hall, RoomType.Laundry, RoomType.Bathroom]],
            FacadeStyle.ChurchHall => [[RoomType.Hall, RoomType.Dining, RoomType.Kitchen], [RoomType.Hall, RoomType.Classroom, RoomType.Kitchen, RoomType.Storage]],
            FacadeStyle.AutoRepair => [[RoomType.Garage, RoomType.Workshop, RoomType.Office], [RoomType.Garage, RoomType.Garage, RoomType.Storage, RoomType.Office]],
            FacadeStyle.Tailor => [[RoomType.Shop, RoomType.Workshop, RoomType.Storage], [RoomType.Shop, RoomType.Office, RoomType.Storage]],
            _ => null,
        };

    /// <summary>Returns the sign name of a style, or null to use the name of the kind. The words step by slot like the other names, so neighbours never share one.</summary>
    public static string? NameOf(FacadeStyle style, int variant, string surname, string first, string street)
        => style switch
        {
            FacadeStyle.GasStation => variant switch { 0 => $"{surname} Gas", 1 => $"{first}'s Fuel Stop", _ => $"{street} Gas & Go" },
            FacadeStyle.GarageRow => variant switch { 0 => $"{surname} Auto Bays", 1 => $"{street} Self Storage", _ => $"{first}'s Repair Bays" },
            FacadeStyle.DriveThrough => variant switch { 0 => $"{first}'s Drive In", 1 => $"{surname} Burgers", _ => $"{street} Drive Thru" },
            FacadeStyle.Motel => variant switch { 0 => $"{surname} Motel", 1 => $"{street} Motor Lodge", _ => $"{first}'s Motel" },
            FacadeStyle.Chapel => variant switch { 0 => $"{surname} Chapel", 1 => $"{street} Street Chapel", _ => $"{first}'s Chapel" },
            FacadeStyle.Patisserie => variant switch { 0 => $"{first}'s Patisserie", 1 => $"{surname} Cakes", _ => $"{street} Sweets" },
            FacadeStyle.PawnShop => variant switch { 0 => $"{surname} Pawn", 1 => $"{first}'s Pawn & Loan", _ => $"{street} Gold & Loan" },
            FacadeStyle.LaundryFront => variant switch { 0 => $"{street} Laundromat", 1 => $"{surname} Wash & Dry", _ => $"{first}'s Suds" },
            FacadeStyle.TattooParlor => variant switch { 0 => $"{first}'s Ink", 1 => $"{surname} Tattoo", _ => $"{street} Ink Co" },
            FacadeStyle.BankBranch => variant switch { 0 => $"{surname} Savings", 1 => $"{street} Branch", _ => $"{surname} Trust" },
            FacadeStyle.PostOffice => variant switch { 0 => $"{street} Post Office", 1 => $"{surname} Postal", _ => $"{first}'s Post Office" },
            FacadeStyle.FireStation => variant switch { 0 => $"{street} Fire Dept", 1 => $"{surname} Engine Co", _ => $"{surname} Fire Station" },
            FacadeStyle.SchoolGym => variant switch { 0 => $"{surname} Gymnasium", 1 => $"{street} Field House", _ => $"{first} Memorial Gym" },
            FacadeStyle.HardwareStore => variant switch { 0 => $"{surname} Hardware", 1 => $"{first}'s Tools & Supply", _ => $"{street} Hardware" },
            FacadeStyle.ThriftShop => variant switch { 0 => $"{street} Thrift", 1 => $"{first}'s Second Hand", _ => $"{surname} Resale" },
            FacadeStyle.Florist => variant switch { 0 => $"{first}'s Flowers", 1 => $"{surname} Florist", _ => $"{street} Blooms" },
            FacadeStyle.BarberShop => variant switch { 0 => $"{first}'s Barbers", 1 => $"{surname} Cuts", _ => $"{street} Barber Shop" },
            FacadeStyle.Butcher => variant switch { 0 => $"{surname} Meats", 1 => $"{first}'s Butchers", _ => $"{street} Quality Meats" },
            FacadeStyle.Tavern => variant switch { 0 => $"The {surname} Arms", 1 => $"{first}'s Tavern", _ => $"The {street} Inn" },
            FacadeStyle.InternetCafe => variant switch { 0 => $"{street} Net Cafe", 1 => $"{first}'s Cyber Cafe", _ => $"{surname} Web Stop" },
            FacadeStyle.FuneralHome => variant switch { 0 => $"{surname} Funeral Home", 1 => $"{surname} & Sons", _ => $"{street} Memorial" },
            FacadeStyle.Gym => variant switch { 0 => $"{street} Fitness", 1 => $"{first}'s Gym", _ => $"{surname} Strength" },
            FacadeStyle.ChurchHall => variant switch { 0 => $"{surname} Church Hall", 1 => $"{street} Parish Hall", _ => $"{first} Fellowship Hall" },
            FacadeStyle.AutoRepair => variant switch { 0 => $"{surname} Auto Repair", 1 => $"{first}'s Garage", _ => $"{street} Tyre & Brake" },
            FacadeStyle.Tailor => variant switch { 0 => $"{surname} Tailors", 1 => $"{first}'s Alterations", _ => $"{street} Bespoke" },
            _ => null,
        };

    /// <summary>Returns the kind of building a style belongs to.</summary>
    public static BuildingKind KindOf(FacadeStyle style)
        => style switch
        {
            FacadeStyle.GasStation or FacadeStyle.GarageRow or FacadeStyle.FireStation or FacadeStyle.AutoRepair => BuildingKind.Garage,
            FacadeStyle.Tavern => BuildingKind.Bar,
            FacadeStyle.Butcher or FacadeStyle.Florist => BuildingKind.Bakery,
            FacadeStyle.HardwareStore or FacadeStyle.ThriftShop or FacadeStyle.Tailor => BuildingKind.CornerShop,
            FacadeStyle.Gym or FacadeStyle.BarberShop => BuildingKind.Laundromat,
            FacadeStyle.FuneralHome or FacadeStyle.ChurchHall => BuildingKind.Church,
            FacadeStyle.DriveThrough or FacadeStyle.InternetCafe => BuildingKind.Diner,
            FacadeStyle.Motel => BuildingKind.Hotel,
            FacadeStyle.Patisserie => BuildingKind.Bakery,
            FacadeStyle.PawnShop or FacadeStyle.TattooParlor => BuildingKind.CornerShop,
            FacadeStyle.LaundryFront => BuildingKind.Laundromat,
            FacadeStyle.BankBranch => BuildingKind.Bank,
            FacadeStyle.PostOffice => BuildingKind.Office,
            FacadeStyle.SchoolGym => BuildingKind.School,
            _ => BuildingKind.Church,
        };

    private static float Weight(District? district, float suburbs, float midtown, float downtown, float medical, float military, float industrial, float waterfront, float oldTown)
        => district switch
        {
            District.Suburbs => suburbs,
            District.Midtown => midtown,
            District.Downtown => downtown,
            District.Medical => medical,
            District.Military => military,
            District.Industrial => industrial,
            District.Waterfront => waterfront,
            District.OldTown => oldTown,
            _ => (suburbs + midtown + downtown + medical + military + industrial + waterfront + oldTown) / 8f,
        };
}
