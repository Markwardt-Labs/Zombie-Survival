namespace Markwardt.ZombieSurvival;

public partial class PlayerActor
{
    private RideMount? mount;

    private int fuelStage = FuelGauge.MaxStage;

    private bool spareFuel;

    /// <summary>Gets or sets the multiplier on the walking speed of the local player, set by the world from the zone and the built projects.</summary>
    public float SpeedFactor { get; set; } = 1f;

    /// <summary>Gets what the player rides now.</summary>
    public RideKind Ride => mount?.Ride ?? RideKind.None;

    /// <summary>Gets the stage of the dash gauge of the car under the player.</summary>
    public int FuelStage => fuelStage;

    /// <summary>Gets whether a spare fuel can rides in the bed of the car.</summary>
    public bool SpareFuel => spareFuel;

    /// <summary>Gets whether the engine of the car under the player coughs: the tank is in the red and nothing waits in the bed.</summary>
    public bool Sputtering => mount?.Sputtering ?? false;

    /// <summary>Sets what the car under the player shows of its fuel; the local machine knows its tank and tells the other peers through the tells word.</summary>
    public void SetFuel(int stage, bool spare)
    {
        fuelStage = stage;
        spareFuel = spare;
        mount?.SetFuel(stage, spare);
    }

    /// <summary>Switches the lamp of the ride under the player: lit in the dark, and always underground.</summary>
    public void LightRide(LightRig rig, bool underground)
        => mount?.Light(rig, underground);

    /// <summary>Shows a handcar or boat under the player, or nothing.</summary>
    public void SetRide(RideKind ride, RideLook look = default)
    {
        if (mount == null)
        {
            if (ride == RideKind.None)
            {
                return;
            }

            mount = new RideMount(sprite);
            AddChild(mount);
            MoveChild(mount, 0);
        }

        mount.Set(ride, look);
        mount.SetFuel(fuelStage, spareFuel);
    }
}
