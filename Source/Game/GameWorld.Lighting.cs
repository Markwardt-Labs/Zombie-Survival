namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly LightRig lighting = new();

    private float timeTimer;

    private float flashlightDrain;

    private bool lightingSnap = true;

    /// <summary>Gets or sets a day number that stands in for the real one when the moon phase is chosen, so an automated run can show every phase.</summary>
    public int? DebugMoonDay { get; set; }

    /// <summary>Starts a burst of a kind at a point of the zone the local player is in, so an automated run can show blood stains.</summary>
    public void DebugFx(FxKind kind, Vector2 position)
        => SpawnFxLocal(Local.Zone, position, kind);

    /// <summary>Gets the scene lighting and the clock of the city.</summary>
    public LightRig Lighting => lighting;

    /// <summary>Returns whether the local player sees a point of a zone: it is in their room or one joined by an open door. Interaction prompts only name things that pass this.</summary>
    public bool PointSeen(int zone, Vector2 point)
        => !views.TryGetValue(zone, out ZoneView? view) || view.Sees(point);

    private void SetupLighting()
    {
        AddChild(lighting);
        lighting.Cycle.Set(session.Save?.Hour ?? session.StartHour ?? DayCycle.StartHour);
    }

    // A zone is entered already lit: only changes while the player stays in it are eased.
    private void LightArrival()
    {
        ZoneInfo zone = City.Zones[Local.Zone];
        lighting.Update(0f, zone.IsRoom, true, InteriorBoost, zone.Kind == ZoneKind.Tunnel, zone.Kind == ZoneKind.Yard);
        Hud.SetDaylight(zone.IsRoom ? lighting.Cycle.Daylight : 0f);
        EnsureView(Local.Zone).UpdateLighting(lighting);
        ShowWeatherIn(zone);
        skyOverlay?.Snap();
        rain?.Snap();
    }

    private void UpdateLighting(float dt)
    {
        ZoneInfo zone = City.Zones[Local.Zone];
        lighting.Update(dt, zone.IsRoom, lightingSnap, InteriorBoost, zone.Kind == ZoneKind.Tunnel, zone.Kind == ZoneKind.Yard);
        Hud.SetDaylight(zone.IsRoom ? lighting.Cycle.Daylight : 0f);
        lightingSnap = false;
        UpdateEcho(zone);
        lighting.MoonPhase = GroundSky.MoonPhaseOfDay(DebugMoonDay ?? DayNumber);
        ZoneView view = EnsureView(Local.Zone);
        view.UpdateLighting(lighting);
        view.UpdateSight(Local.Position, !Local.Dead);
        view.UpdateParallax(camera.Position.X);
        view.SetHorizonSmoke(status.Smoke);
        if (IsHost && HasPeers)
        {
            timeTimer -= dt;
            if (timeTimer <= 0f)
            {
                timeTimer = 5f;
                Rpc(nameof(RpcTime), lighting.Cycle.Hour);
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTime(float hour)
    {
        if (built)
        {
            lighting.Cycle.Set(hour);
        }
    }

    /// <summary>Switches the local flashlight on or off, if the bag holds one.</summary>
    public void ToggleFlashlight()
    {
        if (Local.Dead)
        {
            return;
        }

        int slot = FlashlightSlot();
        if (slot < 0)
        {
            return;
        }

        if (Local.FlashlightOn)
        {
            SetFlashlight(false);
        }
        else if (EnsureCharge(slot))
        {
            SetFlashlight(true);
        }
        else
        {
        }
    }

    private int FlashlightSlot()
        => GearRules.LampSlot(Local.Bag.Slots);

    private void SetFlashlight(bool on)
    {
        Local.SetFlashlight(on);
        PlayOwn("equip", 0.5f);
        if (IsHost)
        {
            HostFlashlightChanged(Local.PeerId, on);
        }
        else
        {
            RpcId(1, nameof(RpcFlashlight), on);
        }
    }

    private void HostFlashlightChanged(int peer, bool on)
    {
        if (peer != Local.PeerId && Players.TryGetValue(peer, out PlayerActor? player))
        {
            player.SetFlashlight(on);
        }

        if (HasPeers)
        {
            foreach (int other in Multiplayer.GetPeers())
            {
                if (other != peer)
                {
                    RpcId(other, nameof(RpcFlashlightChanged), peer, on);
                }
            }
        }
    }

    private bool EnsureCharge(int slot)
    {
        ItemStack stack = Local.Bag.Slots[slot]!;
        if (stack.Durability > 0)
        {
            return true;
        }

        if (!Local.Bag.Remove("battery", 1))
        {
            return false;
        }

        Local.Bag.Slots[slot] = stack with { Durability = stack.Def.Durability };
        BagChanged();
        return true;
    }

    private void UpdateFlashlight(float dt)
    {
        if (!Local.FlashlightOn)
        {
            flashlightDrain = 0f;
            Local.BeamSeconds = 999f;
            return;
        }

        int slot = FlashlightSlot();
        if (slot < 0 || Local.Dead)
        {
            SetFlashlight(false);
            return;
        }

        Local.BeamSeconds = Math.Max(0f, Local.Bag.Slots[slot]!.Durability - flashlightDrain);
        flashlightDrain += dt * ProjectGoods.FlashlightDrain(Campaign.HasProject(BaseProjects.LanternRack));
        if (flashlightDrain < 1f)
        {
            return;
        }

        int seconds = (int)flashlightDrain;
        flashlightDrain -= seconds;
        ItemStack stack = Local.Bag.Slots[slot]!;
        Local.Bag.Slots[slot] = stack with { Durability = Math.Max(0, stack.Durability - seconds) };
        if (Local.Bag.Slots[slot]!.Durability <= 0 && !EnsureCharge(slot))
        {
            SetFlashlight(false);
            SpawnFxLocal(Local.Zone, Local.Position + new Vector2(Local.FacingRight ? 7f : -7f, -26f), FxKind.Spark);
        }

        BagChanged();
    }
}
