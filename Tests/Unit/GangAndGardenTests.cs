namespace Markwardt.ZombieSurvival;

public class GangAndGardenTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly PlantKind[] gardens = [PlantKind.Pumpkins, PlantKind.Tomatoes, PlantKind.Sweetcorn, PlantKind.Grapes];

    private static readonly string[] shaped = ["pitchfork", "sickle", "scythe", "billhook", "meathook", "gaffhook", "harpoon", "pickaxe", "shovel", "bicyclechain"];

    [Test]
    public void EveryGangRoamsSomeDistrictWithItsOwnArmsTauntsAndKeepsake()
    {
        HostileGang[] gangs = [.. Enum.GetValues<HostileGang>().Where(g => g != HostileGang.None)];
        Enum.GetValues<District>().SelectMany(HostileGangs.Of).Distinct().ShouldBe(gangs, ignoreOrder: true);
        foreach (HostileGang gang in gangs)
        {
            IReadOnlyList<string> arms = HostileGangs.Arms(gang);
            arms.ShouldNotBeEmpty();
            for (int variant = 0; variant < HostileArt.Variants; variant++)
            {
                string weapon = HostileStats.WeaponItem(HostileKind.Raider, HostileGangs.Join(variant, gang));
                arms.ShouldContain(weapon);
                ItemCatalog.Get(weapon).Kind.ShouldBe(ItemKind.Weapon, weapon);
            }

            BarkPlan.GangTaunts(gang).Count.ShouldBeGreaterThan(2, gang.ToString());
            (string id, int count) = HostileGangs.Keepsake(gang)!.Value;
            ItemCatalog.Exists(id).ShouldBeTrue(id);
            count.ShouldBeInRange(1, ItemCatalog.Get(id).MaxStack);
            HostileDrops.Items().ShouldContain(id);
        }

        HostileGangs.Arms(HostileGang.None).ShouldBeEmpty();
        BarkPlan.GangTaunts(HostileGang.None).ShouldBeEmpty();
    }

    [Test]
    public void AGangDropAddsItsKeepsakeWithoutChangingTheRest()
    {
        int kept = 0;
        for (int i = 0; i < 200; i++)
        {
            List<(string Id, int Count)> plain = HostileDrops.Roll(SeededRandom.From(7, 213, i), HostileKind.Raider, "cleaver");
            List<(string Id, int Count)> gang = HostileDrops.Roll(SeededRandom.From(7, 213, i), HostileKind.Raider, "cleaver", HostileGang.Butchers);
            plain.ShouldAllBe(p => gang.Any(g => g.Id == p.Id && g.Count >= p.Count));
            kept += gang.Sum(g => g.Count) > plain.Sum(p => p.Count) ? 1 : 0;
        }

        kept.ShouldBeInRange(60, 140);
    }

    [Test]
    public void TheNewCrewsAreDressedUnlikeAnyOtherCrew()
    {
        List<FigureLook> looks = [.. Enum.GetValues<HostileGang>().Select(g => HostileArt.Look(HostileKind.Raider, HostileGangs.Join(1, g), District.Suburbs))];
        looks.Select(l => (l.Vest, l.Helmet)).Distinct().Count().ShouldBe(looks.Count);
        looks.ShouldAllBe(l => l.Vest <= SurvivorLook.MaxVest && l.Helmet <= SurvivorLook.MaxHelmet);
        SocialArt.ImageOf(SocialArt.GangGear(HostileGang.Burners)).GetData().ShouldNotBe(SocialArt.ImageOf(SocialArt.GangGear(HostileGang.Poachers)).GetData());
    }

    [Test]
    public void ToolsWithHeadsOfTheirOwnAreHeldAsThemselves()
    {
        foreach (string id in shaped)
        {
            WeaponLook look = WeaponLooks.Of(id)!;
            look.Shape.ShouldBe(id);
            FigureWeapon style = Enum.Parse<FigureWeapon>(look.Style.ToString());
            FigureLook holder = HostileArt.Look(HostileKind.Raider, 0);
            Image own = FigureSheet.Paint(holder, style, look).Frames.First();
            Image plain = FigureSheet.Paint(holder, style, look with { Shape = null }).Frames.First();
            own.GetData().ShouldNotBe(plain.GetData(), id);
        }

        WeaponLooks.Of("bat")!.Shape.ShouldBeNull();
    }

    [Test]
    public void EveryCityGrowsEveryGardenCropAfterTheOlderSites()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<ForageSite> sites = [.. ForagePlan.Plan(city, seed).Where(s => !s.Flooded)];
            List<ForageSite> grown = [.. sites.Where(s => s.Kind == ForageKind.Plant && gardens.Contains(s.Plant))];
            gardens.ShouldAllBe(k => grown.Any(s => s.Plant == k), $"seed {seed}");
            grown.Select(s => s.Id).Order().ShouldBe(Enumerable.Range(sites.Count - grown.Count + 1, grown.Count), "gardens are numbered last");
            foreach (ForageSite site in grown)
            {
                city.Zones[site.Zone].CanStand(site.Position + new Vector2(0f, 16f)).ShouldBeTrue($"seed {seed} {site.Plant} {site.Id}");
            }
        }
    }

    [Test]
    public void MostGardenBedsAreOnRoofsNumberedAfterEveryStreetSiteAndClearOfTheWayDown()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<ForageSite> sites = [.. ForagePlan.Plan(city, seed).Where(s => !s.Flooded)];
            List<ForageSite> roofs = [.. sites.Where(s => city.Zones[s.Zone].IsRoof)];
            roofs.Count.ShouldBeGreaterThan(12, $"seed {seed}");
            roofs.Select(s => s.Zone).Distinct().Count().ShouldBe(roofs.Count, "one bed to a roof");
            roofs.Min(s => s.Id).ShouldBeGreaterThan(sites.Where(s => !city.Zones[s.Zone].IsRoof).Max(s => s.Id));
            foreach (ForageSite site in roofs)
            {
                ZoneInfo roof = city.Zones[site.Zone];
                gardens.ShouldContain(site.Plant);
                city.Buildings[roof.BuildingId].IsManor.ShouldBeFalse();
                roof.CanStand(site.Position + new Vector2(0f, 16f)).ShouldBeTrue($"seed {seed} site {site.Id}");
                roof.Gates.ShouldAllBe(g => roof.Arrival(g).DistanceTo(site.Position) >= 90f);
            }
        }
    }

    [Test]
    public void GardenCropsShowRipeBareAndSproutingAndGiveTheirOwnFood()
    {
        foreach (PlantKind plant in gardens)
        {
            HashSet<string> pictures = [];
            foreach (int stage in new[] { ForageLook.PlantRipe, ForageLook.PlantBare, ForageLook.PlantSprouting })
            {
                pictures.Add(Convert.ToHexString(ForageArt.Plant(plant, 0, stage).GetImage().GetData())).ShouldBeTrue($"{plant} stage {stage}");
            }

            string item = ForageRules.ItemOf(plant);
            ForageRules.IsForaged(item).ShouldBeTrue(item);
            ForageRules.RollPlant(SeededRandom.From(5, 8450, 1), plant, 0)[0].Id.ShouldBe(item);
            ReachabilityAudit.Obtainable.ShouldContain(item);
        }
    }
}
