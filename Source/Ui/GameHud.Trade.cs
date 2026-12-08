namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private static readonly Color rareColor = new(1f, 0.82f, 0.4f);

    private static readonly Color shortColor = new(0.78f, 0.45f, 0.4f);

    /// <summary>Opens the trade panel of the trader who is in the street, if there is one.</summary>
    public void OpenTrade()
    {
        if (openPanel == null && dialogue == null && world.Trader != null)
        {
            Open(new ModalPanel("Trade", BuildTrade, ClosePanel));
        }
    }

    /// <summary>Redraws the trade panel if it is open, or closes it when the trader has left.</summary>
    public void RefreshTrade()
    {
        if (openPanel is not { Title: "Trade" })
        {
            return;
        }

        if (world.Trader == null)
        {
            ClosePanel();
        }
        else
        {
            openPanel.Refresh();
        }
    }

    /// <summary>Closes whatever panel is open.</summary>
    public void CloseOpenPanel()
        => ClosePanel();

    private Control BuildTrade(ModalPanel panel)
    {
        TradeVisit trader = world.Trader!;
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(560, 0) };
        box.AddThemeConstantOverride("separation", 3);
        box.AddChild(UiKit.Label($"{trader.Name}, wandering trader", 13, UiKit.Text));
        string? zombies = world.TradeZombieBlocker();
        box.AddChild(zombies != null ? UiKit.Label(zombies, 11, UiKit.Danger) : UiKit.Label("Barter only: nothing here is money, and every deal asks a quarter more than it is worth.", 10, UiKit.Muted));
        box.AddChild(new HSeparator());
        for (int i = 0; i < trader.Offers.Count; i++)
        {
            box.AddChild(TradeRow(trader.Offers[i], i));
        }

        box.AddChild(new HSeparator());
        box.AddChild(UiKit.Label("The trader leaves when the time is up. Whatever is left unsold goes with them.", 10, UiKit.Muted));
        return box;
    }

    private Control TradeRow(TradeOffer offer, int index)
    {
        string? blocker = world.TradeBlocker(offer);
        bool affordable = TradeRules.CanPay(world.Local.Bag, offer.Ask);
        HBoxContainer line = new() { CustomMinimumSize = new Vector2(0, 26) };
        line.AddThemeConstantOverride("separation", 6);
        HBoxContainer ask = new() { CustomMinimumSize = new Vector2(250, 0) };
        ask.AddThemeConstantOverride("separation", 6);
        foreach (TradeStack stack in offer.Ask)
        {
            ask.AddChild(StackView(stack, offer.Special ? rareColor : affordable ? UiKit.Text : shortColor, world.Local.Bag.CountOf(stack.Item)));
        }

        line.AddChild(ask);
        line.AddChild(UiKit.Label("for", 10, UiKit.Muted));
        HBoxContainer give = new() { CustomMinimumSize = new Vector2(150, 0) };
        give.AddChild(StackView(offer.Give, offer.Special ? rareColor : UiKit.Accent, -1));
        line.AddChild(give);
        Label stock = UiKit.Label(offer.Stock > 0 ? $"x{offer.Stock}" : "sold", 11, offer.Stock > 0 ? UiKit.Muted : UiKit.Danger);
        stock.CustomMinimumSize = new Vector2(34, 0);
        line.AddChild(stock);
        Button buy = UiKit.Button(offer.Special ? "Rare" : "Buy", () => world.BuyOffer(index), 48, 22);
        buy.Disabled = blocker != null;
        buy.TooltipText = blocker ?? string.Empty;
        line.AddChild(buy);
        return line;
    }

    private static Control StackView(TradeStack stack, Color color, int have)
    {
        HBoxContainer view = new();
        view.AddThemeConstantOverride("separation", 2);
        view.AddChild(new TextureRect { ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, Texture = ArtLibrary.ItemIcon(stack.Item), CustomMinimumSize = new Vector2(20, 20), MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
        Label label = UiKit.Label($"{stack.Count} {ItemCatalog.Get(stack.Item).Name}", 10, color);
        label.MouseFilter = Control.MouseFilterEnum.Pass;
        label.TooltipText = have >= 0 ? $"{ItemCatalog.Get(stack.Item).Description}\nYou have {have}." : ItemCatalog.Get(stack.Item).Description;
        view.AddChild(label);
        return view;
    }
}
