namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of which marker pieces show on a base, an outpost, a station or a lost outpost.</summary>
public static class BaseMarkerPlan
{
    /// <summary>Returns the pieces of a base: its banner and one addition for each built project that shows from the street.</summary>
    public static List<MarkerPiece> ForBase(IReadOnlyCollection<string> projects)
    {
        List<MarkerPiece> pieces = [MarkerPiece.Banner];
        if (projects.Contains(BaseProjects.Windows) || projects.Contains(BaseProjects.Palisade))
        {
            pieces.Add(MarkerPiece.Sandbags);
        }

        AddIf(pieces, projects, BaseProjects.Palisade, MarkerPiece.Palisade);
        AddIf(pieces, projects, BaseProjects.ElectricFence, MarkerPiece.Fence);
        AddIf(pieces, projects, BaseProjects.Garden, MarkerPiece.Planters);
        AddIf(pieces, projects, BaseProjects.Generator, MarkerPiece.Lamp);
        AddIf(pieces, projects, BaseProjects.Turret, MarkerPiece.Turret);
        AddIf(pieces, projects, BaseProjects.WatchPost, MarkerPiece.WatchPost);
        AddIf(pieces, projects, BaseProjects.RadioRoom, MarkerPiece.Antenna);
        AddIf(pieces, projects, BaseProjects.BeaconTower, MarkerPiece.Beacon);
        AddIf(pieces, projects, BaseProjects.SirenArray, MarkerPiece.Siren);
        AddIf(pieces, projects, BaseProjects.Infirmary, MarkerPiece.CrossSign);
        return pieces;
    }

    /// <summary>Returns the pieces of an outpost: a flag, and a lantern as well at a station or junction.</summary>
    public static List<MarkerPiece> ForOutpost(bool node)
        => node ? [MarkerPiece.Lantern, MarkerPiece.Flag] : [MarkerPiece.Flag];

    /// <summary>Returns the pieces of an outpost the enemy took.</summary>
    public static List<MarkerPiece> ForLost()
        => [MarkerPiece.LostCross];

    /// <summary>Returns a text that changes whenever what is drawn changes, so a marker is only rebuilt when it has to be.</summary>
    public static string Signature(IEnumerable<MarkerPiece> pieces, bool manned)
        => $"{string.Join(',', pieces)}|{(manned ? 'm' : 'u')}";

    private static void AddIf(List<MarkerPiece> pieces, IReadOnlyCollection<string> projects, string project, MarkerPiece piece)
    {
        if (projects.Contains(project))
        {
            pieces.Add(piece);
        }
    }
}
