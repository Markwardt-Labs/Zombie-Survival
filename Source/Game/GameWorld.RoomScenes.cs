namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets the scenes of the rooms of this city, the same on every machine since they come from the seed.</summary>
    public IReadOnlyList<RoomScene> RoomSceneList { get; private set; } = [];

    // Runs after every other planner has put its pieces in the rooms, so the scenes only ever add to the end of a floor.
    private void InitRoomScenes()
    {
        HashSet<int> excluded = [.. Encounters.Select(e => e.Id), .. SpecialistEncounters.Select(e => e.Building), .. Safehouses.Select(p => p.Building), .. Secrets.Select(s => s.Building), .. Places.Select(p => p.Building)];
        RoomSceneList = RoomScenes.Plan(City.Buildings, City.Zones, Seed, excluded);
        RoomScenes.Apply(City.Zones, RoomSceneList);
    }
}
