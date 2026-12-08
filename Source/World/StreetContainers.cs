namespace Markwardt.ZombieSurvival;

/// <summary>One kind of outdoor prop that can be searched: the container kind it holds, the names it can carry, how long a search takes and the verb of its prompt.</summary>
public sealed record StreetContainerDef(string Prop, ContainerKind Kind, string[] Names, float Seconds, string Verb = "Search");

/// <summary>The searchable props of the streets and tunnels. A street container is a <see cref="ContainerInfo"/> of its zone whose <see cref="ContainerInfo.PropIndex"/> is the index of a <see cref="StreetProp"/>, so it shares the searched set, loot rolls, locks and skill experience of the furniture of buildings.</summary>
public static partial class StreetContainers
{
    private static readonly Dictionary<string, StreetContainerDef> defs = new StreetContainerDef[]
    {
        new("car_sedan", ContainerKind.Vehicle, ["Trunk", "Glove Box"], 3f),
        new("car_van", ContainerKind.Vehicle, ["Trunk", "Glove Box"], 3f),
        new("car_wreck", ContainerKind.Vehicle, ["Trunk", "Glove Box"], 3f),
        new("truck", ContainerKind.Vehicle, ["Glove Box", "Cab"], 3.5f),
        new("army_truck", ContainerKind.Vehicle, ["Cab", "Glove Box"], 3.5f),
        new("army_jeep", ContainerKind.Vehicle, ["Glove Box", "Trunk"], 3f),
        new("mailbox", ContainerKind.Mailbox, ["Mailbox"], 2f),
        new("news_box", ContainerKind.Mailbox, ["Newspaper Box"], 2f),
        new("dumpster", ContainerKind.Dumpster, ["Dumpster"], 3.5f),
        new("trash_bags", ContainerKind.Dumpster, ["Garbage Bags"], 2.5f),
        new("street_vending", ContainerKind.Vending, ["Vending Machine"], 2f, "Smash"),
        new("phone_booth", ContainerKind.Kiosk, ["Phone Booth"], 2.5f),
        new("newsstand", ContainerKind.Kiosk, ["Newsstand"], 3f),
        new("suitcase_st", ContainerKind.Luggage, ["Suitcase"], 2f),
        new("stroller", ContainerKind.Luggage, ["Stroller"], 2f),
        new("cart_street", ContainerKind.Luggage, ["Shopping Cart"], 2.5f),
        new("boxes_st", ContainerKind.Cargo, ["Boxes"], 2.5f),
        new("crate_pile", ContainerKind.Cargo, ["Crates"], 3f),
        new("utility_box", ContainerKind.Maintenance, ["Utility Box"], 3f),
        new("ambulance_wreck", ContainerKind.CrashCart, ["Ambulance"], 3.5f),
        new("duffel_st", ContainerKind.Luggage, ["Duffel Bag"], 2f),
        new("cargo_crate", ContainerKind.Cargo, ["Cargo Crate"], 3.5f),
        new("bus_locker", ContainerKind.StreetLocker, ["Bus Stop Locker"], 3f),
        new("army_crate", ContainerKind.MilitaryCrate, ["Supply Crate"], 4f),
        new("crash_cart_st", ContainerKind.CrashCart, ["Crash Cart"], 3f),
        new("maint_box", ContainerKind.Maintenance, ["Maintenance Box"], 3f),
        new("toolbox_st", ContainerKind.Maintenance, ["Toolbox"], 2.5f),
        new("emergency_locker", ContainerKind.StreetLocker, ["Emergency Locker"], 3f),
        new("ticket_machine", ContainerKind.Kiosk, ["Ticket Machine"], 2.5f, "Smash"),
        new("subway_kiosk", ContainerKind.Kiosk, ["Subway Kiosk"], 3.5f),
        new("reliquary_chest", ContainerKind.Reliquary, ["Reliquary Chest"], 4f),
        new("roof_ac", ContainerKind.Maintenance, ["AC Unit", "Vent Housing"], 3f),
        new("roof_locker", ContainerKind.StreetLocker, ["Maintenance Locker"], 3f),
        new("roof_crate", ContainerKind.Cargo, ["Supply Crate"], 3f),
        new("taxi", ContainerKind.Vehicle, ["Trunk", "Glove Box"], 3f),
        new("police_car", ContainerKind.Vehicle, ["Trunk", "Glove Box"], 3f),
        new("pickup", ContainerKind.Vehicle, ["Truck Bed", "Glove Box"], 3f),
        new("tow_truck", ContainerKind.Vehicle, ["Cab", "Glove Box"], 3.5f),
        new("mail_truck", ContainerKind.Cargo, ["Mail Sacks", "Parcels"], 3f),
        new("ambulance", ContainerKind.CrashCart, ["Ambulance"], 3.5f),
        new("ice_cream_truck", ContainerKind.Fridge, ["Freezer"], 3f),
        new("food_cart", ContainerKind.Kiosk, ["Food Cart"], 2.5f),
        new("luggage_heap", ContainerKind.Luggage, ["Luggage"], 2.5f),
    }.ToDictionary(d => d.Prop);

    /// <summary>Gets the props that only exist to be searched, which the planner adds on top of the ordinary street props.</summary>
    public static IReadOnlyList<string> DedicatedIds { get; } = ["duffel_st", "cargo_crate", "bus_locker", "army_crate", "crash_cart_st", "maint_box", "toolbox_st", "emergency_locker", "ticket_machine", "subway_kiosk", "reliquary_chest"];

    /// <summary>Gets every searchable prop.</summary>
    public static IReadOnlyCollection<StreetContainerDef> All => defs.Values;

    /// <summary>Looks up the container description of a street prop id, or null when the prop cannot be searched.</summary>
    public static StreetContainerDef? Of(string propId)
        => defs.GetValueOrDefault(propId);

    /// <summary>Returns the street prop a container of a street or tunnel stands for.</summary>
    public static StreetProp PropOf(ZoneInfo zone, ContainerInfo container)
        => zone.StreetProps[container.PropIndex];

    /// <summary>Returns how a container of a street or tunnel is searched.</summary>
    public static StreetContainerDef DefOf(ZoneInfo zone, ContainerInfo container)
        => defs[PropOf(zone, container).Id];

    /// <summary>Returns the prompt of a street container, such as "E  Search the trunk" or "E  Smash the vending machine".</summary>
    public static string Prompt(ZoneInfo zone, ContainerInfo container)
        => $"E  {DefOf(zone, container).Verb} the {container.Name.ToLowerInvariant()}";

    /// <summary>Returns the seconds the local player holds the key to search a container of a street, before skills shorten it.</summary>
    public static float Seconds(ZoneInfo zone, ContainerInfo container)
        => DefOf(zone, container).Seconds;

    /// <summary>Returns the name a prop gets as a container, picked from its seed.</summary>
    public static string NameOf(StreetContainerDef def, StreetProp prop)
        => def.Names[SeededRandom.From(prop.Seed, 77).Int(0, def.Names.Length)];

    /// <summary>Returns whether a point is inside the search window of a container of a street or tunnel.</summary>
    public static bool Reaches(ZoneInfo zone, ContainerInfo container, Vector2 point)
        => ContainerReach.Reaches(container.UsePoint, StreetPropCatalog.Get(PropOf(zone, container).Id).Width, point);
}
