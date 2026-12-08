namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Opens the long lists (notes, awards, hints, crafting, a full bag) at 100 and 150 percent with everything filled in, reports panels that overflow and saves a sheet of every item icon.</summary>
    private async Task TourLists(GameWorld world)
    {
        GameSettings settings = GameSettings.Current;
        string saved = FileAccess.FileExists("user://settings.json") ? FileAccess.GetFileAsString("user://settings.json") : string.Empty;
        try
        {
            world.DebugFillProgress();
            world.DebugFillJournal();
            foreach (ItemDef item in ItemCatalog.All.Where(i => !i.IsWeapon).OrderBy(i => (int)i.Kind).Take(40).Where((_, i) => i % 3 == 0).Take(14))
            {
                world.DebugGive(item.Id, 1);
            }

            world.DebugGive("bat", 1);
            world.DebugGive("flashlight", 1);
            TourIconSheet();
            foreach (int percent in new[] { 100, 150 })
            {
                settings.UiScalePercent = percent;
                world.Hud.OpenJournalNote(5);
                await Wait(0.4);
                TourPanelFits(world, $"notes list {percent}");
                Shot($"lists_{percent}_notes");
                foreach ((int page, string name) in new[] { (3, "awards"), (4, "hints"), (2, "stats") })
                {
                    world.Hud.OpenJournalTab(page);
                    await Wait(0.35);
                    TourPanelFits(world, $"{name} {percent}");
                    Shot($"lists_{percent}_{name}");
                }

                world.Hud.OpenMenu(MenuTab.Crafting);
                await Wait(0.35);
                TourPanelFits(world, $"crafting {percent}");
                Shot($"lists_{percent}_crafting");
                world.Hud.OpenMenu(MenuTab.Inventory);
                await Wait(0.35);
                if (world.Hud.Menu?.PageOf(MenuTab.Inventory) is InventoryPage page2)
                {
                    page2.Select(3);
                }

                await Wait(0.3);
                TourPanelFits(world, $"inventory {percent}");
                Shot($"lists_{percent}_inventory");
                world.Hud.CloseMenu();
                await Wait(0.2);
            }

            settings.UiScalePercent = 100;
        }
        finally
        {
            world.Hud.CloseMenu();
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

    /// <summary>Paints every item icon at 3x into one sheet in catalog order and prints the ids row by row.</summary>
    private void TourIconSheet()
    {
        List<ItemDef> items = ItemCatalog.All.ToList();
        int columns = 12;
        int rows = (items.Count + columns - 1) / columns;
        Image sheet = Image.CreateEmpty(columns * 80, rows * 80, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.16f, 0.14f, 0.12f));
        for (int i = 0; i < items.Count; i++)
        {
            Image icon = (Image)ItemIcons.Icon(items[i].Id).Image.Duplicate();
            icon.Resize(72, 72, Image.Interpolation.Nearest);
            sheet.BlendRect(icon, new Rect2I(Vector2I.Zero, icon.GetSize()), new Vector2I((i % columns * 80) + 4, (i / columns * 80) + 4));
        }

        sheet.SavePng($"{output}/icons.png");
        for (int r = 0; r < rows; r++)
        {
            GD.Print($"icons row {r}: {string.Join(" ", items.Skip(r * columns).Take(columns).Select(i => i.Id))}");
        }
    }
}
