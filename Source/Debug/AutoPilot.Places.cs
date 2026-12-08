namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Visits three special locations: teleports into each, checks that the building holds no zombies, talks to the character with E, opens a service and shoots the dialogue and the journal map list.</summary>
    private async Task Places(GameWorld world)
    {
        GD.Print($"special places planned: {world.Places.Count}");
        foreach (SpecialPlan line in world.Places)
        {
            GD.Print($"  {line.Location.Name} ({line.Location.Service}) in {world.PlaceName(line.Building)}, {line.Location.District}");
        }

        string[] keys = ["kitchen", "arms", "sanctuary"];
        foreach (string key in keys)
        {
            SpecialPlan? plan = world.Places.FirstOrDefault(p => p.Location.Key == key) ?? world.Places.ElementAtOrDefault(Array.IndexOf(keys, key));
            if (plan == null)
            {
                continue;
            }

            world.DebugTeleport(plan.Zone, plan.Position + new Vector2(-34, 6));
            await Wait(0.8);
            GD.Print($"{plan.Location.Name}: zombies in building={world.DebugZombiesIn(plan.Building)} cleared={world.IsPlaceBuilding(plan.Building)}");
            GD.Print($"prompt: {world.PromptText}");
            Shot($"places_{plan.Location.Key}_room");
            await Tap(GameInput.Interact);
            await Wait(3.0);
            GD.Print($"talking={world.Talking} node={world.Conversation?.Node.Id} text={world.Conversation?.Text}");
            Shot($"places_{plan.Location.Key}_talk");
            if (world.Conversation is { } session)
            {
                int service = session.Options.ToList().FindIndex(o => o.Enabled && !o.IsMore && o.Text.Contains("service", StringComparison.OrdinalIgnoreCase));
                world.ChooseDialogue(Math.Max(0, service));
                await Wait(2.5);
                GD.Print($"  {world.Conversation?.Node.Id}: {world.Conversation?.Text} | {string.Join(" | ", world.Conversation?.Options.Select(o => o.Text) ?? [])}");
                Shot($"places_{plan.Location.Key}_service");
            }

            world.EndTalk(null);
        }

        GD.Print($"known places: {string.Join("; ", world.KnownPlaces().Select(k => world.PlaceLine(k.Location)))}");
        await Tap(GameInput.Survey);
        await Wait(0.6);
        Shot("places_locations");
    }
}
