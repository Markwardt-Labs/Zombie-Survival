namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Captures the screen small enough to keep dozens in memory, for frame by frame checks.</summary>
    private Image Snap()
    {
        Image image = GetViewport().GetTexture().GetImage();
        image.Resize(image.GetWidth() / 2, image.GetHeight() / 2, Image.Interpolation.Bilinear);
        return image;
    }

    private void SaveSnaps(string prefix, List<Image> snaps)
    {
        for (int i = 0; i < snaps.Count; i++)
        {
            snaps[i].SavePng($"{output}/{prefix}_{i:000}.png");
            snaps[i].Dispose();
        }

        GD.Print($"shot {prefix} x{snaps.Count}");
    }

    /// <summary>Runs one part of the screens review (`--part=load|fade|character|keys`): the frames from a new game's first loading frame to the first game frame, the frames of a door fade, the Start panel with its character editor and the key binding list.</summary>
    private async Task Screens()
    {
        string part = arguments.GetValueOrDefault("part", "load");
        string saved = FileAccess.FileExists(UserFiles.Settings) ? FileAccess.GetFileAsString(UserFiles.Settings) : string.Empty;
        try
        {
            switch (part)
            {
                case "load":
                    await ScreensLoad();
                    break;
                case "fade":
                    await ScreensFade();
                    break;
                case "character":
                    await ScreensCharacter();
                    break;
                case "keys":
                    await ScreensKeys();
                    break;
            }
        }
        finally
        {
            if (saved.Length > 0)
            {
                using FileAccess file = FileAccess.Open(UserFiles.Settings, FileAccess.ModeFlags.Write);
                file.StoreString(saved);
            }
            else
            {
                DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(UserFiles.Settings));
            }
        }
    }

    private async Task ScreensLoad()
    {
        boot.ShowMenu(null);
        await Wait(0.5);
        GameWorld world = boot.StartGame(new GameSession { Mode = SessionMode.Host, PlayerName = "Tester", Seed = 12345, Look = new SurvivorLook { Female = true, HairStyle = 2, Shirt = 9 } });
        List<Image> snaps = [];
        int after = 0;
        int frame = 0;
        LoadStage last = LoadStage.Idle;
        while (after < 40 && frame < 3000)
        {
            await Frames(1);
            frame++;
            LoadStage stage = world.LoadStage;
            bool interesting = frame <= 2 || stage != last || stage >= LoadStage.Revealing;
            if (interesting && snaps.Count < 120)
            {
                snaps.Add(Snap());
                string camera = world.IsReady ? $"camera {world.DebugCameraCenter} player {world.Local.Position} zone {world.Local.Zone}" : "not built";
                GD.Print($"LOAD frame {frame} snap {snaps.Count - 1} stage {stage} {camera}");
            }

            last = stage;
            if (stage == LoadStage.Done)
            {
                after++;
            }
        }

        SaveSnaps("load", snaps);
    }

    private async Task ScreensFade()
    {
        GameWorld world = await Start();
        CityMap city = world.City;
        GateKind kind = Enum.TryParse(arguments.GetValueOrDefault("kind", "FrontDoor"), true, out GateKind parsed) ? parsed : GateKind.FrontDoor;
        GateInfo gate = city.Gates.First(g => g.ZoneId == city.StartZone && g.Kind == kind);
        ZoneInfo street = city.Zones[gate.ZoneId];
        world.DebugTeleport(street.Id, new Vector2(gate.Position, CityMap.LaneY));
        await Wait(1.0);
        Shot("fade_before");
        List<Image> snaps = [];
        world.DebugUseGate(gate.Id);
        for (int i = 0; i < 60; i++)
        {
            await Frames(1);
            snaps.Add(Snap());
            GD.Print($"FADE {i} zone {world.Local.Zone} camera {world.DebugCameraCenter} player {world.Local.Position}");
        }

        SaveSnaps("fade", snaps);
        Shot("fade_after");
        GateInfo back = city.Other(gate);
        world.DebugUseGate(back.Id);
        snaps.Clear();
        for (int i = 0; i < 60; i++)
        {
            await Frames(1);
            snaps.Add(Snap());
            GD.Print($"FADEBACK {i} zone {world.Local.Zone} camera {world.DebugCameraCenter} player {world.Local.Position}");
        }

        SaveSnaps("fadeback", snaps);
    }

    private async Task ScreensCharacter()
    {
        boot.ShowMenu(null);
        await Wait(0.6);
        MainMenu menu = boot.GetChildren().OfType<MainMenu>().First();
        menu.DebugOpenCharacter();
        await Wait(0.8);
        Shot("character_form");
        Window window = GetWindow();
        CharacterEditor? editor = Find<CharacterEditor>(menu, _ => true);
        if (editor != null)
        {
            Rect2 rect = editor.GetGlobalRect();
            GD.Print($"CHAR editor rect {rect} window {window.Size} logical {InterfaceLayer.LogicalOf(window)}");
        }

        ModalPanel? panel = Find<ModalPanel>(menu, _ => true);
        if (panel != null)
        {
            GD.Print($"CHAR panel rect {panel.GetGlobalRect()}");
        }
    }

    private async Task ScreensKeys()
    {
        boot.ShowMenu(null);
        await Wait(0.6);
        Button settings = Find<Button>(boot, b => b.Text == "Settings")!;
        await Click(settings);
        await Wait(0.5);
        SettingsForm form = Find<SettingsForm>(boot, _ => true)!;
        form.ScrollToControls();
        await Wait(0.3);
        KeyBindingsForm keys = Find<KeyBindingsForm>(boot, _ => true)!;
        Shot("keys_top");
        KeyAction[] actions = KeyBindings.Catalog.Where(a => !a.Locked).ToArray();
        KeyAction last = actions[^1];
        form.ScrollTo(keys.SlotButton(last.Name, 0));
        await Frames(4);
        await Click(keys.SlotButton(last.Name, 0));
        Shot("keys_listening_bottom");
        GD.Print($"KEYS listening {keys.IsListening} message '{keys.Message}'");
        Key taken = KeyBindings.Table.Get(actions[0].Name, 0);
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = taken, Keycode = taken, Pressed = true });
        await Frames(4);
        Shot("keys_conflict_bottom");
        GD.Print($"KEYS conflict message '{keys.Message}' listening {keys.IsListening}");
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = taken, Keycode = taken, Pressed = false });
        await Frames(2);
        KeyBindings.ResetAll();
    }
}
