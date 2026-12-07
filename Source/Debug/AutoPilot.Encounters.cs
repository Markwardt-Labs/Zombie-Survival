namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Visits one street encounter of each kind with a screenshot, and then plays a few of them through.</summary>
    private async Task Encounters(GameWorld world)
    {
        world.Lighting.Cycle.Set(12f);
        List<EncounterPlan> plans = [.. world.StreetEncounters.Plans.GroupBy(p => p.Kind).Select(g => g.First())];
        GD.Print($"encounters: {world.StreetEncounters.Plans.Count} planned, kinds {string.Join(",", plans.Select(p => p.Kind))}");
        foreach (EncounterPlan plan in plans)
        {
            world.DebugClearZone(plan.Zone);
            world.DebugTeleport(plan.Zone, new Vector2(plan.Anchor.X - 70f, CityMap.LaneY));
            await Wait(1.2);
            Shot($"encounters_{plan.Kind.ToString().ToLowerInvariant()}");
        }

        await Visit(world, plans, EncounterKind.Traveler, [("bandage", 2)], "traveler");
        await Visit(world, plans, EncounterKind.Dog, [], "dog", 4.4);
        await Visit(world, plans, EncounterKind.Radio, [], "radio", 4.4);
        await Visit(world, plans, EncounterKind.Shrine, [("cloth", 1)], "shrine");
        await Visit(world, plans, EncounterKind.Soldier, [("bandage", 2), ("medkit", 1)], "soldier", 3.5);
    }

    private async Task Visit(GameWorld world, List<EncounterPlan> plans, EncounterKind kind, (string Item, int Count)[] give, string name, double hold = 1.0)
    {
        EncounterPlan? plan = plans.FirstOrDefault(p => p.Kind == kind);
        if (plan == null)
        {
            GD.Print($"encounters: no {kind} in this city");
            return;
        }

        foreach ((string item, int count) in give)
        {
            world.DebugGive(item, count);
        }

        EncounterSpot spot = plan.Spots[0];
        world.DebugTeleport(plan.Zone, spot.Point + new Vector2(-14f, 0f));
        await Wait(0.9);
        GD.Print($"encounters: {kind} prompt='{world.PromptText}'");
        Shot($"encounters_{name}_prompt");
        await Tap(GameInput.Interact);
        await Wait(hold + 1.0);

        GD.Print($"encounters: {kind} done={world.StreetEncounters.State(plan).Done}");
        Shot($"encounters_{name}_after");
    }

    /// <summary>Builds a base with a contract board, opens the panel, takes jobs, shows the tracker and hands one in.</summary>
    private async Task Contracts(GameWorld world)
    {
        world.Lighting.Cycle.Set(12f);
        CityMap city = world.City;
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.4);
        world.DebugBaseWithBoard();
        await Wait(0.6);
        (int Zone, float X)? board = world.DebugBoardSpot();
        GD.Print($"contracts: board={board} level={world.Contracts.Level} offers={string.Join(" | ", world.Contracts.Offers.Select(o => ContractText.Title(o, world.ContractPlace)))}");
        if (board == null)
        {
            return;
        }

        world.DebugTeleport(board.Value.Zone, new Vector2(board.Value.X - 40f, room.Floor.Position.Y + 24f));
        await Wait(0.8);
        Shot("contracts_board");
        world.DebugTeleport(board.Value.Zone, new Vector2(board.Value.X, room.Floor.Position.Y + 24f));
        await Wait(0.6);
        GD.Print($"contracts: prompt='{world.PromptText}'");
        await Tap(GameInput.Interact);
        await Wait(0.8);
        Shot("contracts_panel");
        foreach (int id in world.Contracts.Offers.Select(o => o.Id).Take(2).ToList())
        {
            world.ContractAction("accept", id);
            await Wait(0.5);
        }

        world.Hud.RefreshContracts();
        await Wait(0.5);
        Shot("contracts_taken");
        world.Hud.CloseOpenPanel();
        await Wait(0.8);
        Shot("contracts_tracker");
        foreach (Contract job in world.Contracts.Active.ToList())
        {
            world.DebugFinishContract(job.Id);
        }

        world.DebugReputation(140);
        await Wait(0.8);
        GD.Print($"contracts: tracker ready, level={world.Contracts.Level}");
        world.DebugTeleport(board.Value.Zone, new Vector2(board.Value.X, room.Floor.Position.Y + 24f));
        await Wait(0.6);
        await Tap(GameInput.Interact);
        await Wait(0.8);
        Shot("contracts_ready");
        foreach (Contract job in world.Contracts.Active.ToList())
        {
            world.ContractAction("turnin", job.Id);
            await Wait(0.5);
        }

        world.Hud.RefreshContracts();
        await Wait(0.6);
        Shot("contracts_done");
        GD.Print($"contracts: reputation={world.Contracts.Reputation} level={world.Contracts.Level} completed={world.Contracts.Completed} bag={string.Join(",", world.Local.Bag.Slots.Where(s => s != null).Select(s => $"{s!.Id}x{s.Count}"))}");
        world.Hud.CloseOpenPanel();
        world.Hud.OpenJournalContracts();
        await Wait(0.8);
        Shot("contracts_journal");
    }
}
