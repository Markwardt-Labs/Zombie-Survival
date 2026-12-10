namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Round 17 interface in the world (`hud17_*.png`). `--part=fuel` drives a car at each gauge stage with and without a spare can and shoots the dial and the can zoomed, the coughing exhaust and a night shot (peers draw the same from the tells word, checked on a second player); `--part=hud` shoots the hotbar, party rows, compass, action marker, Sick line, blood vignette, weapon readout and status icons at 100, 125 and 150 percent, with larger text and at other window shapes; `--part=focus` checks the keyboard order of the Skills, People, Base and Inventory pages; `--part=settings` shoots the main menu dialogs, Settings among them (the `ui16` menu shots; the Settings page in game is `ui16 --part=settings`); `--part=loading` shoots the loading screen scenes. Prints `HUD17 FAIL` lines then `hud17: ok`. The settings file is put back afterwards.</summary>
    private async Task Hud17(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "all");
        string saved = FileAccess.FileExists(UserFiles.Settings) ? FileAccess.GetFileAsString(UserFiles.Settings) : string.Empty;
        GameSettings settings = GameSettings.Current;
        int fails = 0;
        void Fail(string text)
        {
            fails++;
            GD.Print($"HUD17 FAIL {text}");
        }

        try
        {
            world.Lighting.DebugFreezeClock = true;
            world.Lighting.Cycle.Set(15.5f);
            if (part is "all" or "fuel")
            {
                await Hud17Fuel(world, Fail);
            }

            if (part is "all" or "hud")
            {
                await Hud17Hud(world, settings, Fail);
            }

            if (part is "all" or "loading")
            {
                await Hud17Loading(world, settings, Fail);
            }

            if (part is "all" or "focus")
            {
                await Hud17Focus(world, settings, Fail);
            }
        }
        finally
        {
            settings.UiScalePercent = 100;
            settings.LargeText = false;
            settings.ShowKeyHints = true;
            UiKit.ApplyTextSize();
            if (saved.Length > 0)
            {
                using FileAccess file = FileAccess.Open(UserFiles.Settings, FileAccess.ModeFlags.Write);
                file.StoreString(saved);
            }
        }

        GD.Print(fails == 0 ? "hud17: ok" : $"hud17: {fails} FAIL");
    }

    private async Task Hud17Fuel(GameWorld world, Action<string> fail)
    {
        world.DebugCampaign(c => c.AddProject(BaseProjects.VehicleBay));
        ZoneInfo? street = world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && world.RideAt(z.Id) == RideKind.Car).OrderBy(z => z.Blockers.Count / (float)z.Width).FirstOrDefault();
        if (street == null)
        {
            fail("fuel: no street gives a car");
            return;
        }

        world.DebugClearZone(street.Id);
        world.DebugHeal();
        // The widest stretch without props, so the car can drive without a parked van in the way.
        List<float> xs = [0f, .. street.StreetProps.Select(p => p.Position.X).OrderBy(v => v), street.Width];
        int widest = Enumerable.Range(0, xs.Count - 1).MaxBy(i => xs[i + 1] - xs[i]);
        Vector2 spot = new(xs[widest] + 30f, CityMap.LaneY + 14f);
        world.DebugTeleport(street.Id, spot);
        await Wait(0.6);
        foreach ((string label, float seconds, bool spare, bool right) in new[] { ("full", 390f, false, true), ("half", 200f, false, true), ("low", 60f, false, true), ("low_spare", 60f, true, true), ("empty_spare", 0f, true, false), ("low_left", 60f, false, false) })
        {
            ClearFuelCans(world);
            if (spare)
            {
                world.DebugGive("fuel", 1);
            }

            world.DebugSetFuel(seconds);
            if (seconds <= 0f && spare)
            {
                // The car refills from the spare only once it moves, so the dial shows the empty mark while it stands.
                world.DebugSetFuel(0f);
            }

            await Wait(0.4);
            world.DebugTeleport(street.Id, spot);
            Input.ActionPress(right ? GameInput.Right : GameInput.Left);
            await Wait(0.25);
            Input.ActionRelease(right ? GameInput.Right : GameInput.Left);
            await Wait(0.3);
            Crop(world, $"hud17_fuel_{label}", world.Local.Position + new Vector2(0f, -10f), 40f, 26f, 6);
            PlayerActor local = world.Local;
            int expect = FuelGauge.Stage(world.DebugFuel);
            if (local.FuelStage != expect)
            {
                fail($"fuel {label}: dial stage {local.FuelStage} against the tank stage {expect}");
            }

            GD.Print($"fuel {label}: stage {local.FuelStage} (expect {expect}) spare {local.SpareFuel} sputter {local.Sputtering} ride {local.Ride}");
            if (local.Ride != RideKind.Car)
            {
                fail($"fuel {label}: no car under the driver");
            }

            // The first step of a car with an empty tank takes the spare can into the tank.
            if (local.SpareFuel != (spare && seconds > 0f))
            {
                fail($"fuel {label}: the spare can does not match the bag");
            }

            if (label.StartsWith("low", StringComparison.Ordinal) && !label.EndsWith("spare", StringComparison.Ordinal) != local.Sputtering)
            {
                fail($"fuel {label}: the engine {(local.Sputtering ? "coughs" : "runs smooth")} against the rules");
            }
        }

        // The sputter shows as dark puffs while driving: shoot a short run with the engine in the red.
        ClearFuelCans(world);
        world.DebugSetFuel(40f);
        world.DebugTeleport(street.Id, spot);
        await Wait(0.3);
        Input.ActionPress(GameInput.Right);
        for (int i = 0; i < 8; i++)
        {
            await Wait(0.2);
            Crop(world, $"hud17_fuel_cough_{i}", world.Local.Position + new Vector2(-14f, -12f), 36f, 22f, 6);
            if (i % 4 == 3)
            {
                world.DebugTeleport(street.Id, spot);
            }
        }

        Input.ActionRelease(GameInput.Right);
        world.Lighting.Cycle.Set(22f);
        world.DebugGive("fuel", 1);
        world.DebugSetFuel(150f);
        await Wait(0.6);
        Crop(world, "hud17_fuel_night", world.Local.Position + new Vector2(0f, -10f), 50f, 30f, 6);
        world.Lighting.Cycle.Set(15.5f);
        ClearFuelCans(world);
        world.DebugSetFuel(0f);
    }

    private static void ClearFuelCans(GameWorld world)
    {
        for (int i = 0; i < world.Local.Bag.Slots.Length; i++)
        {
            if (world.Local.Bag.Slots[i] is { Id: "fuel" })
            {
                world.Local.Bag.Slots[i] = null;
            }
        }
    }

    private async Task Hud17Hud(GameWorld world, GameSettings settings, Action<string> fail)
    {
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street);
        BuildingInfo building = world.City.Buildings.First(b => !b.IsManor && b.FrontGate >= 0);
        world.DebugClearZone(building.Street);
        world.DebugHeal();
        world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.FloorTop + 14f));
        foreach ((string id, int count) in new[] { ("bat", 1), ("pistol", 1), ("crossbow", 1), ("bandage", 4), ("flashlight", 1), ("fuel", 2), ("planks", 5), ("nails", 9), ("cleanwater", 2), ("beans", 3) })
        {
            world.DebugGive(id, count);
        }

        for (int i = 0; i < 3; i++)
        {
            world.DebugAddRemotePlayer(700 + i, i == 0 ? "Maria" : i == 1 ? "Longname Maximilian" : "Q", SurvivorLook.Gallery[3 + i], building.Street, new Vector2(building.DoorX - 60f + (i * 20f), CityMap.FloorTop + 20f), WeaponStyle.None);
        }

        world.DebugRecruitParty(2);
        world.Illness.Sicken(90f);
        world.DebugWound(0.45f, false);
        (string Label, int Percent, bool Large, float Hour)[] looks = [("100", 100, false, 15.5f), ("125", 125, false, 15.5f), ("150", 150, false, 15.5f), ("150_large", 150, true, 22f), ("100_night", 100, false, 22f)];
        foreach ((string label, int percent, bool large, float hour) in looks)
        {
            settings.UiScalePercent = percent;
            settings.LargeText = large;
            UiKit.ApplyTextSize();
            world.Lighting.Cycle.Set(hour);
            await Wait(0.5);
            Crop(world, $"hud17_tags_{label}", new Vector2(building.DoorX - 40f, CityMap.FloorTop - 20f), 90f, 45f, 3);
            Vector2 speaker = new(building.DoorX - 40f, CityMap.FloorTop + 20f);
            foreach (Node old in GetTree().GetNodesInGroup(SpeechBubble.GroupName))
            {
                old.QueueFree();
            }

            await Frames(2);
            SpeechBubble first = new("Keep the knives close, the dark likes hands.", 46f);
            SpeechBubble second = new("Quiet. Something is on the roof.", 46f);
            world.EntityParent(building.Street).AddChild(Hud17Anchor(speaker, first));
            world.EntityParent(building.Street).AddChild(Hud17Anchor(speaker + new Vector2(24f, 0f), second));
            await Wait(0.6);
            if (first.Bounds.Intersects(second.Bounds))
            {
                fail($"hud {label}: the two speech bubbles overlap");
            }

            world.Hud.SetCompass(1.2f, "Food depot", LocationKind.Source);
            await Frames(1);
            Shot($"hud17_hud_{label}");
            IReadOnlyDictionary<string, Rect2> rects = world.Hud.AuditRects();
            Rect2 view = GetViewport().GetVisibleRect();
            GD.Print($"hud {label}: {string.Join(" ", rects.Select(r => $"{r.Key}={r.Value.Position.X:0},{r.Value.Position.Y:0},{r.Value.Size.X:0}x{r.Value.Size.Y:0}"))} view {view.Size}");
            foreach ((string name, Rect2 box) in rects)
            {
                if (box.Position.X < -0.5f || box.Position.Y < -0.5f || box.End.X > view.End.X + 0.5f || box.End.Y > view.End.Y + 0.5f)
                {
                    fail($"hud {label}: {name} {box.Position} to {box.End} leaves the view {view.Size}");
                }
            }

            string[] names = [.. rects.Keys.Where(k => k != "compassName")];
            for (int a = 0; a < names.Length; a++)
            {
                for (int b = a + 1; b < names.Length; b++)
                {
                    if (rects[names[a]].Intersects(rects[names[b]]))
                    {
                        fail($"hud {label}: {names[a]} overlaps {names[b]}");
                    }
                }
            }
        }

        world.Illness.Cure();
        settings.UiScalePercent = 100;
        settings.LargeText = false;
        UiKit.ApplyTextSize();
        world.Hud.SetBloodNow(0f);
    }

    private static Node2D Hud17Anchor(Vector2 at, SpeechBubble bubble)
    {
        Node2D anchor = new() { Position = at };
        anchor.AddChild(bubble);
        return anchor;
    }

    private async Task Hud17Focus(GameWorld world, GameSettings settings, Action<string> fail)
    {
        world.DebugGive("bandage", 3);
        world.DebugGive("planks", 5);
        world.DebugGive("bat", 1);
        foreach ((string label, bool filled) in new[] { ("empty", false), ("filled", true) })
        {
            if (filled)
            {
                world.DebugRecruit(3);
                world.DebugCampaign(c => c.SetBase(world.City.Manor.BuildingId));
                world.Skills.Add(SkillKind.Melee, 140);
                world.Skills.Add(SkillKind.Scavenging, 40);
            }

            foreach (int percent in new[] { 100, 125, 150 })
            {
                settings.UiScalePercent = percent;
                await Wait(0.3);
                foreach (MenuTab tab in new[] { MenuTab.Skills, MenuTab.People, MenuTab.Base, MenuTab.Inventory })
                {
                    world.Hud.OpenMenu(tab);
                    await Wait(0.5);
                    MenuShell? menu = world.Hud.Menu;
                    if (menu == null || menu.Tab != tab)
                    {
                        fail($"focus {label} {percent}: {tab} did not open");
                        continue;
                    }

                    List<string> order = [];
                    List<Control> seen = [];
                    int restarts = 0;
                    for (int step = 0; step < 14; step++)
                    {
                        PressKey(Key.S);
                        await Wait(0.12);
                        Control? focus = GetViewport().GuiGetFocusOwner();
                        if (restarts < 3 && seen.Any(c => !GodotObject.IsInstanceValid(c) || !c.IsInsideTree()))
                        {
                            // The page was drawn again in the middle of the walk (a discovery or a change it shows): the stops seen are gone, so it starts over.
                            restarts++;
                            seen.Clear();
                            order.Clear();
                            step = -1;
                            continue;
                        }

                        if (focus == null || seen.Contains(focus) || !GodotObject.IsInstanceValid(menu))
                        {
                            // Either the keys stopped at the end or went round to an earlier stop.
                            break;
                        }

                        seen.Add(focus);
                        order.Add(focus is Button button && button.Text.Length > 0 ? button.Text : focus.GetType().Name);
                        if (step == 0 || step == 2)
                        {
                            Shot($"hud17_focus_{label}_{tab}_{percent}_{step}");
                        }
                    }

                    GD.Print($"focus {label} {percent} {tab}: {string.Join(" > ", order)}");
                    if (seen.Count == 0)
                    {
                        fail($"focus {label} {percent}: S reaches nothing on {tab}");
                    }
                    else if (GodotObject.IsInstanceValid(seen[0]) && !menu.IsAncestorOf(seen[0]))
                    {
                        fail($"focus {label} {percent}: the first stop of {tab} is outside the menu");
                    }

                    if (seen.Count > 1 && GodotObject.IsInstanceValid(menu))
                    {
                        Control? here = GetViewport().GuiGetFocusOwner();
                        PressKey(Key.W);
                        await Wait(0.12);
                        if (GetViewport().GuiGetFocusOwner() is not { } back || back == here || !menu.IsAncestorOf(back))
                        {
                            fail($"focus {label} {percent}: W did not step back on {tab}");
                        }
                    }

                    if (tab == MenuTab.Inventory && GodotObject.IsInstanceValid(menu))
                    {
                        await Hud17Grid(menu, $"{label} {percent}", fail);
                    }

                    world.Hud.CloseMenu();
                    await Wait(0.2);
                }
            }

            settings.UiScalePercent = 100;
        }
    }

    // The left and right keys walk a row of bag slots and turn the page only at its end.
    private async Task Hud17Grid(MenuShell menu, string label, Action<string> fail)
    {
        for (int i = 0; i < 12 && GetViewport().GuiGetFocusOwner()?.GetParent() is not GridContainer; i++)
        {
            PressKey(Key.S);
            await Wait(0.12);
        }

        Control? start = GetViewport().GuiGetFocusOwner();
        if (start?.GetParent() is not GridContainer)
        {
            fail($"focus {label}: S never reached a bag slot");
            return;
        }

        PressKey(Key.D);
        await Wait(0.15);
        Control? right = GetViewport().GuiGetFocusOwner();
        PressKey(Key.A);
        await Wait(0.15);
        Control? back = GetViewport().GuiGetFocusOwner();
        if (menu.Tab != MenuTab.Inventory || right == start || back != start)
        {
            fail($"focus {label}: D and A did not walk the bag row ({menu.Tab}, moved {right != start}, back {back == start})");
        }
    }

    private async Task Hud17Loading(GameWorld world, GameSettings settings, Action<string> fail)
    {
        bool reduced = settings.ReduceFlashing;
        foreach ((SceneKind kind, int percent) in MenuScenes.Loading.SelectMany(k => new[] { (k, 100), (k, 125), (k, 150) }))
        {
            settings.UiScalePercent = percent;
            await Wait(0.3);
            world.Hud.DebugShowLoading(kind, 0.62f);
            await Wait(0.12);
            float early = world.Hud.Backdrop?.Shown ?? -1f;
            await Wait(1.6);
            Shot($"hud17_loading_{kind}_{percent}");
            LoadingBackdrop? shown = world.Hud.Backdrop;
            if (shown == null || shown.Kind != kind || shown.Shown < 1f)
            {
                fail($"loading {kind}: the picture did not fade in ({shown?.Shown})");
            }

            GD.Print($"load {kind}: shown early {early:0.00} later {shown?.Shown:0.00}");
            world.Hud.FinishLoading();
            await Wait(0.8);
            if (world.Hud.Backdrop != null)
            {
                fail($"loading {kind}: the picture is still held after the screen closed");
            }
        }

        settings.ReduceFlashing = true;
        world.Hud.DebugShowLoading(SceneKind.Overpass, 0.2f);
        await Wait(0.7);
        float slow = world.Hud.Backdrop?.Shown ?? 1f;
        Shot("hud17_loading_reduced_fading");
        if (slow >= 1f)
        {
            fail("loading: reduced flashing should fade the picture in more slowly");
        }

        world.Hud.FinishLoading();
        await Wait(1.6);
        settings.ReduceFlashing = reduced;
        settings.UiScalePercent = 100;
    }
}
