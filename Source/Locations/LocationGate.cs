namespace Markwardt.ZombieSurvival;

/// <summary>What the campaign allows to be found right now: the tier the players have reached. Every route of discovery asks the same gate, through <see cref="LocationDiscoveryRules.IsEligible"/>.</summary>
/// <param name="RevealedGroups">The source groups revealed so far, from 1.</param>
/// <param name="SpecialistsKnown">Whether the Communications source is connected, which is when specialists exist for the players.</param>
/// <param name="DistrictsReached">The highest district number any player has entered.</param>
public sealed record LocationGate(int RevealedGroups, bool SpecialistsKnown, int DistrictsReached)
{
    /// <summary>Returns the gate of a campaign.</summary>
    public static LocationGate Of(CampaignState campaign, int districtsReached)
        => new(campaign.RevealedGroups(), campaign.SpecialistsKnown(), districtsReached);
}
