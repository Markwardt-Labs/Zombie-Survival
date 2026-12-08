namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Prints whether the open panel lies inside the window (in base canvas units), so a menu that overflows a window shape is reported as a TOUR FAIL line.</summary>
    private bool TourPanelFits(GameWorld world, string label)
    {
        Rect2 shown = world.Hud.PanelRect;
        Vector2 view = GetViewport().GetVisibleRect().Size;
        bool inside = shown.Size.X > 0f && shown.Position.X >= -0.5f && shown.Position.Y >= -0.5f && shown.End.X <= view.X + 0.5f && shown.End.Y <= view.Y + 0.5f;
        bool readable = world.Hud.PanelScale >= ModalPanel.MinimumScale - 0.001f;
        inside &= readable;
        int clipped = ScrollBarsOutside(world.Hud, shown);
        inside &= clipped == 0;
        if (clipped > 0)
        {
            GD.Print($"TOUR scroll bars outside the panel: {clipped}");
        }

        GD.Print($"TOUR {(inside ? "ok" : "FAIL")}: {label} scale={world.Hud.PanelScale:0.00} rect={shown.Position}..{shown.End} view={view} window={GetWindow().Size}");
        return inside;
    }

    // Counts the scroll bars that show but whose far end lies past the panel, which means a list is wider than its page and the bar is clipped away.
    private static int ScrollBarsOutside(Node node, Rect2 panel)
    {
        int count = 0;
        if (node is ScrollContainer scroll && scroll.IsVisibleInTree())
        {
            VScrollBar bar = scroll.GetVScrollBar();
            if (bar.Visible)
            {
                float end = (bar.GetGlobalTransformWithCanvas() * bar.Size).X;
                bool outside = end > panel.End.X + 0.5f;
                for (Node? up = scroll.GetParent(); up != null && !outside; up = up.GetParent())
                {
                    if (up is Control { ClipContents: true } clip)
                    {
                        outside = end > (clip.GetGlobalTransformWithCanvas() * clip.Size).X + 0.5f;
                    }
                }

                if (outside)
                {
                    GD.Print($"TOUR   bar of {scroll.GetPath()} ends at {end:0.0}, panel ends at {panel.End.X:0.0}; scroll size {scroll.Size} child {scroll.GetChild<Control>(0).Size} min {scroll.GetChild<Control>(0).GetCombinedMinimumSize()} bar {bar.Size} scale {scroll.GetGlobalTransformWithCanvas().Scale}");
                    count++;
                }
            }
        }

        foreach (Node child in node.GetChildren())
        {
            count += ScrollBarsOutside(child, panel);
        }

        return count;
    }

    private async Task TourUi(GameWorld world)
    {
        GameSettings settings = GameSettings.Current;
        string saved = FileAccess.FileExists("user://settings.json") ? FileAccess.GetFileAsString("user://settings.json") : string.Empty;
        try
        {
            CityMap city = world.City;
            world.Lighting.Cycle.Set(15f);
            world.DebugFillProgress();
            world.DebugGive("bat", 1);
            world.DebugGive("beans", 3);
            world.DebugGive("planks", 4);
            foreach (int percent in new[] { 100, 125, 150 })
            {
                settings.UiScalePercent = percent;
                foreach (MenuTab tab in MenuTabs.Order)
                {
                    world.Hud.OpenMenu(tab);
                    await Wait(0.35);
                    TourPanelFits(world, $"menu {percent} {tab}");
                    Shot($"ui_{percent}_{tab}");
                }

                world.Hud.OpenCharacter();
                await Wait(0.2);
                world.Hud.OpenJournalTab(1);
                await Wait(0.3);
                TourPanelFits(world, $"journal notes {percent}");
                Shot($"ui_{percent}_journal_notes");
                world.Hud.CloseMenu();
                await Wait(0.2);
                world.DebugBaseWithBoard();
                world.Hud.OpenContracts();
                await Wait(0.4);
                TourPanelFits(world, $"contracts {percent}");
                Shot($"ui_{percent}_contracts");
                world.Hud.CloseOpenPanel();
                await Wait(0.2);
            }

            settings.UiScalePercent = 100;
            int zone = city.StartZone;
            world.DebugTeleport(zone, new Vector2(700f, CityMap.LaneY));
            await Wait(0.5);
            world.DebugTrader(zone, 900f);
            await Wait(1.0);
            world.DebugTeleport(zone, new Vector2(900f, CityMap.LaneY + 8f));
            await Wait(0.6);
            foreach (int percent in new[] { 100, 150 })
            {
                settings.UiScalePercent = percent;
                world.Hud.OpenTrade();
                await Wait(0.4);
                TourPanelFits(world, $"trade {percent}");
                Shot($"ui_{percent}_trade");
                world.Hud.CloseOpenPanel();
                await Wait(0.2);
            }

            settings.UiScalePercent = 100;
        }
        finally
        {
            world.Hud.CloseMenu();
            world.Hud.CloseOpenPanel();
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
