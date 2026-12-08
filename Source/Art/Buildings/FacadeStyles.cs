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
}

/// <summary>Plans which facade style a building has, from its kind, seed and district only, with a stream of its own so nothing else about the city changes. The styles are weighted by district, and the same plan picks the rooms behind the front.</summary>
internal static class FacadeStyles
{
    /// <summary>Returns the styles that appear in the game, which tests and galleries walk through.</summary>
    public static readonly FacadeStyle[] All = [FacadeStyle.GasStation, FacadeStyle.GarageRow, FacadeStyle.DriveThrough, FacadeStyle.Motel, FacadeStyle.Chapel, FacadeStyle.Patisserie, FacadeStyle.PawnShop, FacadeStyle.LaundryFront, FacadeStyle.TattooParlor, FacadeStyle.BankBranch, FacadeStyle.PostOffice, FacadeStyle.FireStation, FacadeStyle.SchoolGym];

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
                return roll < gas ? FacadeStyle.GasStation : roll < gas + row ? FacadeStyle.GarageRow : roll < gas + row + fire ? FacadeStyle.FireStation : FacadeStyle.Plain;
            case BuildingKind.CornerShop:
                float pawn = Weight(district, 0.15f, 0.25f, 0.25f, 0.1f, 0.2f, 0.3f, 0.25f, 0.2f);
                float tattoo = Weight(district, 0.1f, 0.3f, 0.3f, 0f, 0f, 0.2f, 0.25f, 0.15f);
                return roll < pawn ? FacadeStyle.PawnShop : roll < pawn + tattoo ? FacadeStyle.TattooParlor : FacadeStyle.Plain;
            case BuildingKind.Bakery:
                return roll < Weight(district, 0.5f, 0.5f, 0.4f, 0.3f, 0.2f, 0.3f, 0.4f, 0.5f) ? FacadeStyle.Patisserie : FacadeStyle.Plain;
            case BuildingKind.Laundromat:
                return roll < 0.55f ? FacadeStyle.LaundryFront : FacadeStyle.Plain;
            case BuildingKind.Bank:
                return roll < Weight(district, 0.5f, 0.5f, 0.35f, 0.5f, 0.4f, 0.5f, 0.5f, 0.35f) ? FacadeStyle.BankBranch : FacadeStyle.Plain;
            case BuildingKind.Office:
                return roll < Weight(district, 0.2f, 0.25f, 0.1f, 0.2f, 0.25f, 0.2f, 0.2f, 0.2f) ? FacadeStyle.PostOffice : FacadeStyle.Plain;
            case BuildingKind.School:
                return roll < Weight(district, 0.4f, 0.35f, 0.25f, 0.35f, 0.4f, 0.3f, 0.35f, 0.3f) ? FacadeStyle.SchoolGym : FacadeStyle.Plain;
            case BuildingKind.Diner:
                return roll < Weight(district, 0.45f, 0.4f, 0.2f, 0.3f, 0.25f, 0.35f, 0.3f, 0.05f) ? FacadeStyle.DriveThrough : FacadeStyle.Plain;
            case BuildingKind.Hotel:
                return roll < Weight(district, 0.5f, 0.4f, 0.15f, 0.3f, 0.25f, 0.35f, 0.45f, 0.1f) ? FacadeStyle.Motel : FacadeStyle.Plain;
            case BuildingKind.Church:
                return roll < Weight(district, 0.5f, 0.3f, 0.2f, 0.3f, 0.2f, 0.25f, 0.4f, 0.35f) ? FacadeStyle.Chapel : FacadeStyle.Plain;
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
            _ => null,
        };

    /// <summary>Returns the kind of building a style belongs to.</summary>
    public static BuildingKind KindOf(FacadeStyle style)
        => style switch
        {
            FacadeStyle.GasStation or FacadeStyle.GarageRow or FacadeStyle.FireStation => BuildingKind.Garage,
            FacadeStyle.DriveThrough => BuildingKind.Diner,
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
