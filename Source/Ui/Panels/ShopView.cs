namespace Markwardt.ZombieSurvival;

/// <summary>Builds the content of the shop panel: the goods of the stall or counter as rows with their prices in items, and beside them the bag with what each thing is worth. The rows are data; the buttons call back into the world.</summary>
public static class ShopView
{
    /// <summary>Builds the content for a width from sections of deals and the bag.</summary>
    public static PanelContent Build(PanelArgs args, IReadOnlyList<ShopSection> sections, IReadOnlyList<BagRow> bag, string quote, string summary, Color summaryColor, Func<string, int> have, Action<ShopRow> take)
    {
        VBoxContainer list = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        list.AddThemeConstantOverride("separation", 3);
        PanelContent content = new() { Main = list, Quote = quote, Summary = summary, SummaryColor = summaryColor };
        bool titled = sections.Count(s => s.Rows.Count > 0) > 1;
        foreach (ShopSection section in sections.Where(s => s.Rows.Count > 0))
        {
            if (titled)
            {
                list.AddChild(PanelParts.Header(section.Title));
            }

            foreach (ShopRow row in section.Rows)
            {
                list.AddChild(Row(content, row, have, take));
            }
        }

        if (content.Rows.Count == 0)
        {
            list.AddChild(PanelParts.Quote("Nothing is offered right now."));
        }

        if (args.Columns)
        {
            content.Side = Side(bag);
        }
        else
        {
            list.AddChild(Strip(bag));
        }

        return content;
    }

    private static Control Row(PanelContent content, ShopRow row, Func<string, int> have, Action<ShopRow> take)
    {
        int number = content.Rows.Count + 1;
        PickRow line = new(true, 3) { Enabled = row.Enabled, Use = () => take(row) };
        content.Rows.Add(line);
        HBoxContainer box = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        box.AddThemeConstantOverride("separation", 5);
        line.AddChild(box);
        if (number <= 9)
        {
            box.AddChild(PanelParts.Badge(number, false, row.Enabled));
        }

        box.AddChild(PanelParts.Icon(row.Goods.Item, 22f));
        VBoxContainer text = new() { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, CustomMinimumSize = new Vector2(40f, 0f) };
        text.AddThemeConstantOverride("separation", 0);
        string name = ItemCatalog.Get(row.Goods.Item).Name;
        Label title = PanelParts.Fit(row.Goods.Count > 1 ? $"{row.Goods.Count} {name}" : name, 12, row.Rare ? PanelParts.Rare : MenuTheme.Text);
        title.TooltipText = ItemCatalog.Get(row.Goods.Item).Description;
        title.MouseFilter = Control.MouseFilterEnum.Pass;
        text.AddChild(title);
        bool sold = row.Note == "sold";
        string sub = !row.Enabled && row.Reason != null && !sold ? row.Reason : row.Note;
        text.AddChild(PanelParts.Fit(sub, 9, sold || (!row.Enabled && row.Reason != null) ? PanelParts.Short : MenuTheme.Faint));
        box.AddChild(text);
        HBoxContainer price = new() { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
        price.AddThemeConstantOverride("separation", 4);
        foreach (ItemAmount cost in row.Price)
        {
            price.AddChild(PanelParts.Chip(cost.Item, cost.Count, have(cost.Item), true));
        }

        box.AddChild(price);
        Button button = UiKit.Button(row.Button, () => take(row), 42, 22);
        button.Disabled = !row.Enabled;
        button.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        UiKit.SetSize(button, 11);
        box.AddChild(button);
        line.Dim(!row.Enabled);
        return line;
    }

    private static Control Side(IReadOnlyList<BagRow> bag)
    {
        VBoxContainer side = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        side.AddThemeConstantOverride("separation", 3);
        side.AddChild(PanelParts.Header("Your bag"));
        ScrollContainer scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsVertical = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(40f, 40f) };
        VBoxContainer rows = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore };
        rows.AddThemeConstantOverride("separation", 1);
        scroll.AddChild(rows);
        foreach (BagRow item in bag)
        {
            HBoxContainer line = new() { MouseFilter = Control.MouseFilterEnum.Pass, TooltipText = $"{ItemCatalog.Get(item.Item).Name}: worth {item.Value} each in barter.{(item.Wanted ? " A deal here asks for it." : string.Empty)}" };
            line.AddThemeConstantOverride("separation", 4);
            line.AddChild(PanelParts.Icon(item.Item, 16f));
            line.AddChild(PanelParts.Fit(ItemCatalog.Get(item.Item).Name, 10, item.Wanted ? MenuTheme.Brass : MenuTheme.Muted));
            line.AddChild(UiKit.Label($"{item.Count}", 10, MenuTheme.Text, false, HorizontalAlignment.Right));
            Label worth = UiKit.Label($"{item.Value}", 9, MenuTheme.Faint, false, HorizontalAlignment.Right);
            worth.CustomMinimumSize = new Vector2(16f, 0f);
            line.AddChild(worth);
            line.AddChild(new Control { CustomMinimumSize = new Vector2(8f, 0f), MouseFilter = Control.MouseFilterEnum.Ignore });
            rows.AddChild(line);
        }

        if (bag.Count == 0)
        {
            rows.AddChild(PanelParts.Quote("Empty."));
        }

        side.AddChild(scroll);
        Label total = PanelParts.Fit($"Worth {ShopModel.BagWorth(bag)}. Brass is wanted.", 9, MenuTheme.Faint);
        total.TooltipText = "What the whole bag is worth in barter. Items in brass are asked for by a deal here.";
        total.MouseFilter = Control.MouseFilterEnum.Pass;
        side.AddChild(total);
        return side;
    }

    private static Control Strip(IReadOnlyList<BagRow> bag)
    {
        VBoxContainer strip = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        strip.AddThemeConstantOverride("separation", 2);
        strip.AddChild(PanelParts.Header($"Your bag, worth {ShopModel.BagWorth(bag)}"));
        HFlowContainer flow = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        flow.AddThemeConstantOverride("h_separation", 6);
        foreach (BagRow item in bag.Take(24))
        {
            flow.AddChild(PanelParts.Chip(item.Item, item.Count, item.Count, false, item.Wanted ? MenuTheme.Brass : null));
        }

        strip.AddChild(flow);
        return strip;
    }
}
