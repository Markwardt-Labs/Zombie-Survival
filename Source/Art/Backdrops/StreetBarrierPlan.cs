namespace Markwardt.ZombieSurvival;

/// <summary>What stands along the near edge of a street.</summary>
public enum BarrierStyle
{
    /// <summary>Steel chain link under a top rail.</summary>
    ChainLink,

    /// <summary>A weathered white picket fence.</summary>
    Picket,

    /// <summary>Two rough timber rails on posts.</summary>
    SplitRail,

    /// <summary>Wrought iron bars with spear tips on a stone kerb.</summary>
    IronRailing,

    /// <summary>A galvanized crash barrier.</summary>
    GuardRail,

    /// <summary>Movable steel crowd control frames.</summary>
    CrowdBarrier,

    /// <summary>Orange plastic safety netting on stakes.</summary>
    SafetyNet,

    /// <summary>Wire mesh under a coil of razor wire.</summary>
    RazorWire,

    /// <summary>A painted pipe rail over a striped toe board.</summary>
    PipeRail,

    /// <summary>Timber pilings joined by sagging ropes.</summary>
    MooringRope,
}

/// <summary>One 32 pixel piece of the front barrier of a street.</summary>
/// <param name="Style">What is built here.</param>
/// <param name="Variant">Which picture of the style: below <see cref="StreetBarrierPlan.PlainVariants"/> it is plain, from there on something has happened to it.</param>
/// <param name="Post">Whether the piece carries a post at its left edge.</param>
public readonly record struct BarrierPiece(BarrierStyle Style, int Variant, bool Post);

/// <summary>Chooses the barrier along the near edge of a street from the district and the seed of the street, which every peer has. It is only looks: nothing blocks or is saved.</summary>
public static class StreetBarrierPlan
{
    /// <summary>The number of pictures of each style.</summary>
    public static readonly int Variants = 8;

    /// <summary>The number of pictures with nothing special on them.</summary>
    public static readonly int PlainVariants = 3;

    /// <summary>The number of pieces built in one style before it may change.</summary>
    public static readonly int RunPieces = 12;

    /// <summary>The number of pieces of which one has something on it.</summary>
    public static readonly int DetailSpacing = 6;

    private static readonly (BarrierStyle Style, int Weight)[] suburbs = [(BarrierStyle.Picket, 60), (BarrierStyle.SplitRail, 22), (BarrierStyle.ChainLink, 18)];
    private static readonly (BarrierStyle Style, int Weight)[] midtown = [(BarrierStyle.ChainLink, 40), (BarrierStyle.GuardRail, 35), (BarrierStyle.IronRailing, 25)];
    private static readonly (BarrierStyle Style, int Weight)[] downtown = [(BarrierStyle.GuardRail, 40), (BarrierStyle.CrowdBarrier, 35), (BarrierStyle.IronRailing, 25)];
    private static readonly (BarrierStyle Style, int Weight)[] medical = [(BarrierStyle.SafetyNet, 40), (BarrierStyle.CrowdBarrier, 35), (BarrierStyle.ChainLink, 25)];
    private static readonly (BarrierStyle Style, int Weight)[] military = [(BarrierStyle.RazorWire, 70), (BarrierStyle.ChainLink, 30)];
    private static readonly (BarrierStyle Style, int Weight)[] industrial = [(BarrierStyle.PipeRail, 45), (BarrierStyle.ChainLink, 40), (BarrierStyle.SafetyNet, 15)];
    private static readonly (BarrierStyle Style, int Weight)[] waterfront = [(BarrierStyle.MooringRope, 72), (BarrierStyle.ChainLink, 28)];
    private static readonly (BarrierStyle Style, int Weight)[] oldTown = [(BarrierStyle.IronRailing, 68), (BarrierStyle.SplitRail, 32)];

    /// <summary>Returns the styles a district is fenced with, the most common first.</summary>
    public static IReadOnlyList<(BarrierStyle Style, int Weight)> StylesOf(District district)
        => district switch
        {
            District.Suburbs => suburbs,
            District.Midtown => midtown,
            District.Downtown => downtown,
            District.Medical => medical,
            District.Military => military,
            District.Industrial => industrial,
            District.Waterfront => waterfront,
            _ => oldTown,
        };

    /// <summary>Returns the style of the piece at an index counted in 32 pixel steps from the left end of a street.</summary>
    public static BarrierStyle StyleAt(District district, int seed, int index)
    {
        // The offset is even, so a style always starts on a piece that can carry a post.
        int offset = (int)(Roll(seed, 0, 11) % (uint)(RunPieces / 2)) * 2;
        IReadOnlyList<(BarrierStyle Style, int Weight)> styles = StylesOf(district);
        int total = 0;
        foreach ((BarrierStyle _, int weight) in styles)
        {
            total += weight;
        }

        int point = (int)(Roll(seed, (index + offset) / RunPieces, 23) % (uint)total);
        foreach ((BarrierStyle style, int weight) in styles)
        {
            point -= weight;
            if (point < 0)
            {
                return style;
            }
        }

        return styles[0].Style;
    }

    /// <summary>Returns the piece at an index of a street.</summary>
    public static BarrierPiece At(District district, int seed, int index)
    {
        BarrierStyle style = StyleAt(district, seed, index);
        bool starts = index == 0 || StyleAt(district, seed, index - 1) != style;
        // One piece in every block is special, never its first, so two never touch; the kinds take turns, so none shows twice on a screen.
        int block = index / DetailSpacing;
        bool detail = index % DetailSpacing == 1 + (int)(Roll(seed, block, 31) % (uint)(DetailSpacing - 1));
        int kinds = Variants - PlainVariants;
        int variant = detail
            ? PlainVariants + (int)((Roll(seed, 0, 41) + (uint)block) % (uint)kinds)
            : (int)(Roll(seed, index, 43) % (uint)PlainVariants);
        return new BarrierPiece(style, variant, HasPost(style, index) || (starts && style != BarrierStyle.CrowdBarrier));
    }

    /// <summary>Returns whether a style stands a post on the piece at an index; crowd barriers carry their own legs.</summary>
    public static bool HasPost(BarrierStyle style, int index)
        => style switch
        {
            BarrierStyle.CrowdBarrier => false,
            BarrierStyle.ChainLink or BarrierStyle.RazorWire or BarrierStyle.IronRailing => index % 4 == 0,
            _ => index % 2 == 0,
        };

    private static uint Roll(int seed, int index, int salt)
    {
        unchecked
        {
            uint h = ((uint)seed * 2654435761u) ^ ((uint)index * 2246822519u) ^ ((uint)salt * 3266489917u);
            h ^= h >> 15;
            h *= 2654435769u;
            h ^= h >> 13;
            h *= 3266489917u;
            return h ^ (h >> 16);
        }
    }
}
