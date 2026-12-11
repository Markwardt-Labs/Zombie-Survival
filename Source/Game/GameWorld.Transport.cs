namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float fuelLeft;

    private bool carFueled = true;

    private Vector2 lastDrive;

    private int lastDriveZone = -1;

    private float exhaustTimer;

    // The players whose car was last seen with something to burn, so the cough of running dry shows once on every machine.
    private readonly HashSet<int> fueled = [];

    private long lastCough;

    /// <summary>Returns the ride a zone gives now: a handcar in the subway with the Handcar Line built, a boat in the large sewers with the Boatyard built, the vehicle on the streets of the suburbs and midtown with the Vehicle Bay built. It does not know about fuel.</summary>
    public RideKind RideAt(int zone)
    {
        ZoneInfo info = City.Zones[zone];
        RideKind ride = TransportRules.Ride(info.Kind, info.Access, Campaign.HasProject(BaseProjects.Handcar), Campaign.HasProject(BaseProjects.Boatyard));
        if (ride != RideKind.None || !Campaign.HasProject(BaseProjects.VehicleBay))
        {
            return ride;
        }

        bool rubble = City.Rubble.Any(r => r.Zone == zone && !clearedRubble.Contains(r.Id));
        return VehicleRules.Ride(info.Kind, info.Access, true, Campaign.HasProject(BaseProjects.VehicleUpgrade), rubble);
    }

    /// <summary>Returns the speed multiplier a zone gives from its ride. A vehicle gives nothing while the local player is out of fuel, so the party shares what the leader has.</summary>
    public float RideFactor(int zone)
    {
        RideKind ride = RideAt(zone);
        return VehicleRules.BurnsFuel(ride) && !carFueled ? 1f : TransportRules.Factor(ride);
    }

    /// <summary>Shows the ride under every player and party member and sets the speed of the local player. Zone and project state are known on every machine, so each one draws the same.</summary>
    private void UpdateTransport()
    {
        float dt = (float)GetProcessDeltaTime();
        exhaustTimer -= dt;
        bool puff = exhaustTimer <= 0f;
        if (puff)
        {
            exhaustTimer = 0.2f;
        }

        foreach (PlayerActor player in Players.Values)
        {
            // Both hands on a handcart: nobody drives and wheels at once.
            RideKind ride = Pushing(player) ? RideKind.None : RideAt(player.Zone);
            if (player.IsLocal)
            {
                ride = DriveLocal(ride, dt);
                player.SetFuel(FuelGauge.Stage(fuelLeft), HasSpareFuel());
            }
            else
            {
                ride = FuelGauge.Shown(ride, player.FuelStage, player.SpareFuel);
            }

            ShowExhaust(player, ride, puff);

            player.SetRide(ride, LookOfRide(ride, player.PeerId));
            player.LightRide(Lighting, City.Zones[player.Zone].Kind == ZoneKind.Tunnel);
            if (player.IsLocal)
            {
                player.SpeedFactor = TransportRules.Factor(ride) * IllnessRules.SpeedFactor(Illness.Sick) * SurvivalRules.SpeedFactor(Survival.Signs);
            }
        }

        foreach (PartyActor member in partyActors.Values)
        {
            // A party shares the tank of whoever leads it.
            PlayerActor? leader = PartyLeader(member.Leader);
            int stage = leader?.FuelStage ?? FuelGauge.MaxStage;
            bool spare = leader?.SpareFuel ?? false;
            RideKind carried = FuelGauge.Shown(leader != null && Pushing(leader) ? RideKind.None : RideAt(member.Zone), stage, spare);
            member.SetRide(carried, LookOfRide(carried, member.Id + 1));
            member.SetFuel(stage, spare);
            member.LightRide(Lighting, City.Zones[member.Zone].Kind == ZoneKind.Tunnel);
        }

        UpdateIllness(dt);
    }

    // The look of a ride follows the day, the weather over the streets and what the city has connected, which every machine knows.
    private RideLook LookOfRide(RideKind ride, int owner)
    {
        if (ride == RideKind.None)
        {
            return default;
        }

        bool street = VehicleRules.BurnsFuel(ride);
        return RideLookRules.For(ride, owner, DayNumber, street && WorldEventPlan.Rains(ActiveEvent), street && GroundSnow > 0.4f, ConnectedSources().Count);
    }

    // A vehicle with fuel in the tank coughs a puff of exhaust behind it while it moves; the puffs stop when the fuel runs out, with one last dark cough.
    private void ShowExhaust(PlayerActor player, RideKind ride, bool puff)
    {
        bool dry = player.IsLocal ? !carFueled : FuelGauge.Dry(player.FuelStage, player.SpareFuel);
        if (!dry && VehicleRules.BurnsFuel(ride))
        {
            fueled.Add(player.PeerId);
        }
        else if (dry && fueled.Remove(player.PeerId) && VehicleRules.BurnsFuel(RideAt(player.Zone)))
        {
            for (int i = 0; i < 3; i++)
            {
                SpawnFxLocal(player.Zone, player.Position + new Vector2((player.FacingRight ? -1f : 1f) * (18f + (i * 5f)), -8f - (i * 3f)), FxKind.Puff);
            }

            if (player.IsLocal)
            {
                player.Pulse(TellPulse.GaveUp);
            }
        }

        if (!VehicleRules.BurnsFuel(ride) || player.Zone != Local.Zone || player.Clip is not (AnimClip.Walk or AnimClip.Run))
        {
            return;
        }

        Vector2 pipe = player.Position + new Vector2(player.FacingRight ? -20f : 20f, -6f);
        if (player.Sputtering)
        {
            // A nearly empty tank coughs dark puffs in uneven bursts instead of the steady grey ones.
            long tick = (long)(Time.GetTicksMsec() / 200UL);
            if (tick != lastCough && FuelGauge.CoughAt(tick))
            {
                SpawnFxLocal(player.Zone, pipe, FxKind.Soot);
            }

            lastCough = tick;
        }
        else if (puff)
        {
            SpawnFxLocal(player.Zone, pipe, FxKind.Puff);
        }
    }

    // The host burns only its own tank; of the others it knows the gauge stage each machine sends.
    private float SavedFuel(PlayerActor player)
        => player.IsLocal ? fuelLeft : FuelGauge.Seconds(player.FuelStage);

    private bool HasSpareFuel()
        => Array.Exists(Local.Bag.Slots, s => s != null && s.Id == "fuel");

    /// <summary>Burns fuel for the local player while driving and drops the ride when the bag has none.</summary>
    private RideKind DriveLocal(RideKind ride, float dt)
    {
        if (!VehicleRules.BurnsFuel(ride))
        {
            carFueled = true;
            lastDriveZone = -1;
            return ride;
        }

        bool moving = lastDriveZone == Local.Zone && Local.Position.DistanceTo(lastDrive) > 0.05f;
        lastDrive = Local.Position;
        lastDriveZone = Local.Zone;
        if (fuelLeft <= 0f)
        {
            int slot = Array.FindIndex(Local.Bag.Slots, s => s != null && s.Id == "fuel");
            if (slot < 0)
            {
                carFueled = false;
                return RideKind.None;
            }

            if (moving)
            {
                Local.Bag.TakeOne(slot);
                BagChanged();
                fuelLeft = VehicleRules.FuelSeconds;
            }
        }

        carFueled = true;
        if (moving)
        {
            fuelLeft = Math.Max(0f, fuelLeft - dt);
        }

        return ride;
    }
}
