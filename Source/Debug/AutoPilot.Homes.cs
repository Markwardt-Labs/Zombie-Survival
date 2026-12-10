namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int homeFails;

    private void HomeCheck(bool ok, string text)
    {
        if (!ok)
        {
            homeFails++;
            GD.Print($"PLACE FAIL {text}");
        }
    }

    /// <summary>Checks the fortified homes of the special places. `--part=check|chase|shots` (default all). `check` looks at every place: no zombie inside, the front door and the keeper are on one connected floor, no piece covers the keeper or a door, every extra resident stands free, has a body and is reachable. `chase` sends zombies after the player at a place: ones that hunt the player into the door follow, ones that do not stay out. `shots` takes the front and the room of `--count=N` places (default 8, ones with several residents first) by day and by night (`homes_KEY_out_day.png`, `_in_day`, `_out_night`, `_in_night`) with the worst frame after each move. Prints `PLACE FAIL` lines.</summary>
    private async Task Homes(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "all");
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        if (part is "all" or "check")
        {
            await HomesCheck(world);
        }

        if (part is "all" or "chase")
        {
            await HomesChase(world);
        }

        if (part is "all" or "shots")
        {
            await HomesShots(world);
        }

        GD.Print(homeFails == 0 ? "homes: ok" : $"homes: {homeFails} FAIL");
    }

    private async Task HomesCheck(GameWorld world)
    {
        await Wait(0.5);
        int pieces = 0;
        foreach (SpecialPlan plan in world.Places)
        {
            if (plan.Hands.Count > 0)
            {
                world.DebugTeleport(plan.Zone, plan.Position + new Vector2(-34f, 6f));
                for (int i = 0; i < 12 && plan.Hands.Any(h => world.DebugNpcBodies.All(b => b.Key != h.Hand.NpcKey)); i++)
                {
                    await Wait(0.25);
                }
            }

            ZoneInfo room = world.City.Zones[plan.Zone];
            string name = plan.Location.Key;
            HomeCheck(world.ZombiesInside(plan.Building) == 0, $"{name}: zombies inside at the start");
            HomeCheck(world.PlaceLives(plan.Building), $"{name}: nobody lives there");
            pieces += room.Props.Count(p => PlaceHomes.Of(name).Any(h => h.Id == p.Def.Id));
            GateInfo? door = room.Gates.FirstOrDefault(g => g.Kind == GateKind.FrontDoor);
            HomeCheck(door != null, $"{name}: no front door");
            Rect2 keeper = new(plan.Position.X - 10f, plan.Position.Y - 6f, 20f, 12f);
            HomeCheck(!room.Blockers.Any(b => b.Intersects(keeper)), $"{name}: a piece overlaps the keeper");
            NavGrid grid = new(room);
            if (door != null)
            {
                Vector2 arrival = room.Arrival(door);
                HomeCheck(room.CanStandBody(arrival), $"{name}: the door is blocked");
                HomeCheck(grid.Region(arrival) >= 0 && grid.Region(arrival) == grid.Region(plan.Position), $"{name}: the keeper cannot be reached from the door");
            }

            foreach (GateInfo gate in room.Gates)
            {
                HomeCheck(room.CanStandBody(room.Arrival(gate)), $"{name}: gate {gate.Kind} is blocked");
            }

            foreach (HandPlan hand in plan.Hands)
            {
                HomeCheck(room.CanStandBody(hand.Position), $"{name}: {hand.Hand.Name} stands in a piece");
                HomeCheck(grid.Region(hand.Position) == grid.Region(plan.Position), $"{name}: {hand.Hand.Name} cannot be reached");
                HomeCheck(hand.Position.DistanceTo(plan.Position) > 30f, $"{name}: {hand.Hand.Name} stands on the keeper");
                HomeCheck(world.DebugNpcBodies.Any(b => b.Key == hand.Hand.NpcKey), $"{name}: {hand.Hand.Name} has no body");
            }
        }

        int residents = world.Places.Sum(p => p.Hands.Count);
        GD.Print($"homes check: {world.Places.Count} places, {pieces} home pieces, {world.Places.Count(p => p.Hands.Count > 0)} places with extra residents, {residents} extra residents");
    }

    private async Task HomesChase(GameWorld world)
    {
        SpecialPlan? plan = world.Places.FirstOrDefault(p => world.City.Buildings[p.Building].Street >= 0 && world.City.Buildings[p.Building].Street != world.City.Manor.StreetZone);
        HomeCheck(plan != null, "no place to chase at");
        if (plan == null)
        {
            return;
        }

        BuildingInfo home = world.City.Buildings[plan.Building];
        GateInfo gate = world.City.Gates.First(g => g.ZoneId == home.Street && g.Kind == GateKind.FrontDoor && Math.Abs(g.Position - home.DoorX) < 4f);
        Vector2 door = new(home.DoorX, CityMap.LaneY);
        world.DebugClearZombies(home.Id);
        world.DebugRemoveZombies(home.Street);

        // Zombies that hunt the player and are near the door follow them in.
        world.DebugTeleport(home.Street, door + new Vector2(-70f, 0f));
        await Wait(0.5);
        world.DebugSpawnAt(home.Street, door + new Vector2(-260f, 0f), 5);
        await Wait(1.5);
        int hunters = world.Zombies.Values.Count(z => z.Zone == home.Street && z.TargetPeer == world.Local.PeerId);
        world.DebugUseGate(gate.Id);
        int followed = 0;
        for (int second = 0; second < 18 && followed == 0; second++)
        {
            await Wait(1.0);
            followed = world.ZombiesInside(home.Id);
            GD.Print($"homes chase {second + 1}s: {string.Join(" ", world.Zombies.Values.Select(z => $"z{z.Id}@{z.Zone}:{z.Position.X:F0} t={z.TargetPeer}"))}");
        }

        GD.Print($"homes chase: {hunters} hunting, {followed} followed into {plan.Location.Key}");
        HomeCheck(hunters == 0 || followed > 0, "zombies that hunt the player did not follow them in");
        Shot("homes_chase_inside");

        // Zombies that do not hunt the player stay out and no new ones wander in.
        world.DebugClearZombies(home.Id);
        world.DebugRemoveZombies(home.Street);
        world.DebugTeleport(home.Street, door + new Vector2(-900f, 0f));
        await Wait(0.5);
        world.DebugSpawnAt(home.Street, door + new Vector2(-30f, 0f), 6, aggro: false);
        world.DebugTeleport(plan.Zone, plan.Position + new Vector2(-34f, 6f));
        await Wait(8.0);
        int wandered = world.ZombiesInside(home.Id);
        GD.Print($"homes chase: {wandered} zombies wandered into {plan.Location.Key} that nobody led");
        HomeCheck(wandered == 0, $"{wandered} zombies came into {plan.Location.Key} without hunting the player");
        world.DebugRemoveZombies(home.Street);
    }

    private async Task HomesShots(GameWorld world)
    {
        int count = int.Parse(arguments.GetValueOrDefault("count", "8"), System.Globalization.CultureInfo.InvariantCulture);
        List<SpecialPlan> chosen = [.. world.Places.OrderByDescending(p => p.Hands.Count > 0).ThenBy(p => p.Location.Id).Where(p => world.City.Buildings[p.Building].Street >= 0).GroupBy(p => p.Location.District).SelectMany(g => g.Take(1)).Take(count)];
        foreach (SpecialPlan plan in world.Places.OrderByDescending(p => p.Hands.Count > 0).Where(p => !chosen.Contains(p) && world.City.Buildings[p.Building].Street >= 0))
        {
            if (chosen.Count >= count)
            {
                break;
            }

            chosen.Add(plan);
        }

        if (arguments.TryGetValue("only", out string? only))
        {
            HashSet<string> wanted = [.. only.Split(',', StringSplitOptions.RemoveEmptyEntries)];
            chosen = [.. world.Places.Where(p => wanted.Contains(p.Location.Key) && world.City.Buildings[p.Building].Street >= 0)];
        }

        float worst = 0f;
        foreach ((string label, float hour, bool bright) in new[] { ("day", 12f, true), ("night", 22.5f, false) })
        {
            world.Lighting.Cycle.Set(hour);
            world.Lighting.DebugBrightInteriors = bright;
            foreach (SpecialPlan plan in chosen)
            {
                BuildingInfo building = world.City.Buildings[plan.Building];
                string key = plan.Location.Key;
                world.DebugClearZombies(building.Id);
                world.DebugClearZone(building.Street);
                world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.LaneY + 6f));
                worst = Math.Max(worst, await Worst(0.9));
                HomeFront? front = world.DebugLocalView.HomeFrontOf(building.Id);
                GD.Print($"homes {key} front: {(front == null ? "none" : $"{front.Pieces} pieces, {front.Lights} lights")} of {world.DebugLocalView.HomeFrontCount} fronts built");
                Shot($"homes_{key}_out_{label}");
                if (bright && front?.Goods is { } goods)
                {
                    GD.Print($"homes {key} goods {await GoodsShown(goods):F0}% visible in {building.Street} at {goods.GetGlobalTransformWithCanvas().Origin}");
                }

                world.DebugTeleport(plan.Zone, plan.Position + new Vector2(-34f, 6f));
                worst = Math.Max(worst, await Worst(0.9));
                GD.Print($"homes {key} ({label}) extra residents {plan.Hands.Count}: {string.Join(", ", plan.Hands.Select(h => h.Hand.Name))}");
                Shot($"homes_{key}_in_{label}");
            }
        }

        GD.Print($"homes shots: {chosen.Count} places, worst frame {worst:F0} ms");
    }

    // The share of the goods' pixels that change the picture when they are taken away. The goods are painted one loud colour for it, so only what is drawn in front of them lowers the share, not a wall of their own colour behind them.
    private async Task<float> GoodsShown(Sprite2D goods)
    {
        Texture2D painted = goods.Texture;
        Image art = painted.GetImage();
        Image loud = Image.CreateEmpty(art.GetWidth(), art.GetHeight(), false, Image.Format.Rgba8);
        for (int y = 0; y < art.GetHeight(); y++)
        {
            for (int x = 0; x < art.GetWidth(); x++)
            {
                loud.SetPixel(x, y, art.GetPixel(x, y).A < 0.9f ? Colors.Transparent : Colors.Magenta);
            }
        }

        goods.Texture = ImageTexture.CreateFromImage(loud);
        await Frames(2);
        Image with = GetViewport().GetTexture().GetImage();
        goods.Visible = false;
        await Frames(2);
        Image without = GetViewport().GetTexture().GetImage();
        goods.Visible = true;
        goods.Texture = painted;
        Transform2D place = goods.GetGlobalTransformWithCanvas();
        float scale = with.GetWidth() / GetViewport().GetVisibleRect().Size.X;
        int solid = 0;
        int seen = 0;
        for (int y = 0; y < art.GetHeight(); y++)
        {
            for (int x = 0; x < art.GetWidth(); x++)
            {
                if (art.GetPixel(x, y).A < 0.9f)
                {
                    continue;
                }

                Vector2I at = (Vector2I)((place * new Vector2(x + 0.5f, y + 0.5f)) * scale);
                if (at.X < 0 || at.Y < 0 || at.X >= with.GetWidth() || at.Y >= with.GetHeight())
                {
                    continue;
                }

                solid++;
                Color a = with.GetPixel(at.X, at.Y);
                Color b = without.GetPixel(at.X, at.Y);
                if (Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B) > 0.06f)
                {
                    seen++;
                }
            }
        }

        return solid == 0 ? 0f : 100f * seen / solid;
    }

    // Waits and returns the longest frame in the time, in milliseconds.
    private async Task<float> Worst(double seconds)
    {
        float worst = 0f;
        ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000d);
        ulong last = Time.GetTicksMsec();
        while (Time.GetTicksMsec() < end)
        {
            await Frames(1);
            ulong now = Time.GetTicksMsec();
            worst = Math.Max(worst, now - last);
            last = now;
        }

        return worst;
    }
}
