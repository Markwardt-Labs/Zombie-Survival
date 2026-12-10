namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private async Task GameMenuShot(string name, double settle = 0.35)
    {
        await Wait(settle);
        Shot($"gm_{name}");
    }

    private async Task GameMenuTab(GameWorld world, MenuTab tab, string name, double settle = 0.35)
    {
        world.Hud.OpenMenu(tab);
        await GameMenuShot(name, settle);
    }

    private void GameMenuCheck(GameWorld world, string label)
    {
        Rect2 shown = world.Hud.PanelRect;
        Vector2 view = GetViewport().GetVisibleRect().Size;
        bool inside = shown.Position.X >= -0.5f && shown.Position.Y >= -0.5f && shown.End.X <= view.X + 0.5f && shown.End.Y <= view.Y + 0.5f;
        MenuShell? menu = world.Hud.Menu;
        GD.Print($"{label}: tab={menu?.Tab} district='{menu?.DistrictText}' place='{menu?.PlaceText}' rect={shown.Position}..{shown.End} onscreen={inside} compact={menu?.Compact} blocked={world.InputBlocked}");
    }

    /// <summary>Opens the unified game menu with the Tab key, walks every page in two districts and states at 100 percent, shows the character and inventory pages at 125 and 150 percent, with larger text and with dark prompt boxes, in the subway and in an interior, edits the appearance and checks the keys and the automatic closing on death. The settings file is put back afterwards.</summary>
    private async Task GameMenuTour(GameWorld world)
    {
        string saved = FileAccess.FileExists(UserFiles.Settings) ? FileAccess.GetFileAsString(UserFiles.Settings) : string.Empty;
        GameSettings settings = GameSettings.Current;
        try
        {
            CityMap city = world.City;
            BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
            ZoneInfo room = city.Zones[home.Rooms[0]];
            world.Lighting.Cycle.Set(15.5f);
            world.DebugTeleport(room.Id, room.Floor.GetCenter());
            await Wait(0.5);
            world.CampaignAction("base");
            world.DebugCampaign(c =>
            {
                c.AddProject(BaseProjects.Workbench);
                c.AddProject(BaseProjects.Kitchen);
            });
            foreach ((string id, int count) in new[] { ("planks", 30), ("scrap", 20), ("nails", 30), ("cloth", 10), ("beans", 8), ("water", 6) })
            {
                world.DebugStash(id, count);
            }

            foreach ((string id, int count) in new[] { ("bat", 1), ("knife", 1), ("pistol", 1), ("bandage", 4), ("beans", 3), ("water", 2), ("cloth", 7), ("scrap", 4), ("tape", 1), ("planks", 3), ("nails", 5), ("antiseptic", 1), ("flashlight", 1), ("riothelmet", 1), ("motojacket", 1), ("ammo_9mm", 12) })
            {
                world.DebugGive(id, count);
            }

            foreach (string armor in new[] { "riothelmet", "motojacket" })
            {
                world.UseSlot(Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == armor));
            }

            int bat = Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "bat");
            world.Local.Bag.Equip(bat);
            int pistol = Array.FindIndex(world.Local.Bag.Slots, s => s is { Id: "pistol" });
            world.Local.Bag.Slots[pistol] = world.Local.Bag.Slots[pistol]! with { Loaded = 7, Mods = "suppressor" };
            world.BagChanged();
            world.DebugGrantXp(SkillKind.Melee, 140);
            world.DebugGrantXp(SkillKind.Scavenging, 60);
            world.DebugGrantXp(SkillKind.Crafting, 420);
            world.DebugGrantXp(SkillKind.Stealth, 2200);
            world.DebugFillProgress();
            world.DebugReadNotes(0, 3, 9, 15, 22, 28, 30, 36, 41, 48, 52, 55);
            world.DebugRecruit(3);
            world.DebugAddRequests();
            world.DebugMarkStory(["group_three"]);
            await Wait(9.0);
            world.Illness.Sicken(IllnessRules.SickSeconds);
            world.Local.Health = 41f;
            world.Local.Stamina = 63f;
            await Wait(0.8);

            MenuMemory.Reset();
            PressKey(Key.Tab);
            await Wait(0.5);
            GameMenuCheck(world, "tab opens");
            GD.Print($"first open on character={world.Hud.Menu?.Tab == MenuTab.Character} open={world.Hud.MenuOpen} blocked={world.InputBlocked}");
            Shot("gm_01_character_interior");
            await GameMenuTab(world, MenuTab.Inventory, "02_inventory_empty");
            ((InventoryPage)world.Hud.Menu!.PageOf(MenuTab.Inventory)).Select(pistol);
            await GameMenuShot("03_inventory_pistol");
            GameMenuCheck(world, "inventory");
            ((InventoryPage)world.Hud.Menu!.PageOf(MenuTab.Inventory)).Select(Array.FindIndex(world.Local.Bag.Slots, s => s is { Id: "bandage" }));
            await GameMenuShot("04_inventory_bandage");
            await GameMenuTab(world, MenuTab.Crafting, "05_crafting");
            CraftingPage crafting = (CraftingPage)world.Hud.Menu!.PageOf(MenuTab.Crafting);
            crafting.Select("bandage");
            await GameMenuShot("06_crafting_ready");
            crafting.SetFilter("Weapons", false);
            crafting.Select("sledge");
            await GameMenuShot("07_crafting_weapons_unavailable");
            crafting.SetFilter(null, true);
            await GameMenuShot("08_crafting_can_make");
            crafting.SetFilter(null, false);
            await GameMenuTab(world, MenuTab.Skills, "09_skills");
            for (int section = 0; section <= 6; section++)
            {
                world.Hud.OpenJournalTab(section);
                if (section == 1)
                {
                    world.Hud.OpenJournalNote(9);
                }

                await GameMenuShot($"10_journal_{section}");
            }

            await GameMenuTab(world, MenuTab.Locations, "11_map");
            await GameMenuTab(world, MenuTab.People, "12_people");
            await GameMenuTab(world, MenuTab.Base, "13_base");
            await GameMenuTab(world, MenuTab.Settings, "14_settings");
            GameMenuCheck(world, "settings");

            // Appearance.
            world.Hud.OpenMenu(MenuTab.Character);
            await Wait(0.3);
            string before = world.Local.Look.Encode();
            world.Hud.OpenCharacter();
            await GameMenuShot("15_appearance");
            GameMenuCheck(world, "appearance");
            CharacterPage page = (CharacterPage)world.Hud.Menu!.PageOf(MenuTab.Character);
            CharacterEditor editor = page.Editor!.Editor!;
            editor.Apply(editor.Look with { Female = true, HairStyle = 3, HairColor = 4, Shirt = 8, Pant = 3, Skin = 5, Headwear = 2 });
            await GameMenuShot("16_appearance_edited");
            GD.Print($"draft dirty={page.Editor.Draft.Dirty} world look unchanged={world.Local.Look.Encode() == before}");
            page.Editor.Cancel();
            await Wait(0.3);
            GD.Print($"after cancel: look unchanged={world.Local.Look.Encode() == before} editing={page.Editing}");
            world.Hud.OpenCharacter();
            await Wait(0.3);
            editor = page.Editor!.Editor!;
            editor.Apply(editor.Look with { Female = true, HairStyle = 3, HairColor = 4, Shirt = 8, Pant = 3, Skin = 5, Headwear = 2 });
            page.Editor.Apply();
            await GameMenuShot("17_appearance_applied");
            GD.Print($"after apply: look={world.Local.Look.Encode()} saved={GameSettings.Current.Look} armorKept={world.Local.Look.Helmet}/{world.Local.Look.Vest}");

            // Navigation.
            world.Hud.OpenMenu(MenuTab.Character);
            await Wait(0.2);
            PressKey(Key.D);
            await Wait(0.3);
            GD.Print($"D goes right: tab={world.Hud.Menu?.Tab}");
            PressKey(Key.A);
            PressKey(Key.A);
            await Wait(0.3);
            GD.Print($"A twice wraps: tab={world.Hud.Menu?.Tab}");
            PressKey(Key.Tab);
            await Wait(0.3);
            GD.Print($"Tab closes: open={world.Hud.MenuOpen}");
            PressKey(Key.Tab);
            await Wait(0.3);
            GD.Print($"Tab reopens on last tab: tab={world.Hud.Menu?.Tab} (expected Settings)");
            await Tap(GameInput.Pause);
            GD.Print($"Esc closes: open={world.Hud.MenuOpen} panel={world.Hud.AnyPanelOpen}");
            await Tap(GameInput.Skills);
            GD.Print($"K opens skills: {world.Hud.Menu?.Tab}");
            await Tap(GameInput.Inventory);
            GD.Print($"I switches to inventory: {world.Hud.Menu?.Tab}");
            await Tap(GameInput.Inventory);
            GD.Print($"I again closes: open={world.Hud.MenuOpen}");
            await Tap(GameInput.Journal);
            await Tap(GameInput.Journal);
            await Tap(GameInput.Survey);
            GD.Print($"B opens map: {world.Hud.Menu?.Tab}");
            await Tap(GameInput.People);
            GD.Print($"N switches to people: {world.Hud.Menu?.Tab}");
            await Tap(GameInput.Pause);
            world.Hud.OpenBase();
            await Wait(0.4);
            Shot("gm_18_base_panel_modal");
            world.Hud.OpenMenu(MenuTab.Base);
            await Wait(0.3);
            GD.Print($"menu closes the modal: modalMenu={world.Hud.MenuOpen}");
            world.Hud.CloseMenu();
            world.Hud.TogglePause();
            await GameMenuShot("19_pause_modal");
            world.Hud.TogglePause();

            // Street in a district, weather, night.
            world.ForceEvent(WorldEventKind.Storm);
            world.DebugTeleport(CityMap.StreetZoneOf(District.Downtown), new Vector2(1400, CityMap.LaneY));
            await Wait(1.0);
            world.Hud.OpenMenu(MenuTab.Character);
            await GameMenuShot("20_downtown_street_storm", 0.6);
            GameMenuCheck(world, "downtown");
            world.Hud.OpenMenu(MenuTab.Inventory);
            await GameMenuShot("21_downtown_inventory");
            world.Hud.CloseMenu();
            world.DebugTeleport(city.TunnelInto(District.Downtown), new Vector2(600, 270));
            await Wait(1.0);
            world.Hud.OpenMenu(MenuTab.Locations);
            await GameMenuShot("22_subway_map", 0.5);
            GameMenuCheck(world, "subway");
            world.Hud.OpenMenu(MenuTab.Character);
            await GameMenuShot("23_subway_character");
            world.Hud.CloseMenu();
            world.DebugTeleport(city.TunnelInto(District.Military), new Vector2(600, 270));
            await Wait(0.8);
            world.Hud.OpenMenu(MenuTab.Character);
            await Wait(0.5);
            GameMenuCheck(world, "sewer");
            world.Hud.CloseMenu();
            world.DebugTeleport(CityMap.StreetZoneOf(District.Medical), new Vector2(1000, CityMap.LaneY));
            await Wait(0.8);
            world.Lighting.Cycle.Set(22.5f);
            world.Hud.OpenMenu(MenuTab.Crafting);
            await GameMenuShot("24_medical_night_crafting", 0.6);
            GameMenuCheck(world, "medical");
            world.Hud.CloseMenu();
            world.DebugTeleport(room.Id, room.Floor.GetCenter());
            await Wait(0.8);
            world.Hud.OpenMenu(MenuTab.Character);
            await GameMenuShot("25_interior_character", 0.5);
            GameMenuCheck(world, "interior");

            // Scales and accessibility.
            foreach (int percent in new[] { 125, 150 })
            {
                settings.UiScalePercent = percent;
                foreach (MenuTab tab in MenuTabs.Order)
                {
                    world.Hud.OpenMenu(tab);
                    await GameMenuShot($"30_scale{percent}_{(int)tab}_{tab.ToString().ToLowerInvariant()}", 0.4);
                    GameMenuCheck(world, $"scale {percent} {tab}");
                }

                world.Hud.OpenCharacter();
                await GameMenuShot($"31_scale{percent}_appearance", 0.4);
                if (arguments.ContainsKey("dump") && percent == 150)
                {
                    DumpLayout(world.Hud);
                }

                GameMenuCheck(world, $"appearance {percent}");
                ((CharacterPage)world.Hud.Menu!.PageOf(MenuTab.Character)).Editor!.Editor!.ShowClothes(true);
                await GameMenuShot($"31_scale{percent}_appearance_clothes", 0.4);
                world.Hud.OpenMenu(MenuTab.Journal);
                world.Hud.OpenJournalTab(1);
                await GameMenuShot($"32_scale{percent}_journal_notes", 0.4);
                world.Hud.OpenJournalTab(5);
                await GameMenuShot($"32_scale{percent}_journal_radio", 0.4);
            }

            settings.UiScalePercent = 100;
            settings.LargeText = true;
            UiKit.ApplyTextSize();
            foreach (MenuTab tab in new[] { MenuTab.Character, MenuTab.Inventory, MenuTab.Crafting, MenuTab.Journal })
            {
                world.Hud.OpenMenu(tab);
                await GameMenuShot($"40_large100_{tab.ToString().ToLowerInvariant()}", 0.4);
                GameMenuCheck(world, $"large {tab}");
            }

            settings.UiScalePercent = 150;
            foreach (MenuTab tab in new[] { MenuTab.Character, MenuTab.Inventory })
            {
                world.Hud.OpenMenu(tab);
                await GameMenuShot($"41_large150_{tab.ToString().ToLowerInvariant()}", 0.4);
                GameMenuCheck(world, $"large 150 {tab}");
            }

            world.Hud.OpenCharacter();
            ((CharacterPage)world.Hud.Menu!.PageOf(MenuTab.Character)).Editor!.Editor!.ShowClothes(true);
            await GameMenuShot("41_large150_appearance_clothes", 0.4);
            ((CharacterPage)world.Hud.Menu!.PageOf(MenuTab.Character)).Editor!.Cancel();

            settings.HighContrastPrompts = true;
            settings.ShowKeyHints = false;
            KeyBindings.Touch();
            world.Hud.OpenMenu(MenuTab.Character);
            await GameMenuShot("42_large150_contrast_nohints", 0.5);
            world.Hud.OpenMenu(MenuTab.Inventory);
            await GameMenuShot("43_large150_contrast_inventory", 0.4);
            settings.UiScalePercent = 100;
            settings.LargeText = false;
            settings.HighContrastPrompts = false;
            settings.ShowKeyHints = true;
            UiKit.ApplyTextSize();
            KeyBindings.Touch();
            await Wait(0.4);

            // Death closes the menu.
            world.Hud.OpenMenu(MenuTab.Inventory);
            await Wait(0.3);
            world.HurtPlayer(world.Local, 500f, 1f);
            await Wait(1.5);
            GD.Print($"death: dead={world.Local.Dead} menuOpen={world.Hud.MenuOpen}");
            Shot("gm_50_death");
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
}
