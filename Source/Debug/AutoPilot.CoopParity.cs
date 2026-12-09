namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    // The first two parts take this long from the start; the third starts after it.
    private static readonly double secondsOfFirstParts = 112.0;

    private int coopFails;

    private double coopZero;

    private async Task CoopAt(double seconds)
    {
        double left = (coopZero + seconds) - Time.GetUnixTimeFromSystem();
        if (left > 0.0)
        {
            await Wait(left);
        }
    }

    private void CoopCheck(string role, bool ok, string text)
    {
        if (!ok)
        {
            coopFails++;
        }

        GD.Print($"COOPPARITY {(ok ? "ok" : "FAIL")} {role} {text}");
    }

    /// <summary>Two peer parity run on a virtual display: the host (`--part=host --host --port=N`) and one client (`--part=client --join=127.0.0.1 --port=N`) run the same timed script and take a screenshot of the same moment, `cp_ROLE_LABEL.png` with the other peer's figure also cropped as `cp_ROLE_LABEL_peer.png`. The host sprints in a cold snap, bleeds, swings a fitted bat at a zombie, searches, brings a horde and hides, the client sprints, bleeds and is hurt, so what each peer sees of the other (footprints, breath, tells, weapon look, hidden, opened lids) can be compared; <see cref="CoopParity2"/> then covers hand tools, weapon wear, the newer zombie kinds, bricks, a burning body, lairs and barricade arms, and <see cref="CoopParity3"/> the states of rounds 16 and 17, also for a late joiner (`--only=third`, `--late`). Prints `COOPPARITY` lines and `COOPPARITY FAIL` for a mismatch.</summary>
    private async Task CoopParity(GameWorld world)
    {
        bool host = arguments.GetValueOrDefault("part", "host") == "host";
        string role = host ? "host" : "client";
        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        bool late = arguments.ContainsKey("late");
        bool thirdOnly = late || arguments.GetValueOrDefault("only", string.Empty) == "third";
        if (!(late && host))
        {
            for (int i = 0; i < 600 && world.Players.Count < 2; i++)
            {
                await Wait(0.1);
            }

            CoopCheck(role, world.Players.Count >= 2, $"both peers present: {world.Players.Count}");
        }

        // Both processes run on one machine, so the shared wall clock keeps the two scripts on the same marks: --t0 is the unix second the script starts at.
        double zero = arguments.TryGetValue("t0", out string? t0) ? double.Parse(t0, System.Globalization.CultureInfo.InvariantCulture) : Time.GetUnixTimeFromSystem();
        coopZero = zero;
        if (thirdOnly)
        {
            await CoopParity3(world, role, host, late);
            GD.Print($"COOPPARITY done {role} fails={coopFails}");
            return;
        }

        world.DebugFreezeWeather(false);
        await Wait(1.0);
        PlayerActor other = world.Players.Values.First(p => !p.IsLocal);
        ZoneInfo street = world.City.Zones[world.Local.Zone];
        netFinished = false;
        _ = NetHealLoop(world);

        // Both stand close together in the same street: the host to the left, the client to the right.
        Vector2 home = new(street.Width / 2f, street.Arrival(world.City.Gates[0]).Y);
        if (host)
        {
            world.DebugClearZone(street.Id);
        }

        world.DebugTeleport(street.Id, home + new Vector2(host ? -60f : 20f, host ? 0f : 6f));
        await CoopAt(3.0);
        if (host)
        {
            world.ForceEvent(WorldEventKind.ColdSnap);
        }

        await CoopAt(4.5);
        CoopCheck(role, world.ActiveEvent == WorldEventKind.ColdSnap, $"cold snap on both: {world.ActiveEvent}");

        // Phase one: the host sprints right in the snow.
        if (host)
        {
            Input.ActionPress(GameInput.Right);
            Input.ActionPress(GameInput.Sprint);
        }

        await CoopAt(6.5);
        if (!host)
        {
            CoopCheck(role, other.Clip is AnimClip.Run or AnimClip.Walk, $"the host runs on the client: {other.Clip}");
            CoopCheck(role, (world.Trail?.Count ?? 0) >= 3, $"prints of the other peer lie in the street: {world.Trail?.Count ?? 0}");
        }

        await CoopAt(7.0);
        await CoopMark(world, role, other, "hostsprint", host);
        if (host)
        {
            Input.ActionRelease(GameInput.Right);
            Input.ActionRelease(GameInput.Sprint);
        }

        // Phase two: the client bleeds, gets wet and sprints left, the host watches the tells and the prints.
        await CoopAt(8.0);
        if (!host)
        {
            world.DebugBleed(0.5f, 30f);
            Input.ActionPress(GameInput.Left);
            Input.ActionPress(GameInput.Sprint);
        }

        await CoopAt(11.0);
        await CoopMark(world, role, other, "clientsprint", !host);
        if (!host)
        {
            Input.ActionRelease(GameInput.Left);
            Input.ActionRelease(GameInput.Sprint);
        }
        else
        {
            CoopCheck(role, other.Clip is AnimClip.Run or AnimClip.Walk, $"the client runs on the host: {other.Clip}");
            CoopCheck(role, other.ConditionTells.HasFlag(FigureTell.Bleeding), $"the client bleeds on the host: {other.ConditionTells}");
            CoopCheck(role, other.ConditionTells.HasFlag(FigureTell.ColdBreath), $"the client's cold breath on the host: {other.ConditionTells}");
            CoopCheck(role, (world.Trail?.Count ?? 0) >= 3, $"prints of the other peer lie in the street: {world.Trail?.Count ?? 0}");
        }

        // Phase three: the host swings a fitted bat at a zombie.
        await CoopAt(12.0);
        if (host)
        {
            world.DebugGive("bat", 1);
            int bat = Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "bat");
            world.Local.Bag.Slots[bat] = world.Local.Bag.Slots[bat]! with { Mods = "sharpened,reinforced" };
            world.Local.Bag.Equip(bat);
            world.BagChanged();
            world.DebugTeleport(street.Id, world.Local.Position);
            world.DebugSpawnAt(street.Id, world.Local.Position + new Vector2(26f, 0f), 1, false);
        }

        await CoopAt(14.0);
        if (host)
        {
            Input.ActionPress(GameInput.Attack);
        }

        await CoopAt(14.25);
        await CoopMark(world, role, other, "swing", host);
        if (host)
        {
            Input.ActionRelease(GameInput.Attack);
        }
        else
        {
            CoopCheck(role, other.Weapon == WeaponStyle.Bat && ModLook.MaskOf(other.WeaponCode) == ModLook.Mask("sharpened,reinforced"), $"the host's bat and mods: {other.Weapon} mask {ModLook.MaskOf(other.WeaponCode)}");
        }

        // Phase four: a one off tell (armor flakes) and hiding.
        await CoopAt(16.0);
        if (host)
        {
            world.Local.Pulse(TellPulse.Flake, 6);
        }

        await CoopAt(16.15);
        await CoopMark(world, role, other, "flake", host);
        await CoopAt(17.0);
        if (host)
        {
            world.DebugClearZone(street.Id);
        }

        await CoopAt(18.0);
        if (host)
        {
            world.Local.SetHidden(true);
        }

        await CoopAt(19.0);
        if (!host)
        {
            CoopCheck(role, other.IsHiding && !other.Visible, $"the hidden host is not drawn: hiding {other.IsHiding} visible {other.Visible}");
        }

        await CoopMark(world, role, other, "hidden", host);
        if (host)
        {
            world.Local.SetHidden(false);
        }

        // Phase five: a horde with its leader.
        await CoopAt(20.0);
        if (host)
        {
            world.DebugHordeNow(6);
        }

        await CoopAt(24.0);
        await CoopMark(world, role, other, "horde", host);
        if (!host)
        {
            CoopCheck(role, world.DebugZombieCounts().Alive >= 3, $"the horde shows on the client: {world.DebugZombieCounts()}");
        }

        await CoopAt(25.0);
        if (host)
        {
            world.DebugClearZone(street.Id);
        }

        await CoopParity2(world, role, other, street, host, home);
        netFinished = true;
        coopZero += secondsOfFirstParts;
        await CoopParity3(world, role, host, false);
        GD.Print($"COOPPARITY done {role} fails={coopFails}");
    }

    private async Task CoopMark(GameWorld world, string role, PlayerActor other, string label, bool localActs)
    {
        Shot($"cp_{role}_{label}");
        Crop(world, $"cp_{role}_{label}_peer", other.Position + new Vector2(0f, -24f), 70f, 40f, 3);
        GD.Print($"COOPPARITY mark {role} {label} peer clip={other.Clip} weapon={other.Weapon}/{other.WeaponCode} tells={other.ShownTells} hiding={other.IsHiding} work={other.WorkTool} prints={world.Trail?.Count ?? 0} zombies={world.DebugZombieCounts()} acts={localActs}");
        await Task.CompletedTask;
    }
}
