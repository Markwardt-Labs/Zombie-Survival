namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Returns the ride a zone gives now: a handcar in the subway with the Handcar Line built, a boat in the large sewers with the Boatyard built.</summary>
    public RideKind RideAt(int zone)
    {
        ZoneInfo info = City.Zones[zone];
        return TransportRules.Ride(info.Kind, info.Access, Campaign.HasProject(BaseProjects.Handcar), Campaign.HasProject(BaseProjects.Boatyard));
    }

    /// <summary>Returns the speed multiplier a zone gives from its ride.</summary>
    public float RideFactor(int zone)
        => TransportRules.Factor(RideAt(zone));

    /// <summary>Shows the ride under every player and party member and sets the speed of the local player. Zone and project state are known on every machine, so each one draws the same.</summary>
    private void UpdateTransport()
    {
        foreach (PlayerActor player in Players.Values)
        {
            RideKind ride = RideAt(player.Zone);
            player.SetRide(ride);
            if (player.IsLocal)
            {
                player.SpeedFactor = TransportRules.Factor(ride);
            }
        }

        foreach (PartyActor member in partyActors.Values)
        {
            member.SetRide(RideAt(member.Zone));
        }
    }
}
