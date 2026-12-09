namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Opens the conversation, the trader's shop, a workbench, a services list and a place's shop at each interface size (`--scales=100,125,150`, `--part=dialogue|shop|craft|services|place|all`), shoots each one and prints `DIALOGUEUI FAIL` when a panel leaves the window or any part of it spills out of its frame.</summary>
    private async Task DialogueUi(GameWorld world)
    {
        int[] scales = [.. arguments.GetValueOrDefault("scales", "100,125,150").Split(',').Select(s => int.Parse(s, System.Globalization.CultureInfo.InvariantCulture))];
        string part = arguments.GetValueOrDefault("part", "all");
        GameSettings settings = GameSettings.Current;
        int zone = world.City.StartZone;
        float lane = CityMap.LaneY;
        world.DebugTeleport(zone, new Vector2(700f, lane));
        
        foreach ((string item, int count) in new[] { ("cloth", 8), ("scrap", 14), ("tape", 4), ("planks", 6), ("beans", 5), ("bar", 3), ("water", 2), ("soup", 1), ("nails", 9), ("battery", 2), ("bandage", 1) })
        {
            world.DebugGive(item, count);
        }

        world.DebugGive("bat", 1);
        Inventory bag = world.Local.Bag;
        int bat = bag.Slots.ToList().FindIndex(i => i is { Id: "bat" });
        bag.Equip(bat);
        bag.Wear(ModRules.MaxDurability(bag.Equipped!) / 2);
        world.DebugWound(0.45f, true);
        world.Dialogue.AddTrust(SpecialCatalog.All.First(l => l.Service == SpecialService.Doctor).SpeakerId, 3);
        await Wait(0.5);
        int failures = 0;
        foreach (int percent in scales)
        {
            settings.UiScalePercent = percent;
            await Wait(0.3);
            if (part is "all" or "dialogue")
            {
                failures += await DialogueUiTalk(world, percent, SpecialService.Doctor, "dialogue", ["What do you do here?"]);
            }

            if (part is "all" or "services")
            {
                failures += await DialogueUiTalk(world, percent, SpecialService.Doctor, "services", ["What do you do here?", "I could use your help"]);
            }

            if (part is "all" or "craft")
            {
                failures += await DialogueUiTalk(world, percent, SpecialService.Gunsmith, "craft", ["What do you do here?", "I need some work done"]);
            }

            if (part is "all" or "place")
            {
                failures += await DialogueUiTalk(world, percent, SpecialService.Barkeep, "place", ["What do you do here?", "What are you pouring?"]);
            }

            if (part is "all" or "shop")
            {
                world.DebugTrader(zone, 900f);
                await Wait(1.0);
                world.DebugTeleport(zone, new Vector2(900f, lane + 8f));
                await Wait(0.6);
                failures += await DialogueUiTrader(world, percent);
            }
        }

        settings.UiScalePercent = 100;
        GD.Print($"DIALOGUEUI {(failures == 0 ? "ok" : $"FAIL: {failures}")}");
    }

    private async Task<int> DialogueUiTalk(GameWorld world, int percent, SpecialService service, string name, string[] steps)
    {
        SpecialLocation location = SpecialCatalog.All.First(l => l.Service == service);
        DialogueSpeaker speaker = new() { Id = location.SpeakerId, Kind = DialogueKind.Place, Name = location.Character.Name, Personality = location.Character.Personality, Tone = location.Character.Tone, Look = location.Character.Look, Home = 0, Place = location, Cost = [] };
        world.StartTalk(speaker, world.Local.Position + new Vector2(24f, 0f), null);
        await Wait(0.5);
        DialoguePanel? box = world.Hud.DialogueBox;
        int failures = 0;
        if (box == null)
        {
            GD.Print($"DIALOGUEUI FAIL: no dialogue box for {service}");
            return 1;
        }

        box.Skip();
        await Wait(0.4);
        if (name == "dialogue")
        {
            Shot($"ui_{percent}_dialogue_start");
            failures += Audit(world, $"{name} start {percent}", box.Frame, box.ShownRect);
        }

        foreach (string step in steps)
        {
            DialogueSession session = world.Conversation!;
            int pick = -1;
            for (int page = 0; page < 4 && pick < 0; page++)
            {
                pick = session.Options.ToList().FindIndex(o => o.Text.Contains(step, StringComparison.Ordinal) && o.Enabled);
                if (pick < 0)
                {
                    int more = session.Options.ToList().FindIndex(o => o.IsMore);
                    if (more < 0)
                    {
                        break;
                    }

                    world.ChooseDialogue(more);
                }
            }

            if (pick < 0)
            {
                GD.Print($"DIALOGUEUI FAIL: {service} has no choice '{step}': {string.Join(" | ", session.Options.Select(o => o.Text))}");
                world.EndTalk(null);
                return failures + 1;
            }

            world.ChooseDialogue(pick);
            await Wait(0.5);
            box.Skip();
            await Wait(0.2);
            if (name == "dialogue")
            {
                Shot($"ui_{percent}_dialogue_{service.ToString().ToLowerInvariant()}");
                failures += Audit(world, $"{name} {step} {percent}", box.Frame, box.ShownRect);
            }
        }

        if (name != "dialogue")
        {
            NpcPanel? panel = world.Hud.NpcBox;
            if (panel == null)
            {
                GD.Print($"DIALOGUEUI FAIL: no panel opened for {service}");
                world.EndTalk(null);
                return failures + 1;
            }

            await Wait(0.4);
            Shot($"ui_{percent}_{name}");
            failures += Audit(world, $"{name} {percent}", panel.Frame, panel.ShownRect);
            if (arguments.ContainsKey("take") && panel.Rows.Count > 0)
            {
                int before = panel.Rows.Count;
                panel.Take(panel.Rows.ToList().FindIndex(r => r.Enabled));
                await Wait(0.5);
                Shot($"ui_{percent}_{name}_taken");
                GD.Print($"took a row of {name}: rows {before} -> {world.Hud.NpcBox?.Rows.Count}, reply '{world.ServiceReply}'");
            }

            if (arguments.ContainsKey("keys") && panel.Rows.Count > 1)
            {
                await KeyTap(Key.S);
                int moved = panel.Selected;
                int count = panel.Rows.Count;
                await KeyTap(Key.Key1);
                await Wait(0.3);
                GD.Print($"keys: S moved the selection to {moved} of {count}, key 1 took a row, reply '{world.ServiceReply}' note");
                await KeyTap(Key.Escape);
                await Wait(0.3);
                GD.Print($"keys: Esc closed the panel={world.Hud.NpcBox == null} talking={world.Talking} dialogueShown={world.Hud.DialogueBox?.Visible}");
            }

            world.Hud.NpcBox?.Close();
            await Wait(0.3);
            GD.Print($"closed: panel={world.Hud.NpcBox != null} talking={world.Talking} dialogue={world.Hud.DialogueBox?.Visible}");
        }

        world.EndTalk(null);
        await Wait(0.3);
        return failures;
    }

    private async Task<int> DialogueUiTrader(GameWorld world, int percent)
    {
        world.StartTalk(GameWorld.SpeakerOf(world.Trader!), world.Trader!.Position, null);
        await Wait(0.5);
        world.Hud.DialogueBox?.Skip();
        await Wait(0.3);
        world.ChooseDialogue(0);
        await Wait(0.6);
        NpcPanel? panel = world.Hud.NpcBox;
        if (panel == null)
        {
            GD.Print("DIALOGUEUI FAIL: no trade panel");
            world.EndTalk(null);
            return 1;
        }

        Shot($"ui_{percent}_shop");
        int failures = Audit(world, $"shop {percent}", panel.Frame, panel.ShownRect);
        if (arguments.ContainsKey("take") && panel.Rows.ToList().FindIndex(r => r.Enabled) is var at and >= 0)
        {
            panel.Take(at);
            await Wait(0.6);
            Shot($"ui_{percent}_shop_bought");
        }

        panel.Close();
        await Wait(0.3);
        GD.Print($"closed: panel={world.Hud.NpcBox != null} talking={world.Talking}");
        world.EndTalk(null);
        await Wait(0.3);
        return failures;
    }

    private async Task KeyTap(Key key)
    {
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = key, Keycode = key, Pressed = true });
        await Wait(0.1);
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = key, Keycode = key, Pressed = false });
        await Wait(0.2);
    }

    // Prints a line for a frame that leaves the window and for every shown control that sticks out of the frame, except what lies inside a list that scrolls.
    private int Audit(GameWorld world, string label, Control frame, Rect2 shown)
    {
        Vector2 view = GetViewport().GetVisibleRect().Size;
        bool inside = shown.Size.X > 0f && shown.Position.X >= -0.5f && shown.Position.Y >= -0.5f && shown.End.X <= view.X + 0.5f && shown.End.Y <= view.Y + 0.5f;
        List<string> spills = [];
        Spills(frame, shown, spills);
        bool ok = inside && spills.Count == 0;
        GD.Print($"DIALOGUEUI {(ok ? "ok" : "FAIL")}: {label} rect={shown.Position}..{shown.End} view={view} size={shown.Size}{(spills.Count > 0 ? $" spills: {string.Join("; ", spills.Take(6))}" : string.Empty)}");
        return ok ? 0 : 1;
    }

    private static void Spills(Node node, Rect2 shown, List<string> found)
    {
        foreach (Node child in node.GetChildren())
        {
            if (child is Control { Visible: true } control)
            {
                Transform2D transform = control.GetGlobalTransformWithCanvas();
                Vector2 a = transform * Vector2.Zero;
                Vector2 b = transform * control.Size;
                Rect2 box = new(a, b - a);
                if (box.Size.X > 0.5f && box.Size.Y > 0.5f && (box.Position.X < shown.Position.X - 1.5f || box.End.X > shown.End.X + 1.5f || box.Position.Y < shown.Position.Y - 1.5f || box.End.Y > shown.End.Y + 1.5f))
                {
                    found.Add($"{control.GetType().Name} {box.Position}..{box.End}");
                }

                if (child is ScrollContainer scroll)
                {
                    // Content of a list is clipped by it; only the list itself has to be inside the frame.
                    _ = scroll;
                    continue;
                }
            }

            Spills(child, shown, found);
        }
    }
}
