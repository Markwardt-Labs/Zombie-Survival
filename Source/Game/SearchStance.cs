namespace Markwardt.ZombieSurvival;

/// <summary>How a survivor stands to go through something.</summary>
public enum SearchStance : byte
{
    /// <summary>Down on their haunches over something low: the search of the figure's own sheet.</summary>
    Kneel = 0,

    /// <summary>Bent at the waist over a counter, a desk or a car boot.</summary>
    Stoop = 1,

    /// <summary>Upright and reaching up into a wardrobe, a fridge or a tall shelf.</summary>
    Reach = 2,
}

/// <summary>The pure rules of <see cref="SearchStance"/>: which one a container asks for and how it travels to the other peers.</summary>
public static class SearchStanceRules
{
    /// <summary>The height from the floor to the top of a thing from which a survivor stands up to search it.</summary>
    public static readonly float Tall = 46f;

    /// <summary>The height from the floor to the top of a thing from which a survivor only bends over it.</summary>
    public static readonly float Waist = 30f;

    /// <summary>Returns the stance for a container of a kind whose top is so many pixels off the floor.</summary>
    public static SearchStance For(ContainerKind kind, float top)
        => kind switch
        {
            ContainerKind.Safe or ContainerKind.Luggage => SearchStance.Kneel,
            ContainerKind.Vehicle => SearchStance.Stoop,
            ContainerKind.Trunk => top >= Tall ? SearchStance.Stoop : SearchStance.Kneel,
            _ => top >= Tall ? SearchStance.Reach : top >= Waist ? SearchStance.Stoop : SearchStance.Kneel,
        };

    /// <summary>Returns the stance for a container of a place and where along the floor the thing stands.</summary>
    public static (SearchStance Stance, float X) Of(ZoneInfo zone, ContainerInfo container)
    {
        if (zone.HasStreetProps)
        {
            if (container.PropIndex < 0 || container.PropIndex >= zone.StreetProps.Count)
            {
                return (SearchStance.Kneel, container.UsePoint.X);
            }

            StreetProp street = zone.StreetProps[container.PropIndex];
            float height = StreetPropCatalog.TryGet(street.Id, out StreetPropDef? def) ? def.Height : 0f;
            return (For(container.Kind, height), street.Position.X);
        }

        PlacedProp? prop = zone.Props.FirstOrDefault(p => p.Index == container.PropIndex);
        return prop == null ? (SearchStance.Kneel, container.UsePoint.X) : (For(container.Kind, prop.Def.WallHeight + prop.Def.Height), prop.X);
    }

    /// <summary>Returns the clip the other peers are told for a search in a stance.</summary>
    public static AnimClip ToWire(SearchStance stance)
        => stance switch
        {
            SearchStance.Stoop => AnimClip.SearchStoop,
            SearchStance.Reach => AnimClip.SearchReach,
            _ => AnimClip.Search,
        };

    /// <summary>Splits a clip off the wire back into the clip the figure plays and its stance.</summary>
    public static (AnimClip Clip, SearchStance Stance) FromWire(AnimClip wire)
        => wire switch
        {
            AnimClip.SearchStoop => (AnimClip.Search, SearchStance.Stoop),
            AnimClip.SearchReach => (AnimClip.Search, SearchStance.Reach),
            _ => (wire, SearchStance.Kneel),
        };
}
