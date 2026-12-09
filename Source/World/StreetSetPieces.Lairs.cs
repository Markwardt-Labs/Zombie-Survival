namespace Markwardt.ZombieSurvival;

public static partial class StreetSetPieces
{
    /// <summary>The chance that an eligible street holds each lair prop of its district.</summary>
    private static readonly float lairChance = 0.35f;

    /// <summary>Places the lairs of the big dead (<see cref="LairPlan"/>) from a random of its own after every older pass, at most one of each prop in a street, only where the street has room off the doors and gates.</summary>
    public static void ApplyLairs(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        foreach (string id in LairPlan.PropIds)
        {
            if (!LairPlan.Districts(id).Contains(street.District) || !random.Chance(lairChance))
            {
                continue;
            }

            Row row = StreetPropCatalog.Get(id).Placement == StreetPlacement.Road ? Row.Lower : Row.Front;
            Piece piece = new(id, [new Part(id, 0f, row)]);
            for (int attempt = 0; attempt < 12; attempt++)
            {
                if (TryPlace(street, piece, random, keepClear, band, end))
                {
                    break;
                }
            }
        }
    }
}
