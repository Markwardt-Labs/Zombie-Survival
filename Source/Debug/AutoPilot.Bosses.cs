namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly ZombieKind[] bossKinds = [ZombieKind.Brute, ZombieKind.Mauler, ZombieKind.Riot, ZombieKind.Soldier, ZombieKind.Juggernaut, ZombieKind.Grinder, ZombieKind.Sapper, ZombieKind.Revenant, ZombieKind.HiveMother, ZombieKind.Warden, ZombieKind.Pitcher, ZombieKind.Bellringer, ZombieKind.Shroud, ZombieKind.Gnawer, ZombieKind.Welder, ZombieKind.Angler, ZombieKind.Orderly];

    /// <summary>Shows the elites, the bosses and the four kinds of the bosses round, and the behaviours of the dead that make them read: every clip of every one on contact sheets (`bosses_clips_N.png`, --part=sheet), the wind-up and the strike of each heavy blow (`bosses_windup.png`, `bosses_strike.png`, --part=windup), a pitcher's brick in the air and landing with the damage it does to a player who stands and one who moves (--part=throw), a bellringer's ring and the dead it draws (--part=bell), a shroud by day and by night (--part=shroud), a gnawer buried and bursting out (--part=gnawer), the idles of the dead (--part=idle), the three deaths (--part=death), flames and a charred body (--part=burn), a crowd out of step (--part=crowd) and the nest of a hive mother (--part=nest). Prints `BOSSES FAIL` lines.</summary>
    private async Task Bosses(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "all");
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        world.Hud.Visible = false;
        int fails = 0;
        void Fail(string text)
        {
            fails++;
            GD.Print($"BOSSES FAIL {text}");
        }

        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street);
        Vector2 origin = new(street.Width / 2f, CityMap.LaneY);
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 40f));
        await Wait(2.5);
        if (part is "all" or "sheet")
        {
            ClipSheets();
        }

        if (part is "all" or "windup")
        {
            await Windups(world, street, origin);
        }

        if (part is "all" or "throw")
        {
            await Throw(world, street, origin, Fail);
        }

        if (part is "all" or "bell")
        {
            await Bell(world, street, origin + new Vector2(600f, 0f), Fail);
        }

        if (part is "all" or "shroud")
        {
            await Shroud(world, street, origin + new Vector2(-600f, 0f));
        }

        if (part is "all" or "gnawer")
        {
            await Gnawer(world, street, origin + new Vector2(1200f, 0f), Fail);
        }

        if (part is "all" or "idle")
        {
            await Idles(world, street, origin + new Vector2(-1200f, 0f), Fail);
        }

        if (part is "all" or "death")
        {
            await Deaths(world, street, origin + new Vector2(300f, 0f), Fail);
        }

        if (part is "all" or "burn")
        {
            await Burns(world, street, origin + new Vector2(-300f, 0f));
        }

        if (part is "all" or "crowd")
        {
            await Crowd(world, street, origin + new Vector2(900f, 0f), Fail);
        }

        if (part is "all" or "nest")
        {
            await Nest(world, street, origin + new Vector2(-900f, 0f), Fail);
        }

        GD.Print(fails == 0 ? "bosses: ok" : $"bosses: {fails} FAIL");
    }

    private void ClipSheets()
    {
        int scale = 2;
        Vector2I cell = FigureSheet.FrameSize * scale;
        int perSheet = 7;
        for (int sheetIndex = 0; sheetIndex * perSheet < bossKinds.Length; sheetIndex++)
        {
            ZombieKind[] kinds = [.. bossKinds.Skip(sheetIndex * perSheet).Take(perSheet)];
            Image sheet = Image.CreateEmpty(8 * cell.X, kinds.Length * cell.Y, false, Image.Format.Rgba8);
            sheet.Fill(new Color(0.45f, 0.5f, 0.55f));
            for (int row = 0; row < kinds.Length; row++)
            {
                FigureFrames f = ArtLibrary.Zombie(kinds[row], 1);
                Texture2D[] clips = [f.Idle[0], f.Walk[f.Walk.Length / 2], f.Sprint[f.Sprint.Length / 2], f.Attack[1], f.Attack[Math.Min(f.HitFrame, f.Attack.Length - 1)], f.Hurt[0], f.Die[f.Die.Length / 2], f.Die[^1]];
                for (int column = 0; column < clips.Length; column++)
                {
                    Paste(sheet, clips[column], scale, column * cell.X, row * cell.Y);
                }
            }

            sheet.SavePng($"{output}/bosses_clips_{sheetIndex + 1}.png");
            GD.Print($"shot bosses_clips_{sheetIndex + 1} rows={string.Join(",", kinds)}");
        }
    }

    private ZombieActor Puppet(GameWorld world, ZoneInfo street, int id, ZombieKind kind, Vector2 at, ZombieState state, bool right = true, int variant = 1)
    {
        ZombieActor zombie = new(world, id, kind, variant, street.Id, true);
        world.EntityParent(street.Id).AddChild(zombie);
        zombie.Position = at;
        zombie.ApplySnapshot(at, street.Id, ZombieState.Wander, right, 1f);
        if (state != ZombieState.Wander)
        {
            zombie.ApplySnapshot(at, street.Id, state, right, 1f);
        }

        return zombie;
    }

    private async Task Windups(GameWorld world, ZoneInfo street, Vector2 origin)
    {
        ZombieKind[] kinds = [ZombieKind.Brute, ZombieKind.Mauler, ZombieKind.Grinder, ZombieKind.Sapper, ZombieKind.Warden, ZombieKind.Juggernaut, ZombieKind.Riot, ZombieKind.Soldier, ZombieKind.HiveMother, ZombieKind.Pitcher];
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 40f));
        await Wait(1.5);
        Vector2 spot = world.Local.Position + new Vector2(0f, -30f);
        List<ZombieActor> row = [];
        for (int i = 0; i < kinds.Length; i++)
        {
            row.Add(Puppet(world, street, 7000 + i, kinds[i], spot + new Vector2(-250f + (i * 54f), (i % 2) * 8f), ZombieState.Attack));
        }

        await Wait(0.5);
        foreach (ZombieActor zombie in row)
        {
            zombie.DebugHoldBlow(0.3f);
        }

        await Wait(0.4);
        Shot("bosses_windup");
        foreach (ZombieActor zombie in row)
        {
            zombie.DebugHoldBlow(0.68f);
        }

        await Wait(0.4);
        Shot("bosses_strike");
        GD.Print($"windup kinds={string.Join(",", kinds)} stages={string.Join(",", row.Select(z => z.BlowStage))}");
        foreach (ZombieActor zombie in row)
        {
            zombie.QueueFree();
        }
    }

    private async Task Throw(GameWorld world, ZoneInfo street, Vector2 origin, Action<string> fail)
    {
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 40f));
        await Wait(1.5);
        Vector2 player = world.Local.Position;
        ZombieActor pitcher = world.SpawnZombie(ZombieKind.Pitcher, street.Id, player + new Vector2(180f, 0f));
        pitcher.DebugFace(false);
        pitcher.DebugHoldBlow(0.3f);
        await Wait(0.3);
        Shot("bosses_throw_windup");
        float before = world.DebugHealth();
        world.HostThrowBrick(pitcher, player, 12f);
        await Wait(0.4);
        Shot("bosses_throw_air");
        List<ThrownDebris> flying = [.. world.EntityParent(street.Id).GetChildren().OfType<ThrownDebris>()];
        GD.Print($"throw: bricks in flight={flying.Count} at={string.Join(";", flying.Select(f => f.Position))} pitcher={pitcher.Position} player={world.Local.Position}");
        if (flying.Count == 0)
        {
            fail("no thrown brick is in the air");
        }

        await Wait(0.7);
        Shot("bosses_throw_land");
        float hurt = before - world.DebugHealth();
        GD.Print($"throw standing: damage={hurt:0.0}");
        if (hurt <= 0f)
        {
            fail("a brick thrown at a player who stands still did no damage");
        }

        await Wait(0.8);
        float again = world.DebugHealth();
        world.HostThrowBrick(pitcher, world.Local.Position, 12f);
        world.DebugTeleport(street.Id, world.Local.Position + new Vector2(-90f, 0f));
        await Wait(1.3);
        float dodged = again - world.DebugHealth();
        GD.Print($"throw dodged: damage={dodged:0.0}");
        if (dodged > 0f)
        {
            fail("a player who moved away before the brick landed was hurt");
        }

        world.DebugRemoveZombie(pitcher);
    }

    private async Task Bell(GameWorld world, ZoneInfo street, Vector2 at, Action<string> fail)
    {
        world.DebugTeleport(street.Id, at + new Vector2(0f, 40f));
        await Wait(1.5);
        Vector2 player = world.Local.Position;
        ZombieActor ringer = world.SpawnZombie(ZombieKind.Bellringer, street.Id, player + new Vector2(120f, 0f));
        List<ZombieActor> others = [];
        for (int i = 0; i < 4; i++)
        {
            ZombieActor walker = world.SpawnZombie(ZombieKind.Walker, street.Id, player + new Vector2(380f + (i * 30f), (i % 2) * 10f));
            others.Add(walker);
        }

        ringer.Alert(world.Local.PeerId);
        await Wait(1.6);
        Shot("bosses_bell_ring");
        int drawn = others.Count(z => z.Lured);
        GD.Print($"bell: ringer state={ringer.State} drawn={drawn}/{others.Count}");
        if (drawn == 0)
        {
            fail("the ring of a bell drew none of the dead");
        }

        await Wait(2.0);
        Shot("bosses_bell_after");
        foreach (ZombieActor zombie in others)
        {
            world.DebugRemoveZombie(zombie);
        }

        world.DebugRemoveZombie(ringer);
    }

    private async Task Shroud(GameWorld world, ZoneInfo street, Vector2 at)
    {
        world.DebugTeleport(street.Id, at + new Vector2(0f, 40f));
        await Wait(1.5);
        Vector2 spot = world.Local.Position + new Vector2(0f, -30f);
        ZombieActor shroud = Puppet(world, street, 7100, ZombieKind.Shroud, spot + new Vector2(-40f, 0f), ZombieState.Wander);
        ZombieActor walker = Puppet(world, street, 7101, ZombieKind.Walker, spot + new Vector2(40f, 0f), ZombieState.Wander, false);
        ZombieActor sheeted = Puppet(world, street, 7102, ZombieKind.Shroud, spot + new Vector2(110f, 6f), ZombieState.Chase, false);
        await Wait(0.6);
        Shot("bosses_shroud_day");
        world.Lighting.Cycle.Set(23f);
        await Wait(0.8);
        Shot("bosses_shroud_night");
        world.Lighting.Cycle.Set(12f);
        foreach (ZombieActor zombie in new[] { shroud, walker, sheeted })
        {
            zombie.QueueFree();
        }
    }

    private async Task Gnawer(GameWorld world, ZoneInfo street, Vector2 at, Action<string> fail)
    {
        world.DebugTeleport(street.Id, at + new Vector2(0f, 40f));
        await Wait(1.5);
        Vector2 player = world.Local.Position;
        ZombieActor gnawer = world.SpawnZombie(ZombieKind.Gnawer, street.Id, player + new Vector2(150f, 0f));
        await Wait(0.8);
        Shot("bosses_gnawer_buried");
        if (!gnawer.BuriedNow || gnawer.State != ZombieState.Dormant)
        {
            fail($"a gnawer lies buried: state={gnawer.State} mound={gnawer.BuriedNow}");
        }

        world.DebugTeleport(street.Id, gnawer.Position + new Vector2(-30f, 10f));
        await Wait(0.25);
        Shot("bosses_gnawer_burst");
        await Wait(0.8);
        Shot("bosses_gnawer_up");
        GD.Print($"gnawer: state={gnawer.State} buried={gnawer.BuriedNow}");
        if (gnawer.BuriedNow)
        {
            fail("the mound stayed after the gnawer rose");
        }

        world.DebugRemoveZombie(gnawer);
    }

    private async Task Idles(GameWorld world, ZoneInfo street, Vector2 at, Action<string> fail)
    {
        world.DebugTeleport(street.Id, at + new Vector2(0f, 40f));
        await Wait(1.5);
        Vector2 spot = world.Local.Position + new Vector2(0f, -30f);
        ZombieIdle[] idles = [ZombieIdle.Stand, ZombieIdle.Sway, ZombieIdle.FaceWall, ZombieIdle.Scratch, ZombieIdle.Huddle, ZombieIdle.Kneel];
        List<ZombieActor> zombies = [];
        ZombieActor body = Puppet(world, street, 7300, ZombieKind.Walker, spot + new Vector2(150f, 0f), ZombieState.Dead, false, 3);
        for (int i = 0; i < idles.Length; i++)
        {
            Vector2 place = idles[i] == ZombieIdle.Kneel ? spot + new Vector2(120f, 0f) : spot + new Vector2(-200f + (i * 52f), (i % 2) * 8f);
            ZombieActor zombie = Puppet(world, street, 7200 + i, ZombieKind.Walker, place, ZombieState.Wander, true, i);
            zombie.ForcedIdle = idles[i];
            zombies.Add(zombie);
        }

        await Wait(1.2);
        Shot("bosses_idles_a");
        await Wait(1.0);
        Shot("bosses_idles_b");
        GD.Print($"idles: {string.Join(",", zombies.Select(z => $"{z.IdleNow}:{z.Clip}"))}");
        if (zombies[5].Clip != AnimClip.Search)
        {
            fail($"a kneeling zombie does not kneel: clip={zombies[5].Clip}");
        }

        foreach (ZombieActor zombie in zombies)
        {
            zombie.QueueFree();
        }

        body.QueueFree();
    }

    private async Task Deaths(GameWorld world, ZoneInfo street, Vector2 at, Action<string> fail)
    {
        world.DebugTeleport(street.Id, at + new Vector2(0f, 40f));
        await Wait(1.5);
        Vector2 spot = world.Local.Position + new Vector2(0f, -30f);
        ZombieKind[] kinds = [ZombieKind.Walker, ZombieKind.Walker, ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute, ZombieKind.Grinder, ZombieKind.Warden];
        List<ZombieActor> zombies = [];
        for (int i = 0; i < kinds.Length; i++)
        {
            zombies.Add(Puppet(world, street, 7400 + i, kinds[i], spot + new Vector2(-170f + (i * 56f), (i % 2) * 8f), ZombieState.Chase, i % 2 == 0, i));
        }

        await Wait(0.5);
        foreach (ZombieActor zombie in zombies)
        {
            zombie.ApplySnapshot(zombie.Position, street.Id, ZombieState.Dead, zombie.FacingRight, 0f);
        }

        await Wait(0.12);
        Shot("bosses_death_a");
        await Wait(0.3);
        Shot("bosses_death_b");
        await Wait(1.2);
        Shot("bosses_death_c");
        string styles = string.Join(",", zombies.Select(z => ZombieTellRules.DeathOf(z.Id, z.Kind)));
        GD.Print($"deaths: {styles}");
        if (zombies.Select(z => ZombieTellRules.DeathOf(z.Id, z.Kind)).Distinct().Count() < 3)
        {
            fail("the zombies do not die in three different ways");
        }

        foreach (ZombieActor zombie in zombies)
        {
            zombie.QueueFree();
        }
    }

    private async Task Burns(GameWorld world, ZoneInfo street, Vector2 at)
    {
        world.DebugTeleport(street.Id, at + new Vector2(0f, 40f));
        await Wait(1.5);
        Vector2 spot = world.Local.Position + new Vector2(0f, -30f);
        ZombieActor runner = Puppet(world, street, 7500, ZombieKind.Runner, spot + new Vector2(-60f, 0f), ZombieState.Chase);
        ZombieActor walker = Puppet(world, street, 7501, ZombieKind.Walker, spot + new Vector2(0f, 6f), ZombieState.Chase, false);
        ZombieActor body = Puppet(world, street, 7502, ZombieKind.Walker, spot + new Vector2(70f, 0f), ZombieState.Dead, true, 2);
        ZombieActor plain = Puppet(world, street, 7503, ZombieKind.Walker, spot + new Vector2(120f, 4f), ZombieState.Dead, true, 2);
        runner.ApplyActBits(1);
        walker.ApplyActBits(1);
        body.ApplyActBits(4);
        await Wait(1.0);
        Shot("bosses_burn");
        foreach (ZombieActor zombie in new[] { runner, walker, body, plain })
        {
            zombie.QueueFree();
        }
    }

    private async Task Crowd(GameWorld world, ZoneInfo street, Vector2 at, Action<string> fail)
    {
        world.DebugTeleport(street.Id, at + new Vector2(0f, 40f));
        await Wait(1.5);
        Vector2 spot = world.Local.Position + new Vector2(0f, -30f);
        List<ZombieActor> crowd = [];
        for (int i = 0; i < 24; i++)
        {
            crowd.Add(Puppet(world, street, 7600 + i, ZombieKind.Walker, spot + new Vector2(-260f + ((i % 12) * 44f), (i / 12) * 16f), ZombieState.Wander, true, i));
        }

        for (int step = 1; step <= 14; step++)
        {
            foreach (ZombieActor zombie in crowd)
            {
                zombie.ApplySnapshot(zombie.Position + new Vector2(5f, 0f), street.Id, ZombieState.Wander, true, 1f);
            }

            await Wait(0.07);
        }

        Shot("bosses_crowd");
        int distinct = crowd.Select(z => z.FrameNow).Distinct().Count();
        int phases = crowd.Select(z => MathF.Round(z.GaitPhase, 2)).Distinct().Count();
        GD.Print($"crowd: distinct frames={distinct} distinct phases={phases} of {crowd.Count}");
        if (distinct < 4)
        {
            fail($"a crowd of {crowd.Count} walks in step: only {distinct} distinct frames");
        }

        foreach (ZombieActor zombie in crowd)
        {
            zombie.QueueFree();
        }
    }

    private async Task Nest(GameWorld world, ZoneInfo street, Vector2 at, Action<string> fail)
    {
        world.DebugTeleport(street.Id, at + new Vector2(0f, 40f));
        await Wait(1.5);
        Vector2 spot = world.Local.Position + new Vector2(0f, -30f);
        ZombieActor mother = Puppet(world, street, 7700, ZombieKind.HiveMother, spot + new Vector2(40f, 0f), ZombieState.Wander, false);
        await Wait(1.0);
        Shot("bosses_nest");
        if (!mother.NestShown)
        {
            fail("a hive mother has no nest under her");
        }

        mother.QueueFree();
    }
}
