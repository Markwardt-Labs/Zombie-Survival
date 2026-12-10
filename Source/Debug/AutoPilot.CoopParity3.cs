namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    // The seconds into the third part at which both peers (or the late joiner) start to look.
    private static readonly double verifyFrom = 80.0;

    private static readonly (EncounterKind Kind, string Step)[] parityEncounters =
    [
        (EncounterKind.TriageTent, "b"),
        (EncounterKind.RopeBasket, "send"),
        (EncounterKind.VendingMachine, "a"),
        (EncounterKind.StalledCar, "b"),
        (EncounterKind.PigeonLoft, "a"),
        (EncounterKind.RainCatcher, "a"),
        (EncounterKind.PedalCharger, "pedal"),
        (EncounterKind.FerryDock, "pay"),
        (EncounterKind.DisinfectionArch, "wash"),
        (EncounterKind.PostalCart, "a"),
    ];

    /// <summary>The third part of the two peer parity run (`--only=third` runs it alone): the states of rounds 16 and 17 are made, then both peers stand at each and print a `PARITY18 D stop | digest` line of what they draw, to set side by side, with `PARITY18 FAIL` for what a peer should see of the other and does not. With `--late` the host makes the states alone and the client, started later, only looks (late join).</summary>
    private async Task CoopParity3(GameWorld world, string role, bool host, bool late)
    {
        CityMap city = world.City;
        int me = host ? 0 : 1;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        world.Lighting.Cycle.Set(12f);
        world.Hud.Visible = false;
        world.DebugFreezeWeather(true);

        // Places both peers work out the same way from the shared city.
        List<ZoneInfo> streets = [.. city.Zones.Where(z => z.Kind == ZoneKind.Street && z.Width > 5000f).OrderByDescending(z => z.Width).ThenBy(z => z.Id).Take(3)];
        ZoneInfo sceneStreet = streets[2];
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        ZoneInfo baseRoom = city.Zones[manor.Rooms[0]];
        ZoneInfo searchRoom = city.Zones.First(z => z.IsRoom && z.BuildingId >= 0 && !city.Buildings[z.BuildingId].IsManor && world.Places.All(p => p.Zone != z.Id) && z.Containers.Count >= 4);
        int placeRoom = world.Places.First(p => city.Zones[p.Zone].IsRoom).Zone;
        GateInfo back = city.Gates.First(g => g.Kind == GateKind.BackDoor && g.HasDoor && city.Zones[g.ZoneId].Kind == ZoneKind.Street);
        GateInfo gate = city.Gates.First(g => g.Kind == GateKind.ManorGate && g.ZoneId == city.Manor.YardZone);
        ForageSite plant = world.ForageSites.Where(s => s.Kind == ForageKind.Plant).OrderBy(s => s.Id).First();
        ForageSite poseSite = world.ForageSites.First(s => s.Kind == ForageKind.Plant && s.Zone == plant.Zone && s.Id != plant.Id);
        ForageSite barrel = world.ForageSites.Where(s => s.Kind == ForageKind.Barrel).OrderBy(s => s.Id).First();
        // A street without staged encounters: a campfire there would move where a late joiner's debug staging lands.
        ZoneInfo fireStreet = city.Zones.Where(z => z.Kind == ZoneKind.Street && z.Width > 3000f && !streets.Contains(z)).OrderByDescending(z => z.Width).ThenBy(z => z.Id).First();
        // The first clear stretch past the middle, so no parked car stands in front of the flames.
        float clear = Enumerable.Range(0, 60).Select(i => (fireStreet.Width * 0.5f) + (i * 40f)).First(x => fireStreet.StreetProps.All(p => Math.Abs(p.Position.X - x) > 90f));
        Vector2 fire = new(clear, CityMap.LaneY + 20f);

        netFinished = false;
        _ = NetHealLoop(world);

        // The ten vignettes of the seventeenth round, staged alike on every machine (a late joiner stages them when it arrives).
        List<(EncounterKind Kind, string Step, EncounterPlan Plan)> staged = [];
        void Stage()
        {
            CityMap untouched = CityMap.Generate(world.Seed);
            foreach (ZoneInfo street in streets.Take(2))
            {
                // A city generated again must lay its streets out as the one in play did, or two machines would not agree.
                string Layout(ZoneInfo z)
                    => GameWorld.DebugHash([.. z.StreetProps.Select(p => $"{p.Id}@{p.Position}"), .. z.Containers.Select(c => $"{c.UsePoint}"), .. z.Gates.Select(g => $"{g.Kind}{g.Position:0}")]);
                CoopCheck(role, Layout(untouched.Zones[street.Id]) == Layout(city.Zones[street.Id]), $"street {street.Id} generated again is the same: {Layout(untouched.Zones[street.Id])} {Layout(city.Zones[street.Id])}");
            }

            for (int i = 0; i < parityEncounters.Length; i++)
            {
                EncounterPlan? plan = world.DebugStageEncounter(parityEncounters[i].Kind, streets[i / 5].Id, 700f + ((i % 5) * 900f), 40 + i, untouched);
                if (plan == null)
                {
                    GD.Print($"PARITY18 FAIL {role} no place for {parityEncounters[i].Kind}");
                    continue;
                }

                staged.Add((parityEncounters[i].Kind, parityEncounters[i].Step, plan));
            }

            foreach (ZoneInfo street in streets.Take(2))
            {
                GD.Print($"PARITY18 S {role} street {street.Id}: {string.Join(' ', world.StreetEncounters.InZone(street.Id).OrderBy(p => p.Index).Select(p => $"{p.Index}:{p.Kind}@{p.Anchor.X:0}"))}");
            }
        }

        double at = 0.0;
        async Task Stop(string name, int zone, Vector2 spot, double seconds, Func<Task>? act, Func<string>? digest, bool shot = true)
        {
            await CoopAt(at);
            world.DebugTeleport(zone, spot + new Vector2(me * 22f, me * 4f));
            await Wait(0.9);
            if (act != null)
            {
                await act();
            }

            if (digest != null)
            {
                GD.Print($"PARITY18 D {name} | {digest()}");
            }

            if (shot)
            {
                Shot($"p18_{role}_{name}");
            }

            at += seconds;
        }

        string EncounterDigest(EncounterPlan plan)
        {
            string prefix = $"Enc{plan.Index}";
            List<Node> nodes = [.. world.EntityParent(plan.Zone).GetChildren().Where(n => n.Name.ToString().StartsWith(prefix, StringComparison.Ordinal) && !char.IsDigit(n.Name.ToString()[prefix.Length]))];
            int art = nodes.Where(n => n is not EncounterFigureNode).Select(n => GameWorld.DebugArtHash(n)).Order().Aggregate(0, (sum, h) => unchecked((sum * 31) + h));
            string flags = string.Join(',', world.StreetEncounters.State(plan).Keys().Select(k => k[(k.LastIndexOf(':') + 1)..]).Order(StringComparer.Ordinal));
            return $"at={plan.Anchor.X:0} flags=[{flags}] pieces={nodes.Count(n => n is not EncounterFigureNode)} people={nodes.Count(n => n is EncounterFigureNode)} art={art}";
        }

        async Task EncounterPass(string tag, double each)
        {
            foreach ((EncounterKind kind, string _, EncounterPlan plan) in staged)
            {
                await Stop($"{tag}_{kind}", plan.Zone, new Vector2(plan.Anchor.X - 40f, CityMap.LaneY + 8f), each, null, () => EncounterDigest(plan));
            }
        }

        string RoomDigest(int zone)
        {
            ZoneView view = world.EnsureView(zone);
            return $"litter={view.LitterCount} opened={view.ContainerStateCount} lamps={view.RoomLampNodes.Count} fixtures=[{string.Join(',', view.RoomFixtures.Select(f => f.Kind))}] stations={view.StationCount}";
        }

        string SceneDigest()
            => $"scenes=[{string.Join(',', world.EnsureView(sceneStreet.Id).Scenes.Select(s => s.Kind.ToString()).Distinct().Order(StringComparer.Ordinal))}]";

        string SiteDigest()
            => $"sites=[{string.Join(',', world.EventSites.OrderBy(s => s.Id).Select(s => $"{s.Id}:{s.Prop}@{s.Zone}{(s.Opened ? " open" : string.Empty)}"))}]";

        // Arms count only on the door asked about and only where they are drawn: an open door has none.
        int Reaching(DoorState door)
            => GetTree().Root.FindChildren("*", "Node2D", true, false).Count(n => n is BarricadeArms { ReachingNow: true } arms && arms.Door == door && !door.Open && arms.IsVisibleInTree());

        string DoorDigest()
        {
            DoorState door = world.Door(back.DoorId);
            BarricadeArms? arms = FindArms(world.EntityParent(back.ZoneId), door);
            return $"barricade={door.Barricade} health={door.Health:0} open={door.Open} stage={arms?.StageNow ?? -1}";
        }

        async Task Events()
        {
            foreach (WorldEventKind kind in new[] { WorldEventKind.ConvoyPass, WorldEventKind.SignalFlare, WorldEventKind.BlockSurge, WorldEventKind.ShopRaid })
            {
                world.ForceEvent(kind);
                await Wait(0.3);
            }

            await Wait(0.5);
            world.DebugClearZone(sceneStreet.Id);
        }

        Vector2 sceneSpot = new(sceneStreet.Width / 2f, CityMap.LaneY + 6f);

        if (!late || host)
        {
            await CoopAt(2.0);
            if (host)
            {
                world.DebugMuteStory();
                world.DebugCampaign(c =>
                {
                    c.SetBase(manor.Id);
                    c.AddProject(BaseProjects.VehicleBay);
                    c.AddProject(BaseProjects.Workbench);
                    c.AddProject(BaseProjects.RadioRoom);
                });
                world.DebugRecruit(4);
                world.DebugRecruitSpecialists();
            }

            await CoopAt(5.0);
            if (host)
            {
                world.DebugClearZone(searchRoom.Id);
                world.DebugTeleport(searchRoom.Id, searchRoom.Floor.GetCenter());
                await Wait(0.6);
                world.DebugRequestSearch(searchRoom.Id, searchRoom.Containers[0].Id);
                world.DebugRequestSearch(searchRoom.Id, searchRoom.Containers[1].Id);
            }
            else
            {
                world.DebugTeleport(searchRoom.Id, searchRoom.Floor.GetCenter() + new Vector2(20f, 4f));
            }

            await CoopAt(7.0);
            if (!host || late)
            {
                // The host takes a search only from a player it knows to be in the room.
                await Wait(0.5);
                world.DebugRequestSearch(searchRoom.Id, searchRoom.Containers[2].Id);
            }

            Stage();
            if (!late)
            {
                at = 8.0;
                await EncounterPass("before", 1.2);
            }

            // The steps: the host takes the first five and the client the rest (alone, the host takes all).
            await CoopAt(22.0);
            for (int i = 0; i < staged.Count; i++)
            {
                bool mine = late ? host : (i < 5) == host;
                if (mine)
                {
                    world.DebugTeleport(staged[i].Plan.Zone, new Vector2(staged[i].Plan.Anchor.X - 40f, CityMap.LaneY + 8f));
                    await Wait(0.2);
                    world.DebugEncounterStep(staged[i].Plan, staged[i].Step);
                }
            }

            if (!late)
            {
                at = 26.0;
                await EncounterPass("during", 1.2);
            }

            // The timers of an encounter run while someone stands in its street.
            await CoopAt(39.0);
            if (host && late)
            {
                world.DebugTeleport(streets[0].Id, new Vector2(900f, CityMap.LaneY));
                await Wait(5.0);
                world.DebugTeleport(streets[1].Id, new Vector2(900f, CityMap.LaneY));
            }
            else
            {
                world.DebugTeleport(streets[host ? 0 : 1].Id, new Vector2(900f, CityMap.LaneY));
            }

            await CoopAt(50.0);
            if (host)
            {
                // One brought item, one task seen through and, with a third on the roster, one still open.
                (RequestKind Kind, string Item)[] asks = [(RequestKind.Fetch, "beans"), (RequestKind.Scout, "beans"), (RequestKind.Fetch, "bandage")];
                foreach ((SurvivorMember member, (RequestKind kind, string item)) in world.Survivors.Members.Zip(asks))
                {
                    world.DebugRequestFor(member.Id, kind, item);
                }
                world.DebugStash("beans", 5);
                world.DebugMeetRequests();
                world.DebugTakeFetchJob();
                world.DebugFinishContract(9001);
                await Wait(0.3);
                world.ContractAction("turnin", 9001);
                await Wait(0.5);
                world.DebugTakeFetchJob();
                world.DebugClearZone(plant.Zone);
                world.DebugTeleport(plant.Zone, plant.Position + new Vector2(-8f, 6f));
                await Wait(0.8);
                await Press(3.0);
                world.DebugFillBarrels();
                world.DebugClearZone(barrel.Zone);
                world.DebugTeleport(barrel.Zone, barrel.Position + new Vector2(-8f, 6f));
                await Wait(0.8);
                await Press(2.0);
            }

            await CoopAt(60.0);
            if (host)
            {
                DoorState door = world.Door(back.DoorId);
                door.Open = false;
                while (door.AddBarricade())
                {
                }

                world.DebugBroadcastDoor(back.DoorId);
                for (int i = 0; i < 4; i++)
                {
                    world.BashDoor(back.DoorId, back.ZoneId, door.MaxHealth * 0.12f, new Vector2(back.Position, CityMap.BaseY + 20f));
                }

                world.DebugCampfire(fireStreet.Id, fire);
                await Wait(0.8);
                world.DebugClearZone(sceneStreet.Id);
                world.DebugTeleport(sceneStreet.Id, sceneSpot);
                await Wait(0.8);
                world.ForceEvent(WorldEventKind.SupplyDrop);
                await Wait(0.8);
                if (world.EventSites.FirstOrDefault(s => s.Kind == EventSiteKind.Crate && s.CanOpen) is { } crate)
                {
                    world.DebugTeleport(crate.Zone, crate.Position + new Vector2(-20f, 2f));
                    await Wait(0.5);
                    world.DebugRequestOpenSite(crate.Id);
                    world.DebugTeleport(sceneStreet.Id, sceneSpot);
                }

                world.DebugClearZone(sceneStreet.Id);
            }

            // Alone, the reactions of the four cues are set off just before the client joins.
            await CoopAt(66.0);
            if (host && late)
            {
                world.DebugTeleport(sceneStreet.Id, sceneSpot);
                await Wait(0.3);
                await Events();
            }
        }

        if (late && !host)
        {
            Stage();
        }

        at = verifyFrom;

        // The four new cues: live, they are set off with both watching; late, they must still be running for the one who arrived.
        await Stop("scenes", sceneStreet.Id, sceneSpot, 5.0, async () =>
        {
            if (!late && host)
            {
                await Events();
                await Wait(0.4);
            }
            else
            {
                await Wait(2.4);
            }
        }, SceneDigest);
        await Stop("sites", sceneStreet.Id, sceneSpot, 2.0, null, SiteDigest);
        // The looters' broken front, from close by.
        float raid = world.EnsureView(sceneStreet.Id).Scenes.FirstOrDefault(s => s.Kind == WorldSceneKind.RaidSmash)?.Position.X ?? sceneSpot.X;
        await Stop("raid", sceneStreet.Id, new Vector2(raid - 70f, CityMap.LaneY + 6f), 3.0, null, () => $"raid={world.EnsureView(sceneStreet.Id).Scenes.Count(s => s.Kind == WorldSceneKind.RaidSmash)}");
        await Stop("searched", searchRoom.Id, searchRoom.Floor.GetCenter(), 2.5, null, () => RoomDigest(searchRoom.Id));
        await EncounterPass("after", 1.4);
        await Stop("crew", baseRoom.Id, baseRoom.Floor.GetCenter(), 3.0, null, () =>
        {
            ContractBoardView? board = world.DebugBoardView;
            return $"wanted={board?.WantedCount ?? -1} crates={board?.CrateCount ?? -1} requests=[{string.Join(',', world.Requests.Active.OrderBy(r => r.Id).Select(r => $"{r.Member}:{r.Kind}"))}] shown=[{string.Join(',', world.DebugCrew.Where(c => c.DeliverableShown.Length > 0).OrderBy(c => c.MemberId).Select(c => $"{c.MemberId}={c.DeliverableShown}"))}] delivered=[{string.Join(',', world.Survivors.Members.OrderBy(m => m.Id).Select(m => $"{m.Id}:{world.Requests.Delivered(m.Id) ?? "-"}:{(world.DebugCrew.Any(c => c.MemberId == m.Id) ? "actor" : "none")}"))}]";
        });
        // The full crate and the done slate stand in whichever base room that survivor spends the hour in.
        foreach (SurvivorMember served in world.Survivors.Members.Where(m => world.Requests.Delivered(m.Id) != null).OrderBy(m => m.Id).ToList())
        {
            int room = world.DebugCrewRoom(served.Id);
            if (room >= 0)
            {
                CrewActor? Figure() => world.DebugCrew.FirstOrDefault(c => c.MemberId == served.Id);

                // Both stand well clear of the survivor, so the crate or slate beside them is not covered.
                await Stop($"served_{served.Id}", room, city.Zones[room].Floor.GetCenter(), 3.5, async () =>
                {
                    if (Figure() is { } figure)
                    {
                        world.DebugTeleport(room, figure.Position + new Vector2(70f + (me * 22f), 24f));
                    }

                    await Wait(1.0);
                }, () => $"shown={Figure()?.DeliverableShown ?? "no figure"} x={Figure()?.Position.X:0}");
            }
        }

        await Stop("radio", baseRoom.Id, baseRoom.Floor.GetCenter(), 3.5, async () =>
        {
            if (host)
            {
                world.DebugStoryBeat();
            }

            await Wait(1.2);
        }, () => $"radio={world.ContactRadio != null} live={world.ContactRadio?.Live}");
        await Stop("place", placeRoom, city.Zones[placeRoom].Floor.GetCenter(), 2.5, null, () => RoomDigest(placeRoom));
        await Stop("baselamps", baseRoom.Id, baseRoom.Floor.GetCenter(), 2.0, null, () => RoomDigest(baseRoom.Id));
        await Stop("forage", plant.Zone, plant.Position + new Vector2(-40f, 8f), 2.5, null, () => world.DebugForageNodes());
        await Stop("barrel", barrel.Zone, barrel.Position + new Vector2(-40f, 8f), 2.5, null, () => world.DebugForageNodes());

        // The plant pose of the other player: the host picks while the client watches the leaves move.
        await Stop("pose", poseSite.Zone, poseSite.Position + new Vector2(-8f, 6f), 6.0, async () =>
        {
            if (late)
            {
                return;
            }

            if (host)
            {
                world.DebugClearZone(poseSite.Zone);
                await Press(3.5);
                return;
            }

            bool handled = false;
            PlayerActor other = world.Players.Values.First(p => !p.IsLocal);
            CrewTool tool = CrewTool.None;
            bool shot = false;
            for (int i = 0; i < 70 && !shot; i++)
            {
                if (world.DebugForageHandled(poseSite.Id))
                {
                    handled = true;
                    tool = other.WorkTool;
                    await Wait(0.4);
                    Crop(world, "p18_client_pose_zoom", poseSite.Position + new Vector2(0f, -16f), 40f, 30f, 5);
                    shot = true;
                }

                await Wait(0.05);
            }

            CoopCheck(role, handled, $"the host's hands are in the plant on the client: {handled} tool {tool}");
        }, null, false);

        ZoneInfo lairStreet = city.Zones.First(z => z.Kind == ZoneKind.Street && z.Id > 0 && LairPlan.Sites(z, city.Rubble, world.Seed).Any(s => s.Prop != "rubble"));
        world.DebugGroup = 5;
        LairSite pen = LairPlan.Sites(lairStreet, city.Rubble, world.Seed).First(s => s.Prop != "rubble");
        await Stop("lair", lairStreet.Id, new Vector2(Math.Max(60f, pen.Spot.X - 140f), pen.Spot.Y + 14f), 4.0, async () =>
        {
            if (host)
            {
                world.DebugTickLairSites();
            }

            await Wait(1.8);
            // What the rules of this machine know of the dead around it (music, hiding, pets and talk all ask this).
            CoopCheck(role, world.ZombiesInZone(lairStreet.Id).Count > 0, $"the dead of the zone are known on this machine: {world.ZombiesInZone(lairStreet.Id).Count} of {world.Zombies.Values.Count(z => z.Zone == lairStreet.Id)}");
        }, () => $"guard=[{string.Join(',', world.Zombies.Values.Where(z => z.Zone == lairStreet.Id && z.Kind == pen.Kind && z.Position.DistanceTo(pen.Spot) < LairPlan.Leash + 60f).Select(z => z.Kind.ToString()))}]");

        await Stop("backdoor", back.ZoneId, new Vector2(back.Position - 70f, CityMap.FloorBottom - 24f), 4.0, async () =>
        {
            int most = 0;
            if (host)
            {
                world.DebugClearZone(back.ZoneId);
            }

            for (int hit = 0; hit < 6; hit++)
            {
                if (host)
                {
                    world.BashDoor(back.DoorId, back.ZoneId, world.Door(back.DoorId).MaxHealth * 0.03f, new Vector2(back.Position, CityMap.BaseY + 20f));
                }

                await Wait(0.25);
                most = Math.Max(most, Reaching(world.Door(back.DoorId)));
            }

            CoopCheck(role, most > 0, $"arms reach through the back door: {most}");

            Shot($"p18_{role}_backarms");
            // The last blow of the host has to reach the other machine before the numbers are read.
            await Wait(0.8);
        }, DoorDigest);
        await Stop("manorgate", city.Manor.YardZone, city.Zones[city.Manor.YardZone].Arrival(gate) + new Vector2(-150f, -30f), 4.0, async () =>
        {
            int most = 0;
            for (int hit = 0; hit < 6; hit++)
            {
                if (host)
                {
                    world.BashGate(city.Manor.YardZone, 3f, city.Zones[city.Manor.YardZone].Arrival(gate));
                }

                await Wait(0.25);
                most = Math.Max(most, Reaching(world.DebugGatePress));
            }

            CoopCheck(role, most > 0, $"arms reach through the manor gate: {most}");
            Shot($"p18_{role}_gatearms");
            // The last blow of the host has to reach the other machine before the numbers are read.
            await Wait(0.8);
        }, () => $"gate={world.Manor.GateHealth:0}");

        // The dead huddle by a campfire, with both players hidden from them.
        bool huddled = false;
        await Stop("huddle", fireStreet.Id, fire + new Vector2(-70f, 8f), 9.0, async () =>
        {
            world.Local.SetHidden(true);
            if (host)
            {
                world.DebugClearZone(fireStreet.Id);
            }

            // Both wait the same, so neither comes out of hiding while the other still looks.
            await Wait(0.3);
            if (host)
            {
                // Just outside the ring the campfire keeps wanderers out of.
                for (int i = 0; i < 12; i++)
                {
                    world.DebugWanderer(fireStreet.Id, fire + new Vector2((i % 2 == 0 ? -1f : 1f) * (150f + (i * 3f)), (i % 3 * 12f) - 20f));
                }
            }

            // The dead take up their idles in stretches of a few seconds, so look all the while.
            for (int i = 0; i < 30; i++)
            {
                huddled |= world.Zombies.Values.Any(z => z.Zone == fireStreet.Id && z.IdleNow == ZombieIdle.Huddle);
                await Wait(0.2);
            }

            foreach (ZombieActor z in world.Zombies.Values.Where(z => z.Zone == fireStreet.Id).OrderBy(z => Math.Abs(z.Position.X - fire.X)).Take(8))
            {
                GD.Print($"COOPPARITY note {role} dead {z.Position.DistanceTo(fire):0} from the fire, {z.State} idle {z.IdleNow} fires {world.HuddlePoints(fireStreet.Id).Count()}");
            }

            CoopCheck(role, huddled, $"the dead huddle by the campfire on this machine: {huddled}, {world.Zombies.Values.Count(z => z.Zone == fireStreet.Id)} dead there");
        }, () => $"fires={world.DebugCampfireActors} huddled={huddled} othersHidden={world.Players.Values.Where(p => !p.IsLocal).All(p => p.IsHiding)}");
        world.Local.SetHidden(false);
        await CoopAt(at);
        if (host)
        {
            world.DebugClearZone(fireStreet.Id);
        }

        // Each drives a car: the host in the red with a can in the bed, the client dry with nothing left.
        ZoneInfo? carStreet = city.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && world.RideAt(z.Id) is RideKind.Car or RideKind.UpgradedCar).OrderBy(z => z.Blockers.Count / (float)z.Width).FirstOrDefault();
        if (carStreet == null)
        {
            CoopCheck(role, false, "a street gives a car");
        }
        else
        {
            Vector2 drive = new(carStreet.Width / 2f, CityMap.LaneY + 14f);
            await Stop("fuel", carStreet.Id, drive + new Vector2(0f, me * 22f), 7.0, async () =>
            {
                world.DebugClearBag();
                if (host)
                {
                    world.DebugGive("fuel", 1);
                    world.DebugSetFuel(50f);
                }
                else
                {
                    world.DebugSetFuel(0f);
                }

                await Wait(2.5);
                PlayerActor other = world.Players.Values.First(p => !p.IsLocal);
                if (host)
                {
                    CoopCheck(role, other.Ride == RideKind.None, $"the dry client walks on the host: ride {other.Ride} stage {other.FuelStage} spare {other.SpareFuel}");
                }
                else
                {
                    CoopCheck(role, other.Ride is RideKind.Car or RideKind.UpgradedCar && other.FuelStage == 1 && other.SpareFuel, $"the host's car on the client: ride {other.Ride} stage {other.FuelStage} spare {other.SpareFuel}");
                }

                Crop(world, $"p18_{role}_fuel_zoom", other.Position + new Vector2(0f, -22f), 60f, 36f, 4);

                // The host takes the can and runs dry too: the car goes on the other screen with it.
                await Wait(0.8);
                if (host)
                {
                    ClearFuelCans(world);
                    world.DebugSetFuel(0f);
                }

                await Wait(1.8);
                if (!host)
                {
                    CoopCheck(role, other.Ride == RideKind.None, $"the host run dry walks on the client: ride {other.Ride}");
                }
            }, null);
        }

        // Crafting at the bench: the piece laid out by the other is seen.
        BaseSpot? bench = world.BaseSpots.FirstOrDefault(s => s.Project == BaseProjects.Workbench);
        Recipe? recipe = Recipes.All.FirstOrDefault(r => r.Station == BaseProjects.Workbench && r.Engineers == 0 && r.Source == null);
        if (!late && bench != null && recipe != null)
        {
            for (int maker = 0; maker < 2; maker++)
            {
                await Stop($"craft{maker}", bench.Zone, new Vector2(bench.Foot.X - 30f, bench.Foot.Y + 40f), 6.0, async () =>
                {
                    if (me == maker)
                    {
                        world.DebugClearBag();
                        foreach (KeyValuePair<string, int> input in recipe.Inputs)
                        {
                            world.DebugGive(input.Key, input.Value);
                        }

                        GD.Print($"COOPPARITY note {role} craft {recipe.Output} in building {world.CurrentBuilding}: {world.CraftBlocker(recipe) ?? "ok"}");
                        world.Craft(recipe.Output);
                    }

                    await Wait(1.8);
                }, () => $"laid={world.EnsureView(bench.Zone).MadeLaid}");
            }
        }

        await CoopAt(at + 1.0);
        netFinished = true;
        world.DebugGroup = null;
    }
}
