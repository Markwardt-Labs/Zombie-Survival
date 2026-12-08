namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Changes the status the world shows, for automated runs; the host resets it within a second.</summary>
    public void DebugStatus(Func<WorldStatus, WorldStatus> change)
    {
        status = change(status);
        statusTimer = 3600f;
    }

    /// <summary>Makes a good rise from the stash, for automated runs.</summary>
    public void DebugDeposit(string item)
        => BroadcastDeposit(item);

    /// <summary>Shows the meal of the base, for automated runs.</summary>
    public void DebugMeal(params string[] eaten)
        => BroadcastMeal(eaten);

    /// <summary>Returns the zone and the top of a prop of a project, or null when it is not placed.</summary>
    public (int Zone, Vector2 Foot)? DebugProjectSpot(string project)
        => BaseSpots.FirstOrDefault(s => s.Project == project) is { } spot ? (spot.Zone, spot.Foot) : null;

    /// <summary>Returns the living zombies of the local zone within a distance of a point, for automated runs.</summary>
    public List<ZombieActor> DebugZombiesNear(Vector2 position, float distance)
        => [.. Zombies.Values.Where(z => z.Alive && z.Zone == Local.Zone && z.Position.DistanceTo(position) <= distance)];

    /// <summary>Removes a zombie, for automated runs.</summary>
    public void DebugRemoveZombie(ZombieActor zombie)
        => RemoveZombie(zombie);

    /// <summary>Removes every hostile, for automated runs.</summary>
    public void DebugClearHostiles()
    {
        foreach (HostileActor hostile in Hostiles.Values.ToList())
        {
            RemoveHostile(hostile);
        }
    }

    /// <summary>Returns where the wardens stand, for automated runs.</summary>
    public string DebugWardens()
        => string.Join(" ", wardens.Where(IsInstanceValid).Select(w => $"{w.Index}:{w.Position.X:0},{w.Position.Y:0}:{w.Visible}"));

    /// <summary>Returns how many pops are alive, for automated runs.</summary>
    public int DebugPops()
        => GetTree().GetNodesInGroup(CuePop.CueGroup).Count;

    /// <summary>Returns the horizon smoke of the street the player is in, for automated runs.</summary>
    public HorizonSmoke? DebugSmoke()
        => EnsureView(Local.Zone).Smoke;
}

public sealed partial class ZombieActor
{
    /// <summary>Forces the alert stage of a zombie, for automated runs.</summary>
    public void DebugAlert(int stage)
    {
        alertStage = stage;
        alertLocked = true;
    }
}
