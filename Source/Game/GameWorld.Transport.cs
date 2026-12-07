namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float fuelLeft;

    private bool outOfFuel;

    private bool carFueled = true;

    private Vector2 lastDrive;

    private int lastDriveZone = -1;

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
        foreach (PlayerActor player in Players.Values)
        {
            RideKind ride = RideAt(player.Zone);
            if (player.IsLocal)
            {
                ride = DriveLocal(ride, dt);
            }

            player.SetRide(ride);
            if (player.IsLocal)
            {
                player.SpeedFactor = TransportRules.Factor(ride) * IllnessRules.SpeedFactor(Illness.Sick);
            }
        }

        foreach (PartyActor member in partyActors.Values)
        {
            member.SetRide(RideAt(member.Zone));
        }

        UpdateIllness(dt);
    }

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
                if (!outOfFuel)
                {
                    outOfFuel = true;
                    Hud.Banner2("Out of fuel", 4f);
                }

                return RideKind.None;
            }

            if (moving)
            {
                Local.Bag.TakeOne(slot);
                BagChanged();
                fuelLeft = VehicleRules.FuelSeconds;
                outOfFuel = false;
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
