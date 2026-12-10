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

    private int stowedBuilding = -1;

    // Moving into a building clears away what somebody else left in its rooms, so the base has the floor to itself.
    private void StowRoomScenes()
    {
        int home = Campaign.Base;
        if (home == stowedBuilding)
        {
            return;
        }

        int before = stowedBuilding;
        stowedBuilding = home;
        RoomScenes.SetStowed(City.Zones, RoomSceneList, before, false);
        RoomScenes.SetStowed(City.Zones, RoomSceneList, home, true);
        foreach (ZoneView view in views.Values.Where(v => v.Zone.IsRoom && (v.Zone.BuildingId == before || v.Zone.BuildingId == home)))
        {
            foreach (PlacedProp prop in view.Zone.Props.Where(p => PropCatalog.IsScene(p.Def.Id)))
            {
                view.RefreshProp(prop, false);
            }

            view.ShowFlies(view.Zone.BuildingId != home);
        }
    }
}
