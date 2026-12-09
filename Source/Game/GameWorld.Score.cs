namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private MusicDirector? score;

    private MusicScene scoreScene;

    private float scoreClock;

    /// <summary>Gets the adaptive score, once the game has started.</summary>
    public MusicDirector? Score => score;

    /// <summary>Gets the scene the score last read from the game.</summary>
    public MusicScene ScoreScene => scoreScene;

    private void UpdateMusic(float dt)
    {
        score ??= new MusicDirector(this);
        scoreClock -= dt;
        if (scoreClock <= 0f)
        {
            scoreClock = 0.4f;
            scoreScene = ReadScoreScene();
        }

        score.Update(dt, scoreScene, Seed);
        UpdateAmbience(dt);
    }

    // Read twice a second: the zombies awake in the zone and after the player, with how close they are, and the rest of the state the score follows.
    private MusicScene ReadScoreScene()
    {
        if (Local == null || Local.Dead)
        {
            return scoreScene with { Tension = 0f, Health = 1f, Hiding = false };
        }

        List<float> hunters = [];
        foreach (ZombieActor zombie in ZombieList(Local.Zone))
        {
            if (zombie.State is ZombieState.Chase or ZombieState.Attack && (zombie.TargetPeer < 0 || zombie.TargetPeer == Local.PeerId))
            {
                hunters.Add(zombie.Position.DistanceTo(Local.Position));
            }
        }

        ZoneInfo zone = City.Zones[Local.Zone];
        int thinOut = ThinOutOf(Local.PeerId)?.Stage ?? 0;
        return new MusicScene(MusicPlan.Tension(hunters), Phase, CurrentRaidStage, AtBase(Local.Zone), lighting.Cycle.Hour, zone.District, zone.Kind, Local.IsHiding, Math.Clamp(Local.Health / MaxHealthNow, 0f, 1f), thinOut, Hud.EndingOpen);
    }
}
