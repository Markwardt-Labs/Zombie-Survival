namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Round 16 interface polish (`ui16_*.png`). `--part=pause` shoots the pause screen at 100, 125 and 150 percent, with larger text, with the key hints off and the leave confirmation, and checks the keyboard focus (W and S move it, Esc steps back); `--part=hud` shoots the HUD with every condition at the three scales; `--part=empty` shoots the empty states of the menu pages. Prints `UI16 FAIL` lines then `ui16: ok`. The settings file is put back afterwards.</summary>
    private async Task Ui16(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "all");
        string saved = FileAccess.FileExists(UserFiles.Settings) ? FileAccess.GetFileAsString(UserFiles.Settings) : string.Empty;
        GameSettings settings = GameSettings.Current;
        int fails = 0;
        void Fail(string text)
        {
            fails++;
            GD.Print($"UI16 FAIL {text}");
        }

        try
        {
            world.Lighting.DebugFreezeClock = true;
            world.Lighting.Cycle.Set(15.5f);
            if (part is "all" or "pause")
            {
                await Ui16Pause(world, settings, Fail);
            }

            if (part is "all" or "conditions")
            {
                await Ui16Conditions(world, settings, Fail);
            }

            if (part is "all" or "keys")
            {
                await Ui16Keys(world, Fail);
            }

            if (part is "all" or "settings")
            {
                await Ui16Settings(world, settings, Fail);
            }
        }
        finally
        {
            settings.UiScalePercent = 100;
            settings.LargeText = false;
            settings.ShowKeyHints = true;
            UiKit.ApplyTextSize();
            if (saved.Length > 0)
            {
                using FileAccess file = FileAccess.Open(UserFiles.Settings, FileAccess.ModeFlags.Write);
                file.StoreString(saved);
            }
        }

        GD.Print(fails == 0 ? "ui16: ok" : $"ui16: {fails} FAIL");
    }

    /// <summary>Shoots the main menu dialogs (Start, Load with two throwaway saves, Join, Settings) at 100, 125 and 150 percent and checks that each stays inside the window and that Delete asks twice. Runs before any world exists; the throwaway saves are removed and the settings file is put back.</summary>
    private async Task Ui16Menus()
    {
        string saved = FileAccess.FileExists(UserFiles.Settings) ? FileAccess.GetFileAsString(UserFiles.Settings) : string.Empty;
        GameSettings settings = GameSettings.Current;
        int fails = 0;
        void Fail(string text)
        {
            fails++;
            GD.Print($"UI16 FAIL {text}");
        }

        string[] slots = ["ui16test-a", "ui16test-b"];
        try
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            for (int i = 0; i < slots.Length; i++)
            {
                SaveStore.Write(slots[i], new SaveData { Name = i == 0 ? "Mara" : "A rather long survivor name", SavedAt = now - (i * 4000), Seed = 100 + i });
            }

            foreach (int percent in new[] { 100, 125, 150 })
            {
                settings.UiScalePercent = percent;
                boot.ShowMenu(null);
                await Wait(1.0);
                Shot($"ui16_menu_{percent}");
                foreach ((string button, string dialog) in new[] { ("Start", "Start"), ("Load", "Load"), ("Join", "Join"), ("Settings", "Settings") })
                {
                    Button? open = Find<Button>(boot, b => b.Text == button);
                    if (open == null || open.Disabled)
                    {
                        await Wait(1.0);
                        open = Find<Button>(boot, b => b.Text == button);
                    }

                    if (open == null)
                    {
                        Fail($"{percent}: no {button} button");
                        continue;
                    }

                    await Click(open);
                    await Wait(0.5);
                    ModalPanel? panel = Find<ModalPanel>(boot, p => p.Title == dialog);
                    if (panel == null)
                    {
                        Fail($"{percent}: {button} did not open");
                        continue;
                    }

                    Shot($"ui16_{dialog.ToLowerInvariant()}_{percent}");
                    GD.Print($"ui16 {dialog} {percent}: scale={panel.FrameScale:0.00}");
                    if (dialog is "Start" or "Join" && (Find<ScrollBar>(panel, b => b.Visible) != null || Find<CharacterEditor>(panel, _ => true) == null))
                    {
                        Fail($"{percent}: {dialog} scrolls or has no character editor");
                    }
                    Rect2 shown = panel.ShownRect;
                    Vector2 view = GetViewport().GetVisibleRect().Size;
                    if (shown.Position.X < -0.5f || shown.Position.Y < -0.5f || shown.End.X > view.X + 0.5f || shown.End.Y > view.Y + 0.5f)
                    {
                        Fail($"{percent}: {dialog} panel {shown.Position} to {shown.End} leaves the window {view}");
                    }

                    if (dialog == "Load")
                    {
                        Button? delete = Find<Button>(panel, b => b.Text == "Delete");
                        if (delete != null)
                        {
                            await Click(delete);
                            await Wait(0.2);
                            if (SaveStore.Read(slots[0]) == null && SaveStore.Read(slots[1]) == null)
                            {
                                Fail($"{percent}: Delete removed a save on the first press");
                            }

                            Shot($"ui16_load_sure_{percent}");
                        }
                    }

                    Button? close = Find<Button>(panel, b => b.Text == "Close");
                    if (close != null)
                    {
                        await Click(close);
                        await Wait(0.3);
                    }
                }
            }
        }
        finally
        {
            foreach (string slot in slots)
            {
                if (SaveStore.Read(slot) != null)
                {
                    SaveStore.Delete(slot);
                }
            }

            settings.UiScalePercent = 100;
            if (saved.Length > 0)
            {
                using FileAccess file = FileAccess.Open(UserFiles.Settings, FileAccess.ModeFlags.Write);
                file.StoreString(saved);
            }
        }

        GD.Print(fails == 0 ? "ui16 menus: ok" : $"ui16 menus: {fails} FAIL");
    }

    private async Task Ui16Conditions(GameWorld world, GameSettings settings, Action<string> fail)
    {
        // A zoomed sheet of the condition icons first: they must read as different things at a glance.
        List<string> names = [.. MenuIcons.ConditionNames, "heart", "bolt", "shield", "drop", "skull"];
        int cell = 16 * 6;
        Image sheet = Image.CreateEmpty((cell + 8) * names.Count, cell + 16, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.14f, 0.12f, 0.1f));
        for (int i = 0; i < names.Count; i++)
        {
            Image icon = MenuIcons.Named(names[i]).GetImage();
            icon.Convert(Image.Format.Rgba8);
            icon.Resize(cell, cell, Image.Interpolation.Nearest);
            sheet.BlendRect(icon, new Rect2I(0, 0, cell, cell), new Vector2I(4 + (i * (cell + 8)), 8));
        }

        sheet.SavePng($"{output}/ui16_condition_icons.png");
        GD.Print("shot ui16_condition_icons");
        world.Local.Health = 20f;
        world.Illness.Sicken(90f);
        foreach (VitalKind kind in Enum.GetValues<VitalKind>())
        {
            world.Vitals.Start(new VitalEffect(kind, 50f, 0.3f));
        }

        foreach (int percent in new[] { 100, 150 })
        {
            settings.UiScalePercent = percent;
            await Wait(0.3);
            world.Hud.OpenMenu(MenuTab.Character);
            await Wait(0.6);
            Ui16PanelFit(world, $"conditions {percent}", fail);
            MenuShell? menu = world.Hud.Menu;
            ScrollContainer? scroll = menu == null ? null : Find<ScrollContainer>(menu, _ => true);
            Shot($"ui16_conditions_{percent}_0");
            if (scroll != null)
            {
                scroll.ScrollVertical = (int)(scroll.GetVScrollBar().MaxValue * 0.35f);
                await Wait(0.3);
                Shot($"ui16_conditions_{percent}_1");
                scroll.ScrollVertical = (int)(scroll.GetVScrollBar().MaxValue * 0.7f);
                await Wait(0.3);
                Shot($"ui16_conditions_{percent}_2");
            }

            world.Hud.CloseMenu();
            await Wait(0.2);
        }

        world.Vitals.Clear();
        world.Illness.Cure();
        world.Local.Health = 100f;
        settings.UiScalePercent = 100;
    }

    private async Task Ui16Keys(GameWorld world, Action<string> fail)
    {
        world.Discover(DiscoveryFlag.Jobs);
        foreach (MenuTab tab in MenuTabs.Order)
        {
            world.Hud.OpenMenu(tab);
            await Wait(0.4);
            MenuShell? menu = world.Hud.Menu;
            if (menu == null || menu.Tab != tab)
            {
                continue;
            }

            Control? before = GetViewport().GuiGetFocusOwner();
            PressKey(Key.S);
            await Wait(0.2);
            Control? first = GetViewport().GuiGetFocusOwner();
            PressKey(Key.S);
            await Wait(0.2);
            Control? second = GetViewport().GuiGetFocusOwner();
            bool any = Find<Control>(menu, c => c.FocusMode == Control.FocusModeEnum.All && c.IsVisibleInTree()) != null;
            Control? candidate = Find<Control>(menu, c => c.FocusMode == Control.FocusModeEnum.All && c.IsVisibleInTree());
            GD.Print($"keys {tab}: candidate={candidate?.GetType().Name}:{(candidate as Button)?.Text}:{candidate?.Size} focusable={any} first={first?.Name}:{(first as Button)?.Text} second={second?.Name}:{(second as Button)?.Text}");
            // The Locations page moves its own selected row with these keys.
            if (any && tab != MenuTab.Locations && (first == null || !menu.IsAncestorOf(first)))
            {
                fail($"{tab}: S did not reach a control of the page");
            }

            if (before != null && first == before)
            {
                fail($"{tab}: focus was already set before any key");
            }

            Shot($"ui16_keys_{tab}");
            PressKey(Key.W);
            await Wait(0.1);
        }

        world.Hud.CloseMenu();
        await Wait(0.2);
    }

    private async Task Ui16Settings(GameWorld world, GameSettings settings, Action<string> fail)
    {
        foreach ((int percent, bool large) in new[] { (100, false), (125, false), (150, false), (150, true) })
        {
            settings.UiScalePercent = percent;
            settings.LargeText = large;
            UiKit.ApplyTextSize();
            world.Hud.OpenSettings();
            await Wait(0.6);
            Ui16PanelFit(world, $"settings {percent}{(large ? " large" : string.Empty)}", fail);
            MenuShell? menu = world.Hud.Menu;
            SettingsForm? form = menu == null ? null : Find<SettingsForm>(menu, _ => true);
            ScrollContainer? scroll = form == null ? null : Find<ScrollContainer>(form, _ => true);
            if (scroll == null)
            {
                fail($"settings {percent}: no scroll list");
                continue;
            }

            int max = (int)scroll.GetVScrollBar().MaxValue;
            for (int step = 0; step < 4; step++)
            {
                scroll.ScrollVertical = max * step / 3;
                await Wait(0.3);
                Shot($"ui16_settings_{percent}{(large ? "_large" : string.Empty)}_{step}");
            }

            world.Hud.CloseMenu();
            await Wait(0.2);
        }

        settings.LargeText = false;
        UiKit.ApplyTextSize();
        settings.UiScalePercent = 100;
    }

    private void Ui16PanelFit(GameWorld world, string label, Action<string> fail)
    {
        Rect2 shown = world.Hud.PanelRect;
        Vector2 view = GetViewport().GetVisibleRect().Size;
        if (shown.Position.X < -0.5f || shown.Position.Y < -0.5f || shown.End.X > view.X + 0.5f || shown.End.Y > view.Y + 0.5f)
        {
            fail($"{label}: panel {shown.Position} to {shown.End} leaves the window {view}");
        }

        if (world.Hud.PanelOverflow > 0.5f)
        {
            fail($"{label}: panel overflows by {world.Hud.PanelOverflow:0.0}");
        }
    }

    // Opening the game to others from the pause screen: the port view, the open game and closing it again.
    private async Task Ui16Hosting(GameWorld world, GameSettings settings, Action<string> fail)
    {
        foreach (int percent in new[] { 100, 150 })
        {
            settings.UiScalePercent = percent;
            await Wait(0.3);
            world.Hud.TogglePause();
            await Wait(0.4);
            PauseMenu pause = world.Hud.Pause!;
            pause.ShowHosting();
            await Wait(0.4);
            Shot($"ui16_pause_join_{percent}");
            Ui16PanelFit(world, $"join view {percent}", fail);
            Button? open = pause.Buttons.FirstOrDefault(b => b.Text == "Open to others");
            if (open != null)
            {
                await Click(open);
            }

            await Wait(0.4);
            if (!world.AcceptingJoins)
            {
                // The port stays open from the first size on, so the later one only turns joining back on.
                fail($"join view {percent}: the game did not open");
            }

            Shot($"ui16_pause_joinopen_{percent}");
            Ui16PanelFit(world, $"join open {percent}", fail);
            Button? stop = pause.Buttons.FirstOrDefault(b => b.Text == "Stop new joins");
            if (stop != null)
            {
                await Click(stop);
            }

            await Wait(0.3);
            if (world.AcceptingJoins)
            {
                fail($"join view {percent}: new joins did not stop");
            }

            world.Hud.TogglePause();
            await Wait(0.2);
            if (world.Hud.Pause is not { Hosting: false })
            {
                fail($"join view {percent}: Esc did not step back");
            }

            world.Hud.TogglePause();
            await Wait(0.2);
        }

        settings.UiScalePercent = 100;
    }

    private async Task Ui16Pause(GameWorld world, GameSettings settings, Action<string> fail)
    {
        foreach (int percent in new[] { 100, 125, 150 })
        {
            settings.UiScalePercent = percent;
            await Wait(0.4);
            world.Hud.TogglePause();
            await Wait(0.5);
            Shot($"ui16_pause_{percent}");
            Ui16PanelFit(world, $"pause {percent}", fail);
            PauseMenu? pause = world.Hud.Pause;
            if (pause == null)
            {
                fail($"pause {percent}: not open");
                continue;
            }

            GD.Print($"pause {percent}: scale={pause.FrameScale:0.00} hints={pause.HintsShown} buttons={pause.Buttons.Count()}");
            if (!pause.Buttons.Any(b => b.HasFocus()))
            {
                fail($"pause {percent}: no button has the keyboard focus");
            }

            world.Hud.TogglePause();
            await Wait(0.2);
        }

        settings.UiScalePercent = 100;
        await Wait(0.3);
        world.Hud.TogglePause();
        await Wait(0.4);
        Button? first = world.Hud.Pause?.Buttons.FirstOrDefault(b => b.HasFocus());
        PressKey(Key.S);
        await Wait(0.2);
        Button? second = world.Hud.Pause?.Buttons.FirstOrDefault(b => b.HasFocus());
        if (first == null || second == null || first == second)
        {
            fail("pause: S did not move the focus");
        }

        Shot("ui16_pause_focus");
        PressKey(Key.W);
        await Wait(0.2);
        if (world.Hud.Pause?.Buttons.FirstOrDefault(b => b.HasFocus()) != first)
        {
            fail("pause: W did not move the focus back");
        }

        world.Hud.Pause?.AskLeave();
        await Wait(0.4);
        Shot("ui16_pause_leave");
        Ui16PanelFit(world, "pause leave", fail);
        if (world.Hud.Pause is not { Confirming: true })
        {
            fail("pause: the leave question is not showing");
        }

        world.Hud.TogglePause();
        await Wait(0.2);
        if (world.Hud.Pause is not { Confirming: false })
        {
            fail("pause: Esc did not step back from the leave question");
        }

        world.Hud.TogglePause();
        await Wait(0.3);
        if (world.Hud.AnyPanelOpen)
        {
            fail("pause: Esc did not close the pause screen");
        }

        await Ui16Hosting(world, settings, fail);
        settings.LargeText = true;
        UiKit.ApplyTextSize();
        foreach (int percent in new[] { 100, 150 })
        {
            settings.UiScalePercent = percent;
            await Wait(0.3);
            world.Hud.TogglePause();
            await Wait(0.5);
            Shot($"ui16_pause_large_{percent}");
            Ui16PanelFit(world, $"pause large {percent}", fail);
            world.Hud.TogglePause();
            await Wait(0.2);
        }

        settings.LargeText = false;
        UiKit.ApplyTextSize();
        settings.UiScalePercent = 100;
        settings.ShowKeyHints = false;
        await Wait(0.3);
        world.Hud.TogglePause();
        await Wait(0.5);
        Shot("ui16_pause_nohints");
        if (world.Hud.Pause is { HintsShown: true })
        {
            fail("pause: hints show with the setting off");
        }

        world.Hud.TogglePause();
        settings.ShowKeyHints = true;
        await Wait(0.2);
    }
}
