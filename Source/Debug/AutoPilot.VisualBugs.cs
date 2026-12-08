namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>The round seven bug hunt: `--auto=bugs --part=critters` shoots the small animals of every district at noon, at night and when the player walks up to them (`--district=Name` picks one).</summary>
    private async Task VisualBugs(GameWorld world)
    {
        switch (arguments.GetValueOrDefault("part", "critters"))
        {
            case "critters":
                await BugCritters(world);
                break;
            case "styles":
                await BugStyles(world);
                break;
            case "scrolls":
                await BugScrolls(world);
                break;
        }
    }

    private async Task BugCritters(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.DebugFreezeClock = true;
        world.Hud.Visible = false;
        foreach (District district in Enum.GetValues<District>())
        {
            if (arguments.TryGetValue("district", out string? only) && only != district.ToString())
            {
                continue;
            }

            ZoneInfo? street = city.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && z.District == district && z.StreetIndex >= 0);
            if (street == null)
            {
                continue;
            }

            world.DebugClearZone(street.Id);
            IReadOnlyList<CritterSpot> spots = AmbientCritters.Plan(city, street);
            GD.Print($"critters {district}: {string.Join(", ", spots.Select(s => $"{s.Kind}@{s.Position.X:0},{s.Position.Y:0}"))}");
            if (spots.Count == 0)
            {
                continue;
            }

            CritterSpot target = spots.GroupBy(s => (int)(s.Position.X / 200f)).OrderByDescending(g => g.Count()).First().First();
            world.Lighting.Cycle.Set(12f);
            world.DebugTeleport(street.Id, new Vector2(target.Position.X - 260f, CityMap.LaneY + 6f));
            await Wait(7.0);
            Shot($"critters_{district}_far");
            world.DebugTeleport(street.Id, new Vector2(target.Position.X - 60f, Math.Clamp(target.Position.Y, CityMap.FloorTop + 10f, CityMap.FloorBottom - 10f)));
            await Wait(0.7);
            Shot($"critters_{district}_near");
            world.Lighting.Cycle.Set(23f);
            await Wait(7.0);
            Shot($"critters_{district}_night");
        }
    }

    /// <summary>Shows the body builds of walkers, runners and crawlers (one row per build) in the clips idle, walk, sprint, attack, hurt and dead, facing right and left, at 45 percent health so the wound marks show, on a plain ground with the shadow under each (`--auto=bugsfigures`, a shot per kind and one per clip pair).</summary>
    private async Task BugFigures()
    {
        ColorRect ground = new() { Color = new Color(0.45f, 0.47f, 0.5f), Size = new Vector2(640f, 360f) };
        AddChild(ground);
        AnimClip[] clips = [AnimClip.Idle, AnimClip.Walk, AnimClip.Run, AnimClip.Attack, AnimClip.Hurt, AnimClip.Die];
        foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Crawler })
        {
            List<ActorSprite> sprites = [];
            for (int build = 0; build <= 5; build++)
            {
                int variant = Enumerable.Range(23, 400).FirstOrDefault(v => ZombieOutfits.BuildOf(v, kind) == build);
                for (int side = 0; side < 2; side++)
                {
                    for (int column = 0; column < clips.Length; column++)
                    {
                        ActorSprite sprite = new() { Position = new Vector2(32f + (side * 320f) + (column * 52f), 62f + (build * 56f)) };
                        sprite.ShowZombie(kind, variant);
                        sprite.Face(side == 0);
                        sprite.SetWounds(0.45f, variant);
                        ground.AddChild(sprite);
                        sprites.Add(sprite);
                    }
                }
            }

            await Wait(2.0);
            for (int frame = 0; frame < 2; frame++)
            {
                for (int i = 0; i < sprites.Count; i++)
                {
                    AnimClip clip = clips[i % clips.Length];
                    sprites[i].Play(clip, true);
                    sprites[i].Step(clip == AnimClip.Die ? 3f : 0.1f + (frame * 0.22f));
                }

                await Wait(0.3);
                Shot($"figures_{kind}_{frame}");
            }

            foreach (ActorSprite sprite in sprites)
            {
                sprite.QueueFree();
            }
        }
    }

    /// <summary>Opens every journal section with a full journal and prints each scroll area under the interface: its size, its content height and whether its bar shows (`--auto=bugs --part=scrolls`).</summary>
    private async Task BugScrolls(GameWorld world)
    {
        world.DebugFillProgress();
        world.DebugFillJournal();
        foreach (int page in new[] { 3, 4, 2 })
        {
            world.Hud.OpenJournalTab(page);
            await Wait(0.5);
            void Walk(Node node)
            {
                if (node is ScrollContainer scroll)
                {
                    VScrollBar bar = scroll.GetVScrollBar();
                    GD.Print($"scrolls page {page}: size {scroll.Size} content {scroll.GetChild<Control>(0).Size} bar visible {bar.Visible} bar size {bar.Size} pos {bar.GlobalPosition}");
                }

                foreach (Node child in node.GetChildren())
                {
                    Walk(child);
                }
            }

            Walk(world.Hud);
            Shot($"scrolls_{page}");
        }
    }

    /// <summary>Stands in the street in front of one building of every facade style (`--auto=bugs --part=styles [--hour=13] [--only=Name,Name]`) and shoots it full size as style_NAME, with the building width, door and any facade taller than the building line printed.</summary>
    private async Task BugStyles(GameWorld world)
    {
        CityMap city = world.City;
        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(float.Parse(arguments.GetValueOrDefault("hour", "13"), System.Globalization.CultureInfo.InvariantCulture));
        HashSet<string> only = [.. arguments.GetValueOrDefault("only", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)];
        if (arguments.TryGetValue("type", out string? typeName) && Enum.TryParse(typeName, out BuildingType picked))
        {
            int shown = 0;
            foreach (BuildingInfo building in city.Buildings.Where(b => b.Type == picked && !b.IsManor).Take(6))
            {
                world.DebugClearZone(building.Street);
                world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.LaneY + 6f));
                await Wait(1.0);
                Shot($"type_{picked}_{shown++}");
            }

            return;
        }

        foreach (FacadeStyle style in FacadeStyles.All.Where(s => only.Count == 0 || only.Contains(s.ToString())))
        {
            BuildingInfo? building = city.Buildings.FirstOrDefault(b => !b.IsManor && b.Rooms.Count > 0 && FacadeStyles.Of(b.Type, b.Seed, b.District) == style);
            if (building == null)
            {
                GD.Print($"styles {style}: no building in this city");
                continue;
            }

            world.DebugClearZone(building.Street);
            GD.Print($"styles {style}: {building.Type} {building.Name} width {building.Width} door {building.DoorX:0} height {building.Height} ruin {building.Ruin} street {building.Street}");
            world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.LaneY + 6f));
            await Wait(1.1);
            Shot($"style_{style}");
        }
    }
}
