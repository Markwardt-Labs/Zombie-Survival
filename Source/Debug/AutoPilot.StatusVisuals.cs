namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly FigureTell[][] conditionRows =
    [
        [FigureTell.Bleeding, FigureTell.Mending, FigureTell.Rested, FigureTell.Warm, FigureTell.Steady, FigureTell.Clotted],
        [FigureTell.Numb, FigureTell.Jittery, FigureTell.Drowsy, FigureTell.Sick, FigureTell.Slowed, FigureTell.Poisoned],
        [FigureTell.ColdBreath | FigureTell.Shiver, FigureTell.Sweat, FigureTell.Wet, FigureTell.Winded, FigureTell.Crouched, FigureTell.None],
    ];

    /// <summary>Shows every condition on figures: the rows of survivors that carry the body tells of each (bleeding, mending, rested, warm, steady, clotted, numb, jittery, drowsy, sick, slowed, poisoned, cold, hot, wet, winded, crouched), then the local player under the screen edge tint of a bleed, sickness, numbness and drowsiness, then zombies that notice, doubt, give up, are lured, rooted, regrowing, crippled or stunned, the noise rings of a walk, a sprint and a crouch, the flashlight at low charge, a gunshot ring and a level up. Writes screenshots.</summary>
    private async Task StatusVisuals(GameWorld world)
    {
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street);
        Vector2 origin = new(street.Width / 2f, CityMap.LaneY);
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 24f));
        int peer = 200;
        int shot = 0;
        world.Hud.Visible = false;
        foreach (FigureTell[] row in conditionRows)
        {
            Vector2 center = origin + new Vector2(shot * 420f - 420f, 0f);
            for (int i = 0; i < row.Length; i++)
            {
                PlayerActor figure = world.DebugAddRemotePlayer(peer++, $"P{peer}", SurvivorLook.Gallery[(3 + i) % SurvivorLook.Gallery.Length], street.Id, center + new Vector2(-110f + (i * 44f), 30f + ((i % 2) * 8f)), i == 2 ? WeaponStyle.Machete : WeaponStyle.None);
                figure.SetConditionTells(row[i]);
            }

            world.DebugTeleport(street.Id, center + new Vector2(0f, 60f));
            await Wait(1.8);
            Shot($"status_row{shot++}");
        }

        world.DebugTeleport(street.Id, origin + new Vector2(0f, 24f));

        // The local player under each screen tint.
        world.Hud.Visible = true;
        FigureTell[] screens = [FigureTell.Bleeding, FigureTell.Sick, FigureTell.Numb, FigureTell.Drowsy];
        foreach (FigureTell screen in screens)
        {
            switch (screen)
            {
                case FigureTell.Bleeding:
                    world.Vitals.Start(new VitalEffect(VitalKind.Bleeding, 30f, 0.01f));
                    break;
                case FigureTell.Sick:
                    world.Illness.Sicken(30f);
                    break;
                case FigureTell.Numb:
                    world.Vitals.Start(new VitalEffect(VitalKind.Numb, 30f));
                    break;
                default:
                    world.Vitals.Start(new VitalEffect(VitalKind.Drowsy, 30f));
                    break;
            }

            await Wait(1.2);
            Shot($"status_screen_{screen}".ToLowerInvariant());
            world.Vitals.Clear();
            world.Illness.Load(0f);
        }

        world.Local.SetConditionTells(FigureTell.None);
        await ZombieTells(world, street, origin + new Vector2(-1000f, 0f));
        await NoiseTells(world, street, origin + new Vector2(1000f, 0f));
    }

    private async Task ZombieTells(GameWorld world, ZoneInfo street, Vector2 origin)
    {
        world.Hud.Visible = false;
        List<ZombieActor> zombies = [];
        (ZombieKind Kind, ZombieState State, byte Bits)[] plan =
        [
            (ZombieKind.Walker, ZombieState.Wander, 0),
            (ZombieKind.Walker, ZombieState.Chase, 2),
            (ZombieKind.Walker, ZombieState.Chase, 3),
            (ZombieKind.Walker, ZombieState.Wander, 4),
            (ZombieKind.Walker, ZombieState.Chase, 8),
            (ZombieKind.Revenant, ZombieState.Chase, 32),
            (ZombieKind.Revenant, ZombieState.Chase, 16),
            (ZombieKind.Walker, ZombieState.Hurt, 0),
        ];
        for (int i = 0; i < plan.Length; i++)
        {
            ZombieActor zombie = new(world, 5000 + i, plan[i].Kind, i, street.Id, true);
            Vector2 at = origin + new Vector2(-130f + (i * 38f), 20f + ((i % 2) * 8f));
            world.EntityParent(street.Id).AddChild(zombie);
            zombie.Position = at;
            zombie.ApplySnapshot(at, street.Id, ZombieState.Wander, i % 2 == 0, 1f);
            zombies.Add(zombie);
        }

        world.DebugTeleport(street.Id, origin + new Vector2(0f, 60f));
        await Wait(0.5);
        for (int i = 0; i < plan.Length; i++)
        {
            zombies[i].ApplySnapshot(zombies[i].Position, street.Id, plan[i].State, i % 2 == 0, plan[i].Kind == ZombieKind.Revenant ? 0.5f : 1f);
            zombies[i].ApplyTellBits(plan[i].Bits);
        }

        await Wait(0.18);
        Shot("status_zombie_notice");
        await Wait(1.4);
        Shot("status_zombie_tells");
        foreach (ZombieActor zombie in zombies)
        {
            zombie.QueueFree();
        }
    }

    private async Task NoiseTells(GameWorld world, ZoneInfo street, Vector2 origin)
    {
        world.Hud.Visible = true;
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 24f));
        await Wait(0.5);
        Input.ActionPress(GameInput.Right);
        Input.ActionPress(GameInput.Sprint);
        await Wait(1.3);
        Shot("status_noise_sprint");
        Input.ActionRelease(GameInput.Sprint);
        Input.ActionPress(GameInput.Crouch);
        await Wait(1.5);
        GD.Print($"crouch: crouched={world.Local.Crouched} noise={world.Local.Noise:0} speed ring worthy={FigureTellRules.RingWorthy(world.Local.Noise)}");
        Shot("status_crouch_walk");
        Input.ActionRelease(GameInput.Right);
        await Wait(0.6);
        Shot("status_crouch_still");
        Input.ActionRelease(GameInput.Crouch);

        // Flashlight at low charge: dim and flicker at 8 s, then a click off with a spark.
        world.DebugGive("flashlight", 1);
        world.DebugGive("battery", 0);
        world.Lighting.Cycle.Set(22f);
        world.ToggleFlashlight();
        await Wait(0.4);
        Shot("status_flashlight_full");
        world.Local.BeamSeconds = 8f;
        await Wait(0.2);
        Shot("status_flashlight_low");
        world.Local.BeamSeconds = 999f;
        world.ToggleFlashlight();
        world.Lighting.Cycle.Set(12f);

        // A gunshot ring and a level up ring.
        world.SpawnFxPublic(street.Id, world.Local.Position, FxKind.RingFar);
        world.Local.Pulse(TellPulse.LevelUp);
        await Wait(0.35);
        Shot("status_gunshot_ring");

        // Car alarm lamps (lit half of every half second), worn weapon chips, armor flakes and a mod glint.
        world.SpawnFxPublic(street.Id, world.Local.Position + new Vector2(90f, 6f), FxKind.CarAlarm);
        world.SpawnFxPublic(street.Id, world.Local.Position + new Vector2(-70f, 6f), FxKind.AlarmLamp);
        world.Local.Pulse(TellPulse.Chip, 6);
        world.Local.Pulse(TellPulse.Flake, 5);
        world.Local.Pulse(TellPulse.Rattle);
        world.Local.Tells.SetGlint(new Color(1f, 1f, 1f));
        await Wait(0.12);
        Shot("status_alarm_lamps");
        await Wait(0.25);
        world.Local.Pulse(TellPulse.Snap);
        await Wait(0.1);
        Shot("status_weapon_snap");
        world.Local.Tells.SetGlint(null);
    }
}
