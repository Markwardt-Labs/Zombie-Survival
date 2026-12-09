namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>The second half of the two peer parity run (`--part=host|client`, from <see cref="CoopParity"/>): hand tools and field uses, the wear and blood of a weapon in the hand, the zombie kinds of the last rounds, a pitcher's bricks, a burning body, lair guards and a buried gnawer, and the arms at a barricaded door. One peer acts and the other samples what it sees, then they swap where it matters; every line is printed as `COOPPARITY` so the two logs can be set side by side.</summary>
    private async Task CoopParity2(GameWorld world, string role, PlayerActor other, ZoneInfo street, bool host, Vector2 home)
    {
        // Hand tools: the host uses each, then the client does, and the other peer must see the same tool in the hands.
        (string Item, CrewTool Tool)[] uses = [("water", CrewTool.Bottle), ("beans", CrewTool.Tin), ("whistle", CrewTool.Whistle), ("flare", CrewTool.Flare), ("", CrewTool.Rod), ("", CrewTool.Coil)];
        for (int round = 0; round < 2; round++)
        {
            bool acts = host == (round == 0);
            for (int i = 0; i < uses.Length; i++)
            {
                double at = 26.0 + (round * 10.0) + (i * 1.6);
                await CoopAt(at);
                (string item, CrewTool tool) = uses[i];
                if (acts)
                {
                    if (item.Length > 0)
                    {
                        world.DebugWound(0.6f, false);
                        world.DebugGive(item, 1);
                        world.DebugUseItem(item);
                        GD.Print($"COOPPARITY note {role} used {item}, own hands show {world.Local.WorkTool}");
                    }
                    else
                    {
                        world.Local.StartWork(tool, tool == CrewTool.Rod ? 1.0f : 0.7f, tool != CrewTool.Rod);
                    }
                }

                bool seen = false;
                bool shot = false;
                while (Time.GetUnixTimeFromSystem() < coopZero + at + 1.4)
                {
                    seen |= !acts && other.WorkTool == tool;
                    if (!acts && !shot && other.WorkTool == tool && Time.GetUnixTimeFromSystem() > coopZero + at + 0.25)
                    {
                        shot = true;
                        Crop(world, $"cp_{role}_tool_{tool}", other.Position + new Vector2(0f, -14f), 34f, 34f, 5);
                    }

                    await Wait(0.05);
                }

                if (!acts)
                {
                    CoopCheck(role, seen, $"the {(round == 0 ? "host" : "client")}'s {tool} is seen in the hands: {seen}");
                }
            }
        }

        // The wear and the blood of a weapon in the hand: the worn stage rides the tells, the mods ride the weapon code.
        for (int round = 0; round < 2; round++)
        {
            bool acts = host == (round == 0);
            double at = 47.0 + (round * 3.0);
            await CoopAt(at);
            if (acts)
            {
                world.DebugGive("axe", 1);
                int slot = Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "axe");
                world.Local.Bag.Slots[slot] = world.Local.Bag.Slots[slot]! with { Durability = Math.Max(1, ItemCatalog.Get("axe").Durability / 25), Mods = "sharpened" };
                world.Local.Bag.Equip(slot);
                world.BagChanged();
                world.Local.Bloody(30f);
                world.Local.RefreshFrames();
            }

            await CoopAt(at + 1.6);
            if (!acts)
            {
                int wear = ModLook.WearOf(other.WeaponCode);
                bool bloody = ModLook.BloodyOf(other.WeaponCode);
                CoopCheck(role, other.Weapon != WeaponStyle.None && wear == 3 && bloody, $"the {(round == 0 ? "host" : "client")}'s worn bloody axe: {other.Weapon} wear {wear} bloody {bloody}");
                Crop(world, $"cp_{role}_wear", other.Position + new Vector2(0f, -18f), 35f, 28f, 6);
            }
        }

        await CoopAt(53.0);
        if (host)
        {
            world.DebugClearZone(street.Id);
            if (world.Local.Bag.HeldSlot >= 0)
            {
                world.Local.Bag.Equip(world.Local.Bag.HeldSlot);
            }

            world.BagChanged();
        }

        // The zombie kinds of rounds 14 and 15, standing in a row: the same kind, variant and place on both peers.
        ZombieKind[] kinds = [ZombieKind.Welder, ZombieKind.Angler, ZombieKind.Orderly, ZombieKind.Pitcher, ZombieKind.Bellringer, ZombieKind.Shroud];
        await CoopAt(54.0);
        if (host)
        {
            world.Local.Health = 100f;
            world.DebugSpawnKinds(kinds, 60f, 34f, false);
        }

        await CoopAt(57.0);
        CoopShowZombies(world, role, kinds);
        Shot($"cp_{role}_kinds");
        if (host)
        {
            world.DebugClearZone(street.Id);
        }

        // A pitcher throws bricks at the players: the client must see the brick fly.
        await CoopAt(58.0);
        world.DebugTeleport(street.Id, new Vector2(home.X - 300f + (host ? 0f : 30f), CityMap.LaneY + (host ? 30f : 36f)));
        await CoopAt(59.0);
        if (host)
        {
            world.DebugSpawnKinds([ZombieKind.Pitcher], 150f, 30f, true);
        }

        double nextNote = 0.0;
        // The pitcher also throws on the marks of the script: where its own legs take it depends on frame times, and this part is about the brick being seen on both peers.
        double nextThrow = coopZero + 61.0;

        int bricks = 0;
        bool shotBrick = false;
        while (Time.GetUnixTimeFromSystem() < coopZero + 69.0)
        {
            if (host && Time.GetUnixTimeFromSystem() > nextThrow)
            {
                nextThrow += 1.5;
                if (world.Zombies.Values.FirstOrDefault(z => z.Kind == ZombieKind.Pitcher && z.Alive) is { } thrower)
                {
                    world.DebugThrowBrick(thrower, world.Local.Position);
                }
            }

            int flying = GetTree().Root.FindChildren("*", "Node2D", true, false).Count(n => n is ThrownDebris);
            bricks = Math.Max(bricks, flying);
            if (host && Time.GetUnixTimeFromSystem() > nextNote)
            {
                nextNote = Time.GetUnixTimeFromSystem() + 1.0;
                ZombieActor? pitcher = world.Zombies.Values.FirstOrDefault(z => z.Kind == ZombieKind.Pitcher);
                GD.Print($"COOPPARITY note host pitcher {(pitcher == null ? "gone" : $"{pitcher.State} at {pitcher.Position} host at {world.Local.Position} aggro {pitcher.Aggro}")} bricks {world.BricksInFlight}");
            }

            if (flying > 0 && !shotBrick)
            {
                shotBrick = true;
                Shot($"cp_{role}_brick");
            }

            await Wait(0.05);
        }

        CoopCheck(role, bricks >= 1, $"a thrown brick is in the air on this peer: {bricks} (host counts {world.BricksInFlight} in flight now)");
        await CoopAt(69.5);
        if (host)
        {
            world.DebugClearZone(street.Id);
            world.Local.Health = 100f;
        }

        // A zombie standing in a fire burns on both peers.
        await CoopAt(70.0);
        world.DebugTeleport(street.Id, home + new Vector2(host ? -60f : 20f, host ? 0f : 6f));
        await CoopAt(71.0);
        if (host)
        {
            world.DebugSpawnAt(street.Id, home + new Vector2(10f, 14f), 1, false);
            world.DebugStartPatch(street.Id, home + new Vector2(10f, 14f), GadgetRules.ThrowMolotov);
        }

        bool burning = false;
        bool burnShot = false;
        while (Time.GetUnixTimeFromSystem() < coopZero + 74.0)
        {
            bool now = world.Zombies.Values.Any(z => z.Zone == street.Id && z.Burning);
            burning |= now;
            if (now && !burnShot)
            {
                burnShot = true;
                Shot($"cp_{role}_burn");
            }

            await Wait(0.05);
        }

        CoopCheck(role, burning, $"a burning zombie was seen on this peer: {world.Zombies.Values.Count(z => z.Zone == street.Id)} zombies now");
        await CoopAt(78.0);
        Shot($"cp_{role}_burn_late");
        if (host)
        {
            world.DebugClearZone(street.Id);
        }

        // A lair: the guard in its pen and a buried gnawer must stand in the same places on both peers.
        world.DebugGroup = 5;
        ZoneInfo lairStreet = world.City.Zones.First(z => z.Kind == ZoneKind.Street && z.Id > 0 && LairPlan.Sites(z, world.City.Rubble, world.Seed).Any(s => s.Prop != "rubble"));
        LairSite pen = LairPlan.Sites(lairStreet, world.City.Rubble, world.Seed).First(s => s.Prop != "rubble");
        await CoopAt(79.0);
        world.DebugTeleport(lairStreet.Id, new Vector2(Math.Max(60f, pen.Spot.X - 160f), pen.Spot.Y + (host ? 14f : 22f)));
        await CoopAt(83.0);
        if (host)
        {
            world.DebugTickLairSites();
        }

        await CoopAt(86.0);
        ZombieActor? guard = world.Zombies.Values.Where(z => z.Zone == lairStreet.Id && z.Kind == pen.Kind).OrderBy(z => z.Position.DistanceTo(pen.Spot)).FirstOrDefault();
        CoopCheck(role, guard != null && guard.Position.DistanceTo(pen.Spot) < LairPlan.Leash + 60f, $"the {pen.Kind} guard of the {pen.Prop} on street {lairStreet.Id}: {(guard == null ? "none" : guard.Position.ToString())} at {pen.Spot}");
        GD.Print($"COOPPARITY lair {role} {pen.Prop} {pen.Kind} guard={(guard == null ? "none" : $"{guard.Position} variant={guard.Variant} state={guard.State}")}");
        Shot($"cp_{role}_lair");

        ZoneInfo? gnawStreet = world.City.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && LairPlan.BuriesGnawers(z.District) && LairPlan.Sites(z, world.City.Rubble, world.Seed).Any(s => s.Kind == ZombieKind.Gnawer));
        if (gnawStreet != null)
        {
            LairSite site = LairPlan.Sites(gnawStreet, world.City.Rubble, world.Seed).First(s => s.Kind == ZombieKind.Gnawer);
            await CoopAt(87.0);
            world.DebugTeleport(gnawStreet.Id, new Vector2(Math.Max(60f, site.Spot.X - 100f), site.Spot.Y + (host ? 6f : 14f)));
            // The sprints and the passes along lair streets before this may or may not have walked into this gnawer, which spends it, so the lairs of the street start over.
            await CoopAt(90.0);
            if (host)
            {
                world.DebugResetLairSites(gnawStreet.Id);
            }

            await CoopAt(91.0);
            if (host)
            {
                world.DebugTickLairSites();
            }

            await CoopAt(93.0);
            ZombieActor? buried = world.Zombies.Values.Where(z => z.Zone == gnawStreet.Id && z.Kind == ZombieKind.Gnawer).OrderBy(z => z.Position.DistanceTo(site.Spot)).FirstOrDefault();
            CoopCheck(role, buried != null && buried.State == ZombieState.Dormant && buried.BuriedNow, $"a buried gnawer on street {gnawStreet.Id}: {(buried == null ? "none" : $"{buried.State} mound {buried.BuriedNow}")}");
            Shot($"cp_{role}_gnawer_a");
            await CoopAt(93.5);
            if (host && buried != null)
            {
                world.DebugTeleport(gnawStreet.Id, buried.Position + new Vector2(-30f, 4f));
            }

            await CoopAt(96.0);
            ZombieActor? burst = world.Zombies.Values.Where(z => z.Zone == gnawStreet.Id && z.Kind == ZombieKind.Gnawer).OrderBy(z => z.Position.DistanceTo(site.Spot)).FirstOrDefault();
            CoopCheck(role, burst != null && burst.State != ZombieState.Dormant, $"the gnawer burst out: {burst?.State.ToString() ?? "none"}");
            Shot($"cp_{role}_gnawer_b");
            if (host)
            {
                world.DebugClearZone(gnawStreet.Id);
            }
        }

        // Arms at a barricaded door: the host bashes, the client must see the arms reach and the planks wear.
        ZoneInfo doorStreet = world.City.Zones.First(z => z.Kind == ZoneKind.Street && z.Id > 0 && world.City.Buildings.Any(b => b.Street == z.Id && !b.IsManor && b.FrontGate >= 0));
        BuildingInfo building = world.City.Buildings.First(b => b.Street == doorStreet.Id && !b.IsManor && b.FrontGate >= 0);
        GateInfo gate = world.City.Gates[building.FrontGate];
        await CoopAt(97.0);
        world.DebugTeleport(doorStreet.Id, new Vector2(gate.Position - (host ? 70f : 40f), CityMap.LaneY + (host ? 30f : 36f)));
        if (host)
        {
            DoorState door = world.Door(gate.DoorId);
            door.Open = false;
            while (door.AddBarricade())
            {
            }

            world.DebugBroadcastDoor(gate.DoorId);
        }

        await CoopAt(101.0);
        bool reached = false;
        int deepest = 0;
        for (int hit = 0; hit < 10; hit++)
        {
            if (host)
            {
                world.BashDoor(gate.DoorId, doorStreet.Id, world.Door(gate.DoorId).MaxHealth * 0.08f, new Vector2(gate.Position, CityMap.BaseY + 20f));
            }

            await Wait(0.3);
            BarricadeArms? arms = FindArms(world.EntityParent(doorStreet.Id), world.Door(gate.DoorId));
            reached |= arms is { ReachingNow: true };
            deepest = Math.Max(deepest, arms?.StageNow ?? 0);
            if (hit == 8)
            {
                Shot($"cp_{role}_arms");
            }
        }

        CoopCheck(role, reached && deepest >= 1, $"arms reach and planks wear at the barricaded door: reached {reached} stage {deepest} health {world.Door(gate.DoorId).Health:0}");
        await CoopAt(106.0);
    }

    // Prints what a peer sees of each kind in the row, sorted by kind, so the two logs compare line by line.
    private void CoopShowZombies(GameWorld world, string role, ZombieKind[] kinds)
    {
        foreach (ZombieKind kind in kinds)
        {
            ZombieActor? zombie = world.Zombies.Values.Where(z => z.Kind == kind).OrderBy(z => z.Position.X).FirstOrDefault();
            CoopCheck(role, zombie != null && zombie.Visible, $"{kind} stands in the row: {(zombie == null ? "none" : $"variant {zombie.Variant} state {zombie.State} at {zombie.Position} visible {zombie.Visible}")}");
        }
    }
}
