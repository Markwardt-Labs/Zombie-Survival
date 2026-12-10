namespace Markwardt.ZombieSurvival;

/// <summary>Where the things put on a base building stand on its painted roof. The facade picture is taller than the roof, since chimneys and aerials stick out of it, so the top of the picture is no place to stand on. Pure.</summary>
public static class RoofStand
{
    /// <summary>Returns the y in the street of the typical roof line of a building, which things hung from its top are measured from.</summary>
    public static float Wall(RoofLine roof)
    {
        List<int> tops = [.. Enumerable.Range(0, roof.Width).Where(roof.Has).Select(roof.TopAt).Order()];
        return CityMap.BaseY - roof.Height + (tops.Count == 0 ? 0 : tops[tops.Count / 2]);
    }

    /// <summary>Returns the y in the street of the feet of something of a size centered on a column of the facade picture: on the lowest roof under it, so no leg hangs in the air, and never so high that it leaves the screen.</summary>
    public static float Feet(RoofLine roof, int column, int width, int height)
    {
        List<int> under = [.. Enumerable.Range(column - (width / 2) + 3, Math.Max(1, width - 6)).Where(roof.Has).Select(roof.TopAt)];
        float feet = under.Count == 0 ? Wall(roof) : CityMap.BaseY - roof.Height + under.Max();
        return Math.Max(feet + 2f, height + 1f);
    }
}
