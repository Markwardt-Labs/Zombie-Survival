namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    // Making something is work: the maker bends to it with the tool of the station, the station breathes steam or throws sparks, and the finished piece then lies out on the station for a few seconds. Peers in the zone see the same through the host.
    private void ShowCrafted(Recipe recipe)
    {
        CrewTool tool = CraftWork.ToolFor(recipe.Station, recipe.Engineers);
        Local.StartWork(tool, CraftWork.WorkSeconds);
        if (recipe.Station == null)
        {
            return;
        }

        if (views.TryGetValue(Local.Zone, out ZoneView? view))
        {
            view.ShowMade(recipe.Station, recipe.Output, tool);
        }

        if (IsHost)
        {
            BroadcastMade(Local.PeerId, Local.Zone, recipe.Station, recipe.Output, tool);
        }
        else
        {
            RpcId(1, nameof(RpcMadeAsk), recipe.Station, recipe.Output, (int)tool);
        }
    }

    // A craft that kept its materials leaves the spare piece on the station beside the finished one, so the saving is something to see.
    private void ShowCraftSpare(string itemId)
    {
        if (views.TryGetValue(Local.Zone, out ZoneView? view))
        {
            view.ShowSpare(itemId);
        }

        if (IsHost)
        {
            BroadcastSpare(Local.PeerId, Local.Zone, itemId);
        }
        else
        {
            RpcId(1, nameof(RpcSpareAsk), itemId);
        }
    }

    private void BroadcastSpare(int maker, int zone, string itemId)
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcSpareShown), maker, zone, itemId);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSpareAsk(string itemId)
    {
        int sender = Multiplayer.GetRemoteSenderId();
        if (!IsHost || !built || !ItemCatalog.Exists(itemId) || !Players.TryGetValue(sender, out PlayerActor? maker))
        {
            return;
        }

        if (views.TryGetValue(maker.Zone, out ZoneView? view))
        {
            view.ShowSpare(itemId);
        }

        BroadcastSpare(sender, maker.Zone, itemId);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSpareShown(int maker, int zone, string itemId)
    {
        if (built && !IsHost && maker != Local.PeerId && ItemCatalog.Exists(itemId) && views.TryGetValue(zone, out ZoneView? view))
        {
            view.ShowSpare(itemId);
        }
    }

    private void BroadcastMade(int maker, int zone, string station, string itemId, CrewTool tool)
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcMadeShown), maker, zone, station, itemId, (int)tool);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcMadeAsk(string station, string itemId, int tool)
    {
        int sender = Multiplayer.GetRemoteSenderId();
        if (!IsHost || !built || !CraftWork.Accepts(station, itemId) || !Players.TryGetValue(sender, out PlayerActor? maker))
        {
            return;
        }

        CrewTool shown = CraftWork.ToolFromWire(tool);
        if (views.TryGetValue(maker.Zone, out ZoneView? view))
        {
            view.ShowMade(station, itemId, shown);
        }

        BroadcastMade(sender, maker.Zone, station, itemId, shown);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcMadeShown(int maker, int zone, string station, string itemId, int tool)
    {
        if (!built || IsHost || maker == Local.PeerId || !CraftWork.Accepts(station, itemId) || !views.TryGetValue(zone, out ZoneView? view))
        {
            return;
        }

        view.ShowMade(station, itemId, CraftWork.ToolFromWire(tool));
    }
}
