namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int respawnFailures;

    private void RespawnCheck(bool ok, string text)
    {
        if (!ok)
        {
            respawnFailures++;
            GD.Print($"RESPAWN FAIL {text}");
        }
    }

    /// <summary>Measures the frames after dying and respawning. Every variant (`--part=control|street|party|horde|building|repeat|bed|bedroll|base`, default all) sets up a crowd, pets, a dog and optionally a base, kills the player, respawns and records 20 s of frame times, printing the worst frames with the traced phases around them, and the node, orphan, object and draw call counts before the death, right after the respawn and at 10 s and 20 s, with the node types that grew. Prints `RESPAWN FAIL` when more than `--limit=N` (default 3) frames after the first 1.5 s take over 50 ms. `--seconds=N` changes the length, `--clock=H` the hour (default 12) and `--storm` starts a storm.</summary>
    private async Task RespawnPerf(GameWorld world)
    {
        CityMap city = world.City;
        HashSet<string> parts = [.. arguments.GetValueOrDefault("part", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)];
        bool Wanted(string part) => parts.Count == 0 || parts.Contains(part);
        double seconds = double.Parse(arguments.GetValueOrDefault("seconds", "20"), System.Globalization.CultureInfo.InvariantCulture);
        int limit = int.Parse(arguments.GetValueOrDefault("limit", "3"), System.Globalization.CultureInfo.InvariantCulture);
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(float.Parse(arguments.GetValueOrDefault("clock", "12"), System.Globalization.CultureInfo.InvariantCulture));
        if (arguments.ContainsKey("storm"))
        {
            world.DebugStorm();
        }

        world.DebugMuteStory();
        world.DebugGive("bat", 1);
        world.DebugGive("pistol", 1);
        world.DebugGive("ammo_9mm", 60);
        world.DebugGive("bandage", 3);
        ZoneInfo far = city.Zones.First(z => z.Kind == ZoneKind.Street && z.Id != city.StartZone);
        BuildingInfo house = city.Buildings.First(b => b.Type == BuildingType.House && b.Street == city.StartZone && !b.IsManor && b.Rooms.Count > 0);
        int room = house.Rooms.OrderBy(r => r).First();
        float lane = CityMap.LaneY;

        // Company that has to be re-seated when the player comes back: a dog, a few pets and survivors.
        world.DebugDogAdoptAll();
        foreach ((PetSpecies species, int variant) in new[] { (PetSpecies.Cat, 0), (PetSpecies.Pigeon, 1), (PetSpecies.Kitten, 2) })
        {
            world.DebugBefriendPet(species, variant);
        }

        int partyJoined = Wanted("party") ? world.DebugRecruitParty(2) : 0;
        int crewJoined = world.DebugRecruit(3);
        GD.Print($"RESPAWN company: party {partyJoined}, crew {crewJoined}, encounters {world.Encounters.Count}, dogs {world.Dogs.Members.Count}, pets {world.Pets.Members.Count}");
        world.DebugClearZone(far.Id);
        world.DebugTeleport(far.Id, new Vector2(1500f, lane));
        await Wait(1.5);

        if (Wanted("control"))
        {
            await RespawnRun(world, "control", () =>
            {
                world.DebugTeleport(far.Id, new Vector2(1500f, lane));
                world.DebugSpawnRow(80f, 40f, true);
                return Task.CompletedTask;
            }, false, seconds, limit);
        }

        if (Wanted("street"))
        {
            await RespawnRun(world, "street", () =>
            {
                world.DebugTeleport(far.Id, new Vector2(1500f, lane));
                world.DebugSpawnRow(80f, 40f, true);
                return Task.CompletedTask;
            }, true, seconds, limit);
        }

        if (Wanted("party"))
        {
            int joined = partyJoined;
            await RespawnRun(world, "party", () =>
            {
                world.DebugTeleport(far.Id, new Vector2(1500f, lane));
                world.DebugTeleportParty(far.Id, new Vector2(1500f, lane));
                world.DebugSpawnAt(far.Id, new Vector2(1800f, lane), 6);
                GD.Print($"RESPAWN party of {joined}");
                return Task.CompletedTask;
            }, true, seconds, limit);
        }

        if (Wanted("horde"))
        {
            await RespawnRun(world, "horde", () =>
            {
                world.DebugTeleport(far.Id, new Vector2(1500f, lane));
                world.DebugPhase(DirectorPhase.Horde);
                world.DebugHordeNow(45);
                return Task.CompletedTask;
            }, true, seconds, limit);
            world.DebugEndHorde();
        }

        if (Wanted("building"))
        {
            await RespawnRun(world, "building", () =>
            {
                world.DebugTeleport(room, city.Zones[room].Floor.GetCenter());
                world.DebugSpawnAt(room, city.Zones[room].Floor.GetCenter() + new Vector2(60f, 0f), 4);
                return Task.CompletedTask;
            }, true, seconds, limit);
        }

        if (Wanted("repeat"))
        {
            for (int i = 1; i <= 3; i++)
            {
                await RespawnRun(world, $"repeat{i}", () =>
                {
                    world.DebugTeleport(far.Id, new Vector2(1500f + (i * 100f), lane));
                    world.DebugSpawnAt(far.Id, new Vector2(1700f + (i * 100f), lane), 6);
                    return Task.CompletedTask;
                }, true, seconds, limit);
            }
        }

        if (Wanted("bed"))
        {
            SafehousePlan plan = world.Safehouses.First(p => city.DistrictOf(city.Buildings[p.Building].Street) == District.Suburbs);
            world.DebugClearZombies(plan.Building);
            world.DebugTeleport(plan.Zone, plan.Bed + new Vector2(8f, 6f));
            await Wait(0.7);
            await Tap(GameInput.Interact);
            GD.Print($"RESPAWN bed set: building {world.RespawnBuilding} (safehouse {plan.Building})");
            await RespawnRun(world, "bed", () =>
            {
                world.DebugTeleport(far.Id, new Vector2(1500f, lane));
                world.DebugSpawnRow(80f, 40f, true);
                return Task.CompletedTask;
            }, true, seconds, limit);
        }

        if (Wanted("bedroll"))
        {
            await RespawnRun(world, "bedroll", async () =>
            {
                world.DebugTeleport(far.Id, new Vector2(900f, lane));
                world.DebugGive("bedroll", 1);
                world.DebugLayBedroll();
                await Wait(0.7);
                await Tap(GameInput.Interact);
                GD.Print($"RESPAWN bedroll set: marker {world.RespawnBuilding}");
                world.DebugTeleport(far.Id, new Vector2(1500f, lane));
                world.DebugSpawnRow(80f, 40f, true);
            }, true, seconds, limit);
        }

        if (Wanted("base"))
        {
            BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
            world.Manor.Reached = true;
            world.Manor.Deposit("beans", 40);
            world.Manor.Deposit("planks", 30);
            world.Manor.Deposit("scrap", 20);
            world.DebugCampaign(c => c.SetBase(manor.Id));
            string[] ids = [.. BaseProjects.All.Select(p => p.Id)];
            world.DebugCampaign(c =>
            {
                foreach (string id in ids)
                {
                    c.AddProject(id);
                }
            });
            world.DebugRecruit(8);
            await Wait(2.0);
            GD.Print($"RESPAWN base: {world.BaseSpots.Count} props");
            foreach (int zone in manor.Rooms.OrderBy(r => r).Append(city.Manor.YardZone))
            {
                world.DebugTeleport(zone, city.Zones[zone].Floor.GetCenter());
                await Wait(0.4);
            }

            int manorRoom = manor.Rooms.OrderBy(r => r).First();
            await RespawnRun(world, "base", () =>
            {
                world.DebugTeleport(manorRoom, city.Zones[manorRoom].Floor.GetCenter());
                world.DebugSpawnAt(manorRoom, city.Zones[manorRoom].Floor.GetCenter() + new Vector2(60f, 0f), 3);
                return Task.CompletedTask;
            }, true, seconds, limit);
            await RespawnRun(world, "baseyard", () =>
            {
                world.DebugTeleport(city.Manor.YardZone, new Vector2(city.Manor.YardGateX, city.Manor.FenceY - 70));
                return Task.CompletedTask;
            }, true, seconds, limit);
        }

        GD.Print(respawnFailures == 0 ? "RESPAWN ok" : $"RESPAWN {respawnFailures} FAIL");
    }

    private async Task RespawnRun(GameWorld world, string label, Func<Task> setup, bool die, double seconds, int limit)
    {
        await setup();
        await Wait(6.0);
        List<double> calm = [];
        StartupTrace.TakeTotals();
        ulong calmLast = Time.GetTicksUsec();
        for (int i = 0; i < 90; i++)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            ulong calmNow = Time.GetTicksUsec();
            calm.Add((calmNow - calmLast) / 1000.0);
            calmLast = calmNow;
        }

        GD.Print($"RESPAWN [{label}] before death per frame ms: {TopScopes(calm.Count)}");
        GD.Print($"RESPAWN [{label}] calm before death: {calm.Count} frames, mean {calm.Average():0.0} ms, worst {calm.Max():0.0} ms, zombies in zone {world.ZombiesInZone(world.Local.Zone).Count}");
        Dictionary<string, int> census = NodeCensus();
        string before = RespawnCounters();
        GD.Print($"RESPAWN [{label}] before death: {before} zone={world.Local.Zone}");
        if (die)
        {
            world.Local.Damage(100000f);

            await Wait(1.7);
            RespawnCheck(world.Local.Dead, $"{label}: the player did not die");
        }

        ulong begin = Time.GetTicksUsec();
        double traceBegin = StartupTrace.Now;
        if (die)
        {
            world.RespawnLocal();
        }

        double call = (Time.GetTicksUsec() - begin) / 1000.0;
        GD.Print($"RESPAWN [{label}] start zone {world.City.StartZone} respawn zone {world.Local.Zone} {world.City.Zones[world.Local.Zone].Kind} at {world.Local.Position}");
        GD.Print($"RESPAWN [{label}] RespawnLocal call {call:0.0} ms, now zone {world.Local.Zone} dead={world.Local.Dead}");
        List<(double At, double Length)> frames = [];
        List<(double Process, double Physics)> costs = [];
        Dictionary<string, int>? at10 = null;
        string? counters10 = null;
        ulong last = Time.GetTicksUsec();
        ulong start = last;
        double[] edges = [1500d, 5000d, 10000d, 20000d];
        int edge = 0;
        int windowFrames = 0;
        StartupTrace.TakeTotals();
        bool tenTaken = false;
        bool firstTaken = false;
        while ((Time.GetTicksUsec() - start) / 1000000.0 < seconds)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            ulong now = Time.GetTicksUsec();
            frames.Add(((now - start) / 1000.0, (now - last) / 1000.0));
            windowFrames++;
            if (edge < edges.Length && (now - start) / 1000.0 >= edges[edge])
            {
                GD.Print($"RESPAWN [{label}] to +{edges[edge] / 1000:0.0} s per frame ms: {TopScopes(windowFrames)}");
                edge++;
                windowFrames = 0;
            }

            costs.Add((Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000.0, Performance.GetMonitor(Performance.Monitor.TimePhysicsProcess) * 1000.0));
            last = now;
            if (!firstTaken && (now - start) / 1000000.0 > 0.5)
            {
                firstTaken = true;
                GD.Print($"RESPAWN [{label}] +0.5 s: {RespawnCounters()}");
            }

            if (!tenTaken && (now - start) / 1000000.0 > 10.0)
            {
                tenTaken = true;
                at10 = NodeCensus();
                counters10 = RespawnCounters();
            }
        }

        string after = RespawnCounters();
        Dictionary<string, int> end = NodeCensus();
        GD.Print($"RESPAWN [{label}] +10 s: {counters10}");
        GD.Print($"RESPAWN [{label}] +{seconds:0} s: {after}");
        IEnumerable<string> grown = end.Keys.Concat(census.Keys).Distinct().Select(k => (Name: k, Delta: end.GetValueOrDefault(k) - census.GetValueOrDefault(k))).Where(d => d.Delta != 0).OrderByDescending(d => Math.Abs(d.Delta)).Take(8).Select(d => $"{d.Name} {d.Delta:+0;-0}");
        GD.Print($"RESPAWN [{label}] node types changed since before death: {string.Join(", ", grown)}");
        if (at10 != null)
        {
            IEnumerable<string> later = end.Keys.Concat(at10.Keys).Distinct().Select(k => (Name: k, Delta: end.GetValueOrDefault(k) - at10.GetValueOrDefault(k))).Where(d => d.Delta != 0).OrderByDescending(d => Math.Abs(d.Delta)).Take(8).Select(d => $"{d.Name} {d.Delta:+0;-0}");
            GD.Print($"RESPAWN [{label}] node types changed between +10 s and the end: {string.Join(", ", later)}");
        }

        double[] sorted = [.. frames.Select(f => f.Length).Order()];
        double median = sorted.Length == 0 ? 0 : sorted[sorted.Length / 2];
        double p95 = sorted.Length == 0 ? 0 : sorted[(int)(sorted.Length * 0.95)];
        double mean = sorted.Length == 0 ? 0 : sorted.Average();
        GD.Print($"RESPAWN [{label}] {frames.Count} frames: median {median:0.0} ms, mean {mean:0.0} ms, p95 {p95:0.0} ms, worst {(sorted.Length == 0 ? 0 : sorted[^1]):0.0} ms");
        foreach (double[] window in new[] { new[] { 0d, 1500d }, new[] { 1500d, 5000d }, new[] { 5000d, 10000d }, new[] { 10000d, 20000d } })
        {
            double[] part = [.. frames.Where(f => f.At >= window[0] && f.At < window[1]).Select(f => f.Length)];
            if (part.Length > 0)
            {
                IEnumerable<(double Process, double Physics)> inside = costs.Where((_, i) => frames[i].At >= window[0] && frames[i].At < window[1]);
                GD.Print($"RESPAWN [{label}] {window[0] / 1000:0.0}-{window[1] / 1000:0.0} s: {part.Length} frames, mean {part.Average():0.0} ms (script {inside.Average(c => c.Process):0.0} ms, physics {inside.Average(c => c.Physics):0.0} ms), worst {part.Max():0.0} ms, over 33 ms {part.Count(l => l > 33)}, over 50 ms {part.Count(l => l > 50)}");
            }
        }

        int index = 0;
        foreach ((double at, double length) in frames)
        {
            index++;
            if (length > 33.0)
            {
                GD.Print($"RESPAWN [{label}] frame {index} at +{at:0} ms (trace {traceBegin + at:0}) took {length:0.0} ms");
            }
        }

        int slow = frames.Count(f => f.At > 1500 && f.Length > 50);
        RespawnCheck(slow <= limit, $"{label}: {slow} frames over 50 ms after the first 1.5 s (limit {limit})");
    }

    private static string TopScopes(int frames)
    {
        List<(string Name, double Total, int Count, double Worst)> totals = StartupTrace.TakeTotals();
        int ticks = Math.Max(1, totals.FirstOrDefault(t => t.Name == "physics host").Count);
        IEnumerable<string> top = totals.Where(t => t.Name.StartsWith("tick ", StringComparison.Ordinal) || t.Name.StartsWith("physics ", StringComparison.Ordinal) || t.Name.StartsWith("zombies ", StringComparison.Ordinal) || t.Name.StartsWith("zombie ", StringComparison.Ordinal))
            .OrderByDescending(t => t.Total).Take(10).Select(t => $"{t.Name} {t.Total / ticks:0.00} (x{t.Count / (double)ticks:0.0}, worst {t.Worst:0.0})");
        return $"[{ticks} ticks in {frames} frames, ms per tick] {string.Join(", ", top)}";
    }

    private static string RespawnCounters()
        => $"nodes {Performance.GetMonitor(Performance.Monitor.ObjectNodeCount):0} orphans {Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount):0} objects {Performance.GetMonitor(Performance.Monitor.ObjectCount):0} resources {Performance.GetMonitor(Performance.Monitor.ObjectResourceCount):0} draws {Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame):0} static {Performance.GetMonitor(Performance.Monitor.MemoryStatic) / 1048576.0:0} MB texmem {Performance.GetMonitor(Performance.Monitor.RenderTextureMemUsed) / 1048576.0:0} MB fps {Performance.GetMonitor(Performance.Monitor.TimeFps):0}";

    private Dictionary<string, int> NodeCensus()
    {
        Dictionary<string, int> census = [];
        void Walk(Node node)
        {
            string name = node.GetType().Name;
            census[name] = census.GetValueOrDefault(name) + 1;
            foreach (Node child in node.GetChildren())
            {
                Walk(child);
            }
        }

        Walk(GetTree().Root);
        return census;
    }
}
