namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Walks the learning curve of the menu: the Tab menu at the start of a new game (Character, Inventory and Settings only), after a first note and the ingredients of a recipe are picked up (Journal and Crafting appear), and with everything unlocked. Prints UNLOCKS ok or UNLOCKS FAIL lines.</summary>
    private async Task UnlocksTour(GameWorld world)
    {
        MenuMemory.Reset();
        world.Lighting.Cycle.Set(15.5f);
        await Wait(0.8);
        world.Hud.OpenMenu(MenuTab.Character);
        await Wait(0.4);
        Shot("unlocks_1_start");
        Report("start tabs", ShownTabs(world) == "Character,Inventory,Settings", ShownTabs(world));
        world.Hud.ToggleSkills();
        world.Hud.ToggleJournal();
        world.Hud.ToggleLocations();
        world.Hud.TogglePeople();
        await Wait(0.2);
        Report("locked hotkeys do nothing", world.Hud.Menu?.Tab == MenuTab.Character, $"{world.Hud.Menu?.Tab}");
        world.Hud.OpenMenu(MenuTab.Inventory);
        await Wait(0.4);
        Shot("unlocks_1b_inventory");
        world.Hud.CloseMenu();

        world.DebugGive(NoteCatalog.IdOf(3), 1);
        world.DebugGive("cloth", 3);
        world.DebugGive("scrap", 2);
        await Wait(0.9);
        world.Hud.OpenMenu(MenuTab.Character);
        await Wait(0.4);
        Shot("unlocks_2_first_finds");
        Report("tabs after a note and cloth", ShownTabs(world) == "Character,Inventory,Crafting,Journal,Settings", ShownTabs(world));
        world.Hud.OpenMenu(MenuTab.Crafting);
        await Wait(0.4);
        Shot("unlocks_3_crafting");
        world.Hud.OpenMenu(MenuTab.Journal);
        await Wait(0.4);
        Shot("unlocks_3b_journal");
        world.Hud.CloseMenu();

        world.DebugUnlockAll();
        foreach ((string id, int count) in new[] { ("cloth", 4), ("scrap", 6), ("tape", 2), ("planks", 4), ("nails", 6), ("bat", 1), ("alcohol", 1), ("glue", 2), ("wire", 2), ("beans", 2), ("water", 2), ("chemicals", 1) })
        {
            world.DebugGive(id, count);
        }

        world.DebugGrantXp(SkillKind.Melee, 140);
        world.DebugGrantXp(SkillKind.Crafting, 60);
        world.DebugReadNotes(0, 3, 9);
        world.DebugRecruit(2);
        await Wait(1.0);
        world.Hud.OpenMenu(MenuTab.Crafting);
        await Wait(0.4);
        Shot("unlocks_4_all_crafting");
        world.Hud.OpenMenu(MenuTab.Skills);
        await Wait(0.4);
        Shot("unlocks_4b_skills");
        world.Hud.OpenMenu(MenuTab.Journal);
        await Wait(0.4);
        Shot("unlocks_4c_journal");
        world.Hud.OpenMenu(MenuTab.People);
        await Wait(0.4);
        Shot("unlocks_4d_people");
        world.Hud.OpenMenu(MenuTab.Locations);
        await Wait(0.4);
        Shot("unlocks_4e_locations");
        Report("all tabs", ShownTabs(world).Split(',').Length == MenuTabs.Order.Count, ShownTabs(world));
        world.Hud.CloseMenu();
    }

    private static string ShownTabs(GameWorld world)
        => string.Join(',', DiscoveryRules.VisibleTabs(world.Discoveries));

    private static void Report(string label, bool ok, string detail)
        => GD.Print($"{(ok ? "UNLOCKS ok" : "UNLOCKS FAIL")}: {label} ({detail})");
}
