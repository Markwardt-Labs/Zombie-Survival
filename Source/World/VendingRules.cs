namespace Markwardt.ZombieSurvival;

/// <summary>The vending machines of rooms and sidewalks: they are broken open rather than searched, and hold snacks and cans whatever kind of container the city was generated with. The kind of the generated container is left as it is, so saves and city generation do not change.</summary>
public static class VendingRules
{
    /// <summary>The prop id of the machine of a room.</summary>
    public static readonly string IndoorProp = "vending_machine";

    /// <summary>The prop id of the single machine of a sidewalk.</summary>
    public static readonly string SidewalkProp = "street_vending";

    /// <summary>The prompt to break a machine open.</summary>
    public static readonly string Prompt = "E  Smash the vending machine";

    /// <summary>The seconds of work it takes to break a machine open, before difficulty and skill.</summary>
    public static readonly float SmashSeconds = 2f;

    /// <summary>The sound everyone near hears when the front of a machine gives.</summary>
    public static readonly string Sound = "glassbreak";

    /// <summary>Returns whether a prop is a machine that can be broken open.</summary>
    public static bool IsMachine(string propId)
        => propId == IndoorProp || propId == SidewalkProp;

    /// <summary>Returns the prop id a container of a place stands for, or an empty text when it stands for none.</summary>
    public static string PropIdOf(ZoneInfo zone, ContainerInfo container)
    {
        if (zone.HasStreetProps)
        {
            return container.PropIndex >= 0 && container.PropIndex < zone.StreetProps.Count ? zone.StreetProps[container.PropIndex].Id : string.Empty;
        }

        return zone.Props.FirstOrDefault(p => p.Index == container.PropIndex)?.Def.Id ?? string.Empty;
    }

    /// <summary>Returns the kind of container a thing is looted as: a machine holds what vending machines hold.</summary>
    public static ContainerKind LootKind(string propId, ContainerKind kind)
        => IsMachine(propId) ? ContainerKind.Vending : kind;

    /// <summary>Returns the kind of container a container of a place is looted as.</summary>
    public static ContainerKind LootKind(ZoneInfo zone, ContainerInfo container)
        => LootKind(PropIdOf(zone, container), container.Kind);

    /// <summary>Returns whether one machine of a double machine on a sidewalk has been broken into (the left one is 0): the other stands sold out, since neither has anything left to take.</summary>
    public static bool PairBroken(int look, int machine)
        => (look % 3) switch
        {
            0 => machine == 1,
            2 => machine == 0,
            _ => true,
        };
}
