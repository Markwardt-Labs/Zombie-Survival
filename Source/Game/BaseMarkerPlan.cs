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
        if (projects.Contains(BaseProjects.WatchPost) || projects.Contains(BaseProjects.Lookout))
        {
            pieces.Add(MarkerPiece.WatchPost);
        }

        if (projects.Contains(BaseProjects.RadioRoom) || projects.Contains(BaseProjects.RadioNetwork))
        {
            pieces.Add(MarkerPiece.Antenna);
        }

        AddIf(pieces, projects, BaseProjects.BeaconTower, MarkerPiece.Beacon);
        AddIf(pieces, projects, BaseProjects.SirenArray, MarkerPiece.Siren);
        AddIf(pieces, projects, BaseProjects.Infirmary, MarkerPiece.CrossSign);
        return pieces;
    }

    /// <summary>Returns the pieces of an outpost: a flag, and a lantern as well at a station or junction.</summary>
    public static List<MarkerPiece> ForOutpost(bool node)
        => node ? [MarkerPiece.Lantern, MarkerPiece.Flag] : [MarkerPiece.Flag];

    /// <summary>Returns the pieces of an outpost from how it reads: a green flag when linked, amber when cut off, red when blocked, grey when empty. The keeper is a figure of their own (<see cref="CrewActor"/>) at <see cref="MarkerGround.KeeperSpot"/>.</summary>
    public static List<MarkerPiece> ForOutpost(bool node, OutpostFlag flag)
    {
        List<MarkerPiece> pieces = node ? [MarkerPiece.Lantern] : [];
        pieces.Add(flag switch
        {
            OutpostFlag.Cut => MarkerPiece.FlagCut,
            OutpostFlag.Blocked => MarkerPiece.FlagBlocked,
            _ => MarkerPiece.Flag,
        });
        return pieces;
    }

    /// <summary>Returns the pieces of a claimed outpost or node from the campaign: its flag state follows the manning, the chain to the base and the blocked routes.</summary>
    public static List<MarkerPiece> ForOutpostOf(CampaignState campaign, int id, IReadOnlySet<int> network, int fortified = 0)
    {
        List<MarkerPiece> pieces = ForOutpost(CampaignState.IsRouteNode(id), BaseStages.FlagOf(false, campaign.IsManned(id), network.Contains(id), campaign.Blocked.Contains(id)));
        if (CampaignState.IsRouteNode(id) && fortified > 0)
        {
            pieces.Add(Fortification(fortified));
        }

        return pieces;
    }

    /// <summary>Returns the barricade of a fortified station or junction: plain sandbags at the first level, planks across them at the second and a coil of wire on top at the third.</summary>
    public static MarkerPiece Fortification(int level)
        => level switch
        {
            <= 1 => MarkerPiece.Sandbags,
            2 => MarkerPiece.SandbagsPlanked,
            _ => MarkerPiece.SandbagsWired,
        };

    /// <summary>Returns the source buildings that are connected to the network, each with whether its whole group is connected. Nothing for a source the player has not joined to the base.</summary>
    public static Dictionary<int, bool> ConnectedSources(CampaignState campaign)
    {
        Dictionary<int, bool> result = [];
        if (campaign.Base < 0)
        {
            return result;
        }

        foreach ((SourceKind kind, int building) in campaign.Sites)
        {
            if (building == campaign.Base || campaign.Outposts.Contains(building) || !campaign.IsConnected(kind))
            {
                continue;
            }

            bool complete = campaign.IsComplete(SourceCatalog.Of(kind).Group);
            result[building] = result.GetValueOrDefault(building) || complete;
        }

        return result;
    }

    /// <summary>Returns the pieces of a connected source building: a lit sign, and a pennant once its group is complete.</summary>
    public static List<MarkerPiece> ForSource(bool groupComplete)
        => groupComplete ? [MarkerPiece.SourceSign, MarkerPiece.SourceBanner] : [MarkerPiece.SourceSign];

    /// <summary>Returns the pieces of an outpost the enemy took.</summary>
    public static List<MarkerPiece> ForLost()
        => [MarkerPiece.LostCross];

    /// <summary>Returns the y the cross of a lost outpost stands on: its thirty pixels are daubed about the middle of the door, from the top of the door to the ground.</summary>
    public static float LostCrossFoot(float doorTop, float ground)
        => MathF.Round((doorTop + ground) / 2f) + 14f;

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
