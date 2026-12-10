namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int npcFightFailures;

    private void NpcFightCheck(bool ok, string text)
    {
        if (!ok)
        {
            npcFightFailures++;
            GD.Print($"NPCFIGHT FAIL {text}");
        }
    }

    /// <summary>Puts people among a pack of zombies and checks what happens. `--part=street|flee|place|survivor|crew` (default all): `street` is the player, a party member, the trader at a stall and a stranger against eight walkers; `flee` adds two brutes, so the weaker people must run; `place` is the person of a special location with zombies in the room; `survivor` a waiting survivor in a building; `crew` the recruits at work in the manor. Prints the targets of the zombies every second and `NPCFIGHT FAIL` lines when every zombie keeps to the player, a runner stands still, a person is not back at their post once it is over or a frame takes over 60 ms after 1.5 s.</summary>
    private async Task NpcFightTour(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "all");
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        world.Lighting.Cycle.Set(14f);
        world.DebugMuteStory();
        if (part is "all" or "street")
        {
            await NpcFightStreet(world, "street", false);
        }

        if (part is "all" or "flee")
        {
            await NpcFightStreet(world, "flee", true);
        }

        if (part is "all" or "place")
        {
            await NpcFightPlace(world);
        }

        if (part is "all" or "survivor")
        {
            await NpcFightSurvivor(world);
        }

        if (part is "all" or "crew")
        {
            await NpcFightCrew(world);
        }

        GD.Print(npcFightFailures == 0 ? "npcfight: ok" : $"npcfight: {npcFightFailures} FAIL");
    }

    private async Task NpcFightStreet(GameWorld world, string label, bool brutes)
    {
        CityMap city = world.City;
        int zone = city.Manor.StreetZone;
        Vector2 at = new(1400f, CityMap.LaneY);
        world.DebugRemoveZombies(zone);
        world.DebugTeleport(zone, at);
        await Wait(0.6);
        if (world.DebugParty.Count == 0)
        {
            world.DebugRecruitParty(1);
        }

        world.DebugTeleportParty(zone, at + new Vector2(-60f, 6f));
        world.DebugTrader(zone, at.X + 80f);
        world.DebugAddStranger(zone, at + new Vector2(-130f, 10f));
        await Wait(1.2);
        world.DebugRefreshNpcs();
        List<NpcBody> people = [.. world.DebugNpcBodies.Where(b => b.Zone == zone)];
        GD.Print($"NPCFIGHT [{label}] people: {string.Join(", ", people.Select(p => $"{p.Spec.Kind}@{p.Position.X:0}"))}; party {world.DebugParty.Count}");
        NpcFightCheck(people.Count >= 2, $"{label}: only {people.Count} simulated people in the street");
        Shot($"npcfight_{label}_0");
        if (brutes)
        {
            world.DebugSpawn(2, ZombieKind.Brute, 260f, true);
            world.DebugSpawn(4, ZombieKind.Walker, 300f, true);
        }
        else
        {
            world.DebugSpawn(8, ZombieKind.Walker, 280f, true);
        }

        await NpcFightWatch(world, label, zone, 14.0, expectSplit: !brutes, expectFlee: brutes);
        await Wait(0.3);
    }

    private async Task NpcFightPlace(GameWorld world)
    {
        SpecialPlan? plan = world.Places.FirstOrDefault(p => world.City.Zones[p.Zone].IsRoom);
        if (plan == null)
        {
            GD.Print("NPCFIGHT [place] no special place in this city");
            return;
        }

        ZoneInfo room = world.City.Zones[plan.Zone];
        world.DebugRemoveZombies(plan.Zone);
        world.DebugTeleport(plan.Zone, plan.Position + new Vector2(-70f, 0f));
        await Wait(1.2);
        world.DebugRefreshNpcs();
        int key = NpcKeys.Of(NpcKind.Resident, plan.Location.Id);
        NpcBody? person = world.DebugNpcBodies.FirstOrDefault(b => b.Key == key);
        NpcFightCheck(person != null, $"place: no body for {plan.Location.Character.Name}");
        Shot("npcfight_place_0");
        for (int i = 0; i < 4; i++)
        {
            Vector2 spot = room.NearestStandable(plan.Position + new Vector2(150f + (i * 24f), (i % 2 * 8f) - 4f), 60f) ?? plan.Position;
            ZombieActor zombie = world.SpawnZombie(ZombieKind.Walker, plan.Zone, spot);
            zombie.Aggro = true;
        }

        await NpcFightWatch(world, "place", plan.Zone, 10.0, expectSplit: true, expectFlee: false);
        if (person != null && !person.Dead)
        {
            world.DebugRemoveZombies(plan.Zone);
            await Wait(14.0);
            NpcFightCheck(person.Position.DistanceTo(person.Spec.Home) < 8f, $"place: {plan.Location.Character.Name} is {person.Position.DistanceTo(person.Spec.Home):0} px from their post after the fight");
        }
    }

    private async Task NpcFightSurvivor(GameWorld world)
    {
        SurvivorEncounter? waiting = world.Encounters.FirstOrDefault(e => !world.Survivors.IsGone(e.Id) && world.City.Zones[e.Zone].IsRoom);
        if (waiting == null)
        {
            GD.Print("NPCFIGHT [survivor] no waiting survivor in this city");
            return;
        }

        world.DebugRemoveZombies(waiting.Zone);
        world.DebugTeleport(waiting.Zone, waiting.Position + new Vector2(-60f, 0f));
        await Wait(1.5);
        ZoneInfo room = world.City.Zones[waiting.Zone];
        Shot("npcfight_survivor_0");
        for (int i = 0; i < 4; i++)
        {
            Vector2 spot = room.NearestStandable(waiting.Position + new Vector2(150f + (i * 24f), (i % 2 * 8f) - 4f), 60f) ?? waiting.Position;
            ZombieActor zombie = world.SpawnZombie(ZombieKind.Walker, waiting.Zone, spot);
            zombie.Aggro = true;
        }

        GD.Print($"NPCFIGHT [survivor] {waiting.Name} in {room.Name} at {waiting.Position}, player zone {world.Local.Zone} at {world.Local.Position} dead {world.Local.Dead}; zombies {string.Join(" ", world.ZombiesInZone(waiting.Zone).Select(z => $"{z.State}@{z.Position.X:0}"))}; figures {world.DebugSurvivorFigures(waiting.Zone).Count()}");
        await NpcFightWatch(world, "survivor", waiting.Zone, 10.0, expectSplit: true, expectFlee: false);
    }

    private async Task NpcFightCrew(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        world.Manor.Deposit("beans", 40);
        world.DebugCampaign(c => c.SetBase(manor.Id));
        world.DebugRecruit(4);
        world.DebugForceRoles(SurvivorRole.Guard, SurvivorRole.Crafter, SurvivorRole.Medic, SurvivorRole.Farmer);
        world.Lighting.Cycle.Set(14f);
        int zone = -1;
        foreach (int room in manor.Rooms.OrderBy(r => r))
        {
            world.DebugTeleport(room, city.Zones[room].Floor.GetCenter());
            await Wait(1.2);
            world.DebugRefreshNpcs();
            if (world.DebugNpcBodies.Any(b => b.Spec.Kind == NpcKind.Crew && b.Zone == room))
            {
                zone = room;
                break;
            }
        }

        NpcFightCheck(zone >= 0, "crew: no recruit at work in any room of the manor");
        if (zone < 0)
        {
            return;
        }

        ZoneInfo info = city.Zones[zone];
        List<NpcBody> crew = [.. world.DebugNpcBodies.Where(b => b.Spec.Kind == NpcKind.Crew && b.Zone == zone)];
        Vector2 middle = crew.Count > 0 ? crew[0].Position : info.Floor.GetCenter();
        world.DebugTeleport(zone, middle + new Vector2(-50f, 0f));
        await Wait(0.8);
        Shot("npcfight_crew_0");
        for (int i = 0; i < 4; i++)
        {
            Vector2 spot = info.NearestStandable(middle + new Vector2(160f + (i * 24f), (i % 2 * 8f) - 4f), 80f) ?? middle;
            ZombieActor zombie = world.SpawnZombie(ZombieKind.Walker, zone, spot);
            zombie.Aggro = true;
        }

        await NpcFightWatch(world, "crew", zone, 10.0, expectSplit: true, expectFlee: false);
    }

    // Watches a fight for some seconds: prints what the zombies go after every second, who runs or died, and the frame times; shoots at 1, 4, 8 and 12 s.
    private async Task NpcFightWatch(GameWorld world, string label, int zone, double seconds, bool expectSplit, bool expectFlee)
    {
        ulong start = Time.GetTicksUsec();
        ulong last = start;
        double worst = 0.0;
        int slow = 0;
        int second = 0;
        bool split = false;
        bool fled = false;
        bool shotLast = false;
        int deadBefore = world.Survivors.FallenCount;
        Dictionary<int, (Vector2 At, double Since)> runners = [];
        List<double> frames = [];
        while ((Time.GetTicksUsec() - start) / 1000000.0 < seconds)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            ulong now = Time.GetTicksUsec();
            double length = (now - last) / 1000.0;
            last = now;
            double elapsed = (now - start) / 1000000.0;
            bool shotTaken = shotLast;
            shotLast = false;
            world.Local.Health = PlayerActor.MaxHealth;
            string scopes = TopScopes(1);
            if (elapsed > 1.5 && !shotTaken)
            {
                worst = Math.Max(worst, length);
                frames.Add(length);
                slow += length > 60.0 ? 1 : 0;
                if (length > 60.0)
                {
                    GD.Print($"NPCFIGHT [{label}] slow frame {length:0} ms at +{elapsed:0.0} s: {scopes}");
                }
            }

            // One who stopped to fight or went down starts afresh when they run again, or the place they stood then counts as standing still now.
            foreach (NpcBody body in world.DebugNpcBodies.Where(b => b.Stance != SurvivorStance.Flee || b.Down))
            {
                runners.Remove(body.Key);
            }

            foreach (NpcBody body in world.DebugNpcBodies.Where(b => b.Zone == zone && b.Stance == SurvivorStance.Flee && !b.Dead && !b.Down))
            {
                if (!runners.TryGetValue(body.Key, out (Vector2 At, double Since) run))
                {
                    runners[body.Key] = (body.Position, elapsed);
                }
                else if (elapsed - run.Since >= 1.0)
                {
                    fled = true;
                    NpcFightCheck(body.Stance != SurvivorStance.Flee || body.Position.DistanceTo(run.At) > 3f, $"{label}: {body.Spec.Kind} {body.Key} keeps fleeing but stood still for a second at {body.Position}");
                    runners[body.Key] = (body.Position, elapsed);
                }
            }

            foreach (int key in runners.Keys.ToList())
            {
                if (world.DebugNpcBodies.FirstOrDefault(b => b.Key == key) is not { Stance: SurvivorStance.Flee })
                {
                    runners.Remove(key);
                }
            }

            if (elapsed >= second + 1)
            {
                second++;
                Dictionary<string, int> hunts = world.DebugHunts(zone);
                split |= hunts.Any(h => h.Key is not ("player" or "nobody"));
                string targets = string.Join(" ", hunts.OrderBy(h => h.Key).Select(h => $"{h.Key}={h.Value}"));
                string people = string.Join(" ", world.DebugNpcBodies.Where(b => b.Zone == zone).Select(b => $"{b.Spec.Kind}:{(b.Dead ? "dead" : b.Down ? "down" : b.Stance.ToString().ToLowerInvariant())}/{b.Health:0}"));
                string party = string.Join(" ", world.DebugParty.Where(a => a.Zone == zone).Select(a => $"party{a.Id}:{(a.Down ? "down" : "up")}/{a.Health:0}"));
                int alive = world.ZombiesInZone(zone).Count(z => z.Alive);
                GD.Print($"NPCFIGHT [{label}] t={second}s zombies={alive} targets[{targets}] people[{people} {party}] frame worst {worst:0} ms");
                if (second is 1 or 4 or 8 or 12)
                {
                    Shot($"npcfight_{label}_{second}");
                    shotLast = true;
                }
            }
        }

        frames.Sort();
        double p95 = frames.Count == 0 ? 0.0 : frames[(int)(frames.Count * 0.95)];
        GD.Print($"NPCFIGHT [{label}] frames {frames.Count} p95 {p95:0.0} ms worst {worst:0.0} ms over 60 ms: {slow}; flee seen {fled}; split seen {split}; people dead {world.Survivors.FallenCount - deadBefore}");
        NpcFightCheck(slow == 0, $"{label}: {slow} frames over 60 ms after the first 1.5 s (worst {worst:0} ms)");
        NpcFightCheck(!expectSplit || split, $"{label}: every zombie chased only the player, none went for a person");
        NpcFightCheck(!expectFlee || fled, $"{label}: nobody ran from the brutes");
    }
}
