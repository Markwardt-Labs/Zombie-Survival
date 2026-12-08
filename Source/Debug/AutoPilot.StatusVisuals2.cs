namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shows the leftover mechanics on figures and in the world: the skill pips and a perk ring, a crouch in the shade, the gas mask and the hazmat suit with a gas patch, zombies that howl, limp on caltrops, wade, lie in wait with pale eyes or die in a shock ring, arrows stuck and picked up, fire in rain, a vehicle's exhaust, the compass needle of each kind of location, the get-up after a respawn and the body language of friends, rivals and loners. Writes screenshots `status2_*.png`.</summary>
    private async Task StatusVisuals2(GameWorld world)
    {
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street);
        Vector2 origin = new(street.Width / 2f, CityMap.LaneY);
        world.DebugTeleport(street.Id, origin + new Vector2(-880f, 34f));
        world.Hud.Visible = false;
        await Wait(2.5);

        // Skill pips on the belt from trained skills, then a perk ring in the color of the skill.
        foreach (SkillKind kind in Enum.GetValues<SkillKind>())
        {
            world.Skills.Add(kind, SkillRules.XpFor(3 + ((int)kind * 1)));
        }

        await Wait(1.3);
        world.Local.SkillRing(SkillKind.Melee, true);
        await Wait(0.25);
        Shot("status2_perks");

        // A crouch in the dark with no light is cover: the figure dims and a ground shade shows.
        world.Lighting.Cycle.Set(23f);
        Input.ActionPress(GameInput.Crouch);
        await Wait(1.2);
        Shot("status2_shade");
        Input.ActionRelease(GameInput.Crouch);
        world.Lighting.Cycle.Set(12f);

        await GasGear(world, street, origin + new Vector2(-700f, 0f));
        await ZombieMoments(world, street, origin + new Vector2(700f, 0f));
        await AmmoAndFire(world, street, origin + new Vector2(1400f, 0f));
        await CrewStances(world, street, origin + new Vector2(-1400f, 0f));
        await CompassAndRespawn(world, street, origin + new Vector2(0f, 0f));
    }

    private async Task GasGear(GameWorld world, ZoneInfo street, Vector2 origin)
    {
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 60f));
        world.SpawnHazard(HazardKind.Gas, street.Id, origin + new Vector2(290f, 44f));
        SurvivorLook[] gallery = SurvivorLook.Gallery;
        (int Helmet, int Vest, FigureTell Tell)[] plan = [(0, 0, FigureTell.None), (4, 0, FigureTell.None), (4, 0, FigureTell.Filtered), (0, 30, FigureTell.None), (4, 30, FigureTell.Filtered | FigureTell.Poisoned), (2, 0, FigureTell.Poisoned)];
        int peer = 300;
        for (int i = 0; i < plan.Length; i++)
        {
            SurvivorLook look = gallery[(i + 5) % gallery.Length] with { Helmet = plan[i].Helmet, Vest = plan[i].Vest };
            PlayerActor figure = world.DebugAddRemotePlayer(peer++, $"G{i}", look, street.Id, origin + new Vector2(-110f + (i * 36f), 34f + ((i % 2) * 8f)), WeaponStyle.None);
            figure.SetConditionTells(plan[i].Tell);
        }

        await Wait(1.6);
        Shot("status2_gas_gear");
    }

    private async Task ZombieMoments(GameWorld world, ZoneInfo street, Vector2 origin)
    {
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 60f));
        await Wait(2.0);
        Vector2 spot = world.Local.Position + new Vector2(0f, -22f);
        List<ZombieActor> zombies = [];
        (ZombieKind Kind, ZombieState State, byte Bits)[] plan =
        [
            (ZombieKind.Howler, ZombieState.Attack, 64),
            (ZombieKind.Screamer, ZombieState.Attack, 64),
            (ZombieKind.Walker, ZombieState.Chase, 128),
            (ZombieKind.Walker, ZombieState.Chase, 8),
            (ZombieKind.Stalker, ZombieState.Dormant, 0),
        ];
        for (int i = 0; i < plan.Length; i++)
        {
            ZombieActor zombie = new(world, 6000 + i, plan[i].Kind, i, street.Id, true);
            Vector2 at = spot + new Vector2(-100f + (i * 46f), (i % 2) * 8f);
            world.EntityParent(street.Id).AddChild(zombie);
            zombie.Position = at;
            zombie.ApplySnapshot(at, street.Id, ZombieState.Wander, i % 2 == 0, 1f);
            zombies.Add(zombie);
        }

        await Wait(0.4);
        for (int i = 0; i < plan.Length; i++)
        {
            if (plan[i].State == ZombieState.Dormant)
            {
                zombies[i].MakeDormant(true);
            }
            else
            {
                zombies[i].ApplySnapshot(zombies[i].Position, street.Id, plan[i].State, i % 2 == 0, 1f);
            }

            zombies[i].ApplyTellBits(plan[i].Bits);
        }

        world.Lighting.Cycle.Set(23f);
        await Wait(0.9);
        Shot("status2_zombie_moments");
        world.Lighting.Cycle.Set(12f);

        // A grinder dies in a shock ring of dust.
        world.SpawnFxPublic(street.Id, spot, FxKind.Shock);
        await Wait(0.3);
        Shot("status2_grinder_ring");
        foreach (ZombieActor zombie in zombies)
        {
            zombie.QueueFree();
        }

        // A drowned zombie wades fast in the sewer water.
        ZoneInfo? sewer = world.City.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Tunnel && z.Access is AccessType.Sewer or AccessType.LargeSewer);
        if (sewer != null)
        {
            Vector2 at = new(sewer.Width / 2f, CityMap.LaneY);
            world.DebugTeleport(sewer.Id, at + new Vector2(0f, 40f));
            await Wait(1.5);
            ZombieActor drowned = new(world, 6100, ZombieKind.Drowned, 1, sewer.Id, true);
            world.EntityParent(sewer.Id).AddChild(drowned);
            drowned.Position = at + new Vector2(50f, 20f);
            drowned.ApplySnapshot(drowned.Position, sewer.Id, ZombieState.Chase, false, 1f);
            await Wait(1.0);
            Shot("status2_drowned_wake");
            drowned.QueueFree();
        }
    }

    private async Task AmmoAndFire(GameWorld world, ZoneInfo street, Vector2 origin)
    {
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 50f));
        await Wait(2.0);
        Vector2 spot = world.Local.Position + new Vector2(0f, -14f);
        world.SpawnFxPublic(street.Id, spot + new Vector2(60f, 0f), FxKind.AmmoKept);
        world.SpawnFxPublic(street.Id, spot + new Vector2(90f, 4f), FxKind.AmmoLost);
        await Wait(0.2);
        Shot("status2_arrows_stuck");
        await Wait(1.2);
        Shot("status2_arrows_leaving");

        // Fire burns lower and steams in a downpour.
        world.SpawnHazard(HazardKind.Fire, street.Id, spot + new Vector2(-80f, 0f));
        await Wait(0.8);
        Shot("status2_fire_dry");
        world.ForceEvent(WorldEventKind.Storm);
        await Wait(4.6);
        world.SpawnHazard(HazardKind.Fire, street.Id, spot + new Vector2(-80f, 0f));
        await Wait(1.0);
        Shot("status2_fire_rain");
        world.ForceEvent(WorldEventKind.None);

        // The exhaust of a driven vehicle.
        world.Campaign.AddProject(BaseProjects.VehicleBay);
        world.DebugGive("fuel", 2);
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 24f));
        await Wait(0.5);
        Input.ActionPress(GameInput.Right);
        await Wait(1.4);
        Shot("status2_exhaust");
        Input.ActionRelease(GameInput.Right);
    }

    private async Task CrewStances(GameWorld world, ZoneInfo street, Vector2 origin)
    {
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 80f));
        List<CrewActor> crew = [];
        (CrewMood Mood, RoutineActivity Activity, float X)[] plan =
        [
            (CrewMood.Friendly, RoutineActivity.Chatting, -120f),
            (CrewMood.Friendly, RoutineActivity.Chatting, -98f),
            (CrewMood.Cold, RoutineActivity.Chatting, -30f),
            (CrewMood.Cold, RoutineActivity.Chatting, 50f),
            (CrewMood.Apart, RoutineActivity.Resting, 120f),
            (CrewMood.Plain, RoutineActivity.Resting, 160f),
        ];
        for (int i = 0; i < plan.Length; i++)
        {
            SurvivorMember member = new() { Id = 40 + i, Name = $"C{i}", Look = SurvivorLook.Gallery[(i + 2) % SurvivorLook.Gallery.Length].Encode(), Role = SurvivorRole.Farmer };
            CrewActor actor = new(world, member, street.Id, origin + new Vector2(plan[i].X, 40f + ((i % 2) * 6f)), plan[i].Activity);
            world.EntityParent(street.Id).AddChild(actor);
            crew.Add(actor);
        }

        crew[0].SetStance(CrewMood.Friendly, crew[1].Position.X);
        crew[1].SetStance(CrewMood.Friendly, crew[0].Position.X);
        crew[2].SetStance(CrewMood.Cold, crew[3].Position.X);
        crew[3].SetStance(CrewMood.Cold, crew[2].Position.X);
        crew[4].SetStance(CrewMood.Apart, crew[5].Position.X);
        crew[5].SetStance(CrewMood.Plain, crew[5].Position.X);
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 90f));
        await Wait(1.2);
        Shot("status2_crew_stances");
        foreach (CrewActor actor in crew)
        {
            actor.QueueFree();
        }
    }

    private async Task CompassAndRespawn(GameWorld world, ZoneInfo street, Vector2 origin)
    {
        world.DebugTeleport(street.Id, origin + new Vector2(0f, 24f));
        world.Hud.Visible = true;
        world.DebugLearnAll();
        int shot = 0;
        foreach (IGrouping<LocationKind, LocationId> group in world.Locations.Known.GroupBy(i => i.Kind))
        {
            world.Track(group.First());
            if (shot == 0)
            {
                world.Hud.PingCompass();
            }

            await Wait(shot == 0 ? 0.3 : 0.2);
            Shot($"status2_compass_{group.Key}".ToLowerInvariant());
            shot++;
        }

        world.Track(null);
        world.Hud.Visible = false;

        // The player dies and gets up with a glow.
        world.Local.Damage(1000f);
        await Wait(3.0);
        world.RespawnLocal();
        await Wait(0.3);
        Shot("status2_respawn_rise");
        world.Hud.Visible = true;
    }
}
