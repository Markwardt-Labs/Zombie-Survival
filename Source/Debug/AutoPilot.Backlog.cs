namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shoots the leftover looks of earlier rounds (`--part=tint|stagger|prints`): the walkers at every difficulty as `backlog_tint_NAME.png`, a heavy hit and then a shot on a zombie as `backlog_stagger_N.png`, and dust and wet paving prints as `backlog_prints.png`.</summary>
    private async Task Backlog(GameWorld world)
    {
        string[] parts = arguments.GetValueOrDefault("part", "tint,stagger,prints").Split(',');
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(13f);
        world.Hud.Visible = false;
        ZoneInfo street = world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == District.Suburbs).OrderBy(z => z.StreetProps.Count).First();
        world.DebugClearZone(street.Id);
        // The stretch of the lane that is emptiest of props, so no parked vehicle hides the fight.
        float start = Enumerable.Range(4, Math.Max(1, (int)(street.Width / 20f) - 20)).Select(i => i * 20f).MaxBy(x => street.StreetProps.Where(p => p.Position.X > x - 120f && p.Position.X < x + 300f).Select(p => 1f).Sum() * -1000f + street.StreetProps.Select(p => Math.Min(Math.Abs(p.Position.X - x), Math.Abs(p.Position.X - x - 150f))).DefaultIfEmpty(900f).Min());
        world.DebugTeleport(street.Id, new Vector2(start, CityMap.LaneY + 14f));
        await Wait(1.0);
        if (parts.Contains("tint"))
        {
            foreach (DifficultyLevel level in Enum.GetValues<DifficultyLevel>())
            {
                world.DebugSetDifficulty(level);
                world.DebugClearZone(street.Id);
                world.DebugHeal();
                for (int i = 0; i < 3; i++)
                {
                    world.SpawnZombie(ZombieKind.Walker, street.Id, world.Local.Position + new Vector2(70f + (i * 40f), (i - 1) * 12f)).Aggro = false;
                }

                await Wait(0.9);
                GD.Print($"BACKLOG tint {level}: {world.Difficulty.ZombieTint}");
                Shot($"backlog_tint_{level}");
            }

            world.DebugSetDifficulty(DifficultyLevel.Normal);
            world.DebugClearZone(street.Id);
        }

        if (parts.Contains("stagger"))
        {
            world.DebugGive("warhammer", 1);
            world.DebugGive("pistol", 1);
            world.DebugGive(RangedRules.Of("pistol")!.Ammo, 20);
            world.SpawnZombie(ZombieKind.Walker, street.Id, world.Local.Position + new Vector2(36f, 0f)).Aggro = false;
            await Wait(0.6);
            world.UseSlot(SlotOf(world, "warhammer"));
            await Wait(0.6);
            Input.ActionPress(GameInput.Attack);
            for (int i = 0; i < 6; i++)
            {
                await Wait(0.18);
                GD.Print($"BACKLOG stagger {i}: {string.Join(",", world.Zombies.Values.Select(z => $"{z.State}:{z.Health:0}"))}");
                Shot($"backlog_stagger_{i}");
            }

            Input.ActionRelease(GameInput.Attack);
            world.DebugClearZone(street.Id);
            world.SpawnZombie(ZombieKind.Walker, street.Id, world.Local.Position + new Vector2(130f, 0f)).Aggro = false;
            world.UseSlot(SlotOf(world, "pistol"));
            await Wait(0.4);
            world.StartReload();
            for (int i = 0; i < 40 && (world.Reloading || i < 2); i++)
            {
                await Wait(0.1);
            }

            GD.Print($"BACKLOG pistol loaded {world.Local.Bag.Equipped?.Loaded}");
            await PressAttack(0.05);
            for (int i = 0; i < 3; i++)
            {
                await Wait(i == 0 ? 0.03 : 0.12);
                GD.Print($"BACKLOG shot {i}: {string.Join(",", world.Zombies.Values.Select(z => $"{z.State}:{z.Health:0}"))}");
                Shot($"backlog_shot_{i}");
            }
        }

        if (parts.Contains("prints"))
        {
            world.DebugClearZone(street.Id);
            world.DebugTeleport(street.Id, new Vector2(start, CityMap.LaneY + 14f));
            foreach ((WorldEventKind weather, string name) in new[] { (WorldEventKind.DustStorm, "dust"), (WorldEventKind.Storm, "wet") })
            {
                world.ForceEvent(weather);
                await Wait(3.0);
                Input.ActionPress(GameInput.Right);
                await Wait(1.4);
                Input.ActionRelease(GameInput.Right);
                await Wait(0.2);
                GD.Print($"BACKLOG prints {name}: {world.Trail?.Count ?? 0} newest {world.Trail?.Newest}");
                Shot($"backlog_prints_{name}");
                world.DebugTeleport(street.Id, new Vector2(start, CityMap.LaneY + 14f));
            }
        }
    }
}
