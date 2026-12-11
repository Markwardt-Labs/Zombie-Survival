namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly float canHostReach = 80f;

    private readonly HashSet<string> tippedCans = [];

    /// <summary>Returns whether the trash can that is a street prop of a zone has been tipped out.</summary>
    public bool CanTipped(int zoneId, int prop)
        => tippedCans.Contains(TrashCanRules.Key(zoneId, prop));

    /// <summary>Returns the nearest trash can in reach of a point that can still be tipped out, as the index of its prop, or null.</summary>
    private int? TrashCanNear(ZoneInfo zone, Vector2 position)
    {
        if (!zone.HasStreetProps)
        {
            return null;
        }

        HashSet<int>? hidden = null;
        int? best = null;
        float bestScore = float.MaxValue;
        for (int i = 0; i < zone.StreetProps.Count; i++)
        {
            StreetProp prop = zone.StreetProps[i];
            if (prop.Id != TrashCanRules.PropId || !ContainerReach.Reaches(prop.Position, StreetPropCatalog.Get(prop.Id).Width, position) || !TrashCanRules.CanTip(prop) || CanTipped(zone.Id, i))
            {
                continue;
            }

            hidden ??= City.HiddenProps(zone);
            float score = ContainerReach.Score(prop.Position, position);
            if (score < bestScore && !hidden.Contains(i))
            {
                best = i;
                bestScore = score;
            }
        }

        return best;
    }

    private Interaction? TrashCanInteraction(ZoneInfo zone, Vector2 position)
        => TrashCanNear(zone, position) is { } can
            ? new Interaction
            {
                Prompt = TrashCanRules.Prompt,
                Primary = () => BeginTip(zone, can),
                Icon = ActionIcon.Search,
                Anchor = new ActionAnchor(zone.StreetProps[can].Position, StreetPropCatalog.Get(TrashCanRules.PropId).Height),
            }
            : null;

    private void BeginTip(ZoneInfo zone, int can)
    {
        if (Local.Busy || searching)
        {
            return;
        }

        Local.FaceRight(zone.StreetProps[can].Position.X >= Local.Position.X);
        BeginHold(() => FinishTip(zone, can), TrashCanRules.Seconds * Campaign.SearchMultiplier * SearchTimeFactor);
    }

    private void FinishTip(ZoneInfo zone, int can)
    {
        if (IsHost)
        {
            HostTip(Local.PeerId, zone.Id, can);
        }
        else
        {
            RpcId(1, nameof(RpcTipCan), zone.Id, can);
        }
    }

    // The host decides who got there first, so two survivors cannot both have what one can held.
    private void HostTip(int peer, int zoneId, int can)
    {
        if (!Players.TryGetValue(peer, out PlayerActor? player) || player.Dead || zoneId < 0 || zoneId >= City.Zones.Count)
        {
            return;
        }

        ZoneInfo zone = City.Zones[zoneId];
        if (!zone.HasStreetProps || can < 0 || can >= zone.StreetProps.Count || !TrashCanRules.CanTip(zone.StreetProps[can]) || City.HiddenProps(zone).Contains(can))
        {
            return;
        }

        Vector2 foot = zone.StreetProps[can].Position;
        if (player.Zone != zoneId || player.Position.DistanceTo(foot) > canHostReach)
        {
            TellCan(peer, "Too far from the can.");
            return;
        }

        if (!tippedCans.Add(TrashCanRules.Key(zoneId, can)))
        {
            TellCan(peer, "Somebody already turned that one out.");
            return;
        }

        if (HasPeers)
        {
            Rpc(nameof(RpcCanTipped), zoneId, can);
        }

        ShowCanTipped(zoneId, can);
        BroadcastSound(TrashCanRules.Sound, zoneId, foot);
        float noise = TrashCanRules.NoiseOf(player.Crouched);
        LureZombies(zoneId, foot, noise, foot, TrashCanRules.LureSeconds);
        LoudNoise(zoneId, foot, noise);

        SeededRandom random = SeededRandom.From(Seed, 9800 + zoneId, can);
        List<(string Id, int Count)> loot = Difficulty.Loot(TrashCanRules.Loot(random), random);
        if (loot.Count == 0)
        {
            TellCan(peer, "Nothing but rubbish.");
            return;
        }

        SendLoot(peer, loot);
    }

    private void TellCan(int peer, string words)
    {
        if (peer == Multiplayer.GetUniqueId())
        {
            LocalSay(words);
        }
        else
        {
            RpcId(peer, nameof(RpcCanWords), words);
        }
    }

    private void ShowCanTipped(int zoneId, int can)
    {
        if (views.TryGetValue(zoneId, out ZoneView? view))
        {
            view.TipCan(can, Local != null && Local.Zone == zoneId);
        }
    }

    /// <summary>Raises the dust of something landing, for whoever watches that place.</summary>
    public void SpawnDust(int zoneId, Vector2 at)
        => SpawnFxLocal(zoneId, at, FxKind.Dust);

    private void LoadTippedCans(List<string>? keys)
    {
        foreach (string key in keys ?? [])
        {
            tippedCans.Add(key);
        }

        // A street drawn before the list arrived is brought up to date.
        foreach (ZoneView view in views.Values)
        {
            view.RefreshCans();
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTipCan(int zoneId, int can)
    {
        if (IsHost && built)
        {
            HostTip(Multiplayer.GetRemoteSenderId(), zoneId, can);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcCanTipped(int zoneId, int can)
    {
        tippedCans.Add(TrashCanRules.Key(zoneId, can));
        if (built)
        {
            ShowCanTipped(zoneId, can);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcCanWords(string words)
    {
        if (built)
        {
            LocalSay(words);
        }
    }

    /// <summary>Tips a can out for a player as the host does when their work on it ends, for automated runs.</summary>
    public void DebugTipCan(int peer, int zoneId, int can)
        => HostTip(peer, zoneId, can);
}
