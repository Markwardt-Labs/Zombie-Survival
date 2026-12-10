namespace Markwardt.ZombieSurvival;

// The city filling again after the beacon is won. All of it follows from synced state: the day of the win, the day and the buildings cleared.
public partial class GameWorld
{
    /// <summary>Gets how far the homecoming is, from zero before the win to <see cref="HomecomingRules.LastStage"/>.</summary>
    public int HomecomingStage
        => HomecomingRules.Stage(Campaign.Beacon == BeaconPhase.Won, DayNumber, Campaign.WonDay);

    /// <summary>Gets how many days have passed since the day of the win, or minus one before it.</summary>
    public int DaysSinceWin
        => Campaign.Beacon != BeaconPhase.Won ? -1 : Campaign.WonDay <= 0 ? 0 : Math.Max(0, DayNumber - Campaign.WonDay);

    /// <summary>Returns the stage a building front shows: only a house with no dead inside, which nobody else holds, with a family home or bunting hung on it.</summary>
    public int HomecomingStageOf(BuildingInfo building, int stage)
        => stage > 0 && Livable(building) && (HomecomingRules.Home(Seed, building.Id, stage) || HomecomingRules.Bunting(Seed, building.Id, stage)) ? stage : 0;

    /// <summary>Returns whether someone alive may stand there without the dead at their elbow.</summary>
    public bool DeadNear(int zone, Vector2 position, float range)
        => ZombieNear(zone, position, range);

    /// <summary>Returns whether a family has come home to a building, so its windows are lit at night.</summary>
    public bool HasFamily(int building)
        => building >= 0 && building < City.Buildings.Count && HomecomingStage > 0 && FamilyHome(City.Buildings[building]);

    private bool Livable(BuildingInfo building)
        => !building.IsManor && !IsPlaceBuilding(building.Id) && building.Id != Campaign.Base && !Campaign.Outposts.Contains(building.Id)
            && (building.Infestation == Infestation.Empty || clearedBuildings.Contains(building.Id));

    private bool FamilyHome(BuildingInfo building)
        => Livable(building) && HomecomingRules.Home(Seed, building.Id, HomecomingStage);

    // The day of a win from before the day was kept is taken to be the day it is first seen.
    private void HostNoteWinDay()
    {
        if (Campaign.Beacon == BeaconPhase.Won && Campaign.WonDay <= 0)
        {
            ChangeCampaign(() => Campaign.WonDay = DayNumber);
        }
    }
}
