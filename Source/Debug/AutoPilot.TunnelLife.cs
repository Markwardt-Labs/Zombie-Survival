namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>The life of the tunnels (--auto=tunnellife): for each kind of tunnel a bat ledge hanging calm, woken, lit and scattering at a shot, then at night, and a rat swimming in a sewer, as crops <c>tl_*.png</c>.</summary>
    private async Task TunnelLifeShots(GameWorld world)
    {
        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        CityMap city = world.City;
        foreach (AccessType access in new[] { AccessType.Subway, AccessType.Sewer, AccessType.LargeSewer, AccessType.Catacomb })
        {
            ZoneInfo tunnel = city.Zones.First(z => z.Kind == ZoneKind.Tunnel && z.Access == access);
            BatRoost roost = TunnelLife.Roosts(tunnel, TunnelWall.Plan(tunnel))[0];
            float lane = tunnel.Floor.Position.Y + 22f;
            Vector2 view = new(roost.At.X, 130f);
            world.DebugClearZone(tunnel.Id);
            world.DebugTeleport(tunnel.Id, new Vector2(roost.At.X + 130f, lane));
            await Wait(2.0);
            Shot($"tl_{access}_calm");
            Crop(world, $"tl_{access}_calm_zoom", view, 80f, 70f, 5);

            // Standing under them with no light only makes them shift when walked past; the light drives them off.
            for (float x = 80f; x > 0f; x -= 1.4f)
            {
                world.Local.Position = new Vector2(roost.At.X + x, lane);
                await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            }

            Crop(world, $"tl_{access}_stir_zoom", view, 80f, 70f, 5);
            await Wait(0.4);
            world.DebugFireShot(new Vector2(roost.At.X + 60f, lane - 26f));
            await Wait(0.3);
            Crop(world, $"tl_{access}_burst_a", view, 130f, 100f, 4);
            await Wait(0.35);
            Crop(world, $"tl_{access}_burst_b", view, 130f, 100f, 4);
            Shot($"tl_{access}_burst");
            await Wait(0.6);
            Crop(world, $"tl_{access}_burst_c", view, 130f, 100f, 4);
        }

        // A light held under a ledge, and the same ledge kind at night when most are out.
        ZoneInfo vault = city.Zones.First(z => z.Kind == ZoneKind.Tunnel && z.Access == AccessType.Catacomb);
        IReadOnlyList<BatRoost> ledges = TunnelLife.Roosts(vault, TunnelWall.Plan(vault));
        Vector2 under = new(ledges[^1].At.X, vault.Floor.Position.Y + 22f);
        world.DebugClearZone(vault.Id);
        world.DebugTeleport(vault.Id, under);
        await Wait(1.5);
        world.DebugGive("flashlight", 1);
        world.Local.SetFlashlight(true);
        Crop(world, "tl_light_a", new Vector2(under.X, 130f), 80f, 70f, 5);
        await Wait(0.7);
        Shot("tl_light");
        await Wait(1.1);
        Crop(world, "tl_light_b", new Vector2(under.X, 130f), 80f, 70f, 5);
        world.Local.SetFlashlight(false);
        world.Lighting.Cycle.Set(23f);
        under = new Vector2(ledges[0].At.X + 120f, under.Y);
        world.DebugTeleport(vault.Id, under);
        await Wait(1.5);
        Crop(world, "tl_night", new Vector2(ledges[0].At.X, 130f), 80f, 70f, 5);
        world.Lighting.Cycle.Set(12f);

        ZoneInfo sewer = city.Zones.First(z => z.Kind == ZoneKind.Tunnel && z.Access == AccessType.Sewer);
        RatSpot? spot = AmbientPlan.Rats(city, sewer).FirstOrDefault(r => TunnelWater.At(sewer, r.Position));
        if (spot is { } rat)
        {
            world.DebugClearZone(sewer.Id);
            world.DebugTeleport(sewer.Id, new Vector2(rat.Position.X + 130f, sewer.Floor.Position.Y + 18f));
            for (int i = 0; i < 14; i++)
            {
                await Wait(0.7);
                Crop(world, $"tl_swim_{i:00}", rat.Position, 70f, 24f, 5);
            }

            world.Local.Position = new Vector2(rat.Position.X, sewer.Floor.Position.Y + 18f);
            await Wait(1.1);
            Crop(world, "tl_swim_dive", rat.Position, 70f, 24f, 5);
        }
        else
        {
            GD.Print("tunnellife: no rat spot in the water of this sewer");
        }
    }
}
