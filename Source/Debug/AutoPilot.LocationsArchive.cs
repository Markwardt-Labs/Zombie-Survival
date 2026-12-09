namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Opens the Locations tab with every location of the world known at each interface size (`--scales=100,125,150`), archives some, expands and collapses the archive, uses the keys, restores them and opens the Base tab inside the base, shooting each state (`locations_arch_*.png`) and printing `LOCATIONS FAIL` for a panel outside the window, a sideways scroll bar, a wrong archive count, a tracked location that stays on the compass after archiving or a key that does nothing.</summary>
    private async Task LocationsArchive(GameWorld world)
    {
        MenuMemory.Reset();
        locationFails = 0;
        GameSettings settings = GameSettings.Current;
        int[] scales = [.. arguments.GetValueOrDefault("scales", "100,125,150").Split(',').Select(s => int.Parse(s, System.Globalization.CultureInfo.InvariantCulture))];
        world.Lighting.Cycle.Set(15.5f);
        world.DebugUnlockAll();
        List<LocationId> everything = world.LocationIndex.All.Select(l => l.Id).ToList();
        LocationReport("the world has many locations", everything.Count >= 20, $"{everything.Count} locations");
        CityMap city = world.City;
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.5);
        world.CampaignAction("base");
        await Wait(0.4);
        foreach (int percent in scales)
        {
            settings.UiScalePercent = percent;
            string tag = $"locations_arch_{percent}";
            world.Track(null);
            world.Locations.Load(new LocationData { Known = everything.Select(i => i.Key).ToList() });
            world.Hud.OpenMenu(MenuTab.Locations);
            await Wait(0.5);
            LocationsPage page = (LocationsPage)world.Hud.Menu!.PageOf(MenuTab.Locations);
            int known = world.KnownLocations().Count();
            LocationReport($"{percent}: the list shows every row", RowCount(world) == known && page.KeyRows.Count == known, $"{RowCount(world)} rows, {known} known");
            LocationReport($"{percent}: the long list fits", LocationFits(world, $"long {percent}"), $"rect {world.Hud.PanelRect}");
            Shot($"{tag}_1_long");

            // Archive six, the tracked one among them.
            List<LocationId> stored = everything.Where(LocationListModel.CanArchive).ToList();
            List<LocationId> picks = Enumerable.Range(0, 6).Select(i => stored[(i * Math.Max(1, stored.Count / 6)) % stored.Count]).Distinct().ToList();
            world.Track(picks[0]);
            await Wait(0.3);
            LocationReport($"{percent}: the compass points at a location", world.Tracked == picks[0] && world.Hud.CompassAngle != null, $"{world.Tracked}");
            foreach (LocationId id in picks)
            {
                world.ArchiveLocation(id);
            }

            await Wait(0.4);
            LocationReport($"{percent}: archiving the tracked location clears the compass", world.Tracked == null && world.Hud.CompassAngle == null, $"{world.Tracked}");
            world.Track(picks[0]);
            LocationReport($"{percent}: an archived location cannot be tracked", world.Tracked == null, $"{world.Tracked}");
            LocationReport($"{percent}: the archive heading counts them, collapsed", ButtonTexts(world).Contains(LocationListModel.ArchiveTitle(picks.Count)) && ButtonTexts(world).Count(t => t == "Restore") == 0 && RowCount(world) == known - picks.Count, $"{string.Join("|", ButtonTexts(world).Where(t => t.StartsWith("Archived", StringComparison.Ordinal)))}, rows {RowCount(world)}");
            await ScrollMenuToEnd(world);
            Shot($"{tag}_2_collapsed");

            page.ToggleArchive();
            await Wait(0.4);
            LocationReport($"{percent}: opening the archive lists them with Restore", ButtonTexts(world).Count(t => t == "Restore") == picks.Count && RowCount(world) == known, $"{ButtonTexts(world).Count(t => t == "Restore")} restore buttons, rows {RowCount(world)}");
            LocationReport($"{percent}: the open archive fits", LocationFits(world, $"open {percent}"), $"rect {world.Hud.PanelRect}");
            await ScrollMenuToEnd(world);
            Shot($"{tag}_3_expanded");

            // Keys: down selects the first row, Enter tracks it, Delete archives it and moves on, down to the heading opens and closes the archive.
            page.Select(null);
            await TapKey(Key.Down);
            LocationId first = page.KeyRows[0];
            LocationReport($"{percent}: Down selects the first row", page.Selected == first, $"{page.Selected}");
            await TapKey(Key.Enter);
            LocationReport($"{percent}: Enter tracks the selected row", world.Tracked == first && world.Hud.CompassAngle != null, $"{world.Tracked}");
            await TapKey(Key.Delete);
            LocationReport($"{percent}: Delete archives it, untracks it and selects the next row", world.Locations.IsArchived(first) && world.Tracked == null && page.Selected == page.KeyRows[0] && page.Selected != first, $"selected {page.Selected}");
            Shot($"{tag}_4_keys");
            page.Select(LocationListModel.HeaderId);
            await TapKey(Key.Enter);
            LocationReport($"{percent}: Enter on the heading closes the archive", !page.ArchiveOpen && ButtonTexts(world).Count(t => t == "Restore") == 0, $"{page.ArchiveOpen}");
            await TapKey(Key.Enter);
            LocationReport($"{percent}: Enter on the heading opens the archive", page.ArchiveOpen && ButtonTexts(world).Count(t => t == "Restore") == picks.Count + 1, $"{page.ArchiveOpen}");
            page.Select(first);
            await TapKey(Key.Delete);
            LocationReport($"{percent}: Delete on an archived row restores it", !world.Locations.IsArchived(first), $"{world.Locations.Archived.Count} archived");

            // Restore the rest with the buttons' own path.
            foreach (LocationId id in world.Locations.Archived.ToList())
            {
                world.RestoreLocation(id);
            }

            await Wait(0.4);
            LocationReport($"{percent}: restoring all removes the archive", world.Locations.Archived.Count == 0 && !ButtonTexts(world).Any(t => t.StartsWith("Archived", StringComparison.Ordinal)) && RowCount(world) == known, $"rows {RowCount(world)}");
            world.Track(picks[0]);
            LocationReport($"{percent}: a restored location can be tracked", world.Tracked == picks[0], $"{world.Tracked}");
            Shot($"{tag}_5_restored");
            world.Hud.OpenMenu(MenuTab.Base);
            await Wait(0.5);
            LocationReport($"{percent}: the Base tab fits", LocationFits(world, $"base {percent}"), $"rect {world.Hud.PanelRect}");
            Shot($"{tag}_6_base");
            world.Hud.CloseMenu();
            await Wait(0.2);
        }

        settings.UiScalePercent = 100;
        world.Hud.OpenMenu(MenuTab.Locations);
        await Wait(0.4);
        string text = string.Join(" | ", LocationPageText(world));
        LocationReport("the Locations tab holds no base controls", !new[] { "Make this my base", "Claim as outpost", "Move base here", "Give up outpost", "Open storage", "Rest and save", "Projects and crafting" }.Any(t => text.Contains(t, StringComparison.Ordinal)), text.Length > 160 ? text[..160] : text);
        world.Hud.CloseMenu();
        GD.Print($"LOCATIONS done fails={locationFails}");
    }

    private async Task TapKey(Key key)
    {
        Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = true });
        await Wait(0.12);
        Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
        await Wait(0.25);
    }

    private async Task ScrollMenuToEnd(GameWorld world)
    {
        ScrollContainer? scroll = world.Hud.Menu == null ? null : MenuNodes<ScrollContainer>(world.Hud.Menu).FirstOrDefault(s => s.IsVisibleInTree());
        if (scroll != null)
        {
            scroll.ScrollVertical = 100000;
        }

        await Wait(0.3);
    }

    private bool LocationFits(GameWorld world, string label)
    {
        bool fits = TourPanelFits(world, label);
        int sideways = world.Hud.Menu == null ? 0 : MenuNodes<ScrollContainer>(world.Hud.Menu).Count(s => s.IsVisibleInTree() && s.GetHScrollBar().Visible);
        if (sideways > 0)
        {
            GD.Print($"LOCATIONS a page scrolls sideways: {sideways} ({label})");
        }

        return fits && sideways == 0;
    }

    private static int RowCount(GameWorld world)
        => ButtonTexts(world).Count(t => t is "Track" or "Untrack" or "Restore");

    private static List<string> ButtonTexts(GameWorld world)
        => world.Hud.Menu == null ? [] : MenuNodes<Button>(world.Hud.Menu).Where(b => b.IsVisibleInTree()).Select(b => b.Text).ToList();

    private static IEnumerable<T> MenuNodes<T>(Node root)
        where T : Node
    {
        foreach (Node child in root.GetChildren())
        {
            if (child is T match)
            {
                yield return match;
            }

            foreach (T nested in MenuNodes<T>(child))
            {
                yield return nested;
            }
        }
    }
}
