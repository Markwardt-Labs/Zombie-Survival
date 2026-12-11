namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly (string Name, SurvivalData Body, AilmentStance? Stance)[] bodyStates =
    [
        ("fine", new SurvivalData(), null),
        ("hungry", new SurvivalData { Food = 20f }, AilmentStance.Clutch),
        ("thirsty", new SurvivalData { Water = 20f }, AilmentStance.Parched),
        ("tired", new SurvivalData { Rest = 10f }, AilmentStance.Yawn),
        ("freezing", new SurvivalData { Temperature = -95f }, AilmentStance.Huddle),
        ("overheating", new SurvivalData { Temperature = 95f }, AilmentStance.Wipe),
        ("soaked", new SurvivalData { Wetness = 100f }, null),
        ("fever", new SurvivalData { Fever = 200f }, AilmentStance.Huddle),
        ("festering", new SurvivalData { Fester = 200f }, AilmentStance.Nurse),
    ];

    /// <summary>Puts the local player through every trouble of the body in a street at noon: a sheet <c>survival_states.png</c> of the figure cropped from the screen with each, a screen shot of each, eating and drinking at full health, a fire warming a chilled body, the Character page and a bag item. Prints <c>SURVIVAL FAIL</c> lines when a pose, a need or an effect does not match.</summary>
    private async Task Survival(GameWorld world)
    {
        int failures = 0;
        void Check(bool ok, string what)
        {
            if (!ok)
            {
                failures++;
                GD.Print($"SURVIVAL FAIL {what}");
            }
        }

        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street);
        world.DebugTeleport(street.Id, new Vector2(street.Width / 2f, CityMap.LaneY + 24f));
        await Wait(1.0);
        Image? sheet = null;
        for (int i = 0; i < bodyStates.Length; i++)
        {
            (string name, SurvivalData body, AilmentStance? stance) = bodyStates[i];
            // A step ends the pose of the state before, and the wait starts anew.
            Input.ActionPress(GameInput.Right);
            await Wait(0.2);
            Input.ActionRelease(GameInput.Right);
            world.Survival.Load(body);
            await Wait(3.4);
            Check(world.Local.BodyStance == stance, $"{name}: pose {world.Local.BodyStance?.ToString() ?? "none"} instead of {stance?.ToString() ?? "none"}");
            Image image = GetViewport().GetTexture().GetImage();
            Shot($"survival_{name}");
            Vector2 scale = image.GetSize() / (Vector2)GetViewport().GetVisibleRect().Size;
            Vector2 feet = world.Local.GetGlobalTransformWithCanvas().Origin * scale;
            Vector2 size = new Vector2(80f, 76f) * (image.GetWidth() / 640f);
            sheet ??= Image.CreateEmpty((int)size.X * 3, (int)size.Y * ((bodyStates.Length + 2) / 3), false, image.GetFormat());
            sheet.BlitRect(image, new Rect2I((Vector2I)(feet - new Vector2(size.X / 2f, size.Y - (14f * image.GetWidth() / 640f))), (Vector2I)size), new Vector2I((i % 3) * (int)size.X, (i / 3) * (int)size.Y));
        }

        sheet?.SavePng($"{output}/survival_states.png");

        // Food and water are taken at full health when the body wants them.
        world.Survival.Load(new SurvivalData { Food = 20f, Water = 20f });
        world.Local.Health = world.MaxHealthNow;
        world.DebugGive("beans", 1);
        world.DebugGive("purified", 1);
        world.DebugUseItem("beans");
        world.DebugUseItem("purified");
        Check(world.Survival.Food > 45f && world.Survival.Water > 85f, $"eating: food {world.Survival.Food:0} water {world.Survival.Water:0}");

        // A fire close by brings a chilled body round.
        world.Lighting.Cycle.Set(1f);
        world.Survival.Load(new SurvivalData { Temperature = -80f });
        world.DebugCampfire(street.Id, world.Local.Position + new Vector2(26f, 0f));
        await Wait(6.0);
        Check(world.Survival.Temperature > -50f, $"fire: temperature {world.Survival.Temperature:0}");
        Shot("survival_fire");

        // Another player shows what their machine sends.
        PlayerActor other = world.DebugAddRemotePlayer(300, "Peer", SurvivorLook.Gallery[3], street.Id, world.Local.Position + new Vector2(-70f, 0f));
        other.SyncTells(0u, FigureTellRules.NeedsToWire(FigureTell.Hungry));
        await Wait(3.4);
        Check(other.BodyStance == AilmentStance.Clutch, $"peer: pose {other.BodyStance?.ToString() ?? "none"}");
        Shot("survival_peer");

        // By the fire a soaked figure steams and holds its hands out, on this machine and for a peer.
        world.Survival.Load(new SurvivalData { Wetness = 100f });
        PlayerActor wet = world.DebugAddRemotePlayer(301, "Wet", SurvivorLook.Gallery[5], street.Id, world.Local.Position + new Vector2(52f, 0f));
        wet.SyncTells(FigureTellRules.ToWire(FigureTell.Wet, false));
        Image? row = null;
        await Wait(2.0);
        Check(world.Local.AtFire && world.Local.Tells.Active.HasFlag(FigureTell.Steaming), $"steam: at fire {world.Local.AtFire}, tells {world.Local.Tells.Active}");
        Check(world.Local.BodyStance == AilmentStance.Warming, $"warming: pose {world.Local.BodyStance?.ToString() ?? "none"}");
        Check(wet.Tells.Active.HasFlag(FigureTell.Steaming), "peer steam");
        Crop(world, ref row, 0, new Vector2(26f, 0f));
        Shot("survival_warming");

        world.DebugSit();
        await Wait(1.5);
        Check(world.Local.BodyStance == AilmentStance.WarmingSat, $"warming sat: pose {world.Local.BodyStance?.ToString() ?? "none"}");
        Crop(world, ref row, 1, new Vector2(10f, 0f));
        Input.ActionPress(GameInput.Left);
        await Wait(0.7);
        Input.ActionRelease(GameInput.Left);
        await Wait(0.4);

        world.Local.Pulse(TellPulse.Nap);
        await Wait(1.2);
        Check(world.Local.Napping, "nap");
        Crop(world, ref row, 2, Vector2.Zero);
        Input.ActionPress(GameInput.Left);
        await Wait(0.4);
        Input.ActionRelease(GameInput.Left);
        Check(!world.Local.Napping, "nap goes on while walking");
        row?.SavePng($"{output}/survival_rest.png");

        // The flames of a barrel camp warm as a campfire does.
        ZoneInfo? camp = world.City.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && z.StreetProps.Any(q => q.Id == "barrel_camp"));
        if (camp != null)
        {
            Vector2 barrel = camp.StreetProps.First(q => q.Id == "barrel_camp").Position;
            world.DebugTeleport(camp.Id, barrel + new Vector2(0f, 8f));
            await Wait(1.5);
            Check(world.Local.AtFire, "barrel camp does not warm");
            Shot("survival_barrels");
            world.DebugTeleport(street.Id, new Vector2(street.Width / 2f, CityMap.LaneY + 24f));
            await Wait(1.0);
        }
        else
        {
            GD.Print("survival: no barrel camp in this city");
        }

        // Death ends what was killing the survivor at once, so nothing saved while they lie dead is lethal.
        world.Survival.Load(new SurvivalData { Food = 0f, Water = 0f, Temperature = -100f });
        world.Local.Damage(10000f);
        await Wait(0.3);
        Check(world.Survival.Food >= 60f && world.Survival.Water >= 60f && world.Survival.HealthDrain <= 0f, "death keeps lethal needs");
        await Wait(2.0);
        Input.ActionPress(GameInput.Interact);
        await Wait(0.2);
        Input.ActionRelease(GameInput.Interact);
        await Wait(2.0);

        world.Lighting.Cycle.Set(12f);
        world.Survival.Load(new SurvivalData { Food = 0f, Water = 20f, Rest = 20f, Temperature = -80f, Wetness = 80f, Fester = 100f });
        world.DebugGive("soup", 1);
        world.Hud.ToggleMenu();
        await Wait(0.8);
        Shot("survival_character");
        world.Hud.ToggleInventory();
        await Wait(0.8);
        Shot("survival_inventory");
        GD.Print(failures == 0 ? "survival: ok" : $"survival: {failures} FAIL");
    }

    // Cuts the figure out of the screen into a row of three.
    private void Crop(GameWorld world, ref Image? row, int place, Vector2 shift)
    {
        Image image = GetViewport().GetTexture().GetImage();
        Vector2 scale = image.GetSize() / (Vector2)GetViewport().GetVisibleRect().Size;
        Vector2 feet = (world.Local.GetGlobalTransformWithCanvas() * shift) * scale;
        Vector2 size = new Vector2(112f, 80f) * (image.GetWidth() / 640f);
        row ??= Image.CreateEmpty((int)size.X * 3, (int)size.Y, false, image.GetFormat());
        row.BlitRect(image, new Rect2I((Vector2I)(feet - new Vector2(size.X / 2f, size.Y - (14f * image.GetWidth() / 640f))), (Vector2I)size), new Vector2I(place * (int)size.X, 0));
    }
}
