namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float socialTimer;

    private float hideTimer;

    private (int Traders, int Wardens, int Ashen, StandingTier Tier)? socialRanks;

    private bool allCampsDressed;

    /// <summary>Gets the faction ranks with the traders, wardens and Ashen and the standing tier the world shows: pennants, stars and stall dressing read them.</summary>
    public (int Traders, int Wardens, int Ashen, StandingTier Tier) SocialRanks
        => socialRanks ?? ShownRanks();

    private (int Traders, int Wardens, int Ashen, StandingTier Tier) ShownRanks()
    {
        (int traders, int wardens, int ashen) = SocialVisualRules.Ranks(IsHost, IsHost ? (TraderRank, WardenRank, AshenRank) : default, status);
        return (traders, wardens, ashen, CurrentStanding.Tier);
    }

    /// <summary>Gets whether every hostile camp shows its dressing whatever group the players reached (automated runs only).</summary>
    public bool AllCampsDressed => allCampsDressed;

    /// <summary>Gets what the market remembers of recent deals, for the stall dressing.</summary>
    public MarketMemory MarketNow => market;

    // Keeps the small signs of people and days in step with the world for the zone the local player is in: the tell of an occupied hiding place, hostile camps, faction pennants, standing stars, the fence, the beacon column and the marks of the days. Cheap polls, and the views only rebuild when what they show changed.
    private void UpdateSocialVisuals(float dt)
    {
        if (Local == null || !IsReady)
        {
            return;
        }

        hideTimer -= dt;
        if (hideTimer <= 0f)
        {
            hideTimer = 0.3f;
            RefreshHideTells();
        }

        socialTimer -= dt;
        if (socialTimer <= 0f)
        {
            socialTimer = 1f;
            RefreshSocialNow();
        }
    }

    /// <summary>Redraws the signs of people and days of the zone of the local player at once.</summary>
    public void RefreshSocialNow()
    {
        if (Local != null && IsReady && views.TryGetValue(Local.Zone, out ZoneView? view))
        {
            view.RefreshSocial();
        }
    }

    /// <summary>Shows or clears the hiding place tells of the zone of the local player at once.</summary>
    public void RefreshHideTells()
    {
        if (Local == null || !views.TryGetValue(Local.Zone, out ZoneView? view))
        {
            return;
        }

        List<Vector2> hiders = [.. Players.Values.Where(p => p.IsHiding && !p.Dead && p.Zone == Local.Zone).Select(p => p.Position)];
        if (hiders.Count > 0 || view.HideTellCount > 0)
        {
            view.ShowHideTells(hiders);
        }
    }
}
