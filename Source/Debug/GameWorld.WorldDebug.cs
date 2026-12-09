namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Marks a building cleared as if its last zombie died, for automated runs.</summary>
    public void DebugMarkCleared(int building)
        => MarkBuildingCleared(building);

    /// <summary>Shows a prop reaction in the street of the local player at an offset from them, for automated runs. Returns the scene.</summary>
    public WorldScene? DebugScene(WorldSceneKind kind, float dx)
    {
        if (Local == null || !City.Zones[Local.Zone].IsStreetLike)
        {
            return null;
        }

        return EnsureView(Local.Zone).ShowScene(kind, new Vector2(Local.Position.X + dx, CityMap.LaneY), Local.Position);
    }

    /// <summary>Sets the difficulty of this game, which colors the zombies spawned after it, for automated runs.</summary>
    public void DebugSetDifficulty(DifficultyLevel level)
        => Difficulty = DifficultyRules.For(level);

    /// <summary>Gets the view of the zone of the local player, for automated runs.</summary>
    public ZoneView DebugLocalView
        => EnsureView(Local.Zone);
}
