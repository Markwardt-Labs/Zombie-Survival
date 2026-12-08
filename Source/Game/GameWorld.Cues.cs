namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<(CueKind, string), double> popTimes = [];

    /// <summary>Shows a pop over the local player alone, such as a glint for experience.</summary>
    public void ShowPop(CueKind kind, string argument = "")
    {
        if (Local == null || !built)
        {
            return;
        }

        ShowPopLocal(kind, Local.Zone, Local.Position + new Vector2(0f, -28f), argument);
    }

    /// <summary>Shows the pulse of a base station: the prop brightens and a spark rises from it, or the spark rises over the player when the prop is not in view. Local only.</summary>
    public void ShowStation(string project)
    {
        if (Local == null || !built)
        {
            return;
        }

        BaseSpot? spot = BaseSpots.FirstOrDefault(s => s.Project == project);
        if (spot != null && spot.Zone == Local.Zone && views.TryGetValue(spot.Zone, out ZoneView? view) && view.BasePropTop(project) is { } top)
        {
            if (PopAllowed(CueKind.Station, project))
            {
                view.PulseBaseProp(project);
                SpawnPop(CueKind.Station, string.Empty, spot.Zone, top + new Vector2(0f, -4f));
            }

            return;
        }

        ShowPop(CueKind.Station, project);
    }

    /// <summary>Shows a pop at a place on every machine (host only).</summary>
    public void BroadcastPop(CueKind kind, int zone, Vector2 position, string argument = "")
    {
        ShowPopLocal(kind, zone, position, argument);
        if (HasPeers)
        {
            Rpc(nameof(RpcPop), (int)kind, zone, position, argument);
        }
    }

    /// <summary>Shows what a deposit into the stash looks like: the good rises from the stash prop, on every machine (host only).</summary>
    public void BroadcastDeposit(string item)
    {
        BaseSpot? stash = BaseSpots.FirstOrDefault(s => s.Prop == BaseProp.Stash);
        if (stash != null)
        {
            float spread = (((item.Length * 7) + item[0]) % 5 - 2) * 6f;
            BroadcastPop(CueKind.Deposit, stash.Zone, new Vector2(stash.Foot.X + spread, stash.SortY - stash.Info.Height - 2f), item);
        }
    }

    // Puts a harvested good into the storage and lets it rise from the stash prop on every machine (host only).
    private void DepositGood(string item, int amount)
    {
        Manor.Deposit(item, amount);
        BroadcastDeposit(item);
    }

    /// <summary>Shows the meal of the base: each kind of food eaten rises from the table, the hearth or the stove, whichever the base has first (host only).</summary>
    private void BroadcastMeal(IEnumerable<string> eaten)
    {
        BaseSpot? table = BaseSpots.FirstOrDefault(s => s.Prop == BaseProp.FeastTable) ?? BaseSpots.FirstOrDefault(s => s.Prop == BaseProp.Hearth) ?? BaseSpots.FirstOrDefault(s => s.Prop == BaseProp.Stove);
        if (table == null)
        {
            return;
        }

        int index = 0;
        foreach (string item in eaten.Take(3))
        {
            BroadcastPop(CueKind.Plate, table.Zone, new Vector2(table.Foot.X + ((index++ - 1) * 9f), table.SortY - table.Info.Height - 2f), item);
        }
    }

    private bool PopAllowed(CueKind kind, string key)
    {
        double last = popTimes.GetValueOrDefault((kind, key), -100.0);
        int alive = GetTree().GetNodesInGroup(CuePop.CueGroup).Count;
        if (!CueRules.May(kind, playTime - last, alive))
        {
            return false;
        }

        popTimes[(kind, key)] = playTime;
        if (popTimes.Count > 64)
        {
            popTimes.Clear();
        }

        return true;
    }

    private void ShowPopLocal(CueKind kind, int zone, Vector2 position, string argument)
    {
        if (Local == null || zone != Local.Zone || zone < 0 || zone >= City.Zones.Count || !PopAllowed(kind, kind is CueKind.Deposit or CueKind.Plate ? argument : string.Empty))
        {
            return;
        }

        if (kind == CueKind.Beam)
        {
            position = new Vector2(Local.Position.X + 140f, Local.Position.Y - 30f);
        }

        SpawnPop(kind, kind == CueKind.Station ? string.Empty : argument, zone, position);
    }

    private void SpawnPop(CueKind kind, string argument, int zone, Vector2 position)
        => EntityParent(zone).AddChild(new CuePop(kind, argument, position));

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
    private void RpcPop(int kind, int zone, Vector2 position, string argument)
    {
        if (built && Enum.IsDefined((CueKind)kind) && !CueRules.IsPrivate((CueKind)kind))
        {
            ShowPopLocal((CueKind)kind, zone, position, argument);
        }
    }
}
