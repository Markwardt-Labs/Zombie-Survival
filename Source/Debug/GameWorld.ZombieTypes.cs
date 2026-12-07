namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Spawns one zombie of each kind in a row beside the local player, for automated runs.</summary>
    public List<ZombieActor> DebugSpawnRow(float start, float gap, bool aggro)
    {
        List<ZombieActor> row = [];
        int index = 0;
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>())
        {
            Vector2 at = Local.Position + new Vector2(start + (index * gap), ((index % 2) * 10) - 5);
            ZombieActor zombie = SpawnZombie(kind, Local.Zone, at);
            zombie.Aggro = aggro;
            row.Add(zombie);
            index++;
        }

        return row;
    }

    /// <summary>Kills a zombie the way a blow would, for automated runs.</summary>
    public void DebugKill(ZombieActor zombie)
    {
        if (zombie.TakeHit(10000f, Vector2.Zero, Local.PeerId))
        {
            OnZombieKilled(zombie);
        }
    }

    /// <summary>Returns the local player's health, for automated runs.</summary>
    public float DebugHealth()
        => Local.Health;
}
