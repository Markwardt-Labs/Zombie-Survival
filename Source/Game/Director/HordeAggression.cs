namespace Markwardt.ZombieSurvival;

/// <summary>How far the active zombies of a horde go to find players: each level hunts everything the one before does.</summary>
public enum HordeAggression : byte
{
    /// <summary>Only players on the streets; the zombies go into a building only behind a player they have spotted.</summary>
    Street = 0,

    /// <summary>Also players on the ground floor of a building: they come in at the front door but not up the stairs.</summary>
    GroundFloor = 1,

    /// <summary>Also players on any floor, rooftops excepted, and players hiding anywhere: they go to the spot and search it.</summary>
    AnyFloor = 2,

    /// <summary>Players wherever they are, rooftops included.</summary>
    Relentless = 3,
}

/// <summary>The kind of place a hunted player stands in, which is what the aggression of a horde looks at.</summary>
public enum HordeSpot : byte
{
    /// <summary>A street, a tunnel or the yard: anywhere outdoors but a roof.</summary>
    Street,

    /// <summary>The ground floor of a building.</summary>
    GroundFloor,

    /// <summary>A floor above the ground floor.</summary>
    UpperFloor,

    /// <summary>The roof of a building.</summary>
    Roof,
}

/// <summary>The pure rules of which players the active zombies of a horde hunt.</summary>
public static class HordeAggressionRules
{
    /// <summary>Returns the kind of place a zone is for the aggression of a horde: rooms by floor, roofs, and everything else as the street.</summary>
    public static HordeSpot SpotOf(ZoneKind kind, int floor)
        => kind switch
        {
            ZoneKind.Roof => HordeSpot.Roof,
            ZoneKind.Room => floor <= 0 ? HordeSpot.GroundFloor : HordeSpot.UpperFloor,
            _ => HordeSpot.Street,
        };

    /// <summary>Returns whether a level of aggression sends the zombies after a player who stands in a kind of zone on a floor. A player the zombie has spotted and is chasing is followed anywhere, which is how a chase goes in through a door; a hidden player is only hunted from <see cref="HordeAggression.AnyFloor"/> on, and on a roof only at the highest level.</summary>
    public static bool CanHunt(HordeAggression aggression, ZoneKind kind, int floor, bool hidden, bool spotted)
        => CanHunt(aggression, SpotOf(kind, floor), hidden, spotted);

    /// <summary>Returns whether a level of aggression sends the zombies after a player in a kind of place; see <see cref="CanHunt(HordeAggression, ZoneKind, int, bool, bool)"/>.</summary>
    public static bool CanHunt(HordeAggression aggression, HordeSpot spot, bool hidden, bool spotted)
    {
        if (hidden)
        {
            return SeeksHidden(aggression) && (spot != HordeSpot.Roof || aggression == HordeAggression.Relentless);
        }

        if (spotted)
        {
            return true;
        }

        return spot switch
        {
            HordeSpot.Street => true,
            HordeSpot.GroundFloor => aggression >= HordeAggression.GroundFloor,
            HordeSpot.UpperFloor => aggression >= HordeAggression.AnyFloor,
            _ => aggression >= HordeAggression.Relentless,
        };
    }

    /// <summary>Returns whether the zombies of a level go after players who hide, which hiding places do not protect from.</summary>
    public static bool SeeksHidden(HordeAggression aggression)
        => aggression >= HordeAggression.AnyFloor;
}
