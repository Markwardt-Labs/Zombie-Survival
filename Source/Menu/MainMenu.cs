namespace Markwardt.ZombieSurvival;

/// <summary>The main menu: Continue, Start, Load, Join, Settings and Quit. A character belongs to its game, so it is chosen in the Start and Join panels.</summary>
public sealed partial class MainMenu : Control
{
    /// <summary>The size of the title and button column, which shrinks to fit when a large interface size leaves less than that much room.</summary>
    private static readonly Vector2 menuBlock = new(200f, 306f);

    private readonly Boot boot;

    private readonly DesignDock columnDock;

    private readonly MenuBackdrop backdrop;

    private readonly InterfaceLayer ui = new();

    private readonly Label notice = UiKit.Label(string.Empty, 13, UiKit.Danger, false, HorizontalAlignment.Left);

    private readonly Task<List<(string Slot, SaveData Data)>> savesTask;

    private readonly Button continueButton;

    private readonly Button loadButton;

    private List<(string Slot, SaveData Data)>? saves;

    private ModalPanel? dialog;

    private string startName;

    private string startPort;

    private SurvivorLook look;

    private string joinAddress;

    public MainMenu(Boot boot, string? message)
    {
        this.boot = boot;
        GameSettings settings = GameSettings.Current;
        startName = settings.PlayerName;
        startPort = settings.Port.ToString(System.Globalization.CultureInfo.InvariantCulture);
        // Every new game gets a character of its own, so the panel starts from a fresh one.
        look = new AppearanceDraft(SurvivorLook.RandomOutfit(new SeededRandom((int)(Time.GetTicksUsec() & 0x7FFFFFFF)))).Current;
        ArtLibrary.PrepareSurvivor(look, WeaponStyle.None);
        joinAddress = settings.LastAddress;
        using (StartupTrace.Begin("UiKit.Theme"))
        {
            Theme = UiKit.Theme;
        }

        SetAnchorsPreset(LayoutPreset.FullRect);
        using (StartupTrace.Begin("MenuBackdrop"))
        {
            backdrop = new MenuBackdrop();
        }

        AddChild(backdrop);
        AddChild(ui);
        DesignDock left = new(DockAlign.Start, DockAlign.Start);
        columnDock = left;
        ui.Root.AddChild(left);
        DesignDock bottomLeft = new(DockAlign.Start, DockAlign.End);
        ui.Root.AddChild(bottomLeft);
        TextureRect title = new()
        {
            Texture = TitleArt.Paint(1).ToTexture(),
            Position = new Vector2(34, 16),
            Size = new Vector2(TitleArt.Width, TitleArt.Height),
            StretchMode = TextureRect.StretchModeEnum.Scale,
            TextureFilter = TextureFilterEnum.Nearest,
            MouseFilter = MouseFilterEnum.Ignore,
            TooltipText = "Zombie Survival",
        };
        left.AddChild(title);
        VBoxContainer column = new() { Position = new Vector2(40, 118) };
        column.AddThemeConstantOverride("separation", 5);
        // Reading and parsing every save takes a noticeable moment, so the saves are read on a worker thread and Continue and Load are enabled when they are in.
        savesTask = Task.Run(() => SaveStore.List());
        continueButton = UiKit.Button("Continue", Continue, 150, 26);
        continueButton.Disabled = true;
        column.AddChild(continueButton);
        column.AddChild(UiKit.Button("Start", OpenStart, 150, 26));
        loadButton = UiKit.Button("Load", OpenLoad, 150, 26);
        loadButton.Disabled = true;
        column.AddChild(loadButton);
        column.AddChild(UiKit.Button("Join", OpenJoin, 150, 26));
        column.AddChild(UiKit.Button("Settings", () => Open(new ModalPanel("Settings", _ => SettingsForm.Build(), CloseDialog)), 150, 26));
        column.AddChild(UiKit.Button("Quit", () => GetTree().Quit(), 150, 26));
        foreach (Button each in column.GetChildren().OfType<Button>())
        {
            each.FocusMode = FocusModeEnum.All;
        }

        left.AddChild(column);
        ui.Root.Resized += FitColumn;
        notice.Position = new Vector2(40, 338);
        notice.Size = new Vector2(400, 20);
        notice.Text = message ?? string.Empty;
        bottomLeft.AddChild(notice);
    }

    public override void _Ready()
        => FitColumn();

    // The control's resized signal is not sent for the size the interface layer gives its root before the root enters the tree, so the first fit is made here.
    private void FitColumn()
        => columnDock.Scale = Vector2.One * UiScale.PanelScale(menuBlock, ui.Root.Size, 1f, 8f);

    private void Open(ModalPanel panel)
    {
        CloseDialog();
        dialog = panel;
        ui.Root.AddChild(panel);
    }

    private void CloseDialog()
    {
        if (dialog != null)
        {
            UiKit.FadeOut(dialog);
            dialog = null;
        }
    }

    /// <summary>Gets the saves, newest first; the first call waits for the read that started with the menu if it is not done.</summary>
    private List<(string Slot, SaveData Data)> Saves
        => saves ??= savesTask.GetAwaiter().GetResult();

    public override void _Process(double delta)
    {
        if (continueButton.Disabled && savesTask.IsCompleted)
        {
            bool any = Saves.Count > 0;
            continueButton.Disabled = !any;
            loadButton.Disabled = !any;
            SetProcess(false);
        }
    }

    private void Continue()
    {
        if (Saves.Count == 0)
        {
            return;
        }

        (string slot, SaveData data) = Saves[0];
        BeginLoad(slot, data);
    }

    private void BeginLoad(string slot, SaveData data)
    {
        GameSettings settings = GameSettings.Current;
        // The character and the name are the ones of this game. The shared look is what a save from before that was played with.
        boot.StartGame(new GameSession
        {
            Mode = SessionMode.Host,
            PlayerName = data.Name.Length > 0 ? data.Name : settings.PlayerName,
            Seed = data.Seed,
            Save = data,
            SlotName = slot,
            OpenToNetwork = false,
            Look = SurvivorLook.Decode(data.Players.GetValueOrDefault(data.Name)?.Look ?? settings.Look),
        });
    }

    private void OpenStart()
        => Open(new ModalPanel("Start", BuildStart, CloseDialog, true));

    private CharacterEditor BuildCharacter()
        => new(look, chosen => look = chosen, startName, value => startName = value);

    private string ChosenName()
        => startName.Trim().Length == 0 ? "Survivor" : startName.Trim();

    private Control BuildStart(ModalPanel panel)
    {
        VBoxContainer box = new();
        box.AddThemeConstantOverride("separation", 4);
        box.AddChild(BuildCharacter());
        box.AddChild(new HSeparator());
        AddDifficultyRow(box, UiKit.Button("Begin", BeginStart, 88, 24));
        return box;
    }

    private static void Field(HBoxContainer row, string label, string value, float width, Action<string> changed)
    {
        row.AddChild(UiKit.Label(label, 12));
        LineEdit edit = new() { Text = value, CustomMinimumSize = new Vector2(width, 22), MaxLength = 40 };
        edit.AddThemeFontSizeOverride("font_size", 12);
        edit.TextChanged += changed.Invoke;
        row.AddChild(edit);
    }

    private void BeginStart()
    {
        GameSettings settings = GameSettings.Current;
        string name = ChosenName();
        settings.PlayerName = name;
        settings.Save();
        boot.StartGame(new GameSession
        {
            Mode = SessionMode.Host,
            PlayerName = name,
            Difficulty = startDifficulty,
            Port = settings.Port,
            Look = look,
        });
    }

    private void OpenLoad()
        => Open(new ModalPanel("Load", BuildLoad, CloseDialog));

    private Control BuildLoad(ModalPanel panel)
    {
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(420), 0) };
        box.AddThemeConstantOverride("separation", 5);
        List<(string Slot, SaveData Data)> saves = Saves;
        if (saves.Count == 0)
        {
            box.AddChild(UiKit.Label("No saved games", 13, UiKit.Muted));
        }

        foreach ((string slot, SaveData data) in saves.Take(8))
        {
            HBoxContainer row = new();
            row.AddThemeConstantOverride("separation", 8);
            VBoxContainer text = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
            string when = DateTimeOffset.FromUnixTimeSeconds(data.SavedAt).ToLocalTime().ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            Label title = UiKit.Label(data.Name, 13, UiKit.Accent);
            // A long name must shorten, or the row grows past a small interface and scrolls its buttons out of view; the date has the second line, so it is never cut off with the name.
            title.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            text.AddChild(title);
            text.AddChild(UiKit.Label($"{when}   {SaveSummary.Line(data)}", 11, UiKit.Muted));
            row.AddChild(text);
            string slotName = slot;
            SaveData saveData = data;
            row.AddChild(UiKit.Button("Play", () => BeginLoad(slotName, saveData), 50, 24));
            row.AddChild(UiKit.ConfirmButton("Delete", "Sure?", () =>
            {
                SaveStore.Delete(slotName);
                Saves.RemoveAll(s => s.Slot == slotName);
                panel.Refresh();
            }, 54, 24));
            box.AddChild(row);
        }

        return box;
    }

    private void OpenJoin()
        => Open(new ModalPanel("Join", BuildJoin, CloseDialog, true));

    private Control BuildJoin(ModalPanel panel)
    {
        VBoxContainer box = new();
        box.AddThemeConstantOverride("separation", 4);
        box.AddChild(BuildCharacter());
        box.AddChild(new HSeparator());
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 6);
        Field(row, "Address", joinAddress, 150, value => joinAddress = value);
        Field(row, "Port", startPort, 54, value => startPort = value);
        row.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });
        row.AddChild(UiKit.Button("Connect", BeginJoin, 88, 24));
        box.AddChild(row);
        box.AddChild(UiKit.Label("A game that already knows your name keeps the character you had in it.", 10, UiKit.Muted));
        return box;
    }

    private void BeginJoin()
    {
        GameSettings settings = GameSettings.Current;
        string name = ChosenName();
        int port = int.TryParse(startPort, out int parsed) && parsed is > 1023 and < 65536 ? parsed : 7777;
        settings.PlayerName = name;
        settings.Port = port;
        settings.LastAddress = joinAddress.Trim();
        settings.Save();
        boot.StartGame(new GameSession
        {
            Mode = SessionMode.Client,
            PlayerName = name,
            Address = joinAddress.Trim(),
            Port = port,
            Look = look,
        });
    }
}
