namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private int baseDaySeen = -1;

    private int lastRaidDay = -1;

    /// <summary>Gets the rank with the traders, from zero to four.</summary>
    public int TraderRank => FactionRules.RankOf(FactionRules.TraderPoints(LivingCount("barters"), Contracts?.Level ?? 1));

    /// <summary>Gets the rank with the wardens, from zero to four.</summary>
    public int WardenRank => FactionRules.RankOf(FactionRules.WardenPoints(Progress.Raids, GarrisonRules.Rank(Campaign.HasProject(BaseProjects.Garrison), Progress.Raids), Campaign.Outposts.Count, LivingCount("inspections")));

    /// <summary>Gets the dread of the Ashen, from zero to four.</summary>
    public int AshenRank => FactionRules.RankOf(FactionRules.AshenPoints(Progress.HostileKills, HostileCamps.Camps.Select(c => c.District).Distinct().Count(HostileCamps.IsFreed)));

    // Spoils some of the perishable food in the stash once a day, silently (host only): a cold box, a root cellar and a salt box slow it.
    private void HostSpoilTick(int day)
    {
        if (Campaign.Base < 0)
        {
            return;
        }

        bool changed = false;
        foreach ((string id, int lost) in FoodRules.Spoilage(Manor.Stash, NinthGoods.ColdKeeping(Campaign.HasProject(BaseProjects.Generator), Campaign.HasProject(BaseProjects.ColdLarder), HasSpecialist(Specialist.Engineer)), Campaign.HasProject(BaseProjects.RootCellar), Campaign.HasProject(BaseProjects.SaltBox), Seed, day, SpecialistEffects.KeepingFactor(HasSpecialist(Specialist.Scientist))))
        {
            changed |= Manor.Take(id, lost) > 0;
        }

        if (changed)
        {
            BroadcastManor();
        }
    }

    // Rolls the day at the base once when a new day begins: a quiet day, a caller at the gate or an inspection (host only).
    private void HostBaseDayTick()
    {
        int day = DayNumber;
        if (baseDaySeen < 0)
        {
            baseDaySeen = day;
            return;
        }

        if (day == baseDaySeen)
        {
            return;
        }

        baseDaySeen = day;
        HostSpoilTick(day);
        HostNinthDay(day);
        BaseDayKind kind = BaseDayRules.Roll(day, Campaign.Base >= 0, lastRaidDay >= day - 1, Campaign.HasProject(BaseProjects.RadioNetwork), TraderRank, WardenRank, SeededRandom.From(Seed, 7071, day).Float(), Campaign.HasProject(BaseProjects.Gatehouse), Campaign.HasProject(BaseProjects.QuietRoom), SpecialistEffects.VisitorBonus(HasSpecialist(Specialist.Scout)));
        BuildingInfo? building = Campaign.Base >= 0 ? City.Buildings[Campaign.Base] : null;
        baseDayKind = kind;
        baseDayKindDay = day;
        switch (kind)
        {
            case BaseDayKind.Quiet:
                eventCooldown = Math.Max(eventCooldown, BaseDayRules.QuietHold);
                CountLiving("quietdays");
                break;
            case BaseDayKind.Visitor when building != null && !RaidActive:
                if (LeaveStrangers(building.Street, new Vector2(building.DoorX, CityMap.LaneY)))
                {
                    BroadcastSound("gateknock", building.Street, new Vector2(building.DoorX, CityMap.LaneY));
                    CountLiving("visitors");
                }

                break;
            case BaseDayKind.Inspection when building != null:
                BroadcastSound("gateknock", building.Street, new Vector2(building.DoorX, CityMap.LaneY));
                if (BaseDayRules.Passes(Defense, SurvivorCount, Campaign.HasProject(BaseProjects.Gatehouse), SpecialistEffects.InspectionEase(HasSpecialist(Specialist.Engineer))))
                {
                    CountLiving("inspections");
                }

                break;
        }
    }
}
