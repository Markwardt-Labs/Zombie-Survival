namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private int sceneLooks;

    /// <summary>Returns whether the keepsake of a room scene has been taken, on every machine.</summary>
    public bool SceneTaken(int zone, int prop)
        => searchedSet.Contains(SceneStories.Key(zone, prop));

    // Looking at a scene is free and can be done again; what was left in it is taken once.
    private Interaction? SceneInteraction(ZoneInfo zone, Vector2 position)
    {
        if (zone.BuildingId == Campaign.Base)
        {
            return null;
        }

        foreach (PlacedProp prop in zone.Props)
        {
            if (!PropCatalog.IsScene(prop.Def.Id) || SceneStories.Of(prop.Def.Id) is not { } story || !SceneInReach(zone, prop, position))
            {
                continue;
            }

            if (!Discoveries.Has(DiscoveryFlag.RoomScene) && position == Local.Position)
            {
                Remark(DiscoveryFlag.RoomScene, "Look at this. Somebody left in the middle of things.");
            }

            bool taken = SceneTaken(zone.Id, prop.Index);
            return new Interaction
            {
                Prompt = $"E  Look at the {prop.Def.Name.ToLowerInvariant()}",
                Primary = () => LookAtScene(zone.Id, prop, story),
                Icon = ActionIcon.Read,
                Anchor = PropAnchor(prop),
                SecondaryPrompt = taken ? null : $"R  Take the {story.Thing}",
                Secondary = taken ? null : () => TakeFromScene(zone.Id, prop.Index),
                SecondaryIcon = ActionIcon.Take,
            };
        }

        return null;
    }

    private bool SceneInReach(ZoneInfo zone, PlacedProp prop, Vector2 position)
        => Math.Abs(prop.UsePoint.X - position.X) <= (prop.Def.Width / 2f) + 8f && Math.Abs(prop.UsePoint.Y - position.Y) <= 16f && PointSeen(zone.Id, prop.UsePoint);

    private void LookAtScene(int zone, PlacedProp prop, SceneStory story)
        => LocalSay(SceneTaken(zone, prop.Index) ? story.After : sceneLooks++ % 2 == 0 ? story.First : story.Second);

    private void TakeFromScene(int zone, int prop)
    {
        if (IsHost)
        {
            HostTakeFromScene(Multiplayer.GetUniqueId(), zone, prop);
        }
        else
        {
            RpcId(1, nameof(RpcTakeFromScene), zone, prop);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTakeFromScene(int zone, int prop)
    {
        if (IsHost && built)
        {
            HostTakeFromScene(Multiplayer.GetRemoteSenderId(), zone, prop);
        }
    }

    private void HostTakeFromScene(int peer, int zone, int prop)
    {
        if (zone < 0 || zone >= City.Zones.Count || City.Zones[zone] is not { IsRoom: true } floor || prop < 0 || prop >= floor.Props.Count || floor.BuildingId == Campaign.Base
            || SceneStories.Of(floor.Props[prop].Def.Id) is not { } story || !Players.TryGetValue(peer, out PlayerActor? player) || player.Zone != zone || SceneTaken(zone, prop))
        {
            return;
        }

        string key = SceneStories.Key(zone, prop);
        searchedSet.Add(key);
        if (HasPeers)
        {
            Rpc(nameof(RpcSceneTaken), key);
        }

        CountLiving("keepsakes");
        BroadcastSound("click", zone, player.Position);
        SendGrant(peer, story.Item, story.Count);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSceneTaken(string key)
    {
        if (built)
        {
            searchedSet.Add(key);
        }
    }
}
