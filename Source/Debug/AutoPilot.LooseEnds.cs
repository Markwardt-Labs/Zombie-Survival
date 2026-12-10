namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int looseFails;

    private void LooseCheck(bool ok, string text)
    {
        if (!ok)
        {
            looseFails++;
            GD.Print($"LOOSEENDS FAIL {text}");
        }
    }

    /// <summary>Checks the loose ends of round eleven (`--part=mods|work|party|idle|crew`, default all): `mods` shows fitted weapon mods on the local figure and on remote peers and shoots crops, `work` makes remote peers work with a tool and sparks, `party` fills the HUD with twelve debug players and a party, `idle` watches the calm poses of place keepers over a day and a sleeper on a bed at night (`--nightonly` skips the day, `--places=N`, `--only=key` for one place), `crew` watches the idle poses of the base crew and of waiting survivors. Prints `LOOSEENDS FAIL` lines.</summary>
    private async Task LooseEnds(GameWorld world)
    {
        string[] parts = arguments.GetValueOrDefault("part", "mods,work,party,idle,crew").Split(',');
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.DebugHeal();
        world.Hud.Visible = false;
        if (parts.Contains("mods"))
        {
            await LooseMods(world);
        }

        if (parts.Contains("work"))
        {
            await LooseWork(world);
        }

        if (parts.Contains("party"))
        {
            await LooseParty(world);
        }

        if (parts.Contains("idle"))
        {
            await LooseIdle(world);
        }

        if (parts.Contains("crew"))
        {
            await LooseCrew(world);
        }

        GD.Print($"looseends done, {looseFails} failures");
    }

    // Where a world point is on the 1280x720 shot, so a crop can be cut from the frame afterwards.
    private string ScreenOf(GameWorld world, Vector2 at)
    {
        Vector2 screen = (at - world.DebugCameraCenter + new Vector2(320f, 180f)) * 2f;
        return $"({screen.X:0},{screen.Y:0})";
    }

    private async Task<(ZoneInfo Street, Vector2 Spot)> LooseStreet(GameWorld world)
    {
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street);
        world.DebugClearZone(street.Id);
        Vector2 spot = new(street.Width / 2f, street.Arrival(world.City.Gates[0]).Y);
        world.DebugTeleport(street.Id, spot);
        await Wait(1.2);
        return (street, spot);
    }

    private async Task LooseMods(GameWorld world)
    {
        (ZoneInfo street, Vector2 spot) = await LooseStreet(world);
        PlayerActor local = world.Local;
        world.DebugGive("huntingrifle", 1);
        int rifle = Array.FindIndex(local.Bag.Slots, s => s != null && s.Id == "huntingrifle");
        local.Bag.Slots[rifle] = local.Bag.Slots[rifle]! with { Mods = "scope,extended" };
        local.Bag.Equip(rifle);
        world.BagChanged();
        await Wait(0.8);
        LooseCheck(ModLook.MaskOf(local.WeaponCode) == ModLook.Mask("scope,extended"), "the local look code carries no mod mask");
        (string Item, string Mods)[] peers = [("bat", "sharpened,reinforced"), ("shotgun", "extended,suppressor"), ("crowbar", "weighted,spiked"), ("pistol", string.Empty)];
        for (int i = 0; i < peers.Length; i++)
        {
            ItemDef def = ItemCatalog.Get(peers[i].Item);
            PlayerActor peer = world.DebugAddRemotePlayer(200 + i, $"Peer{i}", SurvivorLook.Gallery[3 + i], street.Id, spot + new Vector2(-250f + (i * 60f), 4f - (i * 3f)), WeaponStyle.None);
            int wire = ModLook.ToWire(ModLook.Combine(WeaponLooks.Code(peers[i].Item), ModLook.Mask(peers[i].Mods)));
            peer.ApplyState(street.Id, peer.Position, i % 2 == 0, AnimClip.Idle, PlayerActor.MaxHealth, false, false, def.Style, ModLook.FromWire(wire));
            LooseCheck(ModLook.MaskOf(peer.WeaponCode) == ModLook.Mask(peers[i].Mods) && ModLook.CodeOf(peer.WeaponCode) == WeaponLooks.Code(peers[i].Item), $"a peer's {peers[i].Item} lost its mods on the wire");
        }

        await Wait(2.5);
        Shot("looseends_mods_street");
        Crop(world, "looseends_mods_local", local.Position + new Vector2(10f, -24f), 40f, 34f, 5);
        Crop(world, "looseends_mods_peers", spot + new Vector2(-160f, -20f), 110f, 40f, 4);
        for (int i = 0; i < peers.Length; i++)
        {
            world.DebugRemovePlayer(200 + i);
        }
    }

    private async Task LooseWork(GameWorld world)
    {
        (ZoneInfo street, Vector2 spot) = await LooseStreet(world);
        (CrewTool Tool, bool Bends)[] jobs = [(CrewTool.Wrench, true), (CrewTool.Hammer, true), (CrewTool.Binoculars, false), (CrewTool.Compass, false), (CrewTool.Paper, false), (CrewTool.Bandage, false)];
        List<PlayerActor> peers = [];
        for (int i = 0; i < jobs.Length; i++)
        {
            peers.Add(world.DebugAddRemotePlayer(300 + i, $"Worker{i}", SurvivorLook.Gallery[2 + i], street.Id, spot + new Vector2(-170f + (i * 56f), 6f - ((i % 2) * 8f)), WeaponStyle.None));
        }

        // The host sends the work byte with every state packet, twenty times a second.
        for (int tick = 0; tick < 24; tick++)
        {
            for (int i = 0; i < jobs.Length; i++)
            {
                byte wire = (byte)((int)jobs[i].Tool | (jobs[i].Bends ? 0x80 : 0));
                peers[i].ApplyState(street.Id, peers[i].Position, true, AnimClip.Idle, PlayerActor.MaxHealth, false, false, null, 0, wire);
            }

            await Wait(0.05);
        }

        for (int i = 0; i < jobs.Length; i++)
        {
            LooseCheck(peers[i].WorkTool == jobs[i].Tool, $"a remote peer shows {peers[i].WorkTool}, not {jobs[i].Tool}");
        }

        Crop(world, "looseends_work_peers", spot + new Vector2(-60f, -20f), 160f, 40f, 3);
        for (int i = 0; i < jobs.Length; i++)
        {
            peers[i].ApplyState(street.Id, peers[i].Position, true, AnimClip.Idle, PlayerActor.MaxHealth, false, false, null, 0, 0);
        }

        await Wait(0.8);
        LooseCheck(peers.All(p => p.WorkTool == CrewTool.None), "a remote peer keeps its tool after the work byte stops");
        for (int i = 0; i < jobs.Length; i++)
        {
            world.DebugRemovePlayer(300 + i);
        }
    }

    private async Task LooseParty(GameWorld world)
    {
        (ZoneInfo street, Vector2 spot) = await LooseStreet(world);
        world.Hud.Visible = true;
        for (int i = 0; i < 12; i++)
        {
            PlayerActor peer = world.DebugAddRemotePlayer(400 + i, $"Player{i + 1}", SurvivorLook.Gallery[i % SurvivorLook.Gallery.Length], street.Id, spot + new Vector2(-200f + (i * 30f), 4f + ((i % 3) * 4f)));
            peer.Health = PlayerActor.MaxHealth * (0.2f + ((i % 5) * 0.2f));
        }

        await Wait(1.0);
        Shot("looseends_party_12");
        int recruited = world.DebugRecruitParty(4);
        await Wait(1.0);
        Shot("looseends_party_12_and_party");
        for (int i = 12; i < 26; i++)
        {
            world.DebugAddRemotePlayer(400 + i, $"Player{i + 1}", SurvivorLook.Gallery[i % SurvivorLook.Gallery.Length], street.Id, spot + new Vector2(-200f + ((i % 14) * 30f), 24f));
        }

        await Wait(1.0);
        Shot("looseends_party_26_and_party");
        GD.Print($"looseends party: {recruited} party members recruited");
        for (int i = 12; i < 26; i++)
        {
            world.DebugRemovePlayer(400 + i);
        }

        world.Hud.Visible = false;
        for (int i = 0; i < 12; i++)
        {
            world.DebugRemovePlayer(400 + i);
        }

        world.Hud.SetRoster([]);
    }

    private async Task LooseIdle(GameWorld world)
    {
        HashSet<NpcIdlePose> seen = [];
        HashSet<NpcIdlePose> heldShown = [];
        int checkedPlaces = 0;
        int slept = 0;
        foreach (SpecialPlan plan in world.Places.Where(p => world.City.Buildings[p.Building].Street >= 0).OrderBy(p => p.Location.Id))
        {
            if (checkedPlaces >= int.Parse(arguments.GetValueOrDefault("places", "7"), System.Globalization.CultureInfo.InvariantCulture))
            {
                break;
            }

            if (arguments.TryGetValue("only", out string? wanted) && plan.Location.Key != wanted)
            {
                continue;
            }

            ZoneInfo zone = world.City.Zones[plan.Zone];
            if (!zone.IsRoom)
            {
                continue;
            }

            checkedPlaces++;
            RoomSection? own = zone.SectionAt(plan.Position.X, plan.Position.Y);
            Vector2 stand = OpenSpot(zone, plan.Position + new Vector2(110f, 8f));
            foreach (Vector2 offset in new[] { new Vector2(110f, 8f), new Vector2(-110f, 8f), new Vector2(100f, 40f), new Vector2(-100f, 40f), new Vector2(120f, -20f), new Vector2(-120f, -20f) })
            {
                Vector2 candidate = OpenSpot(zone, plan.Position + offset);
                if (candidate.DistanceTo(plan.Position) > 95f && zone.SectionAt(candidate.X, candidate.Y) == own)
                {
                    stand = candidate;
                    break;
                }
            }

            world.DebugClearZombies(plan.Building);
            world.DebugTeleport(plan.Zone, stand);
            await Wait(0.6);
            string key = plan.Location.Key;
            for (float hour = 6f; hour < 22f && !arguments.ContainsKey("nightonly"); hour += 1f)
            {
                world.Lighting.Cycle.Set(hour);
                await Wait(0.42);
                SpecialActor? figure = world.DebugPlaceFigure(plan.Location.Id);
                if (figure is null)
                {
                    break;
                }

                NpcIdlePose pose = figure.IdlePose;
                if (pose != NpcIdlePose.None && seen.Add(pose))
                {
                    GD.Print($"looseends idle: {key} shows {pose} at {hour:0.0} h, offset {figure.FigureOffset}, on screen {ScreenOf(world, figure.Position + figure.FigureOffset)}");
                    Shot($"looseends_idle_{pose}_{key}");
                }
            }

            world.Lighting.Cycle.Set(13f);
            foreach (NpcIdlePose forced in arguments.ContainsKey("nightonly") ? [] : new[] { NpcIdlePose.Hammer, NpcIdlePose.Stir, NpcIdlePose.Lean, NpcIdlePose.Read, NpcIdlePose.Write, NpcIdlePose.Sit })
            {
                SpecialActor? held = world.DebugPlaceFigure(plan.Location.Id);
                if (held is null || !heldShown.Add(forced))
                {
                    continue;
                }

                held.DebugForceIdle(forced);
                for (int tries = 0; tries < 12 && held.IdlePose != forced; tries++)
                {
                    await Wait(0.4);
                }

                await Wait(0.35);
                GD.Print($"looseends forced: {key} holds {forced}, shows {held.IdlePose}, on screen {ScreenOf(world, held.Position + held.FigureOffset)}");
                Shot($"looseends_forced_{forced}_{key}");
                held.DebugForceIdle(null);
            }

            (Vector2 Foot, string Id)? bed = NpcIdle.BedIn(zone, plan.Position);
            world.Lighting.DebugBrightInteriors = false;
            world.Lighting.Cycle.Set(23.5f);
            await Wait(1.6);
            SpecialActor? sleeper = world.DebugPlaceFigure(plan.Location.Id);
            if (sleeper is not null)
            {
                GD.Print($"looseends night: {key} pose {sleeper.IdlePose}, bed {(bed is null ? "none" : bed.ToString())}, offset {sleeper.FigureOffset}, on screen {ScreenOf(world, sleeper.Position + sleeper.FigureOffset)}");
                LooseCheck(sleeper.IdlePose != NpcIdlePose.Sleep || bed != null, $"{key}: sleeps with no bed");
                if (sleeper.IdlePose == NpcIdlePose.Sleep && bed is { Foot: var at })
                {
                    slept++;
                    Vector2 lie = sleeper.Position + sleeper.FigureOffset;
                    LooseCheck(Math.Abs(lie.X - at.X) < 2f && lie.Y < at.Y, $"{key}: the sleeper lies at {lie}, not on the bed at {at}");
                    Shot($"looseends_sleep_{key}");
                }
            }

            world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        }

        GD.Print($"looseends idle: {seen.Count} poses seen ({string.Join(", ", seen)}), {slept} sleepers on a bed in {checkedPlaces} places");
        world.Lighting.Cycle.Set(12f);
    }

    private async Task LooseCrew(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        world.DebugCampaign(c => c.SetBase(manor.Id));
        int joined = world.DebugRecruit(6);
        world.DebugForceRoles(SurvivorRole.Idle, SurvivorRole.Idle, SurvivorRole.Idle, SurvivorRole.Guard, SurvivorRole.Idle, SurvivorRole.Idle);
        world.Lighting.Cycle.Set(13f);
        await Wait(1.2);
        HashSet<NpcIdlePose> seen = [];
        foreach (int zone in manor.Rooms.OrderBy(r => r))
        {
            world.DebugTeleport(zone, city.Zones[zone].Floor.GetCenter());
            await Wait(0.8);
            if (!world.DebugCrew.Any(c => c.Zone == zone))
            {
                continue;
            }

            for (float hour = 9f; hour < 20f; hour += 0.5f)
            {
                world.Lighting.Cycle.Set(hour);
                await Wait(0.42);
                foreach (CrewActor crew in world.DebugCrew.Where(c => c.Zone == zone))
                {
                    if (crew.IdlePose != NpcIdlePose.None && seen.Add(crew.IdlePose))
                    {
                        NpcIdlePose pose = crew.IdlePose;
                        GD.Print($"looseends crew: member {crew.MemberId} shows {crew.IdlePose} at {hour:0.0} h in zone {zone}");

                        // The camera follows the player, who must stand by the member for the picture to hold them.
                        world.DebugTeleport(zone, crew.Position + new Vector2(30f, 16f));
                        await Wait(0.3);
                        Shot($"looseends_crew_{pose}");
                    }

                    LooseCheck(crew.IdlePose != NpcIdlePose.Pace, "a crew member paces off the post");
                }
            }
        }

        GD.Print($"looseends crew: {joined} recruited, poses seen: {string.Join(", ", seen)}");
        LooseCheck(seen.Count > 0, "no idle crew member ever took a pose");
        int survivors = 0;
        HashSet<NpcIdlePose> waiting = [];
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street).Take(6))
        {
            foreach (SurvivorActor figure in world.DebugSurvivorFigures(zone.Id))
            {
                survivors++;
                waiting.Add(figure.IdlePose);
            }
        }

        GD.Print($"looseends survivors: {survivors} waiting figures, poses {string.Join(", ", waiting)}");
    }
}
