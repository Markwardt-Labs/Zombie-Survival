namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shows tall props turning see-through: the player and a walker behind parked vehicles and behind tall furniture, solid and faded (`oc_street_N_a|b.png`, `oc_room_N_a|b.png`, --part=street|room|yard), and every container, foraging place and encounter piece that stands behind a tall prop, approached and aimed at (`oc_target_N.png`, --part=targets). Prints `OCCLUDE FAIL` lines.</summary>
    private async Task Occlude(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "all");
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(13f);
        world.Hud.Visible = false;
        int fails = 0;
        void Fail(string text)
        {
            fails++;
            GD.Print($"OCCLUDE FAIL {text}");
        }

        if (part is "all" or "street")
        {
            await OccludeStreet(world, Fail);
        }

        if (part is "all" or "room")
        {
            await OccludeRoom(world, Fail);
        }

        if (part is "all" or "yard")
        {
            await OccludeYard(world, Fail);
        }

        if (part is "all" or "targets")
        {
            await OccludeTargets(world, Fail);
        }

        GD.Print(fails == 0 ? "occlude: ok" : $"occlude: {fails} FAIL");
    }

    private async Task OccludeStreet(GameWorld world, Action<string> fail)
    {
        int shots = 0;
        HashSet<string> seen = [];
        foreach (ZoneInfo street in world.City.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            foreach (StreetProp prop in street.StreetProps)
            {
                StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                if (shots >= 3 || def.Height < 34 || def.Width < 40 || prop.Position.Y <= CityMap.LaneY + 8f || prop.Position.X < 400f || prop.Position.X > street.Width - 400f || seen.Contains(prop.Id))
                {
                    continue;
                }

                Vector2? behind = BehindSpot(street, prop.Position, def.FootDepth);
                if (behind is not { } spot)
                {
                    continue;
                }

                seen.Add(prop.Id);
                shots++;
                world.DebugClearZone(street.Id);
                world.DebugTeleport(street.Id, spot);
                world.DebugNoFade = true;
                await Wait(1.2);
                world.DebugClearZone(street.Id);
                world.DebugSpawn(1, ZombieKind.Walker, def.Width * 0.3f, false);
                await Wait(0.4);
                Shot($"oc_street_{shots}_a");
                world.DebugNoFade = false;
                await Wait(0.7);
                Shot($"oc_street_{shots}_b");
                ZoneView view = world.DebugView(street.Id);
                float left = view.DebugHidden(OcclusionRules.Box(world.Local.Position, 12f, 32f), world.Local.Position, true);
                GD.Print($"street {prop.Id} at={prop.Position} player={world.Local.Position} faded={view.FadedCount} left={left:0.00}");
                if (view.FadeAt(prop.Position) > 0.5f || left >= OcclusionRules.FigureShare)
                {
                    fail($"{prop.Id} stays solid over the player in street {street.Id}");
                }

                // Walking out from behind it brings it back.
                world.DebugClearZone(street.Id);
                world.DebugTeleport(street.Id, spot + new Vector2(def.Width + 60f, 0f));
                await Wait(0.8);
                if (view.FadeAt(prop.Position) < 0.999f)
                {
                    fail($"{prop.Id} stays see-through after the player left in street {street.Id}");
                    GD.Print(view.DebugWatched(prop.Position));
                }
            }
        }

        ZoneView last = world.DebugView(world.Local.Zone);
        System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 100; i++)
        {
            last.DebugHidden(OcclusionRules.Box(world.Local.Position, 12f, 32f), world.Local.Position, true);
        }

        GD.Print($"one look around costs {watch.Elapsed.TotalMilliseconds / 100.0:0.00} ms");
        if (shots == 0)
        {
            fail("no tall prop in a lower road lane");
        }
    }

    private async Task OccludeYard(GameWorld world, Action<string> fail)
    {
        // The trees of the manor yard stand tall enough to swallow whoever walks behind them.
        ZoneInfo yard = world.City.Zones[world.City.Manor.YardZone];
        YardDecor[] trees = [.. world.City.Manor.Scenery.Where(d => d.Kind == "tree").Take(2)];
        for (int i = 0; i < trees.Length; i++)
        {
            world.DebugTeleport(yard.Id, trees[i].Foot + new Vector2(8f, -14f));
            await Wait(1.2);
            Shot($"oc_yard_{i + 1}_b");
            float left = world.DebugView(yard.Id).DebugHidden(OcclusionRules.Box(world.Local.Position, 12f, 32f), world.Local.Position, true);
            GD.Print($"yard tree at={trees[i].Foot} player={world.Local.Position} left={left:0.00}");
            if (left >= OcclusionRules.FigureShare)
            {
                fail("the player stays hidden behind a yard tree");
            }
        }
    }

    private static Vector2? BehindSpot(ZoneInfo zone, Vector2 foot, int depth)
    {
        for (float back = depth + 3f; back < depth + 24f; back += 3f)
        {
            Vector2 spot = foot + new Vector2(-8f, -back);
            if (zone.CanStandBody(spot))
            {
                return spot;
            }
        }

        return null;
    }

    private async Task OccludeRoom(GameWorld world, Action<string> fail)
    {
        int shots = 0;
        HashSet<string> seen = [];
        foreach (ZoneInfo room in world.City.Zones.Where(z => z.IsRoom))
        {
            foreach (PlacedProp prop in room.Props)
            {
                if (shots >= 3 || prop.Def.Placement is PropPlacement.Wall or PropPlacement.Flat || prop.Def.Height < 36 || prop.Def.Width < 22 || seen.Contains(prop.Def.Id) || BehindSpot(room, new Vector2(prop.X, prop.FootY), prop.Def.FootDepth) is not { } spot)
                {
                    continue;
                }

                seen.Add(prop.Def.Id);
                shots++;
                world.DebugTeleport(room.Id, spot);
                world.DebugClearZone(room.Id);
                world.DebugNoFade = true;
                await Wait(1.2);
                Shot($"oc_room_{shots}_a");
                world.DebugNoFade = false;
                await Wait(0.7);
                Shot($"oc_room_{shots}_b");
                ZoneView view = world.DebugView(room.Id);
                float left = view.DebugHidden(OcclusionRules.Box(world.Local.Position, 12f, 32f), world.Local.Position, true);
                GD.Print($"room {prop.Def.Id} zone={room.Id} player={world.Local.Position} faded={view.FadedCount} left={left:0.00}");
                if (left >= OcclusionRules.FigureShare)
                {
                    fail($"the player stays hidden behind {prop.Def.Id} in room {room.Id}");
                }
            }
        }
    }

    // Every static thing a player can aim at that has a tall prop drawn over much of it: approached, it has to be visible when the marker points at it.
    private async Task OccludeTargets(GameWorld world, Action<string> fail)
    {
        List<(int Zone, string What, Vector2 Foot, float Height, Vector2 Use)> targets = [];
        foreach (ZoneInfo zone in world.City.Zones)
        {
            if (zone.Kind == ZoneKind.Street)
            {
                foreach (ContainerInfo container in zone.Containers)
                {
                    StreetProp prop = StreetContainers.PropOf(zone, container);
                    float height = StreetPropCatalog.Get(prop.Id).Height;
                    if (CoveredByStreetProp(zone, prop.Position, height))
                    {
                        targets.Add((zone.Id, $"container {prop.Id}", prop.Position, height, container.UsePoint));
                    }
                }

                foreach (ForageSite site in world.SitesIn(zone.Id))
                {
                    if (CoveredByStreetProp(zone, site.Position, 20f))
                    {
                        targets.Add((zone.Id, $"forage {site.Kind}", site.Position, 20f, site.Position + new Vector2(0f, -2f)));
                    }
                }

                foreach (EncounterPlan plan in world.StreetEncounters.InZone(zone.Id))
                {
                    if (CoveredByStreetProp(zone, plan.Anchor, 26f) || plan.Points.Values.Any(p => CoveredByStreetProp(zone, p, 26f)))
                    {
                        targets.Add((zone.Id, $"encounter {plan.Kind}", plan.Anchor, 26f, plan.Anchor + new Vector2(0f, 2f)));
                    }
                }
            }
            else if (zone.IsRoom)
            {
                foreach (ContainerInfo container in zone.Containers)
                {
                    PlacedProp prop = zone.Props[container.PropIndex];
                    Rect2 box = OcclusionRules.Box(new Vector2(prop.X, prop.FootY), 18f, Math.Min(48f, prop.Def.Height));
                    if (zone.Props.Any(p => p.Index != prop.Index && p.Def.Placement is not (PropPlacement.Wall or PropPlacement.Flat) && OcclusionRules.InFront(p.FootY, prop.FootY) && OcclusionRules.Box(new Vector2(p.X, p.FootY), p.Def.Width, p.Def.Height).Intersection(box).Area > box.Area * OcclusionRules.TargetShare))
                    {
                        targets.Add((zone.Id, $"container {prop.Def.Id}", new Vector2(prop.X, prop.FootY), prop.Def.Height, container.UsePoint));
                    }
                }
            }
        }

        GD.Print($"targets behind a tall prop: {targets.Count} ({string.Join(", ", targets.GroupBy(t => t.What.Split(' ')[0]).Select(g => $"{g.Key} {g.Count()}"))})");
        int shot = 0;
        int most = int.Parse(arguments.GetValueOrDefault("count", "24"), System.Globalization.CultureInfo.InvariantCulture);
        Dictionary<string, int> taken = [];
        foreach ((int zone, string what, Vector2 foot, float height, Vector2 use) in targets)
        {
            string group = $"{what.Split(' ')[0]}{world.City.Zones[zone].Kind}";
            int count = taken.GetValueOrDefault(group);
            if (count >= most / 4)
            {
                continue;
            }

            taken[group] = count + 1;
            world.DebugTeleport(zone, use);
            world.DebugClearZone(zone);
            await Wait(1.3);
            ZoneView view = world.DebugView(zone);
            Rect2 box = OcclusionRules.Box(foot, 18f, Math.Clamp(height, 10f, 48f));
            float all = view.DebugHidden(box, foot, false);
            float left = view.DebugHidden(box, foot, true);
            bool aimed = world.DebugAimed is { } anchor && anchor.Foot.DistanceTo(foot) < 14f;
            GD.Print($"target {what} zone={zone} foot={foot} aimed={aimed} hidden={all:0.00} left={left:0.00} faded={view.FadedCount} prompt={world.PromptText}");
            if (aimed && left >= OcclusionRules.TargetShare)
            {
                fail($"{what} in zone {zone} is aimed at but stays hidden");
            }

            if (all >= OcclusionRules.TargetShare && shot < 8)
            {
                Shot($"oc_target_{++shot}");
            }
        }
    }

    private static bool CoveredByStreetProp(ZoneInfo zone, Vector2 foot, float height)
    {
        Rect2 box = OcclusionRules.Box(foot, 18f, Math.Clamp(height, 10f, 48f));
        return zone.StreetProps.Any(p =>
        {
            StreetPropDef def = StreetPropCatalog.Get(p.Id);
            return p.Position.DistanceTo(foot) >= 9f && OcclusionRules.InFront(p.Position.Y, foot.Y) && OcclusionRules.Box(p.Position, def.Width, def.Height).Intersection(box).Area > box.Area * OcclusionRules.TargetShare;
        });
    }
}
