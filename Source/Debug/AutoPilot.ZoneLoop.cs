namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>A leak check over zone changes: walks the player through every zone of the city (`--rounds=N`, default 3; `--limit=N` visits only the first N zones), spawning and killing a crowd on the way, then returns to the start street and prints nodes, objects, resources, memory, textures, the art caches, the idle script time and the hidden nodes that still process. Prints `ZONELOOP FAIL` when a later round grows the node count or leaves orphan nodes or more room views stay built than are kept, then `zoneloop: ok`.</summary>
    private async Task ZoneLoop(GameWorld world)
    {
        CityMap city = world.City;
        int rounds = int.Parse(arguments.GetValueOrDefault("rounds", "3"), System.Globalization.CultureInfo.InvariantCulture);
        int limit = int.Parse(arguments.GetValueOrDefault("limit", "100000"), System.Globalization.CultureInfo.InvariantCulture);
        int fails = 0;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        Vector2 home = new(1500f, CityMap.LaneY);
        int start = city.StartZone;
        world.DebugTeleport(start, home);
        await Wait(2.0);

        // A room with three sleeping zombies, shot now and again after the loop, when its view has been dropped and built again.
        ZoneInfo kept = city.Zones[city.Buildings.First(b => b.Type == BuildingType.House && b.Street == start && !b.IsManor && b.Rooms.Count > 0).Rooms.Min()];
        world.DebugTeleport(kept.Id, kept.Floor.GetCenter());
        world.DebugClearZone(kept.Id);
        world.DebugSpawnAt(kept.Id, kept.Floor.GetCenter() + new Vector2(40f, 0f), 3, false);
        await Wait(1.5);
        Shot("zoneloop_room_first");
        int sleepers = world.ZombiesInZone(kept.Id).Count;
        world.DebugTeleport(start, home);
        await Wait(1.0);
        await ZoneLoopReport(world, "before");
        int first = 0;
        for (int round = 1; round <= rounds; round++)
        {
            int visited = 0;
            foreach (ZoneInfo zone in city.Zones.Take(limit).Where(z => z.Id != kept.Id))
            {
                world.DebugTeleport(zone.Id, zone.IsOutdoors ? new Vector2(Math.Min(900f, zone.Width / 2f), zone.Floor.GetCenter().Y) : zone.Floor.GetCenter());
                await Frames(2);
                if (++visited % 25 == 0)
                {
                    world.DebugSpawnAt(zone.Id, world.Local.Position + new Vector2(60f, 0f), 6);
                    await Frames(4);
                    foreach (ZombieActor zombie in world.ZombiesInZone(zone.Id).ToList())
                    {
                        world.DebugKillZombie(zombie);
                    }

                    await Frames(2);
                }
            }

            world.DebugTeleport(start, home);
            await Wait(12.0);
            await ZoneLoopReport(world, $"round {round}");

            // Nothing in a room the loop has left holds it, so only the kept ones and a few holding a trap or a body may stay.
            if (world.DebugRoomViews > GameWorld.KeptViews + 8)
            {
                fails++;
                GD.Print($"ZONELOOP FAIL round {round} keeps {world.DebugRoomViews} room views built, the limit is {GameWorld.KeptViews}");
            }

            // The dead pile up while the loop wanders (they are spawned and killed on the way), so their nodes are not counted. Neither is
            // the ambient life: each zone view fills it in a few sprites at a time, so every further visit adds some up to the planned number.
            int nodes = NodeCensus().Values.Sum() - world.Zombies.Values.Sum(z => Subtree(z)) - AmbientNodes(world);
            if (round == 1)
            {
                first = nodes;
            }
            else if (nodes > first * 1.02 + 50)
            {
                fails++;
                GD.Print($"ZONELOOP FAIL round {round} has {nodes} nodes besides the dead, round 1 had {first}");
            }

            if (Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount) > 20)
            {
                fails++;
                GD.Print($"ZONELOOP FAIL {Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount):0} orphan nodes after round {round}");
            }
        }

        world.DebugTeleport(kept.Id, kept.Floor.GetCenter());
        await Wait(1.5);
        Shot("zoneloop_room_again");
        int now = world.ZombiesInZone(kept.Id).Count;
        int drawn = world.ZombiesInZone(kept.Id).Count(z => z.IsInsideTree() && z.GetParent() == world.EntityParent(kept.Id));
        GD.Print($"ZONELOOP room {kept.Id}: {sleepers} zombies on the first visit, {now} now, {drawn} under the rebuilt view");
        if (drawn != now)
        {
            fails++;
            GD.Print("ZONELOOP FAIL zombies of a rebuilt room are not under its view");
        }
        GD.Print(fails == 0 ? "zoneloop: ok" : $"zoneloop: {fails} FAIL");
    }

    private static int Subtree(Node node)
        => 1 + node.GetChildren().Sum(Subtree);

    private static int AmbientNodes(Node node)
        => node is LoopNode or AmbientCritter or AmbientCrow or AmbientRat ? Subtree(node) : node.GetChildren().Sum(AmbientNodes);

    private async Task ZoneLoopReport(GameWorld world, string label)
    {
        double script = 0d;
        double physics = 0d;
        List<double> frames = [];
        StartupTrace.TakeTotals();
        ulong last = Time.GetTicksUsec();
        for (int i = 0; i < 120; i++)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            ulong now = Time.GetTicksUsec();
            frames.Add((now - last) / 1000.0);
            last = now;
            script += Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000.0;
            physics += Performance.GetMonitor(Performance.Monitor.TimePhysicsProcess) * 1000.0;
        }

        GD.Print($"ZONELOOP [{label}] {RespawnCounters()}");
        GD.Print($"ZONELOOP [{label}] idle frames mean {frames.Average():0.0} ms, worst {frames.Max():0.0} ms, script {script / 120:0.00} ms, physics {physics / 120:0.00} ms; scopes {TopScopes(120)}");
        GD.Print($"ZONELOOP [{label}] {ArtLibrary.CacheSizes()}");
        Dictionary<string, int> hidden = [];
        void Walk(Node node, bool shown)
        {
            bool visible = shown && (node is not CanvasItem item || item.Visible);
            if (!visible && (node.IsProcessing() || node.IsPhysicsProcessing()) && node.CanProcess())
            {
                string name = node.GetType().Name;
                hidden[name] = hidden.GetValueOrDefault(name) + 1;
            }

            foreach (Node child in node.GetChildren())
            {
                Walk(child, visible);
            }
        }

        Walk(world, true);
        GD.Print($"ZONELOOP [{label}] hidden nodes still processing: {string.Join(", ", hidden.OrderByDescending(h => h.Value).Take(10).Select(h => $"{h.Key} {h.Value}"))}");
        GD.Print($"ZONELOOP [{label}] node types: {string.Join(", ", NodeCensus().OrderByDescending(c => c.Value).Take(14).Select(c => $"{c.Key} {c.Value}"))}");
        GD.Print($"ZONELOOP [{label}] zone views {world.DebugViewSummary()}");
    }
}
