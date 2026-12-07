namespace Markwardt.ZombieSurvival;

public partial class PlayerActor
{
    private RideMount? mount;

    /// <summary>Gets or sets the multiplier on the walking speed of the local player, set by the world from the zone and the built projects.</summary>
    public float SpeedFactor { get; set; } = 1f;

    /// <summary>Gets what the player rides now.</summary>
    public RideKind Ride => mount?.Ride ?? RideKind.None;

    /// <summary>Shows a handcar or boat under the player, or nothing.</summary>
    public void SetRide(RideKind ride)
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

        mount.Set(ride);
    }
}
