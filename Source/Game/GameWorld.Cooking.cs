namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    // How often the host sends the fires again while something cooks, so the others never drift far from what it knows.
    private static readonly float cookSyncSeconds = 3f;

    private float cookSyncTimer;

    // Cooks what is on a fire for a moment, as fast as the flames it still has.
    private static void Cook(Campfire fire, float dt)
    {
        float heat = CookRules.Heat(CampfireRules.Stage(fire.Left));
        foreach (CookPiece piece in fire.Food)
        {
            piece.Cooked += dt * heat;
        }
    }

    // Host only: keeps the others' food in step, and leaves what is on a fire that is going out lying where it burned.
    private void HostCookingTick(float dt)
    {
        foreach (Campfire fire in campfires.Where(f => f.Left <= 0f && f.Food.Count > 0))
        {
            HostSpill(fire.Zone, fire.Position, SpillState.Stacks(fire.Food.SelectMany(CookRules.Yield).ToList()));
            fire.Food.Clear();
        }

        cookSyncTimer += dt;
        if (cookSyncTimer >= cookSyncSeconds && campfires.Any(f => f.Food.Count > 0))
        {
            cookSyncTimer = 0f;
            BroadcastCampfires();
        }
    }

    private Campfire? CampfireInReach(ZoneInfo zone, Vector2 position)
        => zone.Kind == ZoneKind.Street ? campfires.Where(f => f.Zone == zone.Id && CampfireRules.CanSit(position, f.Position)).MinBy(f => position.DistanceSquaredTo(f.Position)) : null;

    // The first thing in the bag that can go on a fire as it stands.
    private CookDish? NextDish(Campfire fire)
        => Local.Bag.Slots.Select(s => s == null ? null : CookRules.For(s.Id, Local.Bag.CountOf, fire.Food)).FirstOrDefault(d => d != null);

    private static string DishName(string output)
        => ItemCatalog.Get(output).Name.ToLowerInvariant();

    // What E and R do beside a fire: take off what is done first, else put something on, else sit.
    private Interaction? CampfireInteraction(ZoneInfo zone, Vector2 position)
    {
        Campfire? fire = CampfireInReach(zone, position);
        string seatPrompt = sitting ? "Get up" : "Sit by the fire";
        Action seat = sitting ? StandUp : SitDown;
        if (fire == null)
        {
            return sitting ? new Interaction { Prompt = "E  Get up", Primary = StandUp, Icon = ActionIcon.Fire, Anchor = SelfAnchor } : null;
        }

        ActionAnchor anchor = new(fire.Position, 34f);
        int id = fire.Id;
        CookDish? next = NextDish(fire);
        if (CookRules.NextReady(fire.Food) is { } ready)
        {
            string what = CookRules.StageOf(ready) == CookStage.Burnt ? "burnt food" : DishName(ready.Dish);
            return new Interaction
            {
                Prompt = $"E  Take the {what} off the fire",
                Primary = () => TakeFood(id, ready.Place),
                Icon = ActionIcon.Take,
                Anchor = anchor,
                SecondaryPrompt = next != null ? $"R  Cook {DishName(next.Output)}" : $"R  {seatPrompt}",
                Secondary = next != null ? () => PutOnFire(id, next) : seat,
                SecondaryIcon = ActionIcon.Fire,
            };
        }

        if (next != null)
        {
            return new Interaction { Prompt = $"E  Cook {DishName(next.Output)}", Primary = () => PutOnFire(id, next), Icon = ActionIcon.Use, Anchor = anchor, SecondaryPrompt = $"R  {seatPrompt}", Secondary = seat, SecondaryIcon = ActionIcon.Fire };
        }

        Interaction rest = new() { Prompt = $"E  {seatPrompt}", Primary = seat, Icon = ActionIcon.Fire, Anchor = sitting ? SelfAnchor : anchor };
        if (fire.Food.MaxBy(p => p.Cooked) is not { } early)
        {
            return rest;
        }

        return rest with { SecondaryPrompt = $"R  Take the {DishName(early.Dish)} off early", Secondary = () => TakeFood(id, early.Place), SecondaryIcon = ActionIcon.Take, Anchor = anchor };
    }

    // The number key of a raw food by a fire puts it on instead of eating it raw.
    private bool TryUseCookItem(ItemDef def)
    {
        if (!CookRules.IsRaw(def.Id) || CampfireInReach(City.Zones[Local.Zone], Local.Position) is not { } fire || CookRules.For(def.Id, Local.Bag.CountOf, fire.Food) is not { } dish)
        {
            return false;
        }

        PutOnFire(fire.Id, dish);
        return true;
    }

    private void PutOnFire(int fire, CookDish dish)
    {
        if (!CookRules.CanMake(dish, Local.Bag.CountOf) || campfires.FirstOrDefault(f => f.Id == fire) is not { } at || CookRules.FreePlace(at.Food, dish.Style) < 0)
        {
            return;
        }

        foreach ((string item, int count) in dish.Inputs)
        {
            Local.Bag.Remove(item, count);
        }

        BagChanged();
        TendFire(at);
        if (IsHost)
        {
            HostPutOnFire(Local.PeerId, fire, dish.Output);
        }
        else
        {
            RpcId(1, nameof(RpcPutOnFire), fire, dish.Output);
        }
    }

    private void TakeFood(int fire, int place)
    {
        if (campfires.FirstOrDefault(f => f.Id == fire) is not { } at || at.Food.FirstOrDefault(p => p.Place == place) is not { } piece)
        {
            return;
        }

        if (CookRules.IsReady(CookRules.StageOf(piece)))
        {
            GrantXp(SkillKind.Crafting, 2);
        }

        TendFire(at);
        if (IsHost)
        {
            HostTakeFood(Local.PeerId, fire, place, piece.Dish);
        }
        else
        {
            RpcId(1, nameof(RpcTakeFood), fire, place, piece.Dish);
        }
    }

    // The hands that reach to the fire, seen by everyone; a sitter reaches from the log without getting up.
    private void TendFire(Campfire fire)
    {
        if (!sitting)
        {
            Local.FaceRight(fire.Position.X >= Local.Position.X);
            Local.StartWork(CrewTool.Hand, FieldUseLook.SetSeconds);
        }
    }

    private bool CanTend(int peer, Campfire fire)
        => Players.TryGetValue(peer, out PlayerActor? player) && !player.Dead && player.Zone == fire.Zone && player.Position.DistanceTo(fire.Position) <= CampfireRules.SitRadius + 40f;

    // What goes on has already left the cook's bag: hang it, or give it back.
    private void HostPutOnFire(int peer, int fire, string output)
    {
        if (CookRules.Find(output) is not { } dish)
        {
            return;
        }

        Campfire? at = campfires.FirstOrDefault(f => f.Id == fire && f.Left > 0f);
        int place = at == null ? -1 : CookRules.FreePlace(at.Food, dish.Style);
        if (at == null || place < 0 || !CanTend(peer, at))
        {
            SendLoot(peer, [.. dish.Inputs]);
            return;
        }

        at.Food.Add(new CookPiece { Place = place, Dish = output });
        BroadcastCampfires();
    }

    private void HostTakeFood(int peer, int fire, int place, string output)
    {
        if (campfires.FirstOrDefault(f => f.Id == fire) is not { } at || at.Food.FirstOrDefault(p => p.Place == place && p.Dish == output) is not { } piece || !CanTend(peer, at))
        {
            return;
        }

        at.Food.Remove(piece);
        if (CookRules.IsReady(CookRules.StageOf(piece)))
        {
            CountLiving("campfiremeals");
        }

        SendLoot(peer, CookRules.Yield(piece));
        BroadcastCampfires();
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPutOnFire(int fire, string output)
    {
        if (IsHost && built)
        {
            HostPutOnFire(Multiplayer.GetRemoteSenderId(), fire, output);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTakeFood(int fire, int place, string output)
    {
        if (IsHost && built)
        {
            HostTakeFood(Multiplayer.GetRemoteSenderId(), fire, place, output);
        }
    }
}
