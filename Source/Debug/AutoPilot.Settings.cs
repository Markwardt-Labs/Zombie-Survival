namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static T? FindNode<T>(Node parent)
        where T : Node
    {
        foreach (Node child in parent.GetChildren())
        {
            if (child is T found)
            {
                return found;
            }

            T? deeper = FindNode<T>(child);
            if (deeper != null)
            {
                return deeper;
            }
        }

        return null;
    }

    private void PressKey(Key key)
    {
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = key, Keycode = key, Pressed = true });
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = key, Keycode = key, Pressed = false });
    }

    private void PanelCheck(GameWorld world, string label)
    {
        Rect2 shown = world.Hud.PanelRect;
        Vector2 view = GetViewport().GetVisibleRect().Size;
        bool inside = shown.Position.X >= -0.5f && shown.Position.Y >= -0.5f && shown.End.X <= view.X + 0.5f && shown.End.Y <= view.Y + 0.5f;
        GD.Print($"{label}: panel at {shown.Position} to {shown.End} onscreen={inside} overflow={world.Hud.PanelOverflow:0.0}");
    }

    /// <summary>Shows the settings form, a rebinding in progress, a conflict, a prompt with rebound keys, a dark prompt box, and the interface at 125 and 150 percent with larger text, with screenshots. The settings file is put back afterwards.</summary>
    private async Task SettingsTour(GameWorld world)
    {
        string saved = FileAccess.FileExists("user://settings.json") ? FileAccess.GetFileAsString("user://settings.json") : string.Empty;
        GameSettings settings = GameSettings.Current;
        try
        {
            world.Hud.OpenSettings();
            await Wait(0.5);
            Shot("settings_sound");
            PanelCheck(world, "settings 100");
            SettingsForm form = FindNode<SettingsForm>(world.Hud)!;
            form.ScrollToControls();
            await Wait(0.3);
            form.ScrollToControls();
            await Wait(0.3);
            Shot("settings_controls");
            KeyBindingsForm keys = FindNode<KeyBindingsForm>(form)!;
            keys.BeginRebind("interact", 0);
            form.ScrollTo(keys.SlotButton("interact", 0));
            await Wait(0.3);
            Shot("settings_rebinding");
            PressKey(Key.G);
            await Wait(0.3);
            GD.Print($"rebound interact: message='{keys.Message}' listening={keys.IsListening} key={KeyBindings.Label(GameInput.Interact)} events={string.Join(",", InputMap.ActionGetEvents(GameInput.Interact).Select(e => e.AsText()))}");
            keys.BeginRebind("quick_heal", 0);
            PressKey(Key.R);
            await Wait(0.3);
            form.ScrollTo(keys.SlotButton("quick_heal", 0));
            await Wait(0.3);
            GD.Print($"conflict: message='{keys.Message}' heal={KeyBindings.Label(GameInput.QuickHeal)} secondary={KeyBindings.Label(GameInput.Secondary)}");
            Shot("settings_conflict");
            keys.BeginRebind("sprint", 1);
            PressKey(Key.Escape);
            await Wait(0.3);
            GD.Print($"escape cancels: message='{keys.Message}' listening={keys.IsListening} panelOpen={world.Hud.AnyPanelOpen} sprint2={KeyBindings.Table.Get("sprint", 1)}");
            await Tap(GameInput.Pause);
            GD.Print($"escape outside closes the panel: open={world.Hud.AnyPanelOpen}");

            CityMap city = world.City;
            ZoneInfo floor = city.Zones.First(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Doorways.Any(d => !d.Horizontal && world.PlanBrace(d.DoorId, new Vector2(d.X + 20, d.Y)) != null));
            Doorway doorway = floor.Doorways.First(d => !d.Horizontal && world.PlanBrace(d.DoorId, new Vector2(d.X + 20, d.Y)) != null);
            world.Door(doorway.DoorId).Open = false;
            world.DebugTeleport(floor.Id, new Vector2(doorway.X + 20, doorway.Y));
            await Wait(0.8);
            Shot("settings_prompt_rebound");
            GD.Print($"prompt shown='{world.Hud.PromptShown}' / '{world.Hud.PromptSecondaryShown}' (source '{world.PromptText}')");
            settings.HighContrastPrompts = true;
            KeyBindings.Touch();
            await Wait(0.4);
            Shot("settings_prompt_box");
            settings.ShowKeyHints = false;
            KeyBindings.Touch();
            await Wait(0.4);
            GD.Print($"hints off: '{world.Hud.PromptShown}' / '{world.Hud.PromptSecondaryShown}'");
            Shot("settings_prompt_nohints");
            settings.ShowKeyHints = true;
            settings.HighContrastPrompts = false;
            KeyBindings.Touch();

            world.Hud.Banner("The dead are near", UiKit.Danger, 30f);
            world.Hud.Banner2("Board up a door", 30f);
            world.Hud.Flash(new Color(0.8f, 0.05f, 0.05f, 0.35f));
            await Wait(0.2);
            Shot("settings_flash_normal");
            settings.ReduceFlashing = true;
            world.Hud.Flash(new Color(0.8f, 0.05f, 0.05f, 0.35f));
            await Wait(0.2);
            Shot("settings_flash_reduced");
            settings.ReduceFlashing = false;
            await Wait(1.0);
            Shot("settings_hud100");
            foreach (int percent in new[] { 125, 150 })
            {
                settings.UiScalePercent = percent;
                await Wait(0.5);
                Shot($"settings_hud{percent}");
                world.Hud.TogglePause();
                await Wait(0.4);
                Shot($"settings_pause{percent}");
                PanelCheck(world, $"pause {percent}");
                world.Hud.OpenSettings();
                await Wait(0.5);
                Shot($"settings_form{percent}");
                PanelCheck(world, $"settings {percent}");
                form = FindNode<SettingsForm>(world.Hud)!;
                form.ScrollToControls();
                await Wait(0.3);
                form.ScrollToControls();
                await Wait(0.3);
                Shot($"settings_controls{percent}");
                world.Hud.TogglePause();
                await Wait(0.2);
            }

            settings.LargeText = true;
            UiKit.ApplyTextSize();
            world.Hud.OpenSettings();
            await Wait(0.5);
            Shot("settings_large150");
            PanelCheck(world, "settings large 150");
            world.Hud.TogglePause();
            settings.UiScalePercent = 100;
            world.Hud.TogglePause();
            await Wait(0.5);
            Shot("settings_pause_large");
            PanelCheck(world, "pause large");
            world.Hud.OpenSettings();
            await Wait(0.5);
            Shot("settings_large100");
            PanelCheck(world, "settings large 100");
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
