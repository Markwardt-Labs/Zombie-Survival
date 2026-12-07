namespace Markwardt.ZombieSurvival;

public class HostileTests(Node testScene) : TestClass(testScene)
{
    private static List<BuildingInfo> Buildings()
    {
        List<BuildingInfo> list = [];
        for (int i = 0; i < 10; i++)
        {
            list.Add(new BuildingInfo { Id = i, Type = BuildingType.Warehouse, Seed = i, Width = 200, Ruin = 0, CenterX = 400f + (i * 300f), Infestation = Infestation.Empty, Street = i < 5 ? 5 : 6, DoorX = 400f + (i * 300f) });
        }

        return list;
    }

    private static District DistrictOfStreet(int street)
        => street == 5 ? District.Industrial : street == 6 ? District.OldTown : District.Suburbs;

    private static readonly Dictionary<SourceKind, int> sources = new() { [SourceKind.HeavyIndustry] = 3, [SourceKind.AlarmHardware] = 7, [SourceKind.Food] = 1 };

    private static List<HostileSpawn> Camps(int seed = 42)
        => HostilePlanner.Plan(Buildings(), sources, seed, DistrictOfStreet);

    [Test]
    public void CampsAreDeterministicAndHaveThreeToFiveMembersWithOneLeader()
    {
        List<HostileSpawn> first = Camps();
        string Describe(IEnumerable<HostileSpawn> list) => string.Join(";", list.Select(c => $"{c.CampId}{c.District}{c.Building}{c.Street}{c.Position}{c.Kind}{c.Variant}"));
        Describe(Camps()).ShouldBe(Describe(first));
        foreach (District district in HostilePlan.HeldDistricts)
        {
            List<HostileSpawn> camp = first.Where(c => c.District == district).ToList();
            camp.Count.ShouldBeInRange(3, 5);
            camp.Count(c => c.Kind == HostileKind.Leader).ShouldBe(1);
            camp.Select(c => c.CampId).Distinct().Count().ShouldBe(camp.Count);
            camp.ShouldAllBe(c => c.Variant >= 0 && c.Variant < HostileArt.Variants);
        }

        first.Where(c => c.District == District.Industrial).ShouldAllBe(c => c.Building == 3 && c.Street == 5);
        first.Where(c => c.District == District.OldTown).ShouldAllBe(c => c.Building == 7 && c.Street == 6);
        Enumerable.Range(1, 12).Select(seed => Describe(Camps(seed))).Distinct().Count().ShouldBeGreaterThan(1);
    }

    [Test]
    public void DistrictsTheCityLacksGetNoCamp()
    {
        HostilePlanner.Plan(Buildings(), new Dictionary<SourceKind, int> { [SourceKind.Food] = 1 }, 42, DistrictOfStreet).ShouldBeEmpty();
        HostilePlanner.Plan(Buildings(), sources, 42, _ => District.Suburbs).ShouldBeEmpty();
        HostilePlanner.Plan(Buildings(), sources, 42, street => street == 5 ? District.Industrial : District.Suburbs).ShouldAllBe(c => c.District == District.Industrial);
    }

    [Test]
    public void StatsGrowFromScoutToRaiderToLeaderAndEveryRankCarriesARealWeapon()
    {
        HostileStats scout = HostileStats.For(HostileKind.Scout);
        HostileStats raider = HostileStats.For(HostileKind.Raider);
        HostileStats leader = HostileStats.For(HostileKind.Leader);
        scout.Health.ShouldBeLessThan(raider.Health);
        raider.Health.ShouldBeLessThan(leader.Health);
        scout.Damage.ShouldBeLessThan(leader.Damage);
        leader.Health.ShouldBeGreaterThanOrEqualTo(2f * raider.Health);
        foreach (HostileKind kind in Enum.GetValues<HostileKind>())
        {
            HostileStats stats = HostileStats.For(kind);
            stats.Health.ShouldBeGreaterThan(0f);
            stats.Speed.ShouldBeLessThan(84f);
            stats.Cooldown.ShouldBeGreaterThan(0.5f);
            stats.Detect.ShouldBeInRange(200f, 300f);
            for (int variant = 0; variant < HostileArt.Variants; variant++)
            {
                string weapon = HostileStats.WeaponItem(kind, variant);
                ItemCatalog.Exists(weapon).ShouldBeTrue();
                ItemCatalog.Get(weapon).IsWeapon.ShouldBeTrue();
            }
        }

        HostileStats.For(HostileKind.Raider, 5).Health.ShouldBeGreaterThan(HostileStats.For(HostileKind.Raider, 1).Health);
        Enumerable.Range(0, 2).Select(v => HostileStats.WeaponItem(HostileKind.Scout, v)).Order().ToList().ShouldBe(["bat", "pipe"]);
        HostileStats.WeaponItem(HostileKind.Raider, 0).ShouldBe("machete");
        HostileStats.WeaponItem(HostileKind.Raider, 1).ShouldBe("crowbar");
    }

    [Test]
    public void ScoutsOnlyComeFromGroupThreeAndMoreOftenLater()
    {
        float.IsPositiveInfinity(HostilePlan.ScoutInterval(2, 0.5f)).ShouldBeTrue();
        foreach (float roll in new[] { 0f, 0.5f, 1f })
        {
            HostilePlan.ScoutInterval(3, roll).ShouldBeInRange(360f, 600f);
        }

        HostilePlan.ScoutInterval(3, 0f).ShouldBe(360f);
        HostilePlan.ScoutInterval(3, 1f).ShouldBe(600f);
        HostilePlan.ScoutInterval(4, 0.5f).ShouldBeLessThan(HostilePlan.ScoutInterval(3, 0.5f));
        HostilePlan.ScoutInterval(5, 0.5f).ShouldBeLessThan(HostilePlan.ScoutInterval(4, 0.5f));
        HostilePlan.ScoutInterval(5, 1f).ShouldBeGreaterThan(300f);
        HostilePlan.ScoutCount(3, 0f).ShouldBe(2);
        HostilePlan.ScoutCount(3, 0.9f).ShouldBe(3);
        HostilePlan.ScoutCount(5, 0f).ShouldBe(3);
        HostilePlan.CaravanSize(0f).ShouldBe(3);
        HostilePlan.CaravanSize(0.9f).ShouldBe(4);
        HostilePlan.CaravanCooldown.ShouldBe(600f);
    }

    [Test]
    public void HoldChanceNeedsAKeeperAndGrowsWithBarricadesAndWatch()
    {
        HostilePlan.HoldChance(0, 3, 2).ShouldBe(0f);
        HostilePlan.HoldChance(1, 0, 2).ShouldBeLessThan(HostilePlan.HoldChance(1, 3, 2));
        HostilePlan.HoldChance(1, 2, 2).ShouldBeLessThan(HostilePlan.HoldChance(2, 2, 2));
        HostilePlan.HoldChance(1, 2, 3).ShouldBeLessThan(HostilePlan.HoldChance(1, 2, 2));
        HostilePlan.HoldChance(2, 3, 2).ShouldBeLessThanOrEqualTo(0.9f);
        HostilePlan.HoldChance(1, 0, 3).ShouldBeGreaterThanOrEqualTo(0.05f);
        HostilePlan.HoldChance(1, 99, 2).ShouldBe(HostilePlan.HoldChance(1, DoorState.MaxBarricade, 2));
        HostilePlan.HoldChance(1, DoorState.MaxBarricade, 2).ShouldBeGreaterThan(0.5f);
    }

    [Test]
    public void OtherRulesFleeStealAndParty()
    {
        HostilePlan.ShouldFlee(20f, 40f).ShouldBeTrue();
        HostilePlan.ShouldFlee(21f, 40f).ShouldBeFalse();
        HostilePlan.ShouldFlee(0f, 40f).ShouldBeFalse();
        HostilePlan.StealShare(0.05f).ShouldBeGreaterThan(0f);
        HostilePlan.StealShare(0.5f).ShouldBe(0f);
        HostilePlan.IsParty([100f]).ShouldBeFalse();
        HostilePlan.IsParty([100f, 400f]).ShouldBeTrue();
        HostilePlan.IsParty([100f, 900f]).ShouldBeFalse();
        HostilePlan.CampActive(District.Industrial, 3).ShouldBeFalse();
        HostilePlan.CampActive(District.Industrial, 4).ShouldBeTrue();
        HostilePlan.CampActive(District.OldTown, 4).ShouldBeFalse();
        HostilePlan.CampActive(District.OldTown, 5).ShouldBeTrue();
        HostilePlan.CampActive(District.Suburbs, 5).ShouldBeFalse();
    }

    [Test]
    public void ADistrictStaysHeldUntilEveryCampMemberIsDead()
    {
        HostileRoster roster = new(Camps());
        roster.Control(District.Industrial).ShouldBeTrue();
        roster.Control(District.OldTown).ShouldBeTrue();
        roster.Control(District.Suburbs).ShouldBeFalse();
        roster.IsFreed(District.Industrial).ShouldBeFalse();
        roster.IsFreed(District.Suburbs).ShouldBeFalse();
        List<HostileSpawn> industrial = roster.Camps.Where(c => c.District == District.Industrial).ToList();
        int strength = roster.Strength(District.Industrial);
        strength.ShouldBe(industrial.Count);
        foreach (HostileSpawn member in industrial.Take(industrial.Count - 1))
        {
            roster.Kill(member.CampId).ShouldBeFalse();
            roster.Control(District.Industrial).ShouldBeTrue();
        }

        roster.Strength(District.Industrial).ShouldBe(1);
        roster.Kill(industrial[^1].CampId).ShouldBeTrue();
        roster.Kill(industrial[^1].CampId).ShouldBeFalse();
        roster.Kill(-5).ShouldBeFalse();
        roster.Control(District.Industrial).ShouldBeFalse();
        roster.IsFreed(District.Industrial).ShouldBeTrue();
        roster.Control(District.OldTown).ShouldBeTrue();
    }

    [Test]
    public void ASourceInAHeldDistrictCannotBeConnectedUntilItIsFreed()
    {
        Vector2[] points = [new(0, 0), new(500, 0)];
        CampaignState campaign = new(new Dictionary<SourceKind, int> { [SourceKind.HeavyIndustry] = 1, [SourceKind.Food] = 1 }, id => points[id]);
        campaign.SetBase(0);
        campaign.IsConnected(SourceKind.HeavyIndustry).ShouldBeTrue();
        HostileRoster roster = new(Camps());
        campaign.HeldByHostiles = roster.Control;
        campaign.IsConnected(SourceKind.HeavyIndustry).ShouldBeFalse();
        campaign.IsConnected(SourceKind.Food).ShouldBeTrue();
        foreach (HostileSpawn member in roster.Camps.Where(c => c.District == District.Industrial))
        {
            roster.Kill(member.CampId);
        }

        campaign.IsConnected(SourceKind.HeavyIndustry).ShouldBeTrue();
    }

    [Test]
    public void KilledMembersAndLostOutpostsSurviveASaveRoundTrip()
    {
        HostileRoster roster = new(Camps());
        List<int> ids = roster.Camps.Select(c => c.CampId).ToList();
        roster.Kill(ids[0]);
        roster.Kill(ids[^1]);
        roster.Lost = 3;
        SaveData save = new() { Hostiles = roster.ToData() };
        SaveData back = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(save))!;
        HostileRoster loaded = new(Camps());
        loaded.Load(back.Hostiles);
        loaded.Killed.Order().ShouldBe(roster.Killed.Order());
        loaded.Lost.ShouldBe(3);
        loaded.Strength(District.Industrial).ShouldBe(roster.Strength(District.Industrial));
        loaded.Load(new HostileData { Killed = [-1, 9999, ids[1]], Lost = -4 });
        loaded.Killed.ShouldBe([ids[1]]);
        loaded.Lost.ShouldBe(0);
        new SaveData().Hostiles.Killed.ShouldBeEmpty();
    }

    [Test]
    public void DropsAreDeterministicRealItemsAndLeadersCarryMore()
    {
        HostileDrops.Items().ShouldAllBe(id => ItemCatalog.Exists(id));
        List<(string Id, int Count)> first = HostileDrops.Roll(SeededRandom.From(7, 213, 1), HostileKind.Raider, "machete");
        HostileDrops.Roll(SeededRandom.From(7, 213, 1), HostileKind.Raider, "machete").ShouldBe(first);
        int scouts = 0;
        int leaders = 0;
        for (int i = 0; i < 60; i++)
        {
            List<(string Id, int Count)> scout = HostileDrops.Roll(SeededRandom.From(3, 213, i), HostileKind.Scout, "bat");
            List<(string Id, int Count)> leader = HostileDrops.Roll(SeededRandom.From(3, 213, i), HostileKind.Leader, "machete");
            scout.Count.ShouldBeGreaterThan(0);
            leader.Count.ShouldBeGreaterThan(0);
            scout.Concat(leader).ShouldAllBe(d => ItemCatalog.Exists(d.Id) && d.Count >= 1 && d.Count <= 3 * ItemCatalog.Get(d.Id).MaxStack);
            scouts += scout.Count;
            leaders += leader.Count;
        }

        leaders.ShouldBeGreaterThan(scouts);
    }

    [Test]
    public void EveryRankAndVariantHasItsOwnGearLook()
    {
        FigureLook scout = HostileArt.Look(HostileKind.Scout, 0);
        FigureLook leader = HostileArt.Look(HostileKind.Leader, 0);
        scout.Headwear.ShouldBe(2);
        leader.Headwear.ShouldBe(1);
        leader.Shirt.ShouldNotBe(scout.Shirt);
        HostileArt.Look(HostileKind.Scout, 3).ShouldBe(HostileArt.Look(HostileKind.Scout, 3));
        Enumerable.Range(0, HostileArt.Variants).Select(v => HostileArt.Look(HostileKind.Raider, v).Skin).Distinct().Count().ShouldBeGreaterThan(1);
    }
}
