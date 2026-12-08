namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    /// <summary>Returns whether every zombie that lived in a building has been killed, so its front carries the cleared mark.</summary>
    public bool BuildingCleared(int building)
        => clearedBuildings.Contains(building);

    /// <summary>Returns the mark a building shows on its front: scratches while its dead are inside, a chalk cross once they are gone.</summary>
    public FacadeMark MarkOf(BuildingInfo building)
        => WorldMarkRules.FacadeMarkOf(building.Infestation, clearedBuildings.Contains(building.Id), building.IsManor, IsPlaceBuilding(building.Id));

    /// <summary>Shows a prop reaction at a spot of a street on every machine (host side call).</summary>
    public void BroadcastScene(WorldSceneKind kind, int zone, Vector2 position, Vector2 target = default)
    {
        if (kind == WorldSceneKind.None)
        {
            return;
        }

        ShowSceneLocal(zone, kind, position, target);
        if (HasPeers)
        {
            Rpc(nameof(RpcScene), zone, position, (int)kind, target);
        }
    }

    private void ShowSceneLocal(int zone, WorldSceneKind kind, Vector2 position, Vector2 target)
    {
        if (Local == null || zone != Local.Zone || !City.Zones[zone].IsStreetLike)
        {
            return;
        }

        EnsureView(zone).ShowScene(kind, position, target);
    }

    // Records that a building's dead are all gone and tells the other machines, so every front shows the chalk cross.
    private void MarkBuildingCleared(int building)
    {
        if (!clearedBuildings.Add(building))
        {
            return;
        }

        RefreshFacadeMark(building);
        if (HasPeers)
        {
            Rpc(nameof(RpcBuildingCleared), building);
        }
    }

    private void RefreshFacadeMark(int building)
    {
        if (building >= 0 && building < City.Buildings.Count && views.TryGetValue(City.Buildings[building].Street, out ZoneView? view))
        {
            view.RefreshFacadeMark(building);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcBuildingCleared(int building)
    {
        if (built)
        {
            clearedBuildings.Add(building);
            RefreshFacadeMark(building);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcScene(int zone, Vector2 position, int kind, Vector2 target)
    {
        if (built)
        {
            ShowSceneLocal(zone, (WorldSceneKind)kind, position, target);
        }
    }
}
