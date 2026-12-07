namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Visits every planned district: its street, its access zone, each gate pair, the rubble, the sewer boat and the hidden catacomb entrance, with a screenshot of each.</summary>
    private async Task Districts(GameWorld world)
    {
        CityMap city = world.City;
        world.Hud.Visible = arguments.ContainsKey("hud");
        GD.Print($"districts: {string.Join(", ", city.Districts.Select(d => $"{d.Name}={d.Access}[streets {string.Join("/", d.Streets)} access {string.Join("/", d.AccessZones)}]"))}");
        GD.Print($"rubble heaps: {string.Join(", ", city.Rubble.Select(r => $"#{r.Id}@{r.X}"))}");

        GateInfo subway = city.Gates[city.Info(District.Downtown)!.Entrances[0]];
        await Visit(world, subway.ZoneId, subway.Position - 110, "subway_entrance");
        await AtGate(world, subway, "subway_entrance_prompt");
        GateInfo down = city.Other(subway);
        await Visit(world, down.ZoneId, down.Position - 120, "subway_arrival");
        ZoneInfo tunnel = city.Zones[down.ZoneId];
        foreach (GateInfo station in tunnel.Gates.Where(g => g.Kind == GateKind.StationStairs))
        {
            await Visit(world, tunnel.Id, station.Position - 90, $"subway_station_{(int)station.Position}");
            await AtGate(world, station, "subway_station_prompt");
        }

        GateInfo firstStation = tunnel.Gates.First(g => g.Kind == GateKind.StationStairs);
        GateInfo up = city.Other(firstStation);
        await Visit(world, up.ZoneId, up.Position, "downtown_station");
        ZoneInfo downtown = city.Zones[up.ZoneId];
        await Visit(world, downtown.Id, 1500, "downtown_jam", CityMap.FloorTop + 14);
        await Visit(world, downtown.Id, 1500, "downtown_jam_road", CityMap.LaneY);
        GateInfo rubbleEdge = city.Info(District.Medical)!.Entrances[0] is int rubbleId ? city.Gates[rubbleId] : subway;
        await Visit(world, downtown.Id, rubbleEdge.Position - 100, "downtown_rubble_edge", CityMap.FloorTop + 14);
        await AtGate(world, rubbleEdge, "downtown_rubble_edge_prompt");

        GateInfo medicalGate = city.Other(rubbleEdge);
        ZoneInfo medical = city.Zones[medicalGate.ZoneId];
        await Visit(world, medical.Id, medicalGate.Position, "medical_arrival");
        RubbleSite heap = city.Rubble.OrderByDescending(r => r.X).First();
        await Visit(world, medical.Id, heap.X + 100, "medical_heap", CityMap.LaneY);
        world.DebugTeleport(medical.Id, new Vector2(heap.X + (heap.Block.Size.X / 2f) + 20, CityMap.LaneY));
        await Wait(0.5);
        GD.Print($"rubble without a demolitions specialist: prompt='{world.PromptText}' blocked={!world.RubbleCleared(heap.Id)}");
        Shot("medical_heap_prompt");
        await Tap(GameInput.Interact);
        GD.Print($"after E without a specialist cleared={world.RubbleCleared(heap.Id)}");
        GrantSpecialist(world, Specialist.Demolitions);
        await Wait(0.4);
        GD.Print($"with a demolitions specialist: prompt='{world.PromptText}'");
        Shot("medical_heap_ready");
        await Tap(GameInput.Interact);
        await Wait(0.4);
        GD.Print($"after E cleared={world.RubbleCleared(heap.Id)} standable={medical.CanStand(new Vector2(heap.X, CityMap.LaneY))}");
        Shot("medical_heap_cleared");
        foreach (RubbleSite other in city.Rubble.Where(r => r.Id != heap.Id).OrderByDescending(r => r.X))
        {
            await Visit(world, medical.Id, other.X + 100, $"medical_heap_{other.Id}", CityMap.LaneY);
        }

        GateInfo medicalManhole = city.Gates[city.Info(District.Military)!.Entrances[0]];
        await Visit(world, medical.Id, medicalManhole.Position + 60, "medical_manhole");
        await AtGate(world, medicalManhole, "medical_manhole_prompt");

        GateInfo sewerAIn = city.Other(medicalManhole);
        ZoneInfo sewerA = city.Zones[sewerAIn.ZoneId];
        await Visit(world, sewerA.Id, sewerAIn.Position + 40, "sewer_arrival");
        StreetProp? nest = sewerA.StreetProps.FirstOrDefault(p => p.Id == "sewer_nest");
        if (nest != null)
        {
            await Visit(world, sewerA.Id, nest.Position.X - 60, "sewer_nest");
        }

        GateInfo sewerAOut = sewerA.Gates.First(g => g.Side == GateSide.North);
        await Visit(world, sewerA.Id, sewerAOut.Position - 100, "sewer_exit");
        await AtGate(world, sewerAOut, "sewer_exit_prompt");

        GateInfo militaryGate = city.Other(sewerAOut);
        ZoneInfo military = city.Zones[militaryGate.ZoneId];
        await Visit(world, military.Id, militaryGate.Position, "military_arrival");
        await Visit(world, military.Id, 1600, "military_street");
        GateInfo militaryManhole = city.Gates[city.Info(District.Industrial)!.Entrances[0]];
        await Visit(world, military.Id, militaryManhole.Position, "military_manhole");

        ZoneInfo sewerB = city.Zones[city.Other(militaryManhole).ZoneId];
        await Visit(world, sewerB.Id, 900, "sewer_b_middle");
        GateInfo industrialGate = city.Other(sewerB.Gates.First(g => g.Side == GateSide.North));
        ZoneInfo industrial = city.Zones[industrialGate.ZoneId];
        await Visit(world, industrial.Id, industrialGate.Position, "industrial_arrival");
        await Visit(world, industrial.Id, 1600, "industrial_street");
        GateInfo large = city.Gates[city.Info(District.Waterfront)!.Entrances[0]];
        await Visit(world, industrial.Id, large.Position - 60, "industrial_hatch");
        await AtGate(world, large, "industrial_hatch_blocked");
        GD.Print($"large sewer without a boatyard: blocker='{world.AccessBlocker(large)}' prompt='{world.PromptText}'");
        await Tap(GameInput.Interact);
        GD.Print($"after E without a boat still in zone {world.Local.Zone} (street {industrial.Id})");
        world.Campaign.AddProject(BaseProjects.Boatyard);
        await Wait(0.4);
        GD.Print($"large sewer with a boatyard: blocker='{world.AccessBlocker(large)}' prompt='{world.PromptText}' has={world.Campaign.HasProject(BaseProjects.Boatyard)}");
        Shot("industrial_hatch_ready");

        GateInfo largeIn = city.Other(large);
        ZoneInfo largeSewer = city.Zones[largeIn.ZoneId];
        await Visit(world, largeSewer.Id, largeIn.Position + 40, "large_arrival");
        await Visit(world, largeSewer.Id, largeSewer.Width / 2f, "large_middle");
        GateInfo largeOut = largeSewer.Gates.First(g => g.Side == GateSide.North);
        await Visit(world, largeSewer.Id, largeOut.Position - 100, "large_exit");

        GateInfo waterfrontGate = city.Other(largeOut);
        ZoneInfo waterfront = city.Zones[waterfrontGate.ZoneId];
        await Visit(world, waterfront.Id, waterfrontGate.Position, "waterfront_arrival");
        await Visit(world, waterfront.Id, 1500, "waterfront_street");
        GateInfo catacomb = city.Gates[city.Info(District.OldTown)!.Entrances[0]];
        await Visit(world, waterfront.Id, catacomb.Position - 90, "catacomb_hidden");
        await AtGate(world, catacomb, "catacomb_hidden_prompt");
        GD.Print($"catacomb without a scout: hidden={world.GateHidden(catacomb)} blocker='{world.AccessBlocker(catacomb)}' prompt='{world.PromptText}'");
        GrantSpecialist(world, Specialist.Scout);
        await Wait(0.5);
        GD.Print($"catacomb with a scout: hidden={world.GateHidden(catacomb)} blocker='{world.AccessBlocker(catacomb)}' prompt='{world.PromptText}'");
        Shot("catacomb_found");

        GateInfo catIn = city.Other(catacomb);
        ZoneInfo catacombs = city.Zones[catIn.ZoneId];
        await Visit(world, catacombs.Id, catIn.Position + 40, "catacomb_arrival");
        await Visit(world, catacombs.Id, catacombs.Width / 2f, "catacomb_middle");
        GateInfo catOut = catacombs.Gates.First(g => g.Side == GateSide.North);
        await Visit(world, catacombs.Id, catOut.Position - 100, "catacomb_exit");
        GateInfo oldTownGate = city.Other(catOut);
        ZoneInfo oldTown = city.Zones[oldTownGate.ZoneId];
        await Visit(world, oldTown.Id, oldTownGate.Position, "oldtown_arrival");
        await Visit(world, oldTown.Id, 1600, "oldtown_street");

        foreach (District district in new[] { District.Downtown, District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown })
        {
            ZoneInfo street = city.Zones[city.Info(district)!.Streets[0]];
            GD.Print($"{district}: {city.Buildings.Count(b => b.Street == street.Id)} buildings: {string.Join(", ", city.Buildings.Where(b => b.Street == street.Id).Select(b => $"{b.Type}:{b.Name}"))}");
        }
    }

    private void GrantSpecialist(GameWorld world, Specialist specialist)
    {
        SurvivorEncounter? encounter = world.SpecialistEncounters.FirstOrDefault(e => e.Specialist == specialist);
        if (encounter != null)
        {
            world.Survivors.Add(encounter);
        }

        GD.Print($"granted {specialist}: has={world.HasSpecialist(specialist)}");
    }

    private async Task Visit(GameWorld world, int zone, float x, string shot, float? y = null)
    {
        ZoneInfo info = world.City.Zones[zone];
        float px = Math.Clamp(x, info.Floor.Position.X + 20, info.Floor.End.X - 20);
        float py = y ?? Math.Clamp(CityMap.LaneY, info.Floor.Position.Y + 10, info.Floor.End.Y - 10);
        world.DebugTeleport(zone, new Vector2(px, py));
        await Wait(1.0);
        Shot(shot);
    }

    private async Task AtGate(GameWorld world, GateInfo gate, string shot)
    {
        ZoneInfo zone = world.City.Zones[gate.ZoneId];
        world.DebugTeleport(zone.Id, zone.Standing(gate) + (gate.Side.Inward * 8f));
        await Wait(0.6);
        GD.Print($"gate {gate.Id} {gate.Kind} {gate.Side} in {zone.Name} at {gate.Position}: prompt='{world.PromptText}'");
        Shot(shot);
    }
}
