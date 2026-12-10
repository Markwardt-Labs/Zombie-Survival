namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private ManorHomeState manorHome = new();

    private float manorHomeTimer;

    /// <summary>Gets what the manor shows now, read from the state every player shares.</summary>
    public ManorHomeState ManorHome => manorHome;

    /// <summary>Reads the shared state into what the manor shows; every machine arrives at the same.</summary>
    public ManorHomeState ReadManorHome()
    {
        bool home = Campaign.Base < 0 || Campaign.Base == City.Manor.BuildingId;
        return new()
        {
            Day = DayNumber,
            Residents = home
                ? [.. Survivors.Members.Where(m => m.Role != SurvivorRole.Outpost).OrderBy(m => m.Id).Take(ManorHomeState.MostResidents).Select(m => new ManorResident(m.Id, m.Trade, StoryOf(m.Id, m.Trade).Thing, m.Role == SurvivorRole.Party))]
                : [],
            Raids = Progress.Raids,
            Outposts = Campaign.Outposts.Count,
            Districts = Campaign.Stats.GetValueOrDefault(PlayStat.Districts),
            Jobs = Contracts.Completed,
            CampsFreed = Campaign.Stats.GetValueOrDefault(PlayStat.CampsFreed),
            Elites = Campaign.Stats.GetValueOrDefault(PlayStat.ElitesKilled),
            Fallen = Campaign.Memorials.Count,
            Fish = Campaign.Stats.GetValueOrDefault(PlayStat.FishCaught),
            Pets = Campaign.Stats.GetValueOrDefault(PlayStat.DogsBefriended) + Campaign.Stats.GetValueOrDefault(PlayStat.PetsBefriended),
            Powers = Campaign.Powers.Count,
            Won = Campaign.Beacon == BeaconPhase.Won,
        };
    }

    private void UpdateManorHome(float dt)
    {
        manorHomeTimer -= dt;
        if (manorHomeTimer > 0f || Campaign == null || !IsReady)
        {
            return;
        }

        manorHomeTimer = 0.5f;
        manorHome = ReadManorHome();
        foreach (ZoneView view in views.Values)
        {
            view.RefreshManorHome();
        }
    }
}
