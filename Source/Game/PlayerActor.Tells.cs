namespace Markwardt.ZombieSurvival;

public sealed partial class PlayerActor
{
    /// <summary>Gets whether the player is crouching: slower, quieter and harder to notice, with a lowered body and flashlight. Remote players follow what their machine sends.</summary>
    public bool Crouched => crouched && !Dead && !IsHiding;

    /// <summary>Gets whether the player is walking or running now.</summary>
    public bool Moving => moving;

    /// <summary>Gets whether the player is out of breath and cannot sprint yet.</summary>
    public bool Winded => sprintGate.Winded;

    /// <summary>Gets whether a grip holds the player's feet.</summary>
    public bool Slowed => slowTime > 0f;

    /// <summary>Gets the tells of the player now showing, from conditions and the crouch.</summary>
    public FigureTell ShownTells => Dead || IsHiding
        ? FigureTell.None
        : conditionTells | (crouched ? FigureTell.Crouched : FigureTell.None) | (TunnelWater.At(world.City.Zones[Zone], Position) ? FigureTell.Wading : FigureTell.None);

    /// <summary>Gets the tells of this player that the other peers see, packed for the wire with <see cref="FigureTellRules.ToWire"/>: the conditions, the grip and the lost breath of the local player, or what a remote player's machine last told.</summary>
    public uint WireTells
    {
        get
        {
            if (Dead || IsHiding)
            {
                return 0u;
            }

            FigureTell shown = conditionTells;
            if (IsLocal)
            {
                shown |= (Slowed ? FigureTell.Slowed : FigureTell.None) | (Winded ? FigureTell.Winded : FigureTell.None);
            }

            shown |= FigureTellRules.WeaponTells(WeaponCode);
            // The tank goes along even on foot: a dry driver has no ride here, and the others must still hear why.
            return FigureTellRules.ToWire(shown, FlashlightOn && beamSeconds < FigureTellRules.BatteryWarning) | FuelGauge.ToWire(FuelStage, SpareFuel);
        }
    }

    /// <summary>Gets the tells of the needs that the other peers see, packed with <see cref="FigureTellRules.NeedsToWire"/>.</summary>
    public byte WireNeeds => Dead || IsHiding ? (byte)0 : FigureTellRules.NeedsToWire(conditionTells);

    /// <summary>Gets the condition tells now set on the figure, without the crouch.</summary>
    public FigureTell ConditionTells => conditionTells;

    /// <summary>Takes the tells a remote player's machine sent; the flashlight of a remote player dims and flickers when its battery is nearly out.</summary>
    public void SyncTells(uint wire, byte needs = 0)
    {
        if (IsLocal)
        {
            return;
        }

        conditionTells = FigureTellRules.FromWire(wire) | FigureTellRules.NeedsFromWire(needs);
        SetFuel(FuelGauge.StageOf(wire), FuelGauge.SpareOf(wire));
        beamSeconds = FigureTellRules.LowBatteryOf(wire) ? FigureTellRules.RemoteLowSeconds : 999f;
    }

    /// <summary>Gets the figure tells that sit on this player.</summary>
    public FigureTells Tells => tells;

    /// <summary>Sets the condition tells of the local player: bleeding, a bandage, a chill, soaked clothes. They are computed on this machine from its own conditions and never sent.</summary>
    public void SetConditionTells(FigureTell value)
    {
        conditionTells = value;
    }

    /// <summary>Gets or sets the seconds of charge the flashlight has left; the beam dims and flickers in the last twenty.</summary>
    public float BeamSeconds
    {
        get => beamSeconds;
        set => beamSeconds = value;
    }

    /// <summary>Plays a one off tell on the figure, such as the flakes of broken armor.</summary>
    public void Pulse(TellPulse pulse, int amount = 1)
    {
        ShowPulse(pulse, amount);
        if (IsLocal)
        {
            world.SharePulse(pulse, amount);
        }
    }

    /// <summary>Plays a one off tell on the figure without telling the other peers, for a pulse that came from the player's own machine.</summary>
    public void ShowPulse(TellPulse pulse, int amount = 1)
    {
        tells.Height = sprite.BodyHeight;
        tells.Pulse(pulse, amount);
        if (pulse == TellPulse.Nap && !Dead)
        {
            StartNap();
        }
        if (pulse == TellPulse.PickSnap && GetParent() is { } ground)
        {
            ground.AddChild(new SpentRounds(Position + new Vector2(sprite.FacingRight ? 12f : -12f, 0f), CrewTool.Lockpick, sprite.BodyHeight * 0.5f) { ZIndex = ZIndex });
        }
    }

    private void UpdateTells()
    {
        sprite.ShowAlight((float)GetProcessDeltaTime(), !Dead && !IsHiding && world.InBurningFuel(Zone, Position));
        FigureTell shown = ShownTells;
        if (IsLocal)
        {
            if (Slowed)
            {
                shown |= FigureTell.Slowed;
            }

            if (Winded && !Dead)
            {
                shown |= FigureTell.Winded;
            }
        }

        if (AtFire && !Dead && !IsHiding && (shown & FigureTell.Wet) != 0)
        {
            shown |= FigureTell.Steaming;
        }

        if (crouched && !Dead && !IsHiding && FigureTellRules.InShade(true, world.StealthFactor(this)))
        {
            shown |= FigureTell.Shadowed;
        }

        tells.Riding = Ride != RideKind.None;
        tells.Facing = sprite.FacingRight ? 1f : -1f;
        // A crouch squashes the figure toward its feet, so the head and neck tells come down with it.
        tells.Height = sprite.BodyHeight * FigureTellRules.Posture(shown).Squash;

        tells.Set(shown);
        if (!Dead && (conditionTells & FigureTellRules.GarmentMask) != dressed)
        {
            // Weather gear goes on or comes off: paint the figure again in it, on every machine.
            dressed = conditionTells & FigureTellRules.GarmentMask;
            SetWeapon(Weapon, WeaponCode);
        }

        sprite.SetPosture(FigureTellRules.Posture(shown));
        // Hurt shows on the figure for everyone; the health of a remote player comes with their snapshot.
        sprite.SetWounds(Health / world.MaxHealthNow, PeerId);
    }
}
