namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    /// <summary>Makes a noise of the sixth wave out of sight: it sounds in the street, pulls the dead of the street toward it for a while and leaves a few of them standing there.</summary>
    private bool HearCue(WorldCue cue, int street, Vector2 around, District district)
    {
        Vector2? point = City.FindStreetPoint(spawnRandom, street, around, cue.NearMin, cue.NearMax);
        if (point == null)
        {
            return false;
        }

        Vector2 spot = new(point.Value.X, CityMap.LaneY);
        BroadcastSound(cue.Sound, street, spot);
        BroadcastScene(WorldSceneRules.OfEvent(cue.Kind), street, spot);
        LureZombies(street, spot, cue.Radius * WeatherRules.NoiseFactor(eventKind), spot, cue.Seconds);
        if (cue.MaxSpawn > 0)
        {
            SpawnAround(street, spot, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(cue.MinSpawn, cue.MaxSpawn + 1), ZombieGroup, 5, district, Players.Count)), 30f, 140f, false);
        }

        return true;
    }

    // The radio network brings strangers and traders more often: their events weigh more (host only; the events are chosen on the host).
    private IReadOnlyList<(WorldEventKind Kind, float Weight)> WithVisitors(IReadOnlyList<(WorldEventKind Kind, float Weight)> weights)
    {
        bool network = Campaign.HasProject(BaseProjects.RadioNetwork);
        float trade = FactionRules.VisitorWeight(TraderRank);
        float looters = FactionRules.LooterWeight(AshenRank);
        return [.. weights.Select(w => (w.Kind, w.Weight * (network ? ProjectGoods.VisitorWeight(w.Kind, true) : 1f) * (ProjectGoods.VisitorWeight(w.Kind, true) > 1f ? trade : 1f) * (w.Kind == WorldEventKind.LooterBand ? looters : 1f)))];
    }
}
