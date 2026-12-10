namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the sounds that belong to particular places: which things in a room or on a roof make a sound of their own, and what a kind of building or tunnel sounds like when nothing near does.</summary>
public static class PlaceSounds
{
    /// <summary>How near a thing must be to be the one heard, in pixels.</summary>
    public static readonly float Reach = 360f;

    /// <summary>The share of accents that come from a thing near by when there is one.</summary>
    public static readonly float FromThings = 0.7f;

    /// <summary>Returns the sound of a piece of room furniture, or null for a silent one.</summary>
    public static string? OfProp(string propId)
        => propId switch
        {
            "wall_clock" or "grandfather_clock" or "clock_gear_wall" => "clocktick",
            "sink_counter" or "bath_sink" or "bathtub" or "scene_water" => "tapdrip",
            "boiler" or "furnace_boiler" or "pipe_manifold" or "pipe_rack" => "pipeknock",
            "piano" or "upright_piano" => "pianostring",
            "vending_machine" => "vendsettle",
            "washer" or "dryer" => "drumsettle",
            "pew" => "pewcreak",
            "radio_rack" or "radio_table" or "scene_radio" => "static",
            _ => null,
        };

    /// <summary>Returns the sound of a wall fitting, or null for a silent one.</summary>
    public static string? OfFitting(RoomFittingKind kind)
        => kind switch
        {
            RoomFittingKind.Radiator or RoomFittingKind.PipeValve or RoomFittingKind.PipeRun => "pipeknock",
            RoomFittingKind.ChainHoist => "chain_rattle",
            RoomFittingKind.VentGrille => "ventwhistle",
            RoomFittingKind.GoodsShelf or RoomFittingKind.SpiceShelf or RoomFittingKind.UtensilRail => "shelfsettle",
            RoomFittingKind.Leak => "drip",
            _ => null,
        };

    /// <summary>Returns the sound of a piece of roof furniture, or null for a silent one.</summary>
    public static string? OfRoofProp(string propId)
        => propId switch
        {
            "roof_vent" or "roof_turbine" or "roof_ac" => "turbinecreak",
            "roof_antenna" or "roof_radar" or "roof_dish_array" or "roof_flagpole" => "wirewhine",
            "roof_water_tank" => "tankgroan",
            "roof_tarp" or "roof_lean_to" or "roof_clothesline" => "tarpflap",
            "roof_coop" => "pet_coo",
            "roof_duct" or "roof_pipes" => "pipeknock",
            _ => null,
        };

    /// <summary>Returns the things of a room or a roof that make a sound, where they stand; a thing <paramref name="gone"/> says is no longer there makes none.</summary>
    public static IReadOnlyList<PlaceSound> Sources(ZoneInfo zone, IReadOnlyList<RoomFitting> fittings, Func<PlacedProp, bool>? gone = null)
    {
        List<PlaceSound> sources = [];
        if (zone.IsRoom)
        {
            foreach (PlacedProp prop in zone.Props)
            {
                if (OfProp(prop.Def.Id) is { } name && gone?.Invoke(prop) != true)
                {
                    sources.Add(new PlaceSound(name, new Vector2(prop.X, prop.Def.Placement == PropPlacement.Wall ? ZoneInfo.FloorTop : prop.FootY)));
                }
            }

            foreach (RoomFitting fitting in fittings)
            {
                if (OfFitting(fitting.Kind) is { } name)
                {
                    sources.Add(new PlaceSound(name, new Vector2(fitting.Area.GetCenter().X, ZoneInfo.FloorTop)));
                }
            }
        }
        else if (zone.IsRoof)
        {
            foreach (StreetProp prop in zone.StreetProps)
            {
                if (OfRoofProp(prop.Id) is { } name)
                {
                    sources.Add(new PlaceSound(name, prop.Position));
                }
            }
        }

        return sources;
    }

    /// <summary>Returns what is heard in a building when no thing near makes a sound of its own: homes creak, works groan, halls and wards have their own voices.</summary>
    public static string Of(BuildingType building, float roll)
    {
        string[] options = BuildingTypes.InteriorOf(building) switch
        {
            BuildingType.Church => ["pewcreak", "pewcreak", "drip", "wingflap"],
            BuildingType.Theater => ["floorcreak", "pewcreak", "pianostring"],
            BuildingType.Library or BuildingType.School or BuildingType.Bank => ["pewcreak", "floorcreak", "banner_flap"],
            BuildingType.Warehouse or BuildingType.Garage => ["sheetgroan", "sheetgroan", "chain_rattle", "clank"],
            BuildingType.Clinic or BuildingType.Pharmacy or BuildingType.PoliceStation => ["ventwhistle", "shelfsettle", "drip"],
            BuildingType.Office or BuildingType.Highrise => ["ventwhistle", "floorcreak", "shelfsettle"],
            BuildingType.CornerShop or BuildingType.Supermarket or BuildingType.Hardware => ["shelfsettle", "shelfsettle", "bottleroll"],
            BuildingType.Diner or BuildingType.Bar or BuildingType.Bakery or BuildingType.Laundromat => ["shelfsettle", "drip", "bottleroll"],
            _ => ["floorcreak", "floorcreak", "pipeknock", "drip"],
        };
        return Pick(options, roll);
    }

    /// <summary>Returns what is heard in a tunnel by how it is crossed.</summary>
    public static string Tunnel(AccessType access, float roll)
        => Pick(
            access switch
            {
                AccessType.Subway => ["railtick", "railtick", "drip", "clank"],
                AccessType.Sewer => ["ratsqueak", "drips", "ratsqueak", "drip"],
                AccessType.LargeSewer => ["sluiceslap", "sluiceslap", "drips", "clank"],
                _ => ["bonesettle", "bonesettle", "drip", "drips"],
            },
            roll);

    /// <summary>Picks a thing within reach of a listener from a roll of 0 to 1, or null when none is that near.</summary>
    public static PlaceSound? Near(IReadOnlyList<PlaceSound> sources, Vector2 listener, float roll)
    {
        List<PlaceSound> near = [.. sources.Where(s => s.At.DistanceTo(listener) <= Reach)];

        // One kind of thing gets one chance, so a room full of pews or shelves does not drown the one clock.
        List<string> names = [.. near.Select(s => s.Name).Distinct()];
        if (names.Count == 0)
        {
            return null;
        }

        string name = Pick(names, roll);
        return near.Where(s => s.Name == name).MinBy(s => s.At.DistanceTo(listener));
    }

    private static string Pick(IReadOnlyList<string> options, float roll)
        => options[Math.Clamp((int)(roll * options.Count), 0, options.Count - 1)];
}
