namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Sets up a trader in the start street, walks to the stall, opens the trade panel, buys a deal, then brings zombies near and checks that trading stops.</summary>
    private async Task Trade(GameWorld world)
    {
        int zone = world.City.StartZone;
        float lane = CityMap.LaneY;
        world.DebugTeleport(zone, new Vector2(700f, lane));
        await Wait(0.5);
        world.DebugTrader(zone, 900f);
        await Wait(1.2);
        TradeVisit trader = world.Trader!;
        GD.Print($"trader {trader.Name} visit={trader.Id} district={trader.District} at={trader.Position} deals={trader.Offers.Count}");
        foreach (TradeOffer offer in trader.Offers)
        {
            GD.Print($"  {TradeStack.Describe(offer.Ask)} -> {offer.Give.Describe()} x{offer.Stock}{(offer.Special ? " (rare)" : string.Empty)} values {ItemValues.Of(offer.Ask)} vs {ItemValues.Of(offer.Give.Item) * offer.Give.Count}");
        }

        Shot("trade_arrival");
        world.DebugTeleport(zone, new Vector2(900f, lane + 8f));
        await Wait(0.9);
        GD.Print($"prompt at the stall: '{world.PromptText}'");
        Shot("trade_stall");
        foreach (TradeOffer offer in trader.Offers.Where(o => !o.Special).Take(3))
        {
            foreach (TradeStack stack in offer.Ask)
            {
                world.DebugGive(stack.Item, stack.Count);
            }
        }

        await Tap(GameInput.Interact);
        await Wait(0.5);
        GD.Print($"panel open={world.Hud.AnyPanelOpen} overflow={world.Hud.PanelOverflow} rect={world.Hud.PanelRect}");
        Shot("trade_panel");
        int index = trader.Offers.FindIndex(o => world.TradeBlocker(o) == null);
        TradeOffer chosen = trader.Offers[index];
        string give = chosen.Give.Item;
        int before = world.Local.Bag.CountOf(give);
        int stock = chosen.Stock;
        world.BuyOffer(index);
        await Wait(0.6);
        GD.Print($"bought {chosen.Give.Describe()}: bag {before} -> {world.Local.Bag.CountOf(give)}, stock {stock} -> {world.Trader!.Offers[index].Stock}");
        Shot("trade_bought");
        world.Hud.CloseOpenPanel();
        await Wait(0.3);
        world.DebugSpawnAt(zone, new Vector2(1120f, lane), 2);
        await Wait(0.5);
        GD.Print($"with zombies near: prompt='{world.PromptText}' blocker={world.TradeZombieBlocker()}");
        Shot("trade_zombies");
        world.Lighting.Cycle.Set(21.5f);
        world.DebugTeleport(zone, new Vector2(900f, lane + 20f));
        await Wait(1.2);
        Shot("trade_night");
    }
}
