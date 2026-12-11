namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly float waterReachY = 22f;

    private static readonly float waterHostReach = 110f;

    private readonly Dictionary<string, int> waterDrawn = [];

    private readonly Dictionary<int, IReadOnlyList<WaterSpot>> waterSpots = [];

    /// <summary>Returns every piece of a zone that holds water.</summary>
    public IReadOnlyList<WaterSpot> WaterIn(int zoneId)
    {
        if (!waterSpots.TryGetValue(zoneId, out IReadOnlyList<WaterSpot>? list))
        {
            waterSpots[zoneId] = list = FindWater(City.Zones[zoneId]);
        }

        return list;
    }

    /// <summary>Returns the water of one piece of a zone, or null when it holds none.</summary>
    public WaterSpot? WaterAt(int zoneId, int index)
    {
        foreach (WaterSpot spot in WaterIn(zoneId))
        {
            if (spot.Index == index)
            {
                return spot;
            }
        }

        return null;
    }

    /// <summary>Returns how a water source stands now.</summary>
    public WaterState WaterStateOf(WaterSpot spot)
    {
        int drawn = waterDrawn.GetValueOrDefault(spot.Key);
        int capacity = WaterRules.Capacity(spot.Kind, spot.Seed, spot.Look, Campaign.IsConnected(SourceKind.Water));
        return new WaterState(capacity, WaterRules.Left(capacity, drawn), WaterRules.Foul(spot.Kind, spot.PropId, spot.Seed, spot.Look, SafeWater), drawn > 0);
    }

    /// <summary>Returns whether the fountain under a jet no longer plays: dry, or running brown or green, which the clear jet would belie.</summary>
    public bool FountainStopped(int zoneId, Vector2 jet)
    {
        foreach (WaterSpot spot in WaterIn(zoneId))
        {
            if (spot.Kind is WaterSourceKind.Fountain or WaterSourceKind.Pool && Math.Abs(spot.Foot.X - jet.X) <= spot.Width / 2f && jet.Y <= spot.Foot.Y && jet.Y >= spot.Foot.Y - spot.Height - 8f)
            {
                WaterState state = WaterStateOf(spot);
                return state.Dry || state.Foul;
            }
        }

        return false;
    }

    private List<WaterSpot> FindWater(ZoneInfo zone)
    {
        List<WaterSpot> found = [];
        if (zone.Id == City.Manor.YardZone)
        {
            // The fountain before the house is scenery and not a prop, so it counts from below zero, where no prop is.
            int index = -1;
            foreach (YardDecor decor in City.Manor.Scenery.Where(d => d.Kind == "fountain"))
            {
                found.Add(new WaterSpot(zone.Id, index--, WaterSourceKind.Pool, WaterRules.ManorFountain, 0, 0, decor.Foot, ManorScenery.FountainSize.X, ManorScenery.FountainSize.Y));
            }
        }

        if (zone.HasStreetProps)
        {
            HashSet<int> hidden = City.HiddenProps(zone);
            for (int i = 0; i < zone.StreetProps.Count; i++)
            {
                StreetProp prop = zone.StreetProps[i];
                string drawnId = StreetPropCatalog.DrawnId(zone.StreetProps, i);
                if (!hidden.Contains(i) && WaterRules.KindOf(drawnId) is { } kind)
                {
                    StreetPropDef def = StreetPropCatalog.Get(drawnId);
                    int look = StreetLivery.Look(drawnId, StreetLooks.Seed(zone.StreetProps, i), zone.District);
                    found.Add(new WaterSpot(zone.Id, i, kind, drawnId, prop.Seed, look, prop.Position, def.Width, def.Height));
                }
            }

            return found;
        }

        foreach (PlacedProp prop in zone.Props)
        {
            if (WaterRules.KindOf(prop.Def.Id) is { } kind)
            {
                found.Add(new WaterSpot(zone.Id, prop.Index, kind, prop.Def.Id, prop.Seed, RoomLooks.Of(zone, prop), new Vector2(prop.X, prop.FootY), prop.Def.Width, prop.Def.Height));
            }
        }

        return found;
    }

    // The source in reach of a point, the nearest one.
    private WaterSpot? WaterNear(ZoneInfo zone, Vector2 position)
    {
        WaterSpot? best = null;
        float bestScore = float.MaxValue;
        foreach (WaterSpot spot in WaterIn(zone.Id))
        {
            // A piece against the back wall is drunk from in front of it.
            Vector2 use = zone.HasStreetProps ? spot.Foot : new Vector2(spot.Foot.X, Math.Min(spot.Foot.Y + 12f, zone.Floor.End.Y - 2f));
            float score = ContainerReach.Score(use, position);
            if (score < bestScore && Math.Abs(use.X - position.X) <= (spot.Width / 2f) + 10f && Math.Abs(use.Y - position.Y) <= waterReachY && (zone.HasStreetProps || PointSeen(zone.Id, use)))
            {
                best = spot;
                bestScore = score;
            }
        }

        return best;
    }

    private bool CanFill => Local.Bag.CountOf("bottle") > 0;

    private bool WantsDrink => Survival.Water < WaterRules.WantsBelow || Survival.Temperature >= SurvivalRules.HotAt;

    // E drinks and R fills a bottle; somebody who wants no drink fills with E, so a limited source is not spent on a full stomach. A source is only offered to someone who could use it, so a full survivor with no bottle sees no marker on every hydrant.
    private Interaction? WaterInteraction(ZoneInfo zone, Vector2 position)
    {
        if (WaterNear(zone, position) is not { } spot || (!WantsDrink && !CanFill))
        {
            return null;
        }

        WaterState state = WaterStateOf(spot);
        if (state.Dry)
        {
            return null;
        }

        ActionAnchor anchor = new(spot.Foot, spot.Height);
        string name = WaterRules.Name(spot.Kind);
        string from = state.Foul ? $"foul {name}" : name;
        if (!WantsDrink)
        {
            return new Interaction { Prompt = $"E  Fill a bottle at the {from}", Primary = () => BeginFill(spot), Icon = ActionIcon.Fill, Anchor = anchor };
        }

        return new Interaction
        {
            Prompt = $"E  Drink from the {from}",
            Primary = () => BeginDrink(spot),
            Icon = ActionIcon.Drink,
            Anchor = anchor,
            SecondaryPrompt = CanFill ? "R  Fill a bottle" : null,
            Secondary = CanFill ? () => BeginFill(spot) : null,
            SecondaryIcon = CanFill ? ActionIcon.Fill : ActionIcon.None,
        };
    }

    // Why a thirsty survivor gets nothing here. Only offered when nothing else is, so a dry tap never stands in the way of a door or a find.
    private Interaction? DryWaterInteraction(ZoneInfo zone, Vector2 position)
        => Survival.Water <= SurvivalRules.ThirstyAt && WaterNear(zone, position) is { } spot && WaterStateOf(spot).Dry
            ? Interaction.Refused($"The {WaterRules.Name(spot.Kind)} is dry", ActionIcon.Drink, new ActionAnchor(spot.Foot, spot.Height))
            : null;

    // Beside something else, such as the cupboard under a sink, the water takes the second key when it is free.
    private Interaction? WithWater(Interaction? found, ZoneInfo zone, Vector2 position)
    {
        if (found == null)
        {
            return WaterInteraction(zone, position);
        }

        if (found.Secondary != null || found.SecondaryPrompt != null || WaterNear(zone, position) is not { } spot || WaterStateOf(spot).Dry || (!WantsDrink && !CanFill))
        {
            return found;
        }

        bool fill = !WantsDrink;
        return found with
        {
            SecondaryPrompt = fill ? "R  Fill a bottle" : $"R  Drink from the {WaterRules.Name(spot.Kind)}",
            Secondary = fill ? () => BeginFill(spot) : () => BeginDrink(spot),
            SecondaryIcon = fill ? ActionIcon.Fill : ActionIcon.Drink,
        };
    }

    private void BeginDrink(WaterSpot spot)
    {
        if (!Local.Busy && !searching)
        {
            Local.FaceRight(spot.Foot.X >= Local.Position.X);
            BeginHold(() => SendWater(spot, false), WaterRules.DrinkSeconds, CrewTool.Handful, "gulp");
        }
    }

    private void BeginFill(WaterSpot spot)
    {
        if (!Local.Busy && !searching && CanFill)
        {
            Local.FaceRight(spot.Foot.X >= Local.Position.X);
            BeginHold(() => SendWater(spot, true), WaterRules.FillSeconds, CrewTool.FillBottle, "splash");
        }
    }

    private void SendWater(WaterSpot spot, bool fill)
    {
        if (IsHost)
        {
            HostDrawWater(Local.PeerId, spot.Zone, spot.Index, fill);
        }
        else
        {
            if (fill)
            {
                // The host looks for the bottle in the bag it knows, so it must know it as it is now.
                SendInventoryNow();
            }

            RpcId(1, nameof(RpcDrawWater), spot.Zone, spot.Index, fill);
        }
    }

    // The host counts every draw, so two survivors cannot both take the last of it.
    private void HostDrawWater(int peer, int zoneId, int index, bool fill)
    {
        if (!Players.TryGetValue(peer, out PlayerActor? player) || player.Dead || player.Zone != zoneId || WaterAt(zoneId, index) is not { } spot || player.Position.DistanceTo(spot.Foot) > waterHostReach)
        {
            return;
        }

        WaterState state = WaterStateOf(spot);
        bool own = peer == Multiplayer.GetUniqueId();
        // Somebody else may have had the last of it, or the bottle left the bag while the hands were busy.
        if (state.Dry || (fill && !HasBottle(peer)))
        {
            string why = state.Dry ? "It's run dry." : "No bottle to fill.";
            if (own)
            {
                LocalSay(why);
            }
            else
            {
                RpcId(peer, nameof(RpcWaterRefused), why);
            }

            return;
        }

        int drawn = WaterRules.Drawn(state.Capacity, waterDrawn.GetValueOrDefault(spot.Key));
        waterDrawn[spot.Key] = drawn;
        if (HasPeers)
        {
            Rpc(nameof(RpcWaterDrawn), spot.Key, drawn);
        }

        if (own)
        {
            ReceiveWater(fill, state.Foul, spot.Kind);
        }
        else
        {
            RpcId(peer, nameof(RpcWaterGranted), fill, state.Foul, (int)spot.Kind);
        }

        if (fill)
        {
            SendGrant(peer, WaterRules.Filled(state.Foul), 1);
        }
    }

    private bool HasBottle(int peer)
    {
        if (peer == Multiplayer.GetUniqueId())
        {
            return CanFill;
        }

        Inventory bag = new();
        bag.Load(HostBag(peer).Bag);
        return bag.CountOf("bottle") > 0;
    }

    // What a granted draw does to the survivor who made it, on their own machine.
    private void ReceiveWater(bool fill, bool foul, WaterSourceKind kind)
    {
        if (fill)
        {
            if (Local.Bag.Remove("bottle", 1))
            {
                BagChanged();
            }

            return;
        }

        Survival.Consume(new Nutrition(Water: WaterRules.DrinkWater));
        float chance = WaterRules.SickChance(foul) * SkillRules.SicknessFactor(Skills.Level(SkillKind.Medicine));
        if (chance > 0f && GD.Randf() < chance)
        {
            Illness.Sicken(IllnessRules.SickSeconds);
        }

        if (foul)
        {
            LocalSay(WaterRules.Piped(kind) ? "Tastes of rust." : "That water was green.");
        }
        else
        {
            NoteProgress(ProgressEvent.SafeDrink);
        }
    }

    private void LoadWater(Dictionary<string, int>? drawn)
    {
        foreach (KeyValuePair<string, int> pair in drawn ?? [])
        {
            waterDrawn[pair.Key] = pair.Value;
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDrawWater(int zoneId, int index, bool fill)
    {
        if (IsHost && built && zoneId >= 0 && zoneId < City.Zones.Count)
        {
            HostDrawWater(Multiplayer.GetRemoteSenderId(), zoneId, index, fill);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcWaterDrawn(string key, int drawn)
    {
        waterDrawn[key] = drawn;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcWaterRefused(string why)
    {
        if (built)
        {
            LocalSay(why);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcWaterGranted(bool fill, bool foul, int kind)
    {
        if (built)
        {
            ReceiveWater(fill, foul, (WaterSourceKind)kind);
        }
    }

    /// <summary>Gets the key of the source in reach of the local player, or null, for automated runs.</summary>
    public string? DebugWaterTarget => WaterNear(City.Zones[Local.Zone], Local.Position)?.Key;

    /// <summary>Returns the drinks drawn from the source of one piece, for automated runs.</summary>
    public int DebugWaterDrawn(int zoneId, int index)
        => waterDrawn.GetValueOrDefault($"{zoneId}:{index}");
}
