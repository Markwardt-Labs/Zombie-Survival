namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Throws a weapon of the fourth wave from the local player now, for automated runs, and returns how many targets it hit.</summary>
    public int DebugThrow(string id)
        => HostThrowWeapon(Local.PeerId, id);

    /// <summary>Turns the local player toward the nearest living zombie of the zone, so a throw or a shot flies at it.</summary>
    public void DebugFaceNearestZombie()
    {
        ZombieActor? nearest = ZombieList(Local.Zone).Where(z => z.Targetable).OrderBy(z => z.Position.DistanceTo(Local.Position)).FirstOrDefault();
        if (nearest != null)
        {
            Local.FaceRight(nearest.Position.X >= Local.Position.X);
        }
    }

    /// <summary>Makes the local player bleed, for automated runs.</summary>
    public void DebugBleed(float rate, float seconds)
        => ApplyLocalBleed(rate, seconds);

    /// <summary>Uses a food, drink or dressing of the fourth wave on the local player the way the bag does, for automated runs.</summary>
    public void DebugUseVital(string item)
        => ApplyVitalUse(item);

    /// <summary>Gets how many zombies of a kind stand in the local zone, for automated runs.</summary>
    public int DebugCountKind(ZombieKind kind)
        => Zombies.Values.Count(z => z.Alive && z.Kind == kind && z.Zone == Local.Zone);
}
