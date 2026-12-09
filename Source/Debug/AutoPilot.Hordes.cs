namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int hordeFails;

    private void HordeCheck(bool ok, string text)
    {
        if (!ok)
        {
            hordeFails++;
            GD.Print($"HORDES FAIL {text}");
        }
    }

    /// <summary>Hordes by tier and by level of aggression. `--part=tiers` prints the profile of each tier and ten rolled specs with checks of their ranges; `--part=spec` runs real hordes on the host (out of view spawns, the split among players, waves, lure, leader, active and inactive zombies); `--part=aggro` runs a horde at aggression 0 to 3 against a player in the street, in a ground floor room, upstairs, hidden in a closet and on a roof and prints which zombies reach them (`--part=aggro --levels=0,3`); `--part=perf` runs 60 zombies of a horde and prints the step times. Prints `HORDES FAIL` lines, then `hordes: ok`, and shoots `hordes_*.png`.</summary>
    private async Task HordesTour(GameWorld world)
    {
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(14f);
        world.DebugMuteStory();
        string part = arguments.GetValueOrDefault("part", "tiers,spec,aggro,perf");
        if (part.Contains("tiers", StringComparison.Ordinal))
        {
            HordeTiers(world);
        }

        if (part.Contains("spec", StringComparison.Ordinal))
        {
            await HordeRuns(world);
        }

        if (part.Contains("aggro", StringComparison.Ordinal))
        {
            await HordeAggro(world);
        }

        if (part.Contains("perf", StringComparison.Ordinal))
        {
            await HordePerf(world);
        }

        GD.Print(hordeFails == 0 ? "hordes: ok" : $"hordes: {hordeFails} FAIL");
    }

    private void HordeTiers(GameWorld world)
    {
        _ = world;
        for (int tier = 0; tier < HordeScaling.Tiers; tier++)
        {
            HordeProfile profile = HordeScaling.For(tier, 5);
            PlayerPower power = HordePower.PlayerAt(tier);
            GD.Print($"HORDES tier {tier} ({(District)tier}): one in {profile.MeanInterval / 60f:0.0} min, none before {profile.FirstHordeSeconds / 60f:0.0} min, {profile.MinCount} to {profile.MaxCount} zombies, load band {profile.MinLoad:0.00} to {profile.MaxLoad:0.00}, player {power.Dps:0} dps armor {power.Armor:0.00}");
            double load = 0;
            for (int i = 0; i < 10; i++)
            {
                HordeSpec spec = HordeSpecs.Roll(12345, i, i * 90, profile, (District)tier, 1, false, false, DifficultyRules.Normal);
                float specLoad = HordePower.Load(spec.Kinds, 5, power, spec.ActiveShare);
                load += specLoad;
                GD.Print($"HORDES   {spec.Describe()} load {specLoad:0.00} kinds {string.Join(',', spec.Kinds.GroupBy(k => k).OrderByDescending(g => g.Count()).Take(4).Select(g => $"{g.Key}x{g.Count()}"))}");
                HordeCheck(spec.Count >= profile.MinCount && spec.Count <= profile.MaxCount, $"tier {tier} count {spec.Count} is outside {profile.MinCount} to {profile.MaxCount}");
                HordeCheck(spec.ActiveShare >= 0.25f - 0.0001f && spec.ActiveShare <= 0.75f + 0.0001f, $"tier {tier} active share {spec.ActiveShare:0.00} is outside 25 to 75 percent");
                HordeCheck(spec.Kinds.All(k => HordeSpecs.Allowed((District)tier, 5).Contains(k)), $"tier {tier} has a kind the district does not have");
                HordeCheck(tier > 0 || spec.Aggression != HordeAggression.Relentless, "the first district rolled the highest aggression");
            }

            GD.Print($"HORDES   mean load of ten {load / 10:0.00}");
        }
    }

    // Runs the horde for some seconds of game time and returns the zombies that were put down, with the distance at which each stood from the nearest player of its zone when it came.
    private List<(ZombieActor Zombie, float Distance, float Seconds)> RunHorde(GameWorld world, float seconds)
    {
        List<(ZombieActor, float, float)> arrivals = [];
        HashSet<int> known = [.. world.Zombies.Keys];
        for (float t = 0f; t < seconds; t += 0.1f)
        {
            world.DebugHordeStep(0.1f);
            foreach (ZombieActor zombie in world.Zombies.Values.Where(z => !known.Contains(z.Id)).ToList())
            {
                known.Add(zombie.Id);
                float near = world.Players.Values.Where(p => p.Zone == zombie.Zone).Select(p => Math.Abs(p.Position.X - zombie.Position.X)).DefaultIfEmpty(float.MaxValue).Min();
                arrivals.Add((zombie, near, t));
            }
        }

        return arrivals;
    }

    private async Task HordeRuns(GameWorld world)
    {
        CityMap city = world.City;
        List<ZoneInfo> streets = [.. city.Zones.Where(z => z.Kind == ZoneKind.Street && z.Width >= 2600f && z.Id != city.Manor.StreetZone).OrderBy(z => z.Id)];
        ZoneInfo street = streets[0];
        ZoneInfo other = streets[1];
        PlayerActor local = world.Local;
        foreach (ZoneInfo z in streets)
        {
            world.DebugRemoveZombies(z.Id);
        }

        // One player: out of view spawns, active and inactive zombies, waves, arrival.
        world.DebugTeleport(street.Id, new Vector2(street.Width / 2f, CityMap.LaneY));
        await Wait(0.5);
        HordeSpec spec = world.DebugRollHorde() with { Waves = 3, WaveGap = 12f, Arrival = HordeArrival.Both, Lure = false, HasLeader = false };
        world.StartHorde(spec);
        List<(ZombieActor Zombie, float Distance, float Seconds)> arrived = RunHorde(world, 60f);
        GD.Print($"HORDES spec {spec.Describe()}");
        GD.Print($"HORDES single player: {arrived.Count} of {spec.Count} came, {arrived.Count(a => a.Zombie.Horde)} active (rolled {spec.Active}), {arrived.Count(a => !a.Zombie.Horde)} roam, first at {arrived.Min(a => a.Seconds):0.0} s, last at {arrived.Max(a => a.Seconds):0.0} s");
        HordeCheck(arrived.Count >= spec.Count - 2, $"only {arrived.Count} of {spec.Count} zombies were put down");
        HordeCheck(arrived.All(a => a.Distance >= HordeSpawn.OutOfView - 1f), $"a zombie was put down in view ({arrived.Min(a => a.Distance):0} px from the player)");
        HordeCheck(Math.Abs(arrived.Count(a => a.Zombie.Horde) - spec.Active) <= 2, $"{arrived.Count(a => a.Zombie.Horde)} active, rolled {spec.Active}");
        HordeCheck(world.HordeAlive <= spec.Active, $"{world.HordeAlive} counted as horde, more than the {spec.Active} active");
        HordeCheck(arrived.Any(a => a.Zombie.Position.X < street.Width / 2f) && arrived.Any(a => a.Zombie.Position.X > street.Width / 2f) || spec.Count < 4, "a horde from both sides came from one side only");
        float[] waveStarts = [.. Enumerable.Range(0, 3).Select(w => arrived.Where(a => a.Seconds >= (w * 12f) - 0.5f && a.Seconds < ((w + 1) * 12f) - 0.5f).Select(a => a.Seconds).DefaultIfEmpty(-1f).Min())];
        GD.Print($"HORDES waves start at {string.Join(", ", waveStarts.Select(w => $"{w:0.0} s"))}");
        HordeCheck(arrived.Max(a => a.Seconds) >= 22f, "three waves 12 s apart did not take 22 s or more");
        HordeCheck(arrived.Where(a => a.Zombie.Horde).All(a => a.Zombie.Aggression == spec.Aggression), "an active zombie does not carry the aggression of its horde");
        HordeCheck(arrived.Where(a => !a.Zombie.Horde).All(a => !a.Zombie.Aggro), "an inactive zombie hunts");
        await Wait(0.5);
        Shot("hordes_street_spawn");

        // Two players in two streets: the count is split between them.
        foreach (ZoneInfo z in streets)
        {
            world.DebugRemoveZombies(z.Id);
        }

        world.DebugTeleport(street.Id, new Vector2(street.Width / 2f, CityMap.LaneY));
        PlayerActor friend = world.DebugAddRemotePlayer(101, "Friend", new SurvivorLook(), other.Id, new Vector2(other.Width / 2f, CityMap.LaneY));
        HordeSpec twin = spec with { Kinds = [.. Enumerable.Repeat(ZombieKind.Walker, 20)], Active = 10, Waves = 1, Arrival = HordeArrival.Scattered };
        world.StartHorde(twin);
        arrived = RunHorde(world, 20f);
        int here = arrived.Count(a => a.Zombie.Zone == street.Id);
        int there = arrived.Count(a => a.Zombie.Zone == other.Id);
        GD.Print($"HORDES two players in two streets: {here} and {there} zombies");
        HordeCheck(here >= 8 && there >= 8 && here + there >= 18, $"the horde was not split between the two streets ({here} and {there})");
        HordeCheck(arrived.All(a => a.Distance >= HordeSpawn.OutOfView - 1f), "a zombie of a split horde was put down in view");
        world.DebugRemovePlayer(friend.PeerId);
        foreach (ZoneInfo z in streets)
        {
            world.DebugRemoveZombies(z.Id);
        }

        // A player indoors: the horde gathers on the street of the building.
        BuildingInfo? house = city.Buildings.FirstOrDefault(b => !b.IsManor && b.Rooms.Count > 0 && b.Street == street.Id && !world.IsPlaceBuilding(b.Id));
        if (house != null)
        {
            world.DebugTeleport(house.Rooms[0], city.Zones[house.Rooms[0]].Floor.GetCenter());
            await Wait(0.3);
            world.StartHorde(twin);
            arrived = RunHorde(world, 20f);
            GD.Print($"HORDES player indoors: {arrived.Count(a => a.Zombie.Zone == street.Id)} of {arrived.Count} came to the street of the building");
            HordeCheck(arrived.Count > 0 && arrived.All(a => a.Zombie.Zone == street.Id || city.Zones[a.Zombie.Zone].BuildingId == house.Id), "a horde called on a player indoors did not gather on the street of the building");
            foreach (ZoneInfo z in streets)
            {
                world.DebugRemoveZombies(z.Id);
            }
        }

        // A lured horde walks to the noise before it hunts; its leader breaks it up when it dies.
        world.DebugTeleport(street.Id, new Vector2(street.Width / 2f, CityMap.LaneY));
        HordeSpec lured = twin with { Lure = true, LureSeconds = 25f, HasLeader = true, Kinds = [ZombieKind.Brute, .. Enumerable.Repeat(ZombieKind.Walker, 19)] };
        world.StartHorde(lured);
        RunHorde(world, 10f);
        List<ZombieActor> members = [.. world.Zombies.Values.Where(z => z.Alive)];
        GD.Print($"HORDES lured: {members.Count(z => z.Lured)} of {members.Count} walk to the noise at {world.DebugHordeLure?.X:0}, {members.Count(z => z.Aggro)} hunt at 10 s");
        HordeCheck(world.DebugHordeLure != null, "a lured horde has no noise to go to");
        HordeCheck(members.Count(z => z.Lured) >= members.Count / 2, "a lured horde does not walk to its noise");
        HordeCheck(members.All(z => !z.Aggro), "a lured horde hunts before the lure is over");
        RunHorde(world, 20f);
        members = [.. world.Zombies.Values.Where(z => z.Alive)];
        HordeCheck(members.Where(z => z.Horde).All(z => z.Aggro), "the active zombies of a lured horde do not hunt after the lure");
        ZombieActor? leader = members.FirstOrDefault(z => z.HordeLeader);
        HordeCheck(leader != null, "the horde has no leader");
        if (leader != null)
        {
            int activeBefore = world.HordeAlive;
            world.DebugKillZombie(leader);
            GD.Print($"HORDES leader killed: {activeBefore} active before, {world.HordeAlive} after");
            HordeCheck(world.HordeAlive == 0, "the horde did not break up when its leader died");
            HordeCheck(world.Zombies.Values.Where(z => z.Alive).All(z => !z.Aggro), "a zombie of a broken horde still hunts");
        }

        foreach (ZoneInfo z in streets)
        {
            world.DebugRemoveZombies(z.Id);
        }

        world.DebugHeal();
        _ = local;
    }

    private async Task HordeAggro(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo? tall = null;
        PlacedProp? closet = null;
        foreach (BuildingInfo b in city.Buildings.Where(b => !b.IsManor && b.Floors >= 2 && b.Rooms.Count >= 2 && b.HasRoof && !world.IsPlaceBuilding(b.Id)).OrderBy(b => b.Id))
        {
            ZoneInfo street = city.Zones[b.Street];
            ZoneInfo ground = city.Zones[b.Rooms[0]];
            PlacedProp? hide = ground.Props.FirstOrDefault(p => Shelters.CanHideIn(ground, p));
            if (street.Kind == ZoneKind.Street && street.Width >= 2600f && b.DoorX > 900f && b.DoorX < street.Width - 900f && ground.Level == 0 && city.Zones[b.Rooms[^1]].Level >= 1 && hide != null && city.Zones.Count(z => z.IsRoom && z.BuildingId == b.Id) >= 2)
            {
                tall = b;
                closet = hide;
                break;
            }
        }

        HordeCheck(tall != null, "no building with a ground floor closet, an upper floor and a roof on a long street");
        if (tall == null || closet == null)
        {
            return;
        }

        ZoneInfo front = city.Zones[tall.Street];
        ZoneInfo groundRoom = city.Zones[tall.Rooms[0]];
        ZoneInfo upperRoom = city.Zones[tall.Rooms.First(r => city.Zones[r].Level >= 1)];
        ZoneInfo roof = city.Zones[tall.Roof];
        foreach (int id in tall.Rooms.Append(tall.Roof))
        {
            foreach (GateInfo gate in city.Zones[id].Gates.Where(g => g.HasDoor))
            {
                world.DebugOpenDoor(gate.DoorId);
            }

            foreach (Doorway doorway in city.Zones[id].Doorways)
            {
                world.DebugOpenDoor(doorway.DoorId);
            }
        }

        foreach (GateInfo gate in front.Gates.Where(g => g.HasDoor && g.Id == tall.FrontGate))
        {
            world.DebugOpenDoor(gate.DoorId);
        }

        HashSet<int> inside = [.. tall.Rooms, tall.Roof];
        GD.Print($"HORDES aggro building {tall.Id} {tall.Type} on street {front.Id} at x {tall.DoorX:0}: floors {tall.Floors}, roof {tall.RoofAccess}, ground {groundRoom.Id}, upper {upperRoom.Id}, roof {roof.Id}, closet {closet.Def.Name}");
        string[] spots = ["street", "ground", "upper", "hidden", "roof"];
        int[] levels = [.. arguments.GetValueOrDefault("levels", "0,1,2,3").Split(',').Select(int.Parse)];
        PlayerActor player = world.Local;
        foreach (int level in levels)
        {
            HordeAggression aggression = (HordeAggression)level;
            foreach (string spot in spots)
            {
                foreach (int id in inside.Append(front.Id))
                {
                    world.DebugRemoveZombies(id);
                }

                player.SetHidden(false);
                (int zone, Vector2 at) = spot switch
                {
                    "street" => (front.Id, new Vector2(tall.DoorX + 40f, CityMap.LaneY)),
                    "ground" => (groundRoom.Id, groundRoom.Floor.GetCenter()),
                    "upper" => (upperRoom.Id, upperRoom.Floor.GetCenter()),
                    "hidden" => (groundRoom.Id, closet.UsePoint),
                    _ => (roof.Id, roof.Floor.GetCenter()),
                };
                world.DebugTeleport(zone, at);
                await Wait(0.2);
                world.DebugHeal();
                if (spot == "hidden")
                {
                    player.SetHidden(true);
                }

                world.DebugDropNpcs(front.Id);
                world.DebugHordeAt(10, aggression);
                int zombiesSeen = 0;
                int reachedZone = 0;
                int groundIn = 0;
                int upperIn = 0;
                int roofIn = 0;
                bool revealed = false;
                System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                double worstStep = 0;
                for (float t = 0f; t < 70f; t += 0.1f)
                {
                    long before = watch.ElapsedTicks;
                    world.DebugHordeStep(0.1f);
                    worstStep = Math.Max(worstStep, (watch.ElapsedTicks - before) * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
                    if (((int)(t * 10f)) % 10 == 0)
                    {
                        world.DebugHeal();
                    }

                    int ground = world.Zombies.Values.Count(z => z.Alive && z.Zone == groundRoom.Id);
                    int upper = world.Zombies.Values.Count(z => z.Alive && city.Zones[z.Zone] is { IsRoom: true } r && r.BuildingId == tall.Id && r.Level >= 1);
                    int onRoof = world.Zombies.Values.Count(z => z.Alive && z.Zone == roof.Id);
                    groundIn = Math.Max(groundIn, ground);
                    upperIn = Math.Max(upperIn, upper);
                    roofIn = Math.Max(roofIn, onRoof);
                    reachedZone = Math.Max(reachedZone, world.Zombies.Values.Count(z => z.Alive && z.Zone == zone));
                    revealed |= spot == "hidden" && !player.IsHiding;
                    zombiesSeen = world.Zombies.Count;
                    if (reachedZone >= 3 && (spot != "hidden" || revealed))
                    {
                        break;
                    }
                }

                bool inBuilding = groundIn + upperIn + roofIn > 0;
                GD.Print($"HORDES aggro {aggression} ({level}) player {spot}: zombies {zombiesSeen}, reached the player's zone {reachedZone}, in the building ground {groundIn} upper {upperIn} roof {roofIn}, revealed {revealed}, worst step {worstStep:0.0} ms");
                bool expectReach = spot switch
                {
                    "street" => true,
                    "ground" => level >= 1,
                    "upper" => level >= 2,
                    "hidden" => level >= 2,
                    _ => level >= 3,
                };
                if (spot == "street")
                {
                    HordeCheck(reachedZone > 0, $"aggression {level}: no zombie reached a player on the street");
                }
                else if (expectReach)
                {
                    HordeCheck(spot == "roof" ? roofIn > 0 : reachedZone > 0, $"aggression {level}: no zombie reached a player {spot}");
                    if (spot == "hidden")
                    {
                        HordeCheck(revealed, $"aggression {level}: a hidden player was not found");
                    }
                }
                else
                {
                    HordeCheck(!inBuilding, $"aggression {level}: zombies went into the building for a player {spot} without having spotted them (ground {groundIn}, upper {upperIn}, roof {roofIn})");
                    HordeCheck(spot != "hidden" || player.IsHiding, $"aggression {level}: a hidden player was found");
                }

                if (level == 1 && spot == "ground")
                {
                    HordeCheck(upperIn == 0 && roofIn == 0, "aggression 1: zombies went up the stairs after a player on the ground floor");
                }

                if (level == 3 && spot == "roof")
                {
                    Shot("hordes_roof");
                }

                if (level == 2 && spot == "hidden")
                {
                    Shot("hordes_hidden_found");
                }
            }
        }

        // Zombies that have already spotted the player and chase them follow them in and up, whatever the level.
        foreach (int level in levels.Where(l => l <= 1))
        {
            foreach (int id in inside.Append(front.Id))
            {
                world.DebugRemoveZombies(id);
            }

            player.SetHidden(false);
            world.DebugTeleport(front.Id, new Vector2(tall.DoorX + 40f, CityMap.LaneY));
            await Wait(0.2);
            world.DebugHeal();
            world.DebugDropNpcs(front.Id);
            world.DebugHordeAt(8, (HordeAggression)level);
            float waited = 0f;
            while (waited < 60f && !world.Zombies.Values.Any(z => z.Zone == front.Id && z.State == ZombieState.Chase && Math.Abs(z.Position.X - player.Position.X) < 200f))
            {
                world.DebugHordeStep(0.1f);
                waited += 0.1f;
            }

            world.DebugTeleport(upperRoom.Id, upperRoom.Floor.GetCenter());
            int followed = 0;
            for (float t = 0f; t < 40f && followed < 3; t += 0.1f)
            {
                world.DebugHordeStep(0.1f);
                followed = Math.Max(followed, world.Zombies.Values.Count(z => z.Alive && city.Zones[z.Zone] is { IsRoom: true } r && r.BuildingId == tall.Id));
                if (((int)(t * 10f)) % 10 == 0)
                {
                    world.DebugHeal();
                }
            }

            GD.Print($"HORDES aggro {(HordeAggression)level} ({level}) chased in: {followed} zombies followed the player they were chasing into the building, waited {waited:0.0} s");
            if (followed == 0)
            {
                GD.Print($"HORDES   hunts in the street: {string.Join(", ", world.DebugHunts(front.Id).Select(h => $"{h.Key} {h.Value}"))}");
            }

            HordeCheck(followed > 0, $"aggression {level}: zombies chasing a player did not follow them in");
        }

        player.SetHidden(false);
        foreach (int id in inside.Append(front.Id))
        {
            world.DebugRemoveZombies(id);
        }

        world.DebugTeleport(front.Id, new Vector2(tall.DoorX, CityMap.LaneY));
    }

    private async Task HordePerf(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo street = city.Zones.First(z => z.Kind == ZoneKind.Street && z.Width >= 2600f && z.Id != city.Manor.StreetZone);
        world.DebugRemoveZombies(street.Id);
        world.DebugTeleport(street.Id, new Vector2(street.Width / 2f, CityMap.LaneY));
        await Wait(0.5);
        HordeSpec big = world.DebugRollHorde() with { Kinds = [.. Enumerable.Repeat(ZombieKind.Walker, 60)], Active = 45, Waves = 1, Aggression = HordeAggression.Relentless, Lure = false, HasLeader = false, Arrival = HordeArrival.Both, Cohesion = HordeCohesion.Tight };
        world.StartHorde(big);
        double worst = 0;
        double total = 0;
        int steps = 0;
        for (float t = 0f; t < 40f; t += 0.1f)
        {
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            world.DebugHordeStep(0.1f);
            double ms = System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            worst = Math.Max(worst, ms);
            total += ms;
            steps++;
            if (steps % 10 == 0)
            {
                world.DebugHeal();
            }
        }

        GD.Print($"HORDES perf: {world.Zombies.Count} zombies, step mean {total / steps:0.00} ms, worst {worst:0.0} ms");
        HordeCheck(worst < 40.0, $"a step of the horde took {worst:0.0} ms");
        await Wait(1.0);
        Shot("hordes_crowd");
        world.DebugRemoveZombies(street.Id);
    }
}
