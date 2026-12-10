namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly Vector2I audit19CellSize = new(360, 270);

    private static readonly int audit19Rows = 5;

    private readonly List<Image> audit19Cells = [];

    private int audit19Page;

    private string audit19Prefix = "a19";

    /// <summary>An independent before and after check of the in-world signs of mechanics: every case shoots the same crop with the state off, on and off again, three to a row, and prints how much of the crop changed. `--part=fig,zombie,base,world,projects` picks parts, `--only=name,name` picks cases; sheets are `a19_PART_N.png`, and `--full` also saves the whole frame of every case.</summary>
    private async Task Audit19(GameWorld world)
    {
        HashSet<string> parts = [.. arguments.GetValueOrDefault("part", "fig,zombie,base,world,projects").Split(',')];
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.DebugMarkStory(StoryCatalog.All.Select(b => b.Id));
        world.DebugHoldEvent(WorldEventKind.None);
        world.DebugHeal();
        await Wait(0.5);
        foreach ((string part, Func<GameWorld, Task> run) in new (string, Func<GameWorld, Task>)[] { ("fig", Audit19Figures), ("zombie", Audit19Zombies), ("base", Audit19Base), ("world", Audit19World), ("projects", Audit19Projects) })
        {
            if (!parts.Contains(part))
            {
                continue;
            }

            audit19Prefix = $"a19_{part}";
            audit19Page = 0;
            if (world.Local.Dead)
            {
                world.Local.Revive(world.Local.Position, world.Local.Zone, 100f);
            }

            await run(world);
            Audit19Save();
        }

        GD.Print("audit19 done");
    }

    private bool Audit19Wants(string name)
        => !arguments.TryGetValue("only", out string? list) || list.Split(',').Contains(name);

    private Image Audit19Crop(GameWorld world, Vector2 at, Vector2 half)
    {
        Image frame = GetViewport().GetTexture().GetImage();
        float scale = frame.GetWidth() / 640f;
        Vector2 center = (at - world.DebugCameraCenter + new Vector2(320f, 180f)) * scale;
        int width = Math.Min(frame.GetWidth(), (int)(half.X * 2f * scale));
        int height = Math.Min(frame.GetHeight(), (int)(half.Y * 2f * scale));
        Rect2I rect = new((int)Math.Clamp(center.X - (width / 2f), 0f, frame.GetWidth() - width), (int)Math.Clamp(center.Y - (height / 2f), 0f, frame.GetHeight() - height), width, height);
        Image piece = frame.GetRegion(rect);
        piece.Convert(Image.Format.Rgba8);
        float fit = Math.Min(audit19CellSize.X / (float)width, audit19CellSize.Y / (float)height);
        piece.Resize((int)(width * fit), (int)(height * fit), Image.Interpolation.Nearest);
        return piece;
    }

    private static float Audit19Diff(Image a, Image b)
    {
        int changed = 0;
        int total = 0;
        for (int y = 0; y < Math.Min(a.GetHeight(), b.GetHeight()); y += 3)
        {
            for (int x = 0; x < Math.Min(a.GetWidth(), b.GetWidth()); x += 3)
            {
                Color p = a.GetPixel(x, y);
                Color q = b.GetPixel(x, y);
                total++;
                if (Math.Abs(p.R - q.R) + Math.Abs(p.G - q.G) + Math.Abs(p.B - q.B) > 0.12f)
                {
                    changed++;
                }
            }
        }

        return total == 0 ? 0f : changed / (float)total;
    }

    // One case: the crop with the state off, then on, then off again (when it can be undone).
    private async Task Audit19Case(GameWorld world, string name, Func<Vector2> focus, Vector2 half, Func<Task> on, Func<Task>? off)
    {
        if (!Audit19Wants(name))
        {
            return;
        }

        // Raids and time spent standing about draw zombies, which would cover the picture or kill the player.
        if (audit19Prefix != "a19_zombie")
        {
            world.DebugClearZone(world.Local.Zone);
            world.DebugHeal();
        }

        Image before = Audit19Crop(world, focus(), half);
        await on();
        Image after = Audit19Crop(world, focus(), half);
        if (arguments.ContainsKey("full"))
        {
            Shot($"a19_full_{name}");
        }

        Image? back = null;
        if (off != null)
        {
            await off();
            back = Audit19Crop(world, focus(), half);
        }

        int row = audit19Cells.Count / 3;
        GD.Print($"AUDIT19 {audit19Prefix}_{audit19Page} row {row} {name}: on {Audit19Diff(before, after):P0} back {(back == null ? "-" : Audit19Diff(before, back).ToString("P0", System.Globalization.CultureInfo.InvariantCulture))}");
        audit19Cells.Add(before);
        audit19Cells.Add(after);
        audit19Cells.Add(back ?? Image.CreateEmpty(8, 8, false, Image.Format.Rgba8));
        if (audit19Cells.Count >= audit19Rows * 3)
        {
            Audit19Save();
        }
    }

    private void Audit19Save()
    {
        if (audit19Cells.Count == 0)
        {
            return;
        }

        int rows = audit19Cells.Count / 3;
        Image sheet = Image.CreateEmpty((audit19CellSize.X * 3) + 16, (audit19CellSize.Y + 8) * rows, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.9f, 0.1f, 0.8f));
        for (int i = 0; i < audit19Cells.Count; i++)
        {
            Image cell = audit19Cells[i];
            sheet.BlitRect(cell, new Rect2I(Vector2I.Zero, cell.GetSize()), new Vector2I((i % 3) * (audit19CellSize.X + 8), (i / 3) * (audit19CellSize.Y + 8)));
        }

        sheet.SavePng($"{output}/{audit19Prefix}_{audit19Page}.png");
        audit19Page++;
        audit19Cells.Clear();
    }

    private ZoneInfo Audit19Street(GameWorld world)
        => world.City.Zones.First(z => z.Kind == ZoneKind.Street && z.Id != world.City.Manor.StreetZone);

    private async Task Audit19Figures(GameWorld world)
    {
        ZoneInfo street = Audit19Street(world);
        Vector2 at = new(street.Width / 2f, CityMap.LaneY + 24f);
        world.DebugClearZone(street.Id);
        world.DebugTeleport(street.Id, at);
        await Wait(1.2);
        Vector2 Focus() => world.Local.Position + new Vector2(0f, -22f);
        Vector2 half = new(36f, 27f);

        async Task Calm()
        {
            world.Vitals.Clear();
            world.Illness.Load(0f);
            world.DebugHoldEvent(WorldEventKind.None);
            world.DebugHeal();
            await Wait(0.9);
        }

        async Task Vital(VitalKind kind)
            => await Audit19Case(world, kind.ToString().ToLowerInvariant(), Focus, half, async () =>
            {
                world.Vitals.Start(new VitalEffect(kind, 60f, 0.001f));
                await Wait(1.1);
            }, Calm);

        foreach (VitalKind kind in Enum.GetValues<VitalKind>())
        {
            await Vital(kind);
        }

        await Audit19Case(world, "sick", Focus, half, async () =>
        {
            world.Illness.Sicken(60f);
            await Wait(1.2);
        }, Calm);
        await Audit19Case(world, "poison", Focus, half, async () =>
        {
            world.PoisonPlayer(world.Local, 0.01f, 2.5f);
            await Wait(1.1);
        }, async () =>
        {
            await Wait(3f);
            world.DebugHeal();
        });
        foreach ((string name, WorldEventKind weather) in new[] { ("coldsnap", WorldEventKind.ColdSnap), ("heatwave", WorldEventKind.Heatwave), ("rainwet", WorldEventKind.Thunderstorm) })
        {
            await Audit19Case(world, name, Focus, half, async () =>
            {
                world.DebugHoldEvent(weather);
                await Wait(1.4);
            }, Calm);
        }

        await Audit19Case(world, "rainponcho", Focus, half, async () =>
        {
            world.DebugGive("poncho", 1);
            world.DebugHoldEvent(WorldEventKind.Thunderstorm);
            await Wait(1.4);
        }, async () =>
        {
            world.Local.Bag.Remove("poncho", 1);
            await Calm();
        });
        await Audit19Case(world, "slowed", Focus, half, async () =>
        {
            world.Local.Slow(5f);
            await Wait(1.5);
        }, async () =>
        {
            await Wait(5f);
        });
        await Audit19Case(world, "winded", Focus, half, async () =>
        {
            for (int i = 0; i < 4 && !world.Local.Winded; i++)
            {
                Input.ActionPress(GameInput.Sprint);
                Input.ActionPress(i % 2 == 0 ? GameInput.Right : GameInput.Left);
                await Wait(2.6);
                Input.ActionRelease(GameInput.Right);
                Input.ActionRelease(GameInput.Left);
            }

            Input.ActionRelease(GameInput.Sprint);
            await Wait(0.5);
            GD.Print($"audit19 winded={world.Local.Winded}");
        }, async () =>
        {
            await Wait(8f);
        });
        await Audit19Case(world, "crouch", Focus, half, async () =>
        {
            Input.ActionPress(GameInput.Crouch);
            await Wait(1.0);
        }, async () =>
        {
            Input.ActionRelease(GameInput.Crouch);
            await Wait(0.8);
        });
        world.Lighting.Cycle.Set(23f);
        await Wait(1.4);
        await Audit19Case(world, "shade_night", Focus, half, async () =>
        {
            Input.ActionPress(GameInput.Crouch);
            await Wait(1.2);
        }, async () =>
        {
            Input.ActionRelease(GameInput.Crouch);
            await Wait(1.2);
        });
        await Audit19Case(world, "flashlight_low", Focus, new Vector2(90f, 55f), async () =>
        {
            world.DebugGive("flashlight", 1);
            world.ToggleFlashlight();
            await Wait(1.0);
            world.Local.BeamSeconds = 6f;
            await Wait(0.2);
        }, async () =>
        {
            world.Local.BeamSeconds = 999f;
            world.ToggleFlashlight();
            await Wait(0.8);
        });
        world.Lighting.Cycle.Set(12f);
        await Wait(1.2);
        await Audit19Case(world, "gasmask_helmet", Focus, half, async () =>
        {
            world.Local.Bag.Worn[0] = new ItemStack { Id = "gasmask", Durability = 20 };
            world.DebugGive("bandage", 1);
            await Wait(0.8);
        }, async () =>
        {
            world.Local.Bag.Worn[0] = null;
            world.DebugGive("bandage", 1);
            await Wait(0.8);
        });
        foreach (string weapon in new[] { "bat", "axe" })
        {
            world.DebugGive(weapon, 1);
            world.Local.Bag.Equip(Array.FindIndex(world.Local.Bag.Slots, s => s?.Id == weapon));
            world.DebugGive("bandage", 1);
            await Wait(0.8);
            await Audit19Case(world, $"wear_{weapon}", Focus, half, async () =>
            {
                world.Local.Bag.Wear(world.Local.Bag.Equipped!.Durability - 2);
                world.DebugGive("bandage", 1);
                await Wait(1.0);
            }, async () =>
            {
                world.Local.Bag.RepairHeld();
                world.DebugGive("bandage", 1);
                await Wait(0.8);
            });
        }
    }

    private async Task Audit19Zombies(GameWorld world)
    {
        ZoneInfo street = Audit19Street(world);
        Vector2 at = new((street.Width / 2f) - 300f, CityMap.LaneY + 30f);
        world.DebugClearZone(street.Id);
        world.DebugTeleport(street.Id, at);
        await Wait(1.2);
        Vector2 spot = at + new Vector2(120f, -4f);
        ZombieActor? zombie = null;

        async Task<ZombieActor> Fresh(ZombieKind kind)
        {
            world.DebugClearZone(street.Id);
            ZombieActor made = world.DebugSpawnKinds([kind], spot.X - at.X, 30f, false)[0];
            made.Position = spot;
            await Wait(0.6);
            return made;
        }

        Vector2 Focus() => (zombie != null && IsInstanceValid(zombie) ? zombie.Position : spot) + new Vector2(0f, -24f);
        Vector2 half = new(36f, 27f);
        foreach (int stage in new[] { 1, 2, 3 })
        {
            zombie = await Fresh(ZombieKind.Walker);
            await Audit19Case(world, $"alert_stage{stage}", Focus, half, async () =>
            {
                zombie.DebugAlert(stage);
                await Wait(0.5);
            }, null);
        }

        zombie = await Fresh(ZombieKind.Walker);
        await Audit19Case(world, "wounded", Focus, half, async () =>
        {
            world.DebugHit(zombie, 40f);
            await Wait(1.5);
        }, null);
        // A puppet zombie, since the doubt of a chase is what the host sends: it shows what a client shows.
        world.DebugClearZone(street.Id);
        zombie = new ZombieActor(world, 5000, ZombieKind.Walker, 2, street.Id, true);
        world.EntityParent(street.Id).AddChild(zombie);
        zombie.Position = spot;
        zombie.ApplySnapshot(spot, street.Id, ZombieState.Wander, false, 1f);
        await Wait(0.6);
        await Audit19Case(world, "doubt", Focus, half, async () =>
        {
            zombie.ApplySnapshot(spot, street.Id, ZombieState.Chase, false, 1f);
            zombie.ApplyTellBits(2);
            await Wait(0.9);
        }, null);
        zombie.QueueFree();
        zombie = await Fresh(ZombieKind.Revenant);
        await Audit19Case(world, "revenant_crippled", Focus, half, async () =>
        {
            world.DebugHit(zombie, 60f);
            await Wait(1.2);
        }, null);
        zombie = await Fresh(ZombieKind.Walker);
        await Audit19Case(world, "difficulty_nightmare", Focus, half, async () =>
        {
            world.DebugSetDifficulty(DifficultyLevel.Nightmare);
            zombie = await Fresh(ZombieKind.Walker);
        }, async () =>
        {
            world.DebugSetDifficulty(DifficultyLevel.Normal);
            zombie = await Fresh(ZombieKind.Walker);
        });
        world.DebugClearZone(street.Id);
    }

    private async Task Audit19Base(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        world.DebugCampaign(c => c.SetBase(manor.Id));
        string[] projects =
        [
            BaseProjects.Kitchen, BaseProjects.Garden, BaseProjects.Workbench, BaseProjects.Laboratory, BaseProjects.FuelStore,
            BaseProjects.BunkRoom, BaseProjects.FeastTable, BaseProjects.Memorial, BaseProjects.RainCollector, BaseProjects.Palisade, BaseProjects.ElectricFence,
        ];
        world.DebugCampaign(c =>
        {
            foreach (string id in projects)
            {
                c.AddProject(id);
            }
        });
        world.DebugRecruit(6);
        world.DebugForceRoles(SurvivorRole.Guard, SurvivorRole.Crafter, SurvivorRole.Medic, SurvivorRole.Farmer, SurvivorRole.Engineer, SurvivorRole.Farmer);
        await Wait(3.4);
        GD.Print($"audit19 base skipped {string.Join(",", world.BaseSkipped.Select(s => s.Prop))}");

        async Task<bool> Go(BaseProp prop)
        {
            BaseSpot? found = world.BaseSpots.Where(s => s.Prop == prop).Cast<BaseSpot?>().FirstOrDefault();
            if (found is not { } spot)
            {
                GD.Print($"AUDIT19 FAIL no spot for {prop}");
                return false;
            }

            world.DebugClearZone(spot.Zone);
            world.DebugTeleport(spot.Zone, new Vector2(spot.Foot.X, Math.Min(spot.Foot.Y + 44f, city.Zones[spot.Zone].Floor.End.Y - 10f)));
            world.EndTalk(null);
            await Wait(3.4);
            return true;
        }

        Vector2 Foot(BaseProp prop) => world.BaseSpots.First(s => s.Prop == prop).Foot + new Vector2(0f, -22f);
        Vector2 half = new(48f, 36f);

        async Task PropCase(string name, BaseProp prop, Func<Task> on, Func<Task>? off, Vector2? size = null)
        {
            if (Audit19Wants(name) && await Go(prop))
            {
                await Audit19Case(world, name, () => Foot(prop), size ?? half, on, off);
            }
        }

        foreach (string id in world.Manor.Stash.Keys.ToList())
        {
            world.Manor.Take(id, world.Manor.Stash[id]);
        }

        await PropCase("stash_stock", BaseProp.Stash, async () =>
        {
            world.DebugStash("beans", 60);
            await Wait(1.0);
        }, null);
        await PropCase("stash_spoil", BaseProp.Stash, async () =>
        {
            world.DebugStash("eggs", 30);
            await Wait(3.4);
        }, async () =>
        {
            world.Manor.Take("eggs", 30);
            await Wait(3.4);
        });
        await PropCase("stash_loss", BaseProp.Stash, async () =>
        {
            world.Manor.Take("beans", 55);
            await Wait(0.8);
        }, null);
        await PropCase("fuel_stock", BaseProp.FuelStore, async () =>
        {
            world.DebugStash("fuel", 6);
            await Wait(1.0);
        }, async () =>
        {
            world.Manor.Take("fuel", 6);
            await Wait(1.0);
        });
        world.Lighting.Cycle.Set(8f);
        await PropCase("crop_growth", BaseProp.Planters, async () =>
        {
            world.Lighting.Cycle.Set(18f);
            await Wait(3.4);
        }, null);
        world.Lighting.Cycle.Set(10f);
        await PropCase("stove_cook", BaseProp.Stove, async () =>
        {
            world.Lighting.Cycle.Set(12.4f);
            await Wait(3.4);
        }, async () =>
        {
            world.Lighting.Cycle.Set(10f);
            await Wait(3.4);
        });
        await PropCase("research_running", BaseProp.LabBench, async () =>
        {
            world.DebugStash("antiseptic", 20);
            world.DebugStash("chemicals", 20);
            world.DebugStash("electronics", 20);
            world.DebugCampaign(c => c.StartResearch(ZombiePower.ThickSkin));
            await Wait(3.4);
        }, null);
        await PropCase("research_done", BaseProp.LabBench, async () =>
        {
            world.DebugCampaign(c => c.Load(c.ToData() with { Powers = [.. Enum.GetValues<ZombiePower>().Take(5).Select(p => p.ToString())], Researching = null }, city.Buildings.Count));
            await Wait(3.4);
        }, async () =>
        {
            world.DebugCampaign(c => c.Load(c.ToData() with { Powers = [], Researching = null }, city.Buildings.Count));
            await Wait(3.4);
        });
        await PropCase("feast_day", BaseProp.FeastTable, async () =>
        {
            world.SetBaseDayLook(BaseDayLook.Feast);
            await Wait(3.4);
        }, async () =>
        {
            world.SetBaseDayLook(BaseDayLook.None);
            await Wait(3.4);
        });
        await PropCase("funeral_day", BaseProp.Memorial, async () =>
        {
            world.SetBaseDayLook(BaseDayLook.Funeral);
            await Wait(3.4);
        }, async () =>
        {
            world.SetBaseDayLook(BaseDayLook.None);
            await Wait(3.4);
        });
        await PropCase("rain_barrel", BaseProp.RainBarrel, async () =>
        {
            world.DebugHoldEvent(WorldEventKind.Storm);
            await Wait(12f);
        }, null);
        world.DebugHoldEvent(WorldEventKind.None);
        world.Lighting.Cycle.Set(10f);
        await PropCase("bunk_sleepers", BaseProp.Bunk, async () =>
        {
            world.Lighting.Cycle.Set(23f);
            await Wait(3.4);
        }, async () =>
        {
            world.Lighting.Cycle.Set(10f);
            await Wait(3.4);
        });

        world.Lighting.Cycle.Set(12f);
        int street = city.Manor.StreetZone;
        Vector2 gate = new(city.Manor.StreetGateX, CityMap.LaneY);
        world.DebugClearZone(street);
        world.DebugTeleport(street, gate + new Vector2(-40f, 20f));
        await Wait(1.4);
        // The pennants, torn flags and rags of the base front hang high on the facade, well over the gate.
        Vector2 front = gate + new Vector2(0f, -140f);
        await Audit19Case(world, "escalation_tier", () => front, new Vector2(120f, 80f), async () =>
        {
            world.DebugStatus(s => s with { Tier = 5 });
            await Wait(3.4);
        }, async () =>
        {
            world.DebugStatus(s => s with { Tier = 0 });
            await Wait(3.4);
        });
        await Audit19Case(world, "faction_pennants", () => front, new Vector2(120f, 80f), async () =>
        {
            world.DebugSocialRanks(4, 4, 4, StandingTier.Trusted);
            await Wait(3.4);
        }, async () =>
        {
            world.DebugSocialRanks(0, 0, 0, StandingTier.Stranger);
            await Wait(3.4);
        });
        await Audit19Case(world, "raid_repelled", () => front, new Vector2(120f, 80f), async () =>
        {
            world.DebugStatus(s => s with { Stage = RaidStage.Held });
            await Wait(3.4);
            world.DebugClearZone(world.Local.Zone);
            await Wait(0.3);
        }, async () =>
        {
            world.DebugStatus(s => s with { Stage = RaidStage.Quiet });
            await Wait(3.4);
        });
        await Audit19Case(world, "gate_damaged", () => gate + new Vector2(0f, -40f), new Vector2(70f, 50f), async () =>
        {
            world.Manor.HitGate(world.Manor.MaxGateHealth * 0.75f);
            world.RefreshManorVisuals();
            await Wait(3.4);
        }, async () =>
        {
            world.Manor.GateHealth = world.Manor.MaxGateHealth;
            world.RefreshManorVisuals();
            await Wait(3.4);
        });
    }

    private async Task Audit19World(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(12f);

        // Building doors and fronts.
        BuildingInfo front = city.Buildings.First(b => !b.IsManor && b.Street == 1 && b.Infestation == Infestation.Horde && !world.IsPlaceBuilding(b.Id) && b.FrontGate >= 0);
        world.DebugClearZone(front.Street);
        world.DebugTeleport(front.Street, new Vector2(front.DoorX, CityMap.FloorTop + 40f));
        await Wait(1.4);
        Vector2 door = new(front.DoorX, CityMap.BaseY - 30f);
        DoorState state = world.Door(city.Gates[front.FrontGate].DoorId);
        await Audit19Case(world, "door_barricade", () => door, new Vector2(60f, 45f), async () =>
        {
            state.Barricade = 3;
            state.Health = state.MaxHealth;
            await Wait(0.9);
        }, async () =>
        {
            state.Barricade = 0;
            state.Health = state.MaxHealth;
            await Wait(0.9);
        });
        await Audit19Case(world, "door_broken", () => door, new Vector2(60f, 45f), async () =>
        {
            state.Health = 0f;
            await Wait(0.9);
        }, async () =>
        {
            state.Health = state.MaxHealth;
            await Wait(0.9);
        });
        await Audit19Case(world, "building_cleared", () => door, new Vector2(80f, 55f), async () =>
        {
            world.DebugMarkCleared(front.Id);
            await Wait(1.2);
        }, null);

        // Outposts, their keepers, and the route marks.
        int start = world.DebugRouteBase();
        BuildingInfo home = city.Buildings[start];
        BuildingInfo outpost = city.Buildings.Where(b => b.Street == home.Street && !b.IsManor && b.Id != start && !world.IsPlaceBuilding(b.Id)).OrderBy(b => Math.Abs(b.CenterX - home.CenterX)).First();
        world.DebugClearZone(outpost.Street);
        world.DebugTeleport(outpost.Street, new Vector2(outpost.DoorX + 40f, CityMap.FloorTop + 40f));
        await Wait(1.4);
        Vector2 post = new(outpost.DoorX, CityMap.BaseY - 20f);
        await Audit19Case(world, "outpost_claimed", () => post, new Vector2(80f, 55f), async () =>
        {
            world.DebugClaim(outpost.Id);
            await Wait(1.4);
        }, null);
        await Audit19Case(world, "outpost_keeper", () => post, new Vector2(80f, 55f), async () =>
        {
            GD.Print($"AUDIT19 keepers {world.DebugKeepers(world.Campaign.Outposts.Count)} of {world.Campaign.Outposts.Count}");
            await Wait(3.4);
        }, null);
        await Audit19Case(world, "route_blocked", () => post + new Vector2(0f, 40f), new Vector2(110f, 65f), async () =>
        {
            world.DebugRouteIncident(RouteIncident.Blocked, outpost.Id);
            await Wait(1.4);
        }, null);
        await Audit19Case(world, "route_theft", () => post + new Vector2(0f, 40f), new Vector2(110f, 65f), async () =>
        {
            world.DebugStash("beans", 60);
            world.DebugRouteIncident(RouteIncident.Theft, outpost.Id);
            await Wait(1.0);

        }, null);
        await Audit19Case(world, "outpost_lost", () => post, new Vector2(80f, 55f), async () =>
        {
            world.DebugCampaign(c => c.LoseOutpost(outpost.Id));
            await Wait(1.4);
        }, null);

        // The wandering trader stall: price trend and reputation.
        ZoneInfo street = Audit19Street(world);
        world.DebugClearZone(street.Id);
        float x = (street.Width / 2f) + 60f;
        world.DebugTeleport(street.Id, new Vector2(x - 70f, CityMap.LaneY + 10f));
        world.DebugTrader(street.Id, x);
        await Wait(1.6);
        (int Zone, Vector2 Position)? spot = world.DebugTraderSpot;
        TraderActor? stall = world.DebugTraderActor;
        if (spot != null && stall != null)
        {
            Vector2 at = spot.Value.Position;
            world.DebugTeleport(street.Id, at + new Vector2(-70f, 8f));
            await Wait(1.0);
            await Audit19Case(world, "price_dear", () => at + new Vector2(0f, -36f), new Vector2(80f, 55f), async () =>
            {
                int day = Enumerable.Range(1, 80).FirstOrDefault(d => SocialVisualRules.TrendOf(world.Seed, d, stall.Visit.Offers) == StallTrend.Up, 1);
                world.DebugNights(day - 1);
                stall.Redress();
                await Wait(0.9);
            }, null);
            await Audit19Case(world, "price_kind", () => at + new Vector2(0f, -36f), new Vector2(80f, 55f), async () =>
            {
                int day = Enumerable.Range(1, 80).FirstOrDefault(d => SocialVisualRules.TrendOf(world.Seed, d, stall.Visit.Offers) == StallTrend.Down, 1);
                world.DebugNights(day - 1);
                stall.Redress();
                await Wait(0.9);
            }, null);
            await Audit19Case(world, "reputation", () => at + new Vector2(0f, -36f), new Vector2(80f, 55f), async () =>
            {
                world.DebugSocialRanks(4, 0, 0, StandingTier.Trusted);
                stall.Redress();
                await Wait(1.2);
            }, async () =>
            {
                world.DebugSocialRanks(0, 0, 0, StandingTier.Stranger);
                stall.Redress();
                await Wait(1.2);
            });
        }

        world.DebugNights(0);

        // Weather over the street.
        world.DebugClearZone(street.Id);
        world.DebugTeleport(street.Id, new Vector2(street.Width / 2f, CityMap.LaneY + 24f));
        await Wait(1.2);
        Vector2 sky = new(street.Width / 2f, CityMap.BaseY - 40f);
        world.Lighting.Cycle.Set(23f);
        await Wait(1.4);
        foreach (WorldEventKind weather in new[] { WorldEventKind.PowerOutage, WorldEventKind.BrightMoon })
        {
            await Audit19Case(world, $"weather_{weather}".ToLowerInvariant(), () => sky, new Vector2(200f, 130f), async () =>
            {
                world.DebugHoldEvent(weather);
                await Wait(4.6);
            }, async () =>
            {
                world.DebugHoldEvent(WorldEventKind.None);
                await Wait(4.6);
            });
        }
    }

    // Every built project: the crop where each prop will stand, before and after all the projects are built.
    private async Task Audit19Projects(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        world.Lighting.Cycle.Set(12f);
        world.DebugCampaign(c => c.SetBase(manor.Id));
        await Wait(1.0);
        world.DebugCampaign(c =>
        {
            foreach (BaseProject project in BaseProjects.All)
            {
                c.AddProject(project.Id);
            }
        });
        await Wait(1.5);
        GD.Print($"audit19 all projects skipped {string.Join(",", world.BaseSkipped.Select(s => s.Prop))}");
        List<BaseSpot> spots = [.. world.BaseSpots.OrderBy(s => s.Zone).ThenBy(s => s.Foot.X)];
        List<Image> after = [];
        List<(BaseSpot Spot, Vector2 Camera)> views = [];
        foreach (BaseSpot spot in spots)
        {
            world.DebugClearZone(spot.Zone);
            world.DebugTeleport(spot.Zone, new Vector2(spot.Foot.X - 90f, Math.Min(spot.Foot.Y + 40f, city.Zones[spot.Zone].Floor.End.Y - 10f)));
            world.EndTalk(null);
            await Wait(0.9);
            after.Add(Audit19Crop(world, spot.Foot + new Vector2(0f, -24f), new Vector2(48f, 36f)));
            views.Add((spot, world.DebugCameraCenter));
        }

        int cols = 6;
        for (int page = 0; page * 30 < after.Count; page++)
        {
            int count = Math.Min(30, after.Count - (page * 30));
            Image sheet = Image.CreateEmpty((audit19CellSize.X + 6) * cols, (audit19CellSize.Y + 6) * ((count + cols - 1) / cols), false, Image.Format.Rgba8);
            sheet.Fill(new Color(0.9f, 0.1f, 0.8f));
            for (int i = 0; i < count; i++)
            {
                Image cell = after[(page * 30) + i];
                sheet.BlitRect(cell, new Rect2I(Vector2I.Zero, cell.GetSize()), new Vector2I((i % cols) * (audit19CellSize.X + 6), (i / cols) * (audit19CellSize.Y + 6)));
                BaseSpot spot = views[(page * 30) + i].Spot;
                GD.Print($"AUDIT19 projects_{page} cell {i}: {spot.Prop} v{spot.Variant} zone {spot.Zone} foot {spot.Foot}");
            }

            sheet.SavePng($"{output}/a19_projects_{page}.png");
        }
    }
}
