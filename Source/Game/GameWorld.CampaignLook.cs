namespace Markwardt.ZombieSurvival;

// How the campaign shows in the city: which fronts people look after and where the dead of the crew are remembered. All of it comes from synced state.
public partial class GameWorld
{
    /// <summary>Returns how a building front is looked after right now.</summary>
    public FrontCare CareOf(BuildingInfo building)
    {
        FrontCare care = CampaignLookRules.CareOf(MarkOf(building), IsPlaceBuilding(building.Id), building.IsManor, building.Id == Campaign.Base, Campaign.Outposts.Contains(building.Id), NearBase(building));
        // A family that has come home looks after its own wall.
        return care == FrontCare.Neglected && FamilyHome(building) ? FrontCare.Recovering : care;
    }

    private bool NearBase(BuildingInfo building)
    {
        if (Campaign.Base < 0 || Campaign.Base >= City.Buildings.Count)
        {
            return false;
        }

        BuildingInfo home = City.Buildings[Campaign.Base];
        return home.Street == building.Street && Math.Abs(home.CenterX - building.CenterX) <= CampaignLookRules.BaseRadius(CampaignLookRules.BaseLevel(Campaign.Projects.Count, Campaign.Outposts.Count));
    }

    // Records a memorial where someone of the group died (host only) and tells everyone. A death indoors or on a roof is remembered by the front door of the building.
    private void RememberFallen(int zone, Vector2 position, string name)
    {
        if (!IsHost || zone < 0 || zone >= City.Zones.Count)
        {
            return;
        }

        ZoneInfo info = City.Zones[zone];
        int at = zone;
        Vector2 spot = position;
        if (info.IsRoom || info.IsRoof)
        {
            BuildingInfo? building = info.BuildingId >= 0 && info.BuildingId < City.Buildings.Count ? City.Buildings[info.BuildingId] : null;
            if (building == null)
            {
                return;
            }

            if (building.IsManor)
            {
                at = City.Manor.YardZone;
                spot = new Vector2(City.Manor.YardGateX + 90f, City.Manor.FenceY - 70f);
            }
            else
            {
                at = building.Street;
                spot = new Vector2(building.DoorX + (building.DoorWidth / 2f) + 20f, CityMap.BaseY);
            }
        }

        Campaign.AddMemorial(new MemorialData { Zone = at, X = spot.X, Y = spot.Y, Name = name, Day = DayNumber });
        BroadcastCampaign();
    }
}
