namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    /// <summary>Opens the trade panel of the trader who is in the street, if there is one. During a talk it opens over the conversation and closing it goes back to the talk.</summary>
    public void OpenTrade()
    {
        if (npcPanel != null || world.Trader == null || ((openPanel != null || pauseMenu != null) && dialogue == null))
        {
            return;
        }

        panelNote = string.Empty;
        DialogueSpeaker speaker = world.Conversation != null && world.Conversation.Tree.Id == "trader" ? world.ConversationSpeaker! : GameWorld.SpeakerOf(world.Trader);
        ShowNpcPanel(new NpcPanel(speaker, PanelKind.Shop, Cue(speaker), shopSize, leastSize, BuildTrade, () => world.CloseNpcPanel()) { Stall = true });
    }

    /// <summary>Redraws the trade panel if it is open, or closes it when the trader has left.</summary>
    public void RefreshTrade()
    {
        if (npcPanel is not { Stall: true })
        {
            return;
        }

        if (world.Trader == null)
        {
            world.CloseNpcPanel();
        }
        else
        {
            npcPanel.Refresh();
        }
    }

    /// <summary>Closes whatever panel is open.</summary>
    public void CloseOpenPanel()
    {
        if (npcPanel != null)
        {
            world.CloseNpcPanel();
        }

        ClosePanel();
    }

    private PanelContent BuildTrade(PanelArgs args)
    {
        TradeVisit? trader = world.Trader;
        if (trader == null)
        {
            return new PanelContent { Main = new VBoxContainer() };
        }

        string? zombies = world.TradeZombieBlocker();
        List<ShopSection> sections = [new ShopSection("Today's deals", string.Empty, ShopModel.Deals(trader.Offers, world.TradeBlocker))];
        string quote = world.ServiceReply;
        if (world.ServiceBoard is { } swaps)
        {
            sections.AddRange(ShopModel.Counter(swaps));
            quote = quote.Length > 0 ? quote : "Step up. Nothing here is money, and every deal asks a quarter more than it is worth.";
        }
        else if (quote.Length == 0)
        {
            quote = "Nothing here is money, and every deal asks a quarter more than it is worth.";
        }

        IReadOnlyList<BagRow> bag = ShopModel.Bag(BagCounts(), sections.SelectMany(s => s.Rows));
        float mood = TradeMarket.DayMood(world.Seed, world.DayNumber, trader.Offers.Select(o => o.Give.Item));
        string summary = zombies ?? (panelNote.Length > 0 ? panelNote : PanelText.TradeSummary(world.CurrentStanding.Tier, world.CurrentStanding.PriceCut, mood));
        Color color = zombies != null ? MenuTheme.Blood : panelNote.Length > 0 ? MenuTheme.Good : MenuTheme.Muted;
        return ShopView.Build(args, sections, bag, quote, summary, color, Have, row =>
        {
            if (row.FromStall)
            {
                panelNote = $"Bought {row.Goods.Count} {ItemCatalog.Get(row.Goods.Item).Name} for {string.Join(", ", row.Price.Select(p => $"{p.Count} {ItemCatalog.Get(p.Item).Name}"))}.";
                world.BuyOffer(row.Index);
            }
            else if (world.ServiceBoard is { } board)
            {
                panelNote = $"{board.Entries[row.Index].Title}.";
                world.TakeService(row.Index);
            }
        });
    }
}
