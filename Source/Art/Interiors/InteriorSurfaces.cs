namespace Markwardt.ZombieSurvival;

/// <summary>How the walls and floor of a room are weathered, from the district of its building.</summary>
public enum SurfaceWear
{
    /// <summary>Clean apart from the ordinary scuffs.</summary>
    None,

    /// <summary>Oil and dirt, in the Industrial Zone.</summary>
    Grime,

    /// <summary>Faint old splatter, in the Medical District.</summary>
    Blood,

    /// <summary>Damp green mould, in the Waterfront.</summary>
    Mould,

    /// <summary>Dust and cobwebs, in Old Town and in forgotten store rooms.</summary>
    Cobweb,

    /// <summary>Smoke blackening, in Downtown and the Military Reserve.</summary>
    Soot,
}

/// <summary>The family of materials a building kind is finished in.</summary>
public enum SurfaceGroup
{
    /// <summary>Homes and hotels: wallpaper, wood and carpet.</summary>
    Home,

    /// <summary>Shops, bars and diners: painted plaster, brick and linoleum.</summary>
    Shop,

    /// <summary>Offices and banks: plaster, panelling and carpet.</summary>
    Work,

    /// <summary>Warehouses and garages: block, concrete and steel.</summary>
    Industry,

    /// <summary>Clinics, schools, churches and libraries: dados, tile and linoleum.</summary>
    Civic,
}

/// <summary>The surface look of one room: which wall variant, which floor variant and how worn.</summary>
/// <param name="Group">The material family of the building.</param>
/// <param name="Wall">The wall variant, below <see cref="InteriorSurfaces.WallVariants"/>.</param>
/// <param name="Floor">The floor variant, below <see cref="InteriorSurfaces.FloorVariants"/>.</param>
/// <param name="Wear">The weathering.</param>
public readonly record struct SurfaceLook(SurfaceGroup Group, int Wall, int Floor, SurfaceWear Wear);

/// <summary>Chooses the wall and floor variants of rooms. Pure and seeded, so every peer sees the same rooms, and the number of distinct looks is bounded: a room type has at most <see cref="WallVariants"/> wall and <see cref="FloorVariants"/> floor variants in each of five groups and six kinds of wear.</summary>
public static class InteriorSurfaces
{
    /// <summary>The number of wall and floor variants from the first rounds: variants at or above it are the later treatments (plaid, trellis, beadboard, raised panels, herringbone, terrazzo, hexagons and more).</summary>
    public static readonly int BaseVariants = 12;

    /// <summary>The number of wall variants of a room type in one group.</summary>
    public static readonly int WallVariants = 24;

    /// <summary>The number of floor variants of a room type in one group.</summary>
    public static readonly int FloorVariants = 24;

    /// <summary>Returns the material family of a building kind.</summary>
    public static SurfaceGroup GroupOf(BuildingType kind)
        => BuildingTypes.InteriorOf(kind) switch
        {
            BuildingType.CornerShop or BuildingType.Supermarket or BuildingType.Diner or BuildingType.Bar or BuildingType.Pharmacy or BuildingType.Bakery or BuildingType.Laundromat or BuildingType.Hardware or BuildingType.Theater => SurfaceGroup.Shop,
            BuildingType.Office or BuildingType.Bank or BuildingType.PoliceStation or BuildingType.Highrise => SurfaceGroup.Work,
            BuildingType.Warehouse or BuildingType.Garage => SurfaceGroup.Industry,
            BuildingType.Clinic or BuildingType.School or BuildingType.Church or BuildingType.Library => SurfaceGroup.Civic,
            _ => SurfaceGroup.Home,
        };

    /// <summary>Returns the weathering of a room, which depends on the district and a roll from the seed.</summary>
    public static SurfaceWear WearOf(District district, RoomType room, int seed)
    {
        int roll = Mix(seed, 3) % 100;
        bool forgotten = room is RoomType.Storage or RoomType.Garage or RoomType.Workshop or RoomType.Laundry;
        return district switch
        {
            District.Industrial => roll < 65 ? SurfaceWear.Grime : SurfaceWear.None,
            District.Medical => roll < 35 ? SurfaceWear.Blood : SurfaceWear.None,
            District.Waterfront => roll < 55 ? SurfaceWear.Mould : SurfaceWear.None,
            District.OldTown => roll < 60 ? SurfaceWear.Cobweb : SurfaceWear.None,
            District.Downtown => roll < 28 ? SurfaceWear.Soot : SurfaceWear.None,
            District.Military => roll < 22 ? SurfaceWear.Soot : (roll < 40 ? SurfaceWear.Grime : SurfaceWear.None),
            _ => forgotten && roll < 30 ? SurfaceWear.Cobweb : SurfaceWear.None,
        };
    }

    /// <summary>Chooses the look of one room from its section seed.</summary>
    public static SurfaceLook Choose(RoomType room, BuildingType kind, District district, int seed)
        => new(GroupOf(kind), Variant(seed, 1, WallVariants, district, 6), Variant(seed, 2, FloorVariants, district, 7), WearOf(district, room, seed));

    // Half the rooms keep the draw of the first rounds from the first twelve variants; the rest take one of the later treatments, more of them in Downtown and Midtown and fewer in the Industrial Zone.
    private static int Variant(int seed, int salt, int count, District district, int roll)
    {
        int draw = Mix(seed, salt);
        int later = district switch { District.Industrial or District.Military => 38, District.Suburbs or District.OldTown => 52, _ => 48 };
        return Mix(seed, roll) % 100 < later ? BaseVariants + (draw % (count - BaseVariants)) : draw % BaseVariants;
    }

    /// <summary>Chooses the looks of a floor of a city; see <see cref="ForZone(ZoneInfo, BuildingType)"/>.</summary>
    public static SurfaceLook[] ForZone(ZoneInfo zone, CityMap city)
        => ForZone(zone, zone.BuildingId >= 0 && zone.BuildingId < city.Buildings.Count ? city.Buildings[zone.BuildingId].Type : BuildingType.House);

    /// <summary>Chooses the look of every section of a floor, in the order of <see cref="ZoneInfo.Sections"/>. A room never copies the wall or floor variant of a room of the same type beside it.</summary>
    public static SurfaceLook[] ForZone(ZoneInfo zone, BuildingType kind)
    {
        SurfaceLook[] looks = new SurfaceLook[zone.Sections.Count];
        for (int i = 0; i < looks.Length; i++)
        {
            RoomSection section = zone.Sections[i];
            SurfaceLook look = Choose(section.Type, kind, zone.District, section.Seed);
            for (int j = 0; j < i; j++)
            {
                RoomSection other = zone.Sections[j];
                if (other.Type != section.Type || !Touches(section, other))
                {
                    continue;
                }

                if (looks[j].Wall == look.Wall)
                {
                    look = look with { Wall = (look.Wall + 1 + (Mix(section.Seed, 4) % 3)) % WallVariants };
                }

                if (looks[j].Floor == look.Floor)
                {
                    look = look with { Floor = (look.Floor + 1 + (Mix(section.Seed, 5) % 3)) % FloorVariants };
                }
            }

            looks[i] = look;
        }

        return looks;
    }

    internal static int Mix(int value, int salt)
    {
        uint h = ((uint)value * 2654435761u) ^ ((uint)(salt + 1) * 0x85EBCA6Bu);
        h ^= h >> 15;
        h *= 0x2C1B3C6Du;
        h ^= h >> 12;
        h *= 0x297A2D39u;
        h ^= h >> 15;
        return (int)(h & 0x7FFFFFFF);
    }

    private static bool Touches(RoomSection a, RoomSection b)
    {
        bool overlapX = a.X0 < b.X1 - 1f && b.X0 < a.X1 - 1f;
        bool overlapY = a.Y0 < b.Y1 - 1f && b.Y0 < a.Y1 - 1f;
        return (overlapY && (MathF.Abs(a.X0 - b.X1) < 2f || MathF.Abs(b.X0 - a.X1) < 2f)) || (overlapX && (MathF.Abs(a.Y0 - b.Y1) < 2f || MathF.Abs(b.Y0 - a.Y1) < 2f));
    }
}
