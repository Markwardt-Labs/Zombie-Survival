namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    // One staged plan of a vignette and the shots taken of it: each shot is a tag and the flags set before it (flags only ever accumulate, so a second way out of a choice is staged again).
    private static readonly (EncounterKind Kind, (string Tag, string[] Flags)[] Shots)[] seventeenth =
    [
        (EncounterKind.TriageTent, [("a", []), ("b", ["a", "done"])]),
        (EncounterKind.TriageTent, [("c", ["b", "done"])]),
        (EncounterKind.RopeBasket, [("a", []), ("b", ["sent"]), ("c", ["back"]), ("d", ["done"])]),
        (EncounterKind.VendingMachine, [("a", []), ("b", ["a", "done"])]),
        (EncounterKind.VendingMachine, [("c", ["b", "done"])]),
        (EncounterKind.StalledCar, [("a", []), ("b", ["a", "done"])]),
        (EncounterKind.StalledCar, [("c", ["b", "done"])]),
        (EncounterKind.PigeonLoft, [("a", []), ("b", ["a", "done"])]),
        (EncounterKind.PigeonLoft, [("c", ["b", "done"])]),
        (EncounterKind.RainCatcher, [("a", []), ("b", ["a", "done"])]),
        (EncounterKind.RainCatcher, [("c", ["b", "done"])]),
        (EncounterKind.PedalCharger, [("a", []), ("b", ["half"]), ("c", ["full"]), ("d", ["done"])]),
        (EncounterKind.FerryDock, [("a", []), ("b", ["paid"]), ("c", ["done"])]),
        (EncounterKind.DisinfectionArch, [("a", []), ("b", ["spray"]), ("c", ["done"])]),
        (EncounterKind.PostalCart, [("a", []), ("b", ["a", "done"])]),
        (EncounterKind.PostalCart, [("c", ["b", "done"])]),
    ];

    /// <summary>Stages each of the ten street vignettes of the seventeenth round and shoots it before, during and after each way out as `enc3_NAME_a|b|c|d.png`; plays several through the real interaction with their prompts; shoots the four new events at four moments each (`enc3_event_KIND_a|b|c|d.png`) (`--part=sheet|play|events|places|radio`, `--only=Kind`).</summary>
    private async Task Encounters3(GameWorld world)
    {
        string[] parts = arguments.GetValueOrDefault("part", "sheet,play,events,places,radio").Split(',');
        string only = arguments.GetValueOrDefault("only", string.Empty);
        world.Lighting.Cycle.Set(12f);
        world.Lighting.DebugFreezeClock = true;
        List<ZoneInfo> streets = [.. world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.Width > 5000f).OrderByDescending(z => z.Width).Take(3)];
        List<(EncounterKind Kind, EncounterPlan Plan, (string Tag, string[] Flags)[] Shots)> staged = [];
        int index = 0;
        foreach ((EncounterKind kind, (string, string[])[] shots) in seventeenth.Where(t => only.Length == 0 || t.Kind.ToString() == only))
        {
            EncounterPlan? plan = world.DebugStageEncounter(kind, streets[index / 6 % streets.Count].Id, 700f + ((index % 6) * 760f), index + 40);
            GD.Print($"encounters3: {kind} {(plan == null ? "no place" : $"at {plan.Anchor} spots {string.Join(",", plan.Spots.Select(s => s.Id))}")}");
            if (plan == null)
            {
                GD.Print($"ENCOUNTERS3 FAIL: {kind} found no place");
            }
            else
            {
                staged.Add((kind, plan, shots));
            }

            index++;
        }

        if (parts.Contains("sheet"))
        {
            foreach ((EncounterKind kind, EncounterPlan plan, (string Tag, string[] Flags)[] shots) in staged)
            {
                string name = kind.ToString().ToLowerInvariant();
                world.DebugClearZone(plan.Zone);
                world.DebugTeleport(plan.Zone, new Vector2(plan.Anchor.X - 40f, CityMap.LaneY));
                await Wait(1.2);
                foreach ((string tag, string[] flags) in shots)
                {
                    world.DebugEncounterFlags(plan, flags);
                    await Wait(tag == "a" ? 0.2 : 0.8);
                    Shot($"enc3_{name}_{tag}");
                }
            }
        }

        if (parts.Contains("play"))
        {
            await PlaySeventeenth(world);
        }

        if (parts.Contains("events"))
        {
            await Round17Events(world);
        }

        if (parts.Contains("places"))
        {
            await Places17(world);
        }

        if (parts.Contains("radio"))
        {
            await Radio17(world);
        }
    }

    private async Task PlaySeventeenth(GameWorld world)
    {
        (EncounterKind Kind, string Item, int Count, string Spot, double Hold, double After)[] plays =
        [
            (EncounterKind.TriageTent, "bandage", 2, "nurse", 3.2, 1.0),
            (EncounterKind.VendingMachine, "scrap", 2, "coin", 1.8, 1.0),
            (EncounterKind.RopeBasket, "beans", 2, "basket", 2.8, 6.5),
            (EncounterKind.PedalCharger, string.Empty, 0, "saddle", 4.8, 1.0),
            (EncounterKind.FerryDock, "fuel", 2, "ferryman", 2.8, 7.5),
            (EncounterKind.DisinfectionArch, "water", 2, "through", 2.8, 6.5),
        ];
        int slot = 0;
        List<ZoneInfo> lanes = [.. world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.Width > 4000f).OrderByDescending(z => z.Width)];
        foreach ((EncounterKind kind, string item, int count, string spot, double hold, double after) in plays)
        {
            // The shots set flags on the staged plans, so a clean one is staged for the play, on a stretch of its own.
            // The streets the sheet staged on are left alone, so no other piece answers the key.
            ZoneInfo lane = lanes.Count > 3 ? lanes[3 + (slot % (lanes.Count - 3))] : lanes[slot % lanes.Count];
            slot++;
            EncounterPlan? plan = world.DebugStageEncounter(kind, lane.Id, 900f + (slot * 520f), 900 + (int)kind);
            if (plan == null)
            {
                GD.Print($"ENCOUNTERS3 FAIL: {kind} play found no place");
                continue;
            }

            if (item.Length > 0)
            {
                world.DebugGive(item, count);
            }

            world.DebugClearZone(plan.Zone);
            EncounterSpot at = plan.Spots.First(s => s.Id == spot);
            world.DebugTeleport(plan.Zone, at.Point + new Vector2(-6f, 2f));
            await Wait(0.9);
            string name = kind.ToString().ToLowerInvariant();
            GD.Print($"encounters3: {kind} prompt='{world.PromptText}'");
            Shot($"enc3_play_{name}_prompt");
            await Press(hold);
            if (kind == EncounterKind.PedalCharger)
            {
                await Wait(0.5);
                GD.Print($"encounters3: {kind} charge={PedalChargerEncounter.Charge(world.StreetEncounters.State(plan))} prompt='{world.PromptText}'");
                Shot("enc3_play_pedalcharger_half");
                world.DebugClearZone(plan.Zone);
                await Press(hold);
                world.DebugClearZone(plan.Zone);
                await Wait(0.5);
                await Press(2.0);
            }

            await Wait(after / 2.0);
            Shot($"enc3_play_{name}_mid");
            await Wait(after / 2.0);
            if (kind == EncounterKind.RopeBasket)
            {
                GD.Print($"encounters3: {kind} stage={RopeBasketEncounter.Stage(world.StreetEncounters.State(plan))} prompt='{world.PromptText}'");
                await Press(2.0);
                await Wait(0.6);
            }

            GD.Print($"encounters3: {kind} done={world.StreetEncounters.State(plan).Done}");
            Shot($"enc3_play_{name}_after");
        }
    }

    // Presses the interact key as a player would and holds it for a number of seconds.
    private async Task Press(double seconds)
    {
        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = true });
        await Wait(seconds);
        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = false });
        await Wait(0.4);
    }

    private async Task Round17Events(GameWorld world)
    {
        (WorldSceneKind Kind, float Hour, float[] Waits)[] shows =
        [
            (WorldSceneKind.ConvoyPass, 12f, [3.0f, 4.0f, 4.0f, 6.0f]),
            (WorldSceneKind.FlareHang, 22f, [0.8f, 2.5f, 6.0f, 14.0f]),
            (WorldSceneKind.SurgeLamps, 22f, [0.8f, 0.9f, 1.2f, 6.0f]),
            (WorldSceneKind.RaidSmash, 12f, [1.0f, 1.5f, 3.0f, 6.0f]),
        ];
        int step = 0;
        foreach ((WorldSceneKind kind, float hour, float[] waits) in shows)
        {
            step++;
            world.Lighting.Cycle.Set(hour);
            world.DebugClearZone(0);
            world.DebugHeal();
            world.DebugTeleport(0, new Vector2(900f + (step * 700f), 262f));
            await Wait(0.5);
            WorldScene? scene = world.DebugScene(kind, kind == WorldSceneKind.ConvoyPass ? 0f : 70f);
            if (scene == null)
            {
                GD.Print($"ENCOUNTERS3 FAIL: scene {kind} not shown");
                continue;
            }

            string[] tags = ["a", "b", "c", "d"];
            for (int i = 0; i < tags.Length; i++)
            {
                await Wait(waits[i]);
                Shot($"enc3_event_{kind}_{tags[i]}");
            }

            GD.Print($"encounters3: scene {kind} anchor={WorldSceneRules.AnchorOf(kind)} count={world.DebugLocalView.SceneCount} cue={WorldCues.Round17.Any(c => WorldSceneRules.OfEvent(c.Kind) == kind)}");
        }

        world.Lighting.Cycle.Set(12f);
    }
}
