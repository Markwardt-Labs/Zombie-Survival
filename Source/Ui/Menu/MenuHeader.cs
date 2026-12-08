namespace Markwardt.ZombieSurvival;

/// <summary>What the menu header shows: the district the local player is in with smaller facts about where and when.</summary>
public sealed record MenuHeaderInfo(string District, string Place, string Clock, int Day, string Weather);

/// <summary>Builds the text of the menu header from the zone of the local player. It reads only the city map and plain values.</summary>
public static class MenuHeader
{
    /// <summary>Describes where the player is: the district name of the zone (a tunnel shows what kind it is), the place inside it, the clock, the day and any weather.</summary>
    public static MenuHeaderInfo Describe(CityMap city, int zoneId, float hour, int day, WorldEventKind weather)
    {
        ZoneInfo zone = city.Zones[zoneId];
        string district = DistrictName(city, zone.District);
        string title;
        string place;
        switch (zone.Kind)
        {
            case ZoneKind.Tunnel:
                title = TunnelTitle(zone.Access);
                place = zone.Name.Length > 0 ? $"{zone.Name}, to {district}" : $"To {district}";
                break;
            case ZoneKind.Room:
                BuildingInfo building = city.Buildings[zone.BuildingId];
                title = district;
                place = zone.Name.Length > 0 ? zone.Name : building.Name.Length > 0 ? building.Name : "Indoors";
                break;
            case ZoneKind.Roof:
                title = district;
                place = zone.Name.Length > 0 ? zone.Name : "Rooftop";
                break;
            case ZoneKind.Yard:
                title = district;
                place = zone.Name.Length > 0 ? zone.Name : "Manor yard";
                break;
            default:
                title = district;
                place = zone.Name.Length > 0 ? zone.Name : "Street";
                break;
        }

        return new MenuHeaderInfo(title, place, ClockText(hour), Math.Max(1, day), WeatherText(weather));
    }

    /// <summary>Returns the name of a district as the campaign knows it.</summary>
    public static string DistrictName(CityMap city, District district)
        => city.Info(district)?.Name ?? district.ToString();

    /// <summary>Returns the title shown for a tunnel by how it is crossed.</summary>
    public static string TunnelTitle(AccessType access)
        => access switch
        {
            AccessType.Subway => "Subway Tunnel",
            AccessType.Sewer => "Sewers",
            AccessType.LargeSewer => "Large Sewer",
            AccessType.Catacomb => "Catacombs",
            AccessType.Rubble => "Collapsed Streets",
            _ => "Tunnel",
        };

    /// <summary>Returns the clock as 24 hour text.</summary>
    public static string ClockText(float hour)
    {
        int minutes = (int)Math.Floor(((hour % 24f) + 24f) % 24f * 60f);
        return $"{minutes / 60 % 24:00}:{minutes % 60:00}";
    }

    /// <summary>Returns the weather word of an active world event, or an empty text when it is not weather.</summary>
    public static string WeatherText(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Storm => "Storm",
            WorldEventKind.ColdSnap => "Cold snap",
            WorldEventKind.Blackout => "Blackout",
            WorldEventKind.Fog => "Fog",
            WorldEventKind.Heatwave => "Heatwave",
            WorldEventKind.Thunderstorm => "Thunderstorm",
            WorldEventKind.PowerOutage => "Power outage",
            _ => string.Empty,
        };
}
