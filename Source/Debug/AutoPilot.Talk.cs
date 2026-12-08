namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Talks to a waiting survivor and to the trader: opens the dialogue with E, lets the text type, advances a few nodes, checks the zombie interruption and shoots the panel.</summary>
    private async Task Talk(GameWorld world)
    {
        SurvivorEncounter encounter = world.Encounters.First();
        world.DebugClearZombies(encounter.Id);
        world.DebugTeleport(encounter.Zone, encounter.Position + new Vector2(-24, 4));
        await Wait(0.6);
        GD.Print($"prompt: {world.PromptText}");
        await Tap(GameInput.Interact);
        await Wait(0.3);
        DialoguePanel? panel = world.Hud.DialogueBox;
        GD.Print($"talking={world.Talking} panel={panel != null} typing={panel?.Typing} node={world.Conversation?.Node.Id}");
        Shot("talk_typing");
        await Wait(2.5);
        GD.Print($"typed: {world.Conversation?.Text}");
        Shot("talk_open");
        for (int step = 0; step < 3 && world.Talking; step++)
        {
            DialogueSession session = world.Conversation!;
            int pick = session.Options.ToList().FindIndex(o => o.Enabled && !o.IsMore);
            GD.Print($"  options: {string.Join(" | ", session.Options.Select(o => o.Text))}");
            world.ChooseDialogue(Math.Max(0, pick));
            await Wait(2.0);
            GD.Print($"  now {world.Conversation?.Node.Id}: {world.Conversation?.Text}");
            if (step == 1)
            {
                Shot("talk_node");
            }
        }

        world.DebugSpawnAt(encounter.Zone, encounter.Position + new Vector2(70, 8), 2);
        await Wait(1.0);
        GD.Print($"after zombies came: talking={world.Talking}");
        Shot("talk_interrupted");
        world.EndTalk(null);
        world.DebugClearZombies(encounter.Id);

        int zone = world.City.StartZone;
        float lane = CityMap.LaneY;
        world.DebugTeleport(zone, new Vector2(700f, lane));
        await Wait(0.5);
        world.DebugTrader(zone, 900f);
        await Wait(1.2);
        world.DebugTeleport(zone, new Vector2(900f, lane + 8f));
        await Wait(0.9);
        GD.Print($"prompt at the stall: '{world.PromptText}'");
        await Tap(GameInput.Interact);
        await Wait(2.5);
        GD.Print($"trader talk: {world.Conversation?.Text}");
        Shot("talk_trader");
        world.ChooseDialogue(0);
        await Wait(0.6);
        GD.Print($"after Show me your goods: talking={world.Talking} panelOpen={world.Hud.AnyPanelOpen}");
    }
}
