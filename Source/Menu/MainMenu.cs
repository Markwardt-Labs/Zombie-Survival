namespace Markwardt.ZombieSurvival;

/// <summary>The main menu: Continue, Start, Load, Join, Settings and Quit.</summary>
public partial class MainMenu : Control
{
    private readonly Boot boot;

    private readonly MenuBackdrop backdrop;

    private readonly Label notice = UiKit.Label(string.Empty, 13, UiKit.Danger, false, HorizontalAlignment.Left);

    private ModalPanel? dialog;

    private string startName;

    private string startSeed = string.Empty;

    private bool startOpen;

    private string startPort;

    private int startShirt;

    private int startHair;

    private string joinAddress;

    public MainMenu(Boot boot, string? message)
    {
        this.boot = boot;
        GameSettings settings = GameSettings.Current;
        startName = settings.PlayerName;
        startPort = settings.Port.ToString(System.Globalization.CultureInfo.InvariantCulture);
        startShirt = settings.Shirt;
        startHair = settings.Hair;
        joinAddress = settings.LastAddress;
        Theme = UiKit.Theme;
        SetAnchorsPreset(LayoutPreset.FullRect);
        backdrop = new MenuBackdrop(SurvivorLook.For(startName, startShirt, startHair));
        AddChild(backdrop);
        Label title = UiKit.Label("ZOMBIE", 44, new Color(0.85f, 0.18f, 0.15f), true);
        title.Position = new Vector2(34, 22);
        title.AddThemeConstantOverride("outline_size", 6);
        title.AddThemeColorOverride("font_outline_color", new Color(0.1f, 0.02f, 0.02f));
        AddChild(title);
        Label subtitle = UiKit.Label("SURVIVAL", 30, UiKit.Accent, true);
        subtitle.Position = new Vector2(36, 70);
        subtitle.AddThemeConstantOverride("outline_size", 5);
        subtitle.AddThemeColorOverride("font_outline_color", new Color(0.1f, 0.05f, 0.02f));
        AddChild(subtitle);
        VBoxContainer column = new() { Position = new Vector2(40, 118) };
        column.AddThemeConstantOverride("separation", 5);
        bool hasSave = SaveStore.List().Count > 0;
        Button continueButton = UiKit.Button("Continue", Continue, 150, 26);
        continueButton.Disabled = !hasSave;
        column.AddChild(continueButton);
        column.AddChild(UiKit.Button("Start", OpenStart, 150, 26));
        Button load = UiKit.Button("Load", OpenLoad, 150, 26);
        load.Disabled = !hasSave;
        column.AddChild(load);
        column.AddChild(UiKit.Button("Join", OpenJoin, 150, 26));
        column.AddChild(UiKit.Button("Settings", () => Open(new ModalPanel("Settings", _ => SettingsForm.Build(), CloseDialog)), 150, 26));
        column.AddChild(UiKit.Button("Quit", () => GetTree().Quit(), 150, 26));
        AddChild(column);
        notice.Position = new Vector2(40, 300);
        notice.Size = new Vector2(400, 20);
        notice.Text = message ?? string.Empty;
        AddChild(notice);
    }

    private void Open(ModalPanel panel)
    {
        CloseDialog();
        dialog = panel;
        AddChild(panel);
    }

    private void CloseDialog()
    {
        if (dialog != null)
        {
            RemoveChild(dialog);
            dialog.QueueFree();
            dialog = null;
        }
    }

    private void Continue()
    {
        (string slot, SaveData data) = SaveStore.List().First();
        BeginLoad(slot, data);
    }

    private void BeginLoad(string slot, SaveData data)
    {
        GameSettings settings = GameSettings.Current;
        boot.StartGame(new GameSession
        {
            Mode = SessionMode.Host,
            PlayerName = settings.PlayerName,
            Seed = data.Seed,
            Save = data,
            SlotName = slot,
            OpenToNetwork = false,
            Shirt = settings.Shirt,
            Hair = settings.Hair,
        });
    }

    private void OpenStart()
        => Open(new ModalPanel("Start", BuildStart, CloseDialog));

    private Control BuildStart(ModalPanel panel)
    {
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(320, 0) };
        box.AddThemeConstantOverride("separation", 7);
        LineEdit name = Field(box, "Name", startName, value => startName = value);
        _ = name;
        Field(box, "Seed", startSeed, value => startSeed = value, "random");
        HBoxContainer shirts = new();
        shirts.AddThemeConstantOverride("separation", 4);
        shirts.AddChild(UiKit.Label("Shirt", 13));
        shirts.GetChild<Label>(0).CustomMinimumSize = new Vector2(70, 0);
        for (int i = 0; i < SurvivorLook.Shirts.Length; i++)
        {
            int index = i;
            Button swatch = new() { CustomMinimumSize = new Vector2(20, 20), FocusMode = FocusModeEnum.None };
            swatch.AddThemeStyleboxOverride("normal", UiKit.Box(SurvivorLook.Shirts[i], index == startShirt ? UiKit.Accent : Colors.Black, index == startShirt ? 2 : 1, 0, 2));
            swatch.AddThemeStyleboxOverride("hover", UiKit.Box(SurvivorLook.Shirts[i], UiKit.Accent, 2, 0, 2));
            swatch.Pressed += () =>
            {
                startShirt = index;
                backdrop.SetLook(SurvivorLook.For(startName, startShirt, startHair));
                panel.Refresh();
            };
            shirts.AddChild(swatch);
        }

        box.AddChild(shirts);
        HBoxContainer hair = new();
        hair.AddThemeConstantOverride("separation", 4);
        Label hairLabel = UiKit.Label("Hair", 13);
        hairLabel.CustomMinimumSize = new Vector2(70, 0);
        hair.AddChild(hairLabel);
        string[] hairNames = ["Bald", "Short", "Long", "Ponytail", "Mohawk", "Curly"];
        hair.AddChild(UiKit.Button("<", () => ChangeHair(-1, panel), 24, 22));
        Label hairValue = UiKit.Label(hairNames[Math.Abs(startHair) % 6], 13, UiKit.Accent, false, HorizontalAlignment.Center);
        hairValue.CustomMinimumSize = new Vector2(80, 0);
        hair.AddChild(hairValue);
        hair.AddChild(UiKit.Button(">", () => ChangeHair(1, panel), 24, 22));
        box.AddChild(hair);
        CheckBox open = new() { Text = "Allow others to join", ButtonPressed = startOpen, FocusMode = FocusModeEnum.None };
        open.AddThemeFontSizeOverride("font_size", 13);
        open.Toggled += pressed => startOpen = pressed;
        box.AddChild(open);
        Field(box, "Port", startPort, value => startPort = value);
        box.AddChild(UiKit.Button("Begin", BeginStart, 0, 28));
        return box;
    }

    private void ChangeHair(int step, ModalPanel panel)
    {
        startHair = (startHair + step + 6) % 6;
        backdrop.SetLook(SurvivorLook.For(startName, startShirt, startHair));
        panel.Refresh();
    }

    private static LineEdit Field(VBoxContainer box, string label, string value, Action<string> changed, string placeholder = "")
    {
        HBoxContainer row = new();
        Label text = UiKit.Label(label, 13);
        text.CustomMinimumSize = new Vector2(70, 0);
        row.AddChild(text);
        LineEdit edit = new() { Text = value, PlaceholderText = placeholder, CustomMinimumSize = new Vector2(230, 24), MaxLength = 40 };
        edit.TextChanged += changed.Invoke;
        row.AddChild(edit);
        box.AddChild(row);
        return edit;
    }

    private void BeginStart()
    {
        GameSettings settings = GameSettings.Current;
        string name = startName.Trim().Length == 0 ? "Survivor" : startName.Trim();
        int port = int.TryParse(startPort, out int parsed) && parsed is > 1023 and < 65536 ? parsed : 7777;
        int seed = int.TryParse(startSeed, out int s) ? s : startSeed.Length > 0 ? startSeed.GetHashCode(StringComparison.Ordinal) & 0x7FFFFFFF : 0;
        settings.PlayerName = name;
        settings.Port = port;
        settings.Shirt = startShirt;
        settings.Hair = startHair;
        settings.Save();
        boot.StartGame(new GameSession
        {
            Mode = SessionMode.Host,
            PlayerName = name,
            Seed = seed,
            OpenToNetwork = startOpen,
            Port = port,
            Shirt = startShirt,
            Hair = startHair,
        });
    }

    private void OpenLoad()
        => Open(new ModalPanel("Load", BuildLoad, CloseDialog));

    private Control BuildLoad(ModalPanel panel)
    {
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(420, 0) };
        box.AddThemeConstantOverride("separation", 5);
        List<(string Slot, SaveData Data)> saves = SaveStore.List();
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
            text.AddChild(UiKit.Label($"{data.Name}   {when}", 13, UiKit.Accent));
            string progress = data.ManorReached ? $"Manor reached, {data.Upgrades.Count} upgrades, {data.HordesSurvived} hordes survived" : "Heading for the manor";
            text.AddChild(UiKit.Label($"{progress}   {TimeSpan.FromSeconds(data.PlayTime):hh\\:mm\\:ss}", 11, UiKit.Muted));
            row.AddChild(text);
            string slotName = slot;
            SaveData saveData = data;
            row.AddChild(UiKit.Button("Play", () => BeginLoad(slotName, saveData), 50, 24));
            row.AddChild(UiKit.Button("Delete", () =>
            {
                SaveStore.Delete(slotName);
                panel.Refresh();
            }, 54, 24));
            box.AddChild(row);
        }

        return box;
    }

    private void OpenJoin()
        => Open(new ModalPanel("Join", BuildJoin, CloseDialog));

    private Control BuildJoin(ModalPanel panel)
    {
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(320, 0) };
        box.AddThemeConstantOverride("separation", 7);
        Field(box, "Name", startName, value => startName = value);
        Field(box, "Address", joinAddress, value => joinAddress = value);
        Field(box, "Port", startPort, value => startPort = value);
        box.AddChild(UiKit.Button("Connect", BeginJoin, 0, 28));
        return box;
    }

    private void BeginJoin()
    {
        GameSettings settings = GameSettings.Current;
        string name = startName.Trim().Length == 0 ? "Survivor" : startName.Trim();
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
            Shirt = settings.Shirt,
            Hair = settings.Hair,
        });
    }
}
