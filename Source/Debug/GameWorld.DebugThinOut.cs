namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets how many kills the host has counted, for automated runs.</summary>
    public int DebugKills => kills;

    /// <summary>Runs the zombies and the thinning of the crowd that lost a hidden player for some seconds of game time at once, without the director, hazards or saving, for automated runs. Returns the zombies the thinning removed, with where each stood.</summary>
    public List<(int Id, Vector2 Position)> DebugThinStep(float dt)
    {
        IndexZombies();
        CountChasers(dt);
        foreach (ZombieActor zombie in Zombies.Values.ToList())
        {
            zombie.HostThink(dt);
        }

        Dictionary<int, Vector2> before = Zombies.ToDictionary(z => z.Key, z => z.Value.Position);
        TickThinOut(dt);
        return [.. before.Where(b => !Zombies.ContainsKey(b.Key)).Select(b => (b.Key, b.Value))];
    }

    /// <summary>Returns where the camera of a player looks, as the host works it out, for automated runs.</summary>
    public Vector2 DebugCameraOf(PlayerActor player)
        => CameraTarget(City.Zones[player.Zone], player.Position);
}
