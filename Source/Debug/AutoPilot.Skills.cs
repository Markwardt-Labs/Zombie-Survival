namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Trains the skills, shows the level up banner and the skills panel, then fills the journal with requests and notes and shows both tabs, with screenshots.</summary>
    private async Task SkillsTour(GameWorld world)
    {
        world.DebugGrantXp(SkillKind.Melee, 30);
        await Wait(0.3);
        world.DebugGrantXp(SkillKind.Melee, 20);
        await Wait(0.8);
        Shot("skills_levelup");
        GD.Print($"melee level={world.Skills.Level(SkillKind.Melee)} xp={world.Skills.Xp(SkillKind.Melee)}");
        world.DebugGrantXp(SkillKind.Melee, 400);
        await Wait(3.5);
        world.DebugGrantXp(SkillKind.Scavenging, 300);
        world.DebugGrantXp(SkillKind.Stealth, 2200);
        world.DebugGrantXp(SkillKind.Medicine, 105);
        world.DebugGrantXp(SkillKind.Crafting, 12);
        await Wait(0.4);
        await Tap(GameInput.Skills);
        Shot("skills_panel");
        GD.Print($"levels melee={world.Skills.Level(SkillKind.Melee)} scav={world.Skills.Level(SkillKind.Scavenging)} stealth={world.Skills.Level(SkillKind.Stealth)} medicine={world.Skills.Level(SkillKind.Medicine)} crafting={world.Skills.Level(SkillKind.Crafting)} panel={world.Hud.AnyPanelOpen}");
        await Tap(GameInput.Skills);
        GD.Print($"panel closed={!world.Hud.AnyPanelOpen}");
    }

    /// <summary>Opens the journal with requests, reads notes into it and shows the notes tab, with screenshots.</summary>
    private async Task JournalTour(GameWorld world)
    {
        GD.Print($"recruited={world.DebugRecruit(3)}");
        await Wait(0.3);
        world.DebugAddRequests();
        await Tap(GameInput.Journal);
        Shot("journal_empty_open");
        GD.Print($"requests={world.Requests.Active.Count} first='{RequestRules.Text(world.Requests.Active[0], world.PlaceName(world.Requests.Active[0].Building))}'");
        await Tap(GameInput.Journal);

        world.DebugGive(NoteCatalog.IdOf(29), 1);
        world.DebugGive(NoteCatalog.IdOf(50), 1);
        world.DebugGive("beans", 2);
        await Wait(0.3);
        Shot("journal_bag_notes");
        int slot = Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == NoteCatalog.IdOf(50));
        world.UseSlot(slot);
        await Wait(0.6);
        Shot("journal_map_note");
        world.Hud.ToggleJournal();
        await Wait(0.2);
        world.DebugReadNotes(0, 3, 9, 15, 22, 28, 30, 36, 41, 48, 52, 55);
        world.Hud.OpenJournalNote(9);
        await Wait(0.5);
        Shot("journal_notes");
        world.Hud.OpenJournalRequests();
        await Wait(0.5);
        Shot("journal_requests");
        GD.Print($"notes read={world.Journal.Read.Count} loyalty='{world.LoyaltyText()}'");
        world.DebugStash("beans", 4);
        await Wait(3.0);
        GD.Print($"after delivering beans: requests={world.Requests.Active.Count} done={world.Requests.Completed} stash scrap={world.Manor.Stash.GetValueOrDefault("scrap")} beans={world.Manor.Stash.GetValueOrDefault("beans")} loyalty='{world.LoyaltyText()}'");
        Shot("journal_after_delivery");
    }
}
