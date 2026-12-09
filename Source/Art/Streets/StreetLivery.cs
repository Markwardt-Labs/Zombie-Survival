namespace Markwardt.ZombieSurvival;

/// <summary>Which look a parked car, van or truck of a street is drawn in. Part of them wear a livery of their district. It is a draw time choice from the prop's own seed, so generation, colliders and saves are unchanged and every peer sees the same.</summary>
public static class StreetLivery
{
    /// <summary>Look numbers from here up are district liveries.</summary>
    public static readonly int First = 1000;

    /// <summary>How many liveries each district has for each liveried vehicle.</summary>
    public static readonly int PerDistrict = 2;

    private static readonly int spacing = 8;

    /// <summary>Returns whether a vehicle prop has district liveries.</summary>
    public static bool Has(string id)
        => Share(id) > 0f;

    /// <summary>Returns the share of the placed props of an id that wear a district livery.</summary>
    public static float Share(string id)
        => id switch
        {
            "car_van" or "truck" => 0.55f,
            "car_sedan" => 0.35f,
            _ => 0f,
        };

    /// <summary>Returns the look number of a district's livery.</summary>
    public static int Of(District district, int sub)
        => First + ((int)district * spacing) + sub;

    /// <summary>Returns whether a look number is a district livery.</summary>
    public static bool IsLivery(int look)
        => look >= First;

    /// <summary>Returns the district of a livery look.</summary>
    public static District DistrictOf(int look)
        => (District)((look - First) / spacing);

    /// <summary>Returns which of the district's liveries a livery look is.</summary>
    public static int SubOf(int look)
        => (look - First) % spacing;

    /// <summary>Returns the look of a placed street prop of a district: an ordinary look below <see cref="StreetArt.Variants"/> or a livery.</summary>
    public static int Look(string id, int seed, District district)
    {
        float share = Share(id);
        if (share > 0f)
        {
            SeededRandom random = SeededRandom.From(seed, 818);
            if (random.Float() < share)
            {
                return Of(district, random.Int(0, PerDistrict));
            }
        }

        return seed % StreetArt.Variants(id);
    }
}
