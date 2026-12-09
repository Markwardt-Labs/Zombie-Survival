namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shows the lairs of the big dead and the barricades pressed by the dead: each lair prop of the city with its guard standing in it (`lairs_pen_N.png`, --part=pens, at group five), the gnawers buried beside rubble before and after one bursts out (`lairs_gnawer_N_a|b.png`, --part=gnawers), and doors and boards with zombies pressing at them at each damage stage (`lairs_arms_*.png`, --part=arms). Prints `LAIRS FAIL` lines.</summary>
    private async Task Lairs(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "all");
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        world.Hud.Visible = false;
        world.DebugGroup = 5;
        int fails = 0;
        void Fail(string text)
        {
            fails++;
            GD.Print($"LAIRS FAIL {text}");
        }

        if (part is "all" or "pens")
        {
            await LairPens(world, Fail);
        }

        if (part is "all" or "gnawers")
        {
            await LairGnawers(world, Fail);
        }

        if (part is "all" or "props")
        {
            LairProps();
        }

        if (part is "all" or "kinds")
        {
            await LairKinds(world, Fail);
        }

        if (part is "all" or "arms")
        {
            await LairArms(world, Fail);
        }

        if (part is "all" or "more")
        {
            await LairMoreArms(world, Fail);
        }

        GD.Print(fails == 0 ? "lairs: ok" : $"lairs: {fails} FAIL");
    }

    private async Task LairPens(GameWorld world, Action<string> fail)
    {
        int shots = 0;
        HashSet<string> seen = [];
        foreach (ZoneInfo street in world.City.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            foreach (LairSite site in LairPlan.Sites(street, world.City.Rubble, world.Seed).Where(s => s.Prop != "rubble"))
            {
                if (!seen.Add($"{site.Prop}:{street.District}") || shots >= 8)
                {
                    continue;
                }

                world.DebugTeleport(street.Id, new Vector2(Math.Max(60f, site.Spot.X - 200f), site.Spot.Y + 14f));
                await Wait(1.6);
                world.DebugTickLairSites();
                await Wait(1.2);
                ZombieActor? guard = world.DebugLairGuards().FirstOrDefault(z => z.Zone == street.Id && z.Kind == site.Kind);
                GD.Print($"pen {site.Prop} {street.District} street={street.Id} at={site.Spot} guard={(guard == null ? "none" : $"{guard.Kind}@{guard.Position}")}");
                if (guard == null)
                {
                    fail($"{site.Prop} in {street.District} has no {site.Kind} guard");
                }
                else if (guard.Position.DistanceTo(site.Spot) > LairPlan.Leash + 40f)
                {
                    fail($"{site.Kind} wandered {guard.Position.DistanceTo(site.Spot):0} px from its {site.Prop}");
                }

                Shot($"lairs_pen_{++shots}_{site.Prop}");
            }
        }

        if (shots == 0)
        {
            fail("the city has no lair prop");
        }
    }

    private async Task LairGnawers(GameWorld world, Action<string> fail)
    {
        int shots = 0;
        foreach (ZoneInfo street in world.City.Zones.Where(z => z.Kind == ZoneKind.Street && LairPlan.BuriesGnawers(z.District)))
        {
            LairSite? site = LairPlan.Sites(street, world.City.Rubble, world.Seed).FirstOrDefault(s => s.Kind == ZombieKind.Gnawer);
            if (site == null || shots >= 4)
            {
                continue;
            }

            shots++;
            world.DebugTeleport(street.Id, new Vector2(Math.Max(60f, site.Spot.X - 100f), site.Spot.Y + 6f));
            await Wait(1.5);
            world.DebugTickLairSites();
            await Wait(0.8);
            ZombieActor? gnawer = world.DebugLairGuards().Where(z => z.Zone == street.Id && z.Kind == ZombieKind.Gnawer).OrderBy(z => z.Position.DistanceTo(site.Spot)).FirstOrDefault();
            GD.Print($"gnawer {street.District} street={street.Id} at={site.Spot} state={gnawer?.State.ToString() ?? "none"} buried={gnawer?.BuriedNow} visible={gnawer?.Visible} pos={gnawer?.Position} player={world.Local.Position}");
            if (gnawer == null || gnawer.State != ZombieState.Dormant)
            {
                fail($"no buried gnawer in the {street.District} street {street.Id}");
                continue;
            }

            Shot($"lairs_gnawer_{shots}_a");
            world.DebugTeleport(street.Id, gnawer.Position + new Vector2(-40f, 4f));
            await Wait(1.2);
            Shot($"lairs_gnawer_{shots}_b");
        }

        if (shots == 0)
        {
            fail("no Medical, Industrial or Waterfront street has a gnawer site");
        }
    }

    private void LairProps()
    {
        int scale = 4;
        Image sheet = Image.CreateEmpty(140 * scale, LairPlan.PropIds.Length * 66 * scale, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.3f, 0.3f, 0.34f));
        for (int row = 0; row < LairPlan.PropIds.Length; row++)
        {
            PixelCanvas canvas = StreetArt.Prop(LairPlan.PropIds[row], 1);
            Paste(sheet, canvas.ToTexture(), scale, 8 * scale, row * 66 * scale);
        }

        sheet.SavePng($"{output}/lairs_props.png");
        GD.Print("shot lairs_props");
    }

    private async Task LairKinds(GameWorld world, Action<string> fail)
    {
        (ZombieKind Kind, District District)[] wanted = [(ZombieKind.Welder, District.Industrial), (ZombieKind.Angler, District.Waterfront), (ZombieKind.Orderly, District.Medical)];
        foreach ((ZombieKind kind, District district) in wanted)
        {
            ZoneInfo? street = world.City.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && z.District == district);
            if (street == null)
            {
                continue;
            }

            world.DebugTeleport(street.Id, new Vector2(400f, CityMap.LaneY + 30f));
            await Wait(1.5);
            Vector2 spot = world.Local.Position + new Vector2(120f, -26f);
            ZombieActor idle = Puppet(world, street, 9100, kind, spot, ZombieState.Wander, false);
            ZombieActor blow = Puppet(world, street, 9101, kind, spot + new Vector2(70f, 10f), ZombieState.Attack, false);
            blow.DebugHoldBlow(0.3f);
            await Wait(0.5);
            Shot($"lairs_kind_{kind}");
            GD.Print($"kind {kind} in {district}: stats reach={ZombieStats.For(kind).Reach} door={ZombieStats.For(kind).DoorDamage} regen={ZombieRules.Regenerates(kind)} windup={ZombieTellRules.Telegraphs(kind)}");
            if (!ZombieRoster.DistrictPool(district, 5).Any(p => p.Kind == kind))
            {
                fail($"{kind} is not in the {district} pool");
            }

            idle.QueueFree();
            blow.QueueFree();
        }
    }

    private async Task LairArms(GameWorld world, Action<string> fail)
    {
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street && z.Id > 0 && world.City.Buildings.Any(b => b.Street == z.Id && !b.IsManor && b.FrontGate >= 0));
        BuildingInfo building = world.City.Buildings.First(b => b.Street == street.Id && !b.IsManor && b.FrontGate >= 0);
        GateInfo gate = world.City.Gates[building.FrontGate];
        DoorState door = world.Door(gate.DoorId);
        door.Open = false;
        while (door.AddBarricade())
        {
        }

        world.DebugTeleport(street.Id, new Vector2(gate.Position - 60f, CityMap.LaneY + 30f));
        await Wait(1.5);
        float[] fractions = [1f, 0.65f, 0.4f, 0.15f];
        for (int stageIndex = 0; stageIndex < fractions.Length; stageIndex++)
        {
            door.Health = door.MaxHealth * fractions[stageIndex];
            for (int hit = 0; hit < 6; hit++)
            {
                door.Health = door.MaxHealth * fractions[stageIndex];
                world.BashDoor(gate.DoorId, street.Id, 0f, new Vector2(gate.Position, CityMap.BaseY + 20f));
                await Wait(0.25);
            }

            BarricadeArms? arms = FindArms(world.EntityParent(street.Id), door);
            GD.Print($"arms stage {stageIndex}: reaching={arms?.ReachingNow} stage={arms?.StageNow} presses={door.Presses}");
            if (arms == null || !arms.ReachingNow || arms.StageNow != stageIndex)
            {
                fail($"door at health {fractions[stageIndex]:0.00} shows reaching={arms?.ReachingNow} stage={arms?.StageNow}, wanted stage {stageIndex}");
            }

            Shot($"lairs_arms_street_{stageIndex}");
        }

        await Wait(2.4);
        BarricadeArms? idle = FindArms(world.EntityParent(street.Id), door);
        if (idle == null || idle.ReachingNow)
        {
            fail("the arms stay out after the blows stop");
        }

        Shot("lairs_arms_street_idle");
    }

    // The manor gate pressed at by the dead (arms between its bars), and the back doors drawn as a patch of paving and as a patch of room wall, barricaded and hammered.
    private async Task LairMoreArms(GameWorld world, Action<string> fail)
    {
        ManorGrounds manor = world.City.Manor;
        world.DebugTeleport(manor.StreetZone, new Vector2(manor.StreetGateX - 110f, CityMap.LaneY + 30f));
        await Wait(1.5);
        for (int hit = 0; hit < 8; hit++)
        {
            world.BashGate(manor.StreetZone, 0f, new Vector2(manor.StreetGateX, CityMap.BaseY + 20f));
            await Wait(0.2);
        }

        int reaching = GetTree().Root.FindChildren("*", "Node2D", true, false).Count(n => n is BarricadeArms { ReachingNow: true, Door.MaxHealth: > 1000f } && ((BarricadeArms)n).IsVisibleInTree());
        GD.Print($"gate arms reaching={reaching}");
        if (reaching == 0)
        {
            fail("the manor gate shows no arms while it is hammered");
        }

        Shot("lairs_arms_gate");
        await Wait(2.4);

        foreach (bool room in new[] { false, true })
        {
            GateInfo? back = world.City.Gates.FirstOrDefault(g => g.Kind == GateKind.BackDoor && g.HasDoor && world.City.Zones[g.ZoneId].IsRoom == room);
            if (back == null)
            {
                GD.Print($"no back door in a {(room ? "room" : "street")}");
                continue;
            }

            DoorState door = world.Door(back.DoorId);
            door.Open = false;
            while (door.AddBarricade())
            {
            }

            ZoneInfo zone = world.City.Zones[back.ZoneId];
            Vector2 arrival = zone.Arrival(back);
            world.DebugTeleport(zone.Id, new Vector2(Math.Max(60f, arrival.X - 60f), arrival.Y));
            await Wait(1.5);
            for (int hit = 0; hit < 6; hit++)
            {
                world.BashDoor(back.DoorId, zone.Id, 0f, new Vector2(back.Position, arrival.Y));
                await Wait(0.2);
            }

            BarricadeArms? arms = FindArms(world.EntityParent(zone.Id), door);
            GD.Print($"back door room={room} zone={zone.Id} reaching={arms?.ReachingNow}");
            if (arms == null || !arms.ReachingNow)
            {
                fail($"the back door of a {(room ? "room" : "street")} shows no arms while it is hammered");
            }

            Shot($"lairs_arms_back_{(room ? "room" : "street")}");
            await Wait(2.4);
        }
    }

    private BarricadeArms? FindArms(Node root, DoorState door)
    {
        _ = root;
        foreach (Node node in GetTree().Root.FindChildren("*", "Node2D", true, false))
        {
            if (node is BarricadeArms arms && arms.Door == door && arms.IsVisibleInTree())
            {
                return arms;
            }
        }

        return null;
    }
}
