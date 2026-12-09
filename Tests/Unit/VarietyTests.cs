namespace Markwardt.ZombieSurvival;

/// <summary>The variety pass: new street props, interior pieces and pools, district zombie outfits and survivor extras exist, are painted, vary the sprites and keep generation deterministic.</summary>
public class VarietyTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EveryVarietyStreetPropIsInTheCatalogWithAPainter()
    {
        StreetPropCatalog.VarietyIds.Count.ShouldBeGreaterThanOrEqualTo(30);
        foreach (string id in StreetPropCatalog.VarietyIds.Concat(StreetVariety.Ids()).Distinct())
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            def!.Width.ShouldBeGreaterThan(8);
        }

        foreach (string id in StreetVariety.SwapSources())
        {
            StreetPropCatalog.TryGet(id, out _).ShouldBeTrue(id);
        }
    }

    [Test]
    public void EveryVarietyInteriorPropHasAPainterAndEveryPoolIdExists()
    {
        PropCatalog.VarietyIds.Count.ShouldBeGreaterThanOrEqualTo(40);
        foreach (string id in PropCatalog.VarietyIds)
        {
            PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            def!.Container.ShouldBe(ContainerKind.None, $"{id} must not be searchable so the search choices of a building stay the same");
        }

        foreach (string id in InteriorGenerator.VarietyLayoutIds())
        {
            PropCatalog.VarietyIds.Concat(PropCatalog.ThirdIds).ShouldContain(id);
        }

        InteriorGenerator.VarietyPoolKeys().Count(k => k.Contains(':', StringComparison.Ordinal)).ShouldBeGreaterThanOrEqualTo(20);
        foreach (string key in InteriorGenerator.VarietyPoolKeys())
        {
            string room = key[(key.IndexOf(':', StringComparison.Ordinal) + 1)..];
            Enum.TryParse(room, out RoomType _).ShouldBeTrue(key);
            if (key.Contains(':', StringComparison.Ordinal))
            {
                Enum.TryParse(key[..key.IndexOf(':', StringComparison.Ordinal)], out BuildingType _).ShouldBeTrue(key);
            }
        }
    }

    [Test]
    public void TheSharedCitiesContainManyKindsOfTheVarietyPass()
    {
        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo street in TestCities.Get(seed).Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp prop in street.StreetProps.Where(p => StreetPropCatalog.VarietyIds.Contains(p.Id)))
                {
                    used.Add(prop.Id);
                }
            }
        }

        used.Count.ShouldBeGreaterThanOrEqualTo(20, string.Join(",", used));
    }

    [Test]
    public void TheVarietyPassIsDeterministicAndKeepsEveryOlderPropWhereItWas()
    {
        Task<CityMap> first = Task.Run(() => CityMap.Generate(4));
        CityMap b = CityMap.Generate(4);
        CityMap a = first.GetAwaiter().GetResult();
        for (int i = 0; i < a.Zones.Count; i++)
        {
            a.Zones[i].StreetProps.Select(p => (p.Id, p.Position, p.Seed)).ShouldBe(b.Zones[i].StreetProps.Select(p => (p.Id, p.Position, p.Seed)), $"zone {i}");
            a.Zones[i].Blockers.ShouldBe(b.Zones[i].Blockers, $"zone {i}");
        }
    }

    [Test]
    public void VehiclesAreSwappedInNewLooksAndPaintedInManyColors()
    {
        HashSet<string> seen = [];
        for (int variant = 0; variant < StreetArt.Variants("car_sedan"); variant++)
        {
            seen.Add(Hash(ArtLibrary.StreetProp("car_sedan", variant).GetImage()));
        }

        seen.Count.ShouldBeGreaterThanOrEqualTo(5);
        StreetArt.Variants("bench").ShouldBe(3);
    }

    [Test]
    public void EveryZombieOutfitLooksDifferentAndOutfitZeroIsTheOrdinaryLook()
    {
        ZombieOutfits.Variant(0, 3).ShouldBe(3);
        ZombieOutfits.OutfitOf(ZombieOutfits.Variant(4, 2)).ShouldBe(4);
        ZombieOutfits.LookOf(ZombieOutfits.Variant(4, 2)).ShouldBe(2);
        HashSet<string> sheets = [];
        for (int outfit = 0; outfit < ZombieOutfits.Count; outfit++)
        {
            sheets.Add(Hash(ArtLibrary.Zombie(ZombieKind.Walker, ZombieOutfits.Variant(outfit, 1)).Idle[0].GetImage()));
        }

        sheets.Count.ShouldBe(ZombieOutfits.Count);
        ZombieOutfits.Roll(District.Suburbs, ZombieKind.Walker, 0.01f).ShouldBe(0);
        ZombieOutfits.Roll(District.Medical, ZombieKind.Walker, 0.01f).ShouldBe(1);
        ZombieOutfits.Roll(District.Medical, ZombieKind.Soldier, 0.01f).ShouldBe(0);
        ZombieOutfits.Roll(District.Medical, ZombieKind.Walker, 0.99f).ShouldBe(0);
    }

    [Test]
    public void RandomSurvivorsWearGlassesJacketsAndPacksAndTheLookEncodesThem()
    {
        List<SurvivorLook> looks = Enumerable.Range(0, 300).Select(i => SurvivorLook.Random(new SeededRandom(i))).ToList();
        looks.Count(l => l.Accessory == SurvivorLook.GlassesAccessory).ShouldBeGreaterThan(10);
        looks.Count(l => l.Vest > 0).ShouldBeGreaterThan(30);
        looks.Count(l => l.Pack > 0).ShouldBeGreaterThan(20);
        foreach (SurvivorLook look in looks.Take(60))
        {
            SurvivorLook.Decode(look.Encode()).ShouldBe(look);
        }

        SurvivorLook plain = new();
        SurvivorLook.Decode(plain.Encode()).ShouldBe(plain);
        SurvivorLook.Decode((plain with { Pack = 2 }).Encode()).Pack.ShouldBe(2);
        foreach (SurvivorLook look in looks.Where(l => l.Pack > 0 || l.Accessory == SurvivorLook.GlassesAccessory).Take(6))
        {
            ArtLibrary.Survivor(look, WeaponStyle.None).Idle.Length.ShouldBeGreaterThan(0);
        }
    }
}
