namespace Markwardt.ZombieSurvival;

/// <summary>Paints front facades of ordinary small city buildings at run time.</summary>
public static class FacadePainter
{
    /// <summary>Returns the allowed width range of a building kind.</summary>
    public static Vector2I WidthRange(BuildingKind kind) => kind switch
    {
        BuildingKind.House => new Vector2I(130, 190),
        BuildingKind.Cottage => new Vector2I(110, 150),
        BuildingKind.Apartments => new Vector2I(200, 300),
        BuildingKind.CornerShop => new Vector2I(120, 170),
        BuildingKind.Supermarket => new Vector2I(240, 330),
        BuildingKind.Diner => new Vector2I(150, 220),
        BuildingKind.Bar => new Vector2I(130, 180),
        BuildingKind.Office => new Vector2I(170, 250),
        BuildingKind.Clinic => new Vector2I(160, 230),
        BuildingKind.Pharmacy => new Vector2I(130, 180),
        BuildingKind.Warehouse => new Vector2I(240, 330),
        BuildingKind.Garage => new Vector2I(150, 220),
        BuildingKind.Church => new Vector2I(240, 330),
        BuildingKind.School => new Vector2I(240, 330),
        BuildingKind.Hotel => new Vector2I(240, 330),
        BuildingKind.PoliceStation => new Vector2I(180, 250),
        BuildingKind.Bank => new Vector2I(180, 250),
        BuildingKind.Bakery => new Vector2I(120, 170),
        BuildingKind.Tenement => new Vector2I(100, 150),
        BuildingKind.Brownstone => new Vector2I(100, 140),
        BuildingKind.Highrise => new Vector2I(150, 230),
        BuildingKind.Theater => new Vector2I(150, 220),
        BuildingKind.Hardware => new Vector2I(130, 190),
        BuildingKind.Laundromat => new Vector2I(120, 170),
        _ when Landmarks.Is(kind) => Landmarks.WidthRange(kind),
        _ => new Vector2I(180, 260),
    };

    /// <summary>Returns how many empty pixels each painter leaves between the edge of the facade image and its outlined wall, on both sides.</summary>
    public static int WallInset(BuildingKind kind) => kind switch
    {
        BuildingKind.House => 6,
        BuildingKind.Cottage => 9,
        BuildingKind.Library => 4,
        BuildingKind.Bakery or BuildingKind.Diner or BuildingKind.Garage or BuildingKind.Supermarket => 3,
        BuildingKind.Warehouse or BuildingKind.Church => 4,
        _ => 2,
    };

    /// <summary>Returns the height the painter uses for the given kind, width and seed.</summary>
    public static int HeightFor(BuildingKind kind, int width, int seed, District? district = null)
    {
        int w = ClampWidth(kind, width);
        int height = FacadeStyles.Of(kind, seed, district) is { } style and not FacadeStyle.Plain ? StyledHeight(style, seed) : kind switch
        {
            BuildingKind.House => HousePainter.Height(w, seed),
            BuildingKind.Cottage => CottagePainter.Height(w, seed),
            BuildingKind.Apartments => ApartmentsPainter.Height(w, seed),
            BuildingKind.CornerShop => CornerShopPainter.Height(w, seed),
            BuildingKind.Supermarket => SupermarketPainter.Height(w, seed),
            BuildingKind.Diner => DinerPainter.Height(w, seed),
            BuildingKind.Bar => BarPainter.Height(w, seed),
            BuildingKind.Office => OfficePainter.Height(w, seed),
            BuildingKind.Clinic => ClinicPainter.Height(w, seed),
            BuildingKind.Pharmacy => PharmacyPainter.Height(w, seed),
            BuildingKind.Warehouse => WarehousePainter.Height(w, seed),
            BuildingKind.Garage => GaragePainter.Height(w, seed),
            BuildingKind.Church => ChurchPainter.Height(w, seed),
            BuildingKind.School => SchoolPainter.Height(w, seed),
            BuildingKind.Hotel => HotelPainter.Height(w, seed),
            BuildingKind.PoliceStation => PolicePainter.Height(w, seed),
            BuildingKind.Bank => BankPainter.Height(w, seed),
            BuildingKind.Bakery => BakeryPainter.Height(w, seed),
            BuildingKind.Tenement => TenementPainter.Height(w, seed),
            BuildingKind.Brownstone => BrownstonePainter.Height(w, seed),
            BuildingKind.Highrise => HighrisePainter.Height(w, seed),
            BuildingKind.Theater => TheaterPainter.Height(w, seed),
            BuildingKind.Hardware => HardwarePainter.Height(w, seed),
            BuildingKind.Laundromat => LaundromatPainter.Height(w, seed),
            _ when Landmarks.Is(kind) => Landmarks.Height(kind, seed),
            _ => LibraryPainter.Height(w, seed),
        };
        return Math.Clamp(height, 110, MaxHeight);
    }

    /// <summary>The tallest a facade picture may be: the street's building line stands <see cref="CityMap.BaseY"/> below the top of the zone, which the camera never shows past, so anything taller would lose its roof.</summary>
    public static readonly int MaxHeight = CityMap.BaseY;

    /// <summary>Returns the business or family name for a kind and seed.</summary>
    public static string BusinessName(BuildingKind kind, int seed, District? district = null, int rotation = 0, int slot = -1)
        => FacadeNames.Make(kind, seed, district, rotation, slot);

    /// <summary>Paints one facade. It touches no texture, so it can run on a worker thread.</summary>
    public static FacadeResult Paint(FacadeSpec spec)
    {
        FacadeContext f = Render(spec);
        return new FacadeResult(f.C.ToImage(), f.DoorX, f.DoorW, f.Name, f.SignY, f.Openings, f.Floors, f.DoorOpening, f.SignArea)
        {
            Roof = f.Silhouette,
            BaseRoof = f.Roof,
            RoofItems = f.RoofItems,
        };
    }

    /// <summary>Outlines, finishes and shades a composed facade and measures its final roof line.</summary>
    internal static FacadeContext Complete(FacadeContext composed)
    {
        composed.C.Outline(composed.Ink);
        composed.Finish();
        Shade(composed.C);
        composed.Silhouette = RoofLine.Measure(composed.C);
        return composed;
    }

    internal static FacadeContext Render(FacadeSpec spec)
        => Complete(Compose(spec));

    /// <summary>Paints everything of a facade but its outline and shading, so tests can look at the solid pixels as the painters left them.</summary>
    internal static FacadeContext Compose(FacadeSpec spec)
    {
        int width = ClampWidth(spec.Kind, spec.Width);
        int height = HeightFor(spec.Kind, width, spec.Seed, spec.District);
        FacadeContext f = new(spec, width, height);
        f.SignY = height / 2;
        if (f.Style == FacadeStyle.Plain)
        {
            PaintKind(f);
        }
        else
        {
            PaintStyled(f);
        }

        FacadeVariety.MakeRoom(f);
        FacadeVariety.Apply(f);
        _ = f.Roof;
        return f;
    }

    private static void PaintKind(FacadeContext f)
    {
        switch (f.Kind)
        {
            case BuildingKind.House:
                HousePainter.Paint(f);
                break;
            case BuildingKind.Cottage:
                CottagePainter.Paint(f);
                break;
            case BuildingKind.Apartments:
                ApartmentsPainter.Paint(f);
                break;
            case BuildingKind.CornerShop:
                CornerShopPainter.Paint(f);
                break;
            case BuildingKind.Supermarket:
                SupermarketPainter.Paint(f);
                break;
            case BuildingKind.Diner:
                DinerPainter.Paint(f);
                break;
            case BuildingKind.Bar:
                BarPainter.Paint(f);
                break;
            case BuildingKind.Office:
                OfficePainter.Paint(f);
                break;
            case BuildingKind.Clinic:
                ClinicPainter.Paint(f);
                break;
            case BuildingKind.Pharmacy:
                PharmacyPainter.Paint(f);
                break;
            case BuildingKind.Warehouse:
                WarehousePainter.Paint(f);
                break;
            case BuildingKind.Garage:
                GaragePainter.Paint(f);
                break;
            case BuildingKind.Church:
                ChurchPainter.Paint(f);
                break;
            case BuildingKind.School:
                SchoolPainter.Paint(f);
                break;
            case BuildingKind.Hotel:
                HotelPainter.Paint(f);
                break;
            case BuildingKind.PoliceStation:
                PolicePainter.Paint(f);
                break;
            case BuildingKind.Bank:
                BankPainter.Paint(f);
                break;
            case BuildingKind.Bakery:
                BakeryPainter.Paint(f);
                break;
            case BuildingKind.Tenement:
                TenementPainter.Paint(f);
                break;
            case BuildingKind.Brownstone:
                BrownstonePainter.Paint(f);
                break;
            case BuildingKind.Highrise:
                HighrisePainter.Paint(f);
                break;
            case BuildingKind.Theater:
                TheaterPainter.Paint(f);
                break;
            case BuildingKind.Hardware:
                HardwarePainter.Paint(f);
                break;
            case BuildingKind.Laundromat:
                LaundromatPainter.Paint(f);
                break;
            case >= BuildingKind.PowerPlant:
                Landmarks.Paint(f);
                break;
            default:
                LibraryPainter.Paint(f);
                break;
        }
    }

    private static int StyledHeight(FacadeStyle style, int seed)
        => style switch
        {
            FacadeStyle.Motel => MotelPainter.Height(seed),
            FacadeStyle.Chapel => ChapelPainter.Height(seed),
            >= FacadeStyle.GardenWalkup => NinthFronts.Height(style, seed),
            >= FacadeStyle.HardwareStore => EighthStorefronts.Height(style, seed),
            >= FacadeStyle.Patisserie => StorefrontPainter.Height(style, seed),
            _ => RoadsidePainter.Height(style, seed),
        };

    private static void PaintStyled(FacadeContext f)
    {
        switch (f.Style)
        {
            case FacadeStyle.GasStation:
                RoadsidePainter.GasStation(f);
                break;
            case FacadeStyle.GarageRow:
                RoadsidePainter.GarageRow(f);
                break;
            case FacadeStyle.DriveThrough:
                RoadsidePainter.DriveThrough(f);
                break;
            case FacadeStyle.Motel:
                MotelPainter.Paint(f);
                break;
            case FacadeStyle.Chapel:
                ChapelPainter.Paint(f);
                break;
            case >= FacadeStyle.GardenWalkup:
                NinthFronts.Paint(f);
                break;
            case >= FacadeStyle.HardwareStore:
                EighthStorefronts.Paint(f);
                break;
            default:
                StorefrontPainter.Paint(f);
                break;
        }
    }

    /// <summary>Adds depth to a finished facade: a soft shadow where the wall meets the ground, a faint fall off toward the foot and a shaded edge on the right side so neighbours read as separate volumes.</summary>
    internal static void Shade(FacadeCanvas c)
    {
        int height = c.Height;
        for (int y = 0; y < height; y++)
        {
            float fall = 0.07f * (y / (float)height);
            float foot = Math.Max(0f, 1f - ((height - 1 - y) / 18f));
            float alpha = fall + (0.2f * foot * foot);
            int last = -1;
            for (int x = 0; x < c.Width; x++)
            {
                if (c.Solid(x, y))
                {
                    last = x;
                    if (alpha > 0.01f)
                    {
                        c.Set(x, y, new Color(0.04f, 0.02f, 0.08f, alpha));
                    }
                }
            }

            for (int k = 1; k <= 4 && last - k >= 0; k++)
            {
                if (c.Solid(last - k, y))
                {
                    c.Set(last - k, y, new Color(0.04f, 0.02f, 0.08f, 0.15f * (1f - ((k - 1) / 4f))));
                }
            }
        }
    }

    private static int ClampWidth(BuildingKind kind, int width)
    {
        Vector2I range = WidthRange(kind);
        return Math.Clamp(width, range.X, range.Y);
    }
}
