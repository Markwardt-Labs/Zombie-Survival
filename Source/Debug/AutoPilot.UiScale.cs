namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Returns the window pixel a mouse has to be at to point at a place inside a control, given as fractions of its size.</summary>
    private Vector2 WindowPointOf(Control control, Vector2 fraction)
    {
        Vector2 view = control.GetGlobalTransformWithCanvas() * (control.Size * fraction);
        Window window = GetWindow();
        return view * UiMetrics.Stretch(new Vector2(window.Size.X, window.Size.Y), UiMetrics.BaseSize);
    }

    // The page switch takes a few frames, and more on a loaded machine, so wait for it instead of a fixed time.
    private async Task WaitTab(MenuShell menu, MenuTab tab)
    {
        for (int i = 0; i < 30 && menu.Tab != tab; i++)
        {
            await Wait(0.1);
        }

        await Wait(0.3);
    }

    private async Task MouseTo(Vector2 pixel)
    {
        Input.ParseInputEvent(new InputEventMouseMotion { Position = pixel, GlobalPosition = pixel });
        await Frames(3);
    }

    private async Task ClickAt(Vector2 pixel)
    {
        await MouseTo(pixel);
        Input.ParseInputEvent(new InputEventMouseButton { Position = pixel, GlobalPosition = pixel, ButtonIndex = MouseButton.Left, Pressed = true, ButtonMask = MouseButtonMask.Left });
        await Frames(2);
        Input.ParseInputEvent(new InputEventMouseButton { Position = pixel, GlobalPosition = pixel, ButtonIndex = MouseButton.Left, Pressed = false });
        await Frames(4);
    }

    private async Task Click(Control control)
        => await ClickAt(WindowPointOf(control, new Vector2(0.5f, 0.5f)));

    private static T? Find<T>(Node parent, Func<T, bool> match)
        where T : Node
        => parent.FindChildren("*", string.Empty, true, false).OfType<T>().FirstOrDefault(match);

    private void UiReport(string label, bool ok, string detail = "")
        => GD.Print($"UISCALE {(ok ? "ok" : "FAIL")}: {label} {detail}");

    /// <summary>Shows the main menu at the window size the process runs at, clicks its Settings button and a settings slider with real mouse events, and closes the dialog again.</summary>
    private async Task UiScaleMenu()
    {
        Window window = GetWindow();
        GD.Print($"UISCALE window {window.Size} logical {InterfaceLayer.LogicalOf(window)} setting {UiScale.Factor}");
        boot.ShowMenu(null);
        await Wait(1.2);
        Shot("ui_menu");
        Button settings = Find<Button>(boot, b => b.Text == "Settings")!;
        await Click(settings);
        await Wait(0.3);
        ModalPanel? dialog = Find<ModalPanel>(boot, p => p.Title == "Settings");
        UiReport("main menu Settings button opens the dialog", dialog != null);
        Shot("ui_menu_settings");
        if (dialog != null)
        {
            HSlider slider = Find<HSlider>(dialog, _ => true)!;
            double before = slider.Value;
            await ClickAt(WindowPointOf(slider, new Vector2(before > 0.5 * slider.MaxValue ? 0.2f : 0.8f, 0.5f)));
            UiReport("settings slider follows a click", Math.Abs(slider.Value - before) > 0.01, $"{before:0.00} to {slider.Value:0.00}");
            Button close = Find<Button>(dialog, b => b.Text == "Close")!;
            await Click(close);
            await Wait(0.2);
            UiReport("Close button closes the dialog", Find<ModalPanel>(boot, p => p.Title == "Settings") == null);
        }
    }

    /// <summary>Shows the HUD, opens the game menu and clicks a tab, the key binding button and the settings list with real mouse events, then hovers a tooltip.</summary>
    private async Task UiScaleTour(GameWorld world)
    {
        string saved = FileAccess.FileExists("user://settings.json") ? FileAccess.GetFileAsString("user://settings.json") : string.Empty;
        try
        {
            GameHud hud = world.Hud;
            hud.SetRoster([("Mara", 0.8f, false), ("Joss", 0.4f, false)]);
            hud.SetStatus("Sick", new Color(0.7f, 0.9f, 0.4f));
            hud.SetCompass(1f, "Food depot");
            hud.SetBloodNow(0.6f);
            await Wait(0.05);
            hud.SetRoster([("Mara", 0.8f, false), ("Joss", 0.4f, false)]);
            hud.SetStatus("Sick", new Color(0.7f, 0.9f, 0.4f));
            hud.SetCompass(1f, "Food depot");
            await Frames(1);
            Shot("ui_hud");
            hud.OpenMenu(MenuTab.Character);
            await Wait(0.6);
            Shot("ui_character");
            MenuShell menu = hud.Menu!;
            Button inventory = menu.TabButtons.ElementAt(MenuTabs.Order.ToList().IndexOf(MenuTab.Inventory));
            await Click(inventory);
            await WaitTab(menu, MenuTab.Inventory);
            UiReport("tab click switches the page", menu.Tab == MenuTab.Inventory, menu.Tab.ToString());
            Shot("ui_inventory");
            // The strip may rebuild itself once (a wider active tab can tip it into the overflow layout), which frees the buttons.
            await Wait(0.3);
            Button settingsTab = menu.TabButtons.ElementAt(MenuTabs.Order.ToList().IndexOf(MenuTab.Settings));
            await Click(settingsTab);
            await WaitTab(menu, MenuTab.Settings);
            UiReport("settings tab opens", menu.Tab == MenuTab.Settings, menu.Tab.ToString());
            SettingsForm form = Find<SettingsForm>(menu, _ => true)!;
            form.ScrollToControls();
            await Wait(0.3);
            KeyAction action = KeyBindings.Catalog.First(a => !a.Locked);
            KeyBindingsForm keys = Find<KeyBindingsForm>(menu, _ => true)!;
            await Click(keys.SlotButton(action.Name, 0));
            UiReport("key binding button starts listening", keys.IsListening);
            Shot("ui_controls");
            Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Key.Escape, Keycode = Key.Escape, Pressed = true });
            await Frames(3);
            UiReport("Escape cancels the rebind", !keys.IsListening);
            ScrollContainer scroll = Find<ScrollContainer>(form, _ => true)!;
            int top = scroll.ScrollVertical;
            await MouseTo(WindowPointOf(scroll, new Vector2(0.5f, 0.5f)));
            Input.ParseInputEvent(new InputEventMouseButton { Position = WindowPointOf(scroll, new Vector2(0.5f, 0.5f)), ButtonIndex = MouseButton.WheelUp, Pressed = true });
            await Frames(6);
            Input.ParseInputEvent(new InputEventMouseButton { Position = WindowPointOf(scroll, new Vector2(0.5f, 0.5f)), ButtonIndex = MouseButton.WheelUp, Pressed = false });
            await Frames(2);
            UiReport("wheel scrolls the settings list", scroll.ScrollVertical < top, $"{top} to {scroll.ScrollVertical}");
            Button reduce = Find<Button>(menu, b => b.Text == "150%")!;
            form.ScrollTo(reduce);
            await Frames(3);
            await Click(reduce);
            await Wait(0.5);
            UiReport("interface size 150 applies live", GameSettings.Current.UiScalePercent == 150, $"logical {InterfaceLayer.LogicalOf(GetWindow())}");
            Shot("ui_settings150");
            form = Find<SettingsForm>(menu, _ => true)!;
            Button hundred = Find<Button>(menu, b => b.Text == "100%")!;
            form.ScrollTo(hundred);
            await Frames(3);
            await Click(hundred);
            await Wait(0.4);
            UiReport("interface size back to 100", GameSettings.Current.UiScalePercent == 100);
            await Click(menu.TabButtons.ElementAt(MenuTabs.Order.ToList().IndexOf(MenuTab.Locations)));
            await Wait(0.5);
            Control? tip = Find<Control>(menu, c => c.TooltipText.Length > 0 && c.IsVisibleInTree());
            if (tip != null)
            {
                await MouseTo(WindowPointOf(tip, new Vector2(0.5f, 0.5f)));
                await Wait(1.2);
                Shot("ui_tooltip");
            }
        }
        finally
        {
            if (saved.Length > 0)
            {
                using FileAccess file = FileAccess.Open("user://settings.json", FileAccess.ModeFlags.Write);
                file.StoreString(saved);
            }
            else
            {
                DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath("user://settings.json"));
            }
        }
    }
}
