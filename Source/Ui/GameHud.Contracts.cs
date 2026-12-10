namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private Label? contractLabel;

    /// <summary>Shows the line of the tracked contract near the compass, or hides it with an empty text.</summary>
    public void SetContractTracker(string text)
    {
        if (contractLabel == null)
        {
            if (text.Length == 0)
            {
                return;
            }

            contractLabel = UiKit.Label(string.Empty, 10, new Color(0.6f, 0.85f, 0.95f), false, HorizontalAlignment.Right);
            contractLabel.Position = new Vector2(380, 86);
            contractLabel.Size = new Vector2(254, 14);
            contractLabel.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.9f));
            contractLabel.AddThemeConstantOverride("outline_size", 3);
            root.AddChild(contractLabel);
        }

        if (contractLabel.Text != text)
        {
            contractLabel.Text = text;
        }
    }

    /// <summary>Opens the contract board panel.</summary>
    public void OpenContracts()
    {
        if (openPanel == null && pauseMenu == null && dialogue == null)
        {
            world.Discover(DiscoveryFlag.Jobs);
            Open(new ModalPanel("Contracts", BuildContracts, ClosePanel));
        }
    }

    /// <summary>Redraws the contract board panel if it is open.</summary>
    public void RefreshContracts()
    {
        if (openPanel is { Title: "Contracts" })
        {
            openPanel.Refresh();
        }
    }

    /// <summary>Opens the journal on its contracts page.</summary>
    public void OpenJournalContracts()
        => OpenJournalTab(6);

    private Control BuildContracts(ModalPanel panel)
    {
        ContractState state = world.Contracts;
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(500), 0) };
        box.AddThemeConstantOverride("separation", 5);
        box.AddChild(ReputationHeader(state));
        box.AddChild(new HSeparator());
        int minutes = (int)Math.Ceiling(world.BoardRefreshSeconds / 60f);
        box.AddChild(UiKit.Label($"On the board today  (new jobs in about {minutes} min)", 12, UiKit.Muted));
        if (state.Offers.Count == 0)
        {
            box.AddChild(UiKit.Label("Nothing is pinned up right now.", 11, UiKit.Muted));
        }

        foreach (Contract job in state.Offers)
        {
            box.AddChild(ContractRow(job, state, false));
        }

        box.AddChild(new HSeparator());
        box.AddChild(UiKit.Label($"Your jobs  {state.Active.Count} of {ContractRules.MaxActive}", 12, UiKit.Muted));
        if (state.Active.Count == 0)
        {
            box.AddChild(UiKit.Label("You have taken no job.", 11, UiKit.Muted));
        }

        foreach (Contract job in state.Active)
        {
            box.AddChild(ContractRow(job, state, true));
        }

        return box;
    }

    private Control ReputationHeader(ContractState state)
    {
        VBoxContainer box = new();
        box.AddThemeConstantOverride("separation", 2);
        int level = state.Level;
        HBoxContainer line = new();
        Label title = UiKit.Label($"{ContractRules.TitleOf(level)}  (level {level})", 14, UiKit.Accent, true);
        title.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        line.AddChild(title);
        line.AddChild(UiKit.Label($"{state.Completed} done", 11, UiKit.Muted));
        box.AddChild(line);
        StatBar bar = new(new Color(0.6f, 0.85f, 0.95f), new Vector2(MenuMetrics.Fit(480), 6));
        int start = ContractRules.StartOf(level);
        int next = ContractRules.NextOf(level);
        bar.SetFraction(level >= ContractRules.MaxLevel ? 1f : (state.Reputation - start) / (float)Math.Max(1, next - start));
        box.AddChild(bar);
        box.AddChild(UiKit.Label(level >= ContractRules.MaxLevel ? $"{state.Reputation} reputation, the highest level" : $"{state.Reputation} of {next} reputation for {ContractRules.TitleOf(level + 1)}", 10, UiKit.Muted));
        return box;
    }

    private Control ContractRow(Contract job, ContractState state, bool taken)
    {
        PanelContainer frame = new();
        bool ready = taken && (ContractRules.CarriesItems(job.Kind) ? world.Local.Bag.CountOf(job.Item) >= job.Count : job.Ready);
        frame.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.11f, 0.095f, 0.11f), ready ? perkColor : new Color(0.38f, 0.27f, 0.18f), 1, 6, 2));
        VBoxContainer rows = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(480), 0) };
        rows.AddThemeConstantOverride("separation", 2);
        HBoxContainer head = new();
        Label name = UiKit.Label(ContractText.Title(job, world.ContractPlace), 12, UiKit.Text);
        name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        head.AddChild(name);
        if (taken)
        {
            string left = $"{Math.Ceiling(job.Left / DayCycle.DayLength * 24f):0} h left";
            head.AddChild(UiKit.Label(left, 10, job.Left < DayCycle.DayLength * 0.5f ? UiKit.Danger : UiKit.Muted));
        }

        rows.AddChild(head);
        if (!taken)
        {
            rows.AddChild(WrappedLabel(ContractClients.Note(job), 10, new Color(0.88f, 0.8f, 0.6f), 470));
        }

        rows.AddChild(WrappedLabel(KeyBindings.Fill(ContractText.Detail(job)), 10, UiKit.Muted, 470));
        HBoxContainer foot = new();
        foot.AddThemeConstantOverride("separation", 6);
        Label pay = UiKit.Label($"Pays {ContractText.RewardLine(job)}", 10, new Color(0.7f, 0.66f, 0.6f));
        pay.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        foot.AddChild(pay);
        int id = job.Id;
        if (!taken)
        {
            foot.AddChild(UiKit.Button(state.Full ? "Too many jobs" : "Take job", () => world.ContractAction("accept", id), 84, 20));
            ((Button)foot.GetChild(foot.GetChildCount() - 1)).Disabled = state.Full;
        }
        else
        {
            if (!ready)
            {
                string progress = ContractRules.CarriesItems(job.Kind) ? $"{Math.Min(job.Count, world.Local.Bag.CountOf(job.Item))} / {job.Count}" : job.Goal > 1 ? $"{job.Progress} / {job.Goal}" : "in progress";
                foot.AddChild(UiKit.Label(progress, 11, UiKit.Muted));
            }

            Button turn = UiKit.Button("Hand in", () => world.ContractAction("turnin", id), 64, 20);
            turn.Disabled = !ready;
            foot.AddChild(turn);
            foot.AddChild(UiKit.Button("Give up", () => world.ContractAction("abandon", id), 64, 20));
        }

        rows.AddChild(foot);
        frame.AddChild(rows);
        return frame;
    }

    internal Control BuildContractsTab()
    {
        ContractState state = world.Contracts;
        VBoxContainer list = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(520), 0) };
        list.AddThemeConstantOverride("separation", 4);
        list.AddChild(ReputationHeader(state));
        if (ContractText.Counters(state.Active.Count, state.Completed, state.Abandoned, state.Failed) is { Length: > 0 } counters)
        {
            list.AddChild(UiKit.Label(counters, 10, UiKit.Muted));
        }

        foreach (Contract job in state.Active)
        {
            list.AddChild(UiKit.Label($"  {ContractText.Tracker(job, world.ContractPlace, world.Local.Bag.CountOf)}", 10, new Color(0.6f, 0.85f, 0.95f)));
        }

        list.AddChild(new HSeparator());
        list.AddChild(UiKit.Label("Titles and perks", 12, UiKit.Muted));
        for (int level = 1; level <= ContractRules.ShownLevels(state.Level); level++)
        {
            bool reached = state.Level >= level;
            string perk = ContractRules.PerkAt(level) is { } text ? $"  -  {text}" : string.Empty;
            list.AddChild(UiKit.Label($"Level {level}  {ContractRules.TitleOf(level)}  ({(reached ? "reached" : $"{ContractRules.StartOf(level)} rep")}){perk}", 10, reached ? perkColor : UiKit.Muted));
        }

        list.AddChild(UiKit.Label("Jobs are on the board at the base (with a Radio Room or a Watch Post) and at some safehouses.", 10, UiKit.Muted));
        return ScrollBox(list);
    }
}
