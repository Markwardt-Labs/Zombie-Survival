namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    // Every prop reaction still running anywhere, so a machine that was not in the street (or not yet in the game) can show it with its age.
    private readonly List<LiveScene> liveScenes = [];

    private int sceneZone = -1;

    /// <summary>Returns the mark a building shows on its front: scratches while its dead are inside, deep ones with a cracked pane for a horde or a living guardian, a chalk cross once they are gone.</summary>
    public FacadeMark MarkOf(BuildingInfo building)
        => WorldMarkRules.FacadeMarkOf(InfestationRules.Effective(building.Infestation, InfestationRules.IsStartBlock(City, building)), clearedBuildings.Contains(building.Id), building.IsManor, IsPlaceBuilding(building.Id), Elites.In(building.Id) is { } elite && !Elites.IsKilled(elite.Source));

    private void RefreshGuardedFronts()
    {
        foreach (EliteSpawn elite in Elites.Plan)
        {
            RefreshFacadeMark(elite.Building);
        }
    }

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
        if (zone < 0 || zone >= City.Zones.Count || !City.Zones[zone].IsStreetLike)
        {
            return;
        }

        liveScenes.RemoveAll(s => Over(s) || (WorldSceneRules.Renewed(kind) && s.Kind == kind && s.Zone == zone && Math.Abs(s.Position.X - position.X) < WorldSceneRules.SameSpot));
        LiveScene scene = new() { Zone = zone, Kind = kind, Position = position, Target = target, Started = SceneClock };
        liveScenes.Add(scene);
        if (Local != null && zone == Local.Zone)
        {
            ShowLiveScene(scene);
        }
    }

    private static double SceneClock => Time.GetTicksMsec() / 1000.0;

    private static bool Over(LiveScene scene)
        => !WorldSceneRules.Replays(scene.Kind, (float)(SceneClock - scene.Started));

    private void ShowLiveScene(LiveScene scene)
    {
        scene.Shown = true;
        WorldScene? shown = EnsureView(scene.Zone).ShowScene(scene.Kind, scene.Position, scene.Target);
        shown?.Skip((float)(SceneClock - scene.Started));
    }

    // Builds the reactions of a street the local player has just walked or joined into that this machine has not built yet.
    private void TickLiveScenes()
    {
        if (Local == null || Local.Zone == sceneZone)
        {
            return;
        }

        sceneZone = Local.Zone;
        liveScenes.RemoveAll(Over);
        foreach (LiveScene scene in liveScenes.Where(s => s.Zone == sceneZone && !s.Shown))
        {
            ShowLiveScene(scene);
        }
    }

    // The reactions still running, for a client who joins (host side).
    private List<SceneSync> ScenesToSync()
        => liveScenes.Where(s => !Over(s)).Select(s => new SceneSync { Zone = s.Zone, Kind = (int)s.Kind, X = s.Position.X, Y = s.Position.Y, TargetX = s.Target.X, TargetY = s.Target.Y, Age = (float)(SceneClock - s.Started) }).ToList();

    private void LoadScenes(IEnumerable<SceneSync> scenes)
    {
        foreach (SceneSync sync in scenes.Where(s => s.Zone >= 0 && s.Zone < City.Zones.Count && Enum.IsDefined((WorldSceneKind)s.Kind)))
        {
            liveScenes.Add(new LiveScene { Zone = sync.Zone, Kind = (WorldSceneKind)sync.Kind, Position = new Vector2(sync.X, sync.Y), Target = new Vector2(sync.TargetX, sync.TargetY), Started = SceneClock - Math.Max(0f, sync.Age) });
        }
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

    private sealed class LiveScene
    {
        public int Zone { get; init; }

        public WorldSceneKind Kind { get; init; }

        public Vector2 Position { get; init; }

        public Vector2 Target { get; init; }

        public double Started { get; init; }

        public bool Shown { get; set; }
    }
}
