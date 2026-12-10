namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of handcarts and bulky salvage: what a load holds, how heavy and loud a cart is, where it may be wheeled and where it is unloaded.</summary>
public static class HaulRules
{
    /// <summary>The loads a cart holds.</summary>
    public static readonly int Capacity = 3;

    /// <summary>How far ahead of the one pushing it the middle of a cart stands.</summary>
    public static readonly float CartAhead = 36f;

    /// <summary>How far ahead of its middle the front board of a cart reaches, which may not be run into anything either.</summary>
    public static readonly float CartNose = 18f;

    /// <summary>How wide and how deep the ground is that a standing cart or a heaped pallet blocks.</summary>
    public static readonly Vector2 BodySize = new(40f, 8f);

    /// <summary>How far to each side of its middle a standing cart can be taken hold of.</summary>
    public static readonly float ReachX = 40f;

    /// <summary>How far in depth a cart or a pile can be reached.</summary>
    public static readonly float ReachY = 20f;

    /// <summary>How close a cart must stand to a pile for the pile to be heaved onto it.</summary>
    public static readonly float LoadRange = 84f;

    /// <summary>How far from a base or outpost door a cart can be unloaded.</summary>
    public static readonly float DoorRange = 90f;

    /// <summary>How close another survivor must be to a pushed cart to lend a shoulder.</summary>
    public static readonly float HelpRange = 56f;

    /// <summary>Returns whether somebody is seen to put their shoulder to a pushed cart: near the pusher, facing the way it goes and not out in front of them.</summary>
    public static bool LendsShoulder(Vector2 pusher, bool pusherRight, Vector2 helper, bool helperRight)
        => pusher.DistanceTo(helper) <= HelpRange && pusherRight == helperRight && (helper.X - pusher.X) * (pusherRight ? 1f : -1f) <= 8f;

    /// <summary>The seconds of heaving one load onto a cart.</summary>
    public static readonly float HeaveSeconds = 3.2f;

    /// <summary>The seconds of carrying a cart's loads indoors.</summary>
    public static readonly float UnloadSeconds = 2.4f;

    /// <summary>The seconds of passing one load down a way underground to be carried home.</summary>
    public static readonly float PassDownSeconds = 3f;

    /// <summary>The seconds of prising a load open where the cart stands.</summary>
    public static readonly float PriseSeconds = 4f;

    /// <summary>The seconds of play before a taken pile has gathered again: three game days.</summary>
    public static readonly double RefillSeconds = 2160.0;

    /// <summary>The seconds between the rumbles of a rolling cart.</summary>
    public static readonly float RumbleSeconds = 0.55f;

    /// <summary>Gets the name of a load as a survivor would say it.</summary>
    public static string Name(SalvageKind kind)
        => kind switch
        {
            SalvageKind.Lumber => "lumber",
            SalvageKind.Masonry => "bricks and sandbags",
            SalvageKind.ScrapIron => "scrap iron",
            SalvageKind.Provisions => "tinned stores",
            SalvageKind.MedicalStores => "medical stores",
            _ => "machine parts",
        };

    /// <summary>Returns what a load adds to the storage when it is wheeled home.</summary>
    public static IReadOnlyList<(string Id, int Count)> Yield(SalvageKind kind)
        => kind switch
        {
            SalvageKind.Lumber => [("planks", 10), ("nails", 8)],
            SalvageKind.Masonry => [("bricks", 8), ("sandbags", 4), ("scrap", 2)],
            SalvageKind.ScrapIron => [("scrap", 12), ("fittings", 3), ("wire", 3)],
            SalvageKind.Provisions => [("beans", 8), ("cleanwater", 5), ("soup", 3)],
            SalvageKind.MedicalStores => [("bandage", 6), ("antiseptic", 3), ("medkit", 1)],
            _ => [("gears", 4), ("springs", 4), ("electronics", 2), ("fuel", 2)],
        };

    /// <summary>Returns what is got by prising a load open where it is, which spoils or leaves behind half.</summary>
    public static List<(string Id, int Count)> Prised(SalvageKind kind)
        => [.. Yield(kind).Select(y => (y.Id, (y.Count + 1) / 2))];

    /// <summary>Returns the factor on walking speed of someone pushing a cart with some loads, with or without a second pair of hands.</summary>
    public static float Speed(int loads, bool helped)
        => Math.Min(0.92f, 0.84f - (0.08f * Math.Clamp(loads, 0, Capacity)) + (helped ? 0.16f : 0f));

    /// <summary>Returns how far a rolling cart is heard.</summary>
    public static float Noise(int loads)
        => 120f + (25f * Math.Clamp(loads, 0, Capacity));

    /// <summary>Returns how far the rattle draws wandering zombies to look.</summary>
    public static float LureRadius(int loads)
        => 170f + (45f * Math.Clamp(loads, 0, Capacity));

    /// <summary>Returns whether a cart can be wheeled through a way between two zones: alleys and open gates, never doors, stairs or ladders.</summary>
    public static bool Passes(GateKind kind)
        => kind is GateKind.Alley or GateKind.ManorGate or GateKind.RubbleEdge;

    /// <summary>Returns whether a cart stands in a zone it can be left in.</summary>
    public static bool CanStandIn(ZoneKind kind)
        => kind is ZoneKind.Street or ZoneKind.Yard or ZoneKind.Tunnel;

    /// <summary>Returns where the middle of a cart stands for someone at its handles, kept on the floor of the zone.</summary>
    public static Vector2 CartPlace(Rect2 floor, Vector2 pusher, bool facingRight)
        => new(Math.Clamp(pusher.X + ((facingRight ? 1f : -1f) * CartAhead), floor.Position.X, floor.End.X - 1f), Math.Clamp(pusher.Y + 0.5f, floor.Position.Y, Math.Max(floor.Position.Y, floor.End.Y - 0.5f)));

    /// <summary>Returns whether the cart of someone at a point has room: neither its middle nor its front may be in a wall or a prop.</summary>
    public static bool CartFits(ZoneInfo zone, Vector2 pusher, bool facingRight)
    {
        Vector2 cart = CartPlace(zone.Floor, pusher, facingRight);
        Vector2 nose = new(Math.Clamp(cart.X + ((facingRight ? 1f : -1f) * CartNose), zone.Floor.Position.X, zone.Floor.End.X - 1f), cart.Y);
        return zone.CanStand(cart) && zone.CanStand(nose);
    }

    /// <summary>Returns the ground a standing cart blocks.</summary>
    public static Rect2 CartBody(Vector2 position)
        => Colliders.Foot(position.X, position.Y, BodySize.X, BodySize.Y);

    /// <summary>Returns the ground a heaped pallet blocks.</summary>
    public static Rect2 PileBody(Vector2 position)
        => Colliders.Foot(position.X, position.Y, BodySize.X, BodySize.Y);

    /// <summary>Returns whether a thing at a point blocks. In front of a door, alley or stairs it does not, so a cart set down there never shuts the way.</summary>
    public static bool Solid(ZoneInfo zone, Vector2 point)
        => !zone.Gates.Any(g => Math.Abs(zone.Standing(g).X - point.X) < g.HalfWidth + (BodySize.X / 2f) + 14f && Math.Abs(zone.Standing(g).Y - point.Y) < 40f);

    /// <summary>Returns whether a way between zones goes below ground, where no cart follows.</summary>
    public static bool GoesBelow(GateKind kind)
        => kind is GateKind.StationStairs or GateKind.Manhole or GateKind.LargeSewer or GateKind.Catacomb;

    /// <summary>Returns whether a point of a street is at the way underground that leads back toward the manor, where loads are passed down to be carried home. The streets that alleys join to the manor have none.</summary>
    public static bool WayHome(CityMap city, ZoneInfo zone, float x)
    {
        if (zone.Kind != ZoneKind.Street)
        {
            return false;
        }

        int home = city.Manor.YardZone;
        int from = city.Distance(zone.Id, home);
        return zone.Gates.Any(g => GoesBelow(g.Kind) && Math.Abs(g.Position - x) <= DoorRange && city.Distance(city.Other(g).ZoneId, home) < from);
    }

    /// <summary>Picks the kind of a load for a district: building goods in the suburbs, medicine in the medical district, parts in the industrial zone.</summary>
    public static SalvageKind Roll(District district, SeededRandom random)
    {
        float[] weights = district switch
        {
            District.Suburbs => [4f, 2f, 1f, 3f, 0.5f, 0.5f],
            District.Midtown => [2f, 3f, 2f, 2f, 1f, 1f],
            District.Downtown => [1f, 2f, 3f, 2f, 1f, 2f],
            District.Medical => [0.5f, 1f, 1f, 2f, 5f, 0.5f],
            District.Military => [1f, 3f, 2f, 3f, 2f, 2f],
            District.Industrial => [2f, 2f, 4f, 0.5f, 0.5f, 5f],
            District.Waterfront => [3f, 1f, 2f, 4f, 0.5f, 1f],
            _ => [2f, 5f, 2f, 2f, 1f, 0.5f],
        };
        float pick = random.Range(0f, weights.Sum());
        for (int i = 0; i < weights.Length; i++)
        {
            pick -= weights[i];
            if (pick < 0f)
            {
                return (SalvageKind)i;
            }
        }

        return SalvageKind.Lumber;
    }
}
