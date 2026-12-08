namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Spawns a local effect at a point, for automated runs.</summary>
    public void SpawnFxPublic(int zone, Vector2 position, FxKind kind)
        => SpawnFxLocal(zone, position, kind);
}
