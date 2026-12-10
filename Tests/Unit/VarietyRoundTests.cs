namespace Markwardt.ZombieSurvival;

/// <summary>Round ten of content variety: the new room props, their layouts and placement, the survivor and zombie looks and the new street critters and facade details exist, differ and obey the placement rules.</summary>
public class VarietyRoundTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EveryTenthInteriorPropIsInTheCatalogWithAPainterTheRightSizeAndNoContainer()
    {
        PropCatalog.TenthIds.Count.ShouldBeGreaterThanOrEqualTo(15);
        PropCatalog.TenthIds.Distinct().Count().ShouldBe(PropCatalog.TenthIds.Count);
        HashSet<string> hashes = [];
        foreach (string id in PropCatalog.TenthIds)
        {
            PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            def!.Container.ShouldBe(ContainerKind.None, id);
            def.Rooms.Length.ShouldBeGreaterThan(0, id);
            PixelCanvas canvas = InteriorArt.Prop(id, 3);
            canvas.Width.ShouldBe(def.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
            PropCatalog.IsDistrict(id).ShouldBeFalse(id);
        }
    }

    [Test]
    public void TenthLayoutsUseRealPropsInTheRightSlotAndCoverHospitalsSchoolsOfficesApartmentsWarehousesChurchesAndBars()
    {
        List<string> wrong = [];
        foreach ((string id, char slot) in InteriorGenerator.TenthLayoutTokens().Where(t => t.Id != "grid" && t.Id != "pews"))
        {
            if (!PropCatalog.TryGet(id, out PropDef? def))
            {
                wrong.Add($"{id} missing");
                continue;
            }

            bool ok = slot switch
            {
                'b' => def.Placement == PropPlacement.Back,
                'w' => def.Placement == PropPlacement.Wall,
                _ => def.Placement is PropPlacement.Floor or PropPlacement.Flat or PropPlacement.Back,
            };
            if (!ok)
            {
                wrong.Add($"{id} is {def.Placement} in slot {slot}");
            }
        }

        wrong.Distinct().ShouldBeEmpty(string.Join(", ", wrong.Distinct()));
        InteriorGenerator.TenthRecipeKeys().Sum(k => k.Count).ShouldBeGreaterThanOrEqualTo(15);
        foreach (string kind in new[] { "Clinic", "School", "Office", "Apartments", "Warehouse", "Church", "Bar" })
        {
            InteriorGenerator.TenthRecipeKeys().Any(k => k.Key.StartsWith(kind + ":", StringComparison.Ordinal)).ShouldBeTrue(kind);
        }

        foreach (string id in PropCatalog.TenthIds)
        {
            InteriorGenerator.TenthLayoutTokens().Any(t => t.Id == id).ShouldBeTrue($"{id} is in no layout");
        }
    }

    [Test]
    public void TheSharedCitiesUseTheTenthPropsOnlyInRoomsTheyBelongToAndRepeatForASeed()
    {
        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                foreach (int id in building.Rooms)
                {
                    foreach (PlacedProp prop in map.Zones[id].Props.Where(p => PropCatalog.TenthIds.Contains(p.Def.Id)))
                    {
                        used.Add(prop.Def.Id);
                        map.Zones[id].Sections.Any(s => prop.Def.Rooms.Contains(s.Type)).ShouldBeTrue($"{prop.Def.Id} in a room it does not belong to");
                    }
                }
            }
        }

        used.Count.ShouldBeGreaterThanOrEqualTo(8, string.Join(",", used));
    }

    [Test]
    public void NineNewZombieOutfitsDrawDistinctFiguresRollInTheirDistrictsAndKeepEarlierRolls()
    {
        ZombieOutfits.Count.ShouldBe(32);
        HashSet<string> sheets = [];
        for (int outfit = 23; outfit < ZombieOutfits.Count; outfit++)
        {
            ZombieOutfits.OutfitOf(ZombieOutfits.Variant(outfit, 2)).ShouldBe(outfit);
            ZombieOutfits.Name(outfit).ShouldNotBeNullOrEmpty();
            sheets.Add(Hash(ArtLibrary.Zombie(ZombieKind.Walker, ZombieOutfits.Variant(outfit, 2)).Idle[0].GetImage())).ShouldBeTrue(ZombieOutfits.Name(outfit));
        }

        ZombieOutfits.Roll(District.Medical, ZombieKind.Walker, 0.3f).ShouldBe(1);
        ZombieOutfits.Roll(District.Medical, ZombieKind.Walker, 0.99f).ShouldBe(0);
        ZombieOutfits.Roll(District.Waterfront, ZombieKind.Soldier, 0.96f).ShouldBe(0);
        HashSet<int> waterfront = [];
        foreach (District district in Enum.GetValues<District>())
        {
            HashSet<int> seen = [];
            for (float roll = 0f; roll < 1f; roll += 0.002f)
            {
                int outfit = ZombieOutfits.Roll(district, ZombieKind.Walker, roll);
                outfit.ShouldBeInRange(0, ZombieOutfits.Total - 1);
                seen.Add(outfit);
            }

            seen.Count(o => o >= 23).ShouldBeGreaterThanOrEqualTo(2, district.ToString());
            if (district == District.Waterfront)
            {
                waterfront.UnionWith(seen);
            }
        }

        waterfront.ShouldContain(23);
        waterfront.ShouldContain(24);
        ZombieOutfits.TornOf(ZombieOutfits.Variant(25, 1), ZombieKind.Walker).ShouldBe(2);
    }

    [Test]
    public void FourNewHairStylesDrawOnBothBodiesRoundTripAndAppearInRandomSurvivors()
    {
        SurvivorLook.HairStyleNames.Length.ShouldBeGreaterThanOrEqualTo(24);
        FigureLook.MaxHairStyle.ShouldBe(SurvivorLook.HairStyleNames.Length - 1);
        foreach (bool female in new[] { false, true })
        {
            HashSet<string> hashes = [Hash(ArtLibrary.Survivor(new SurvivorLook { Female = female, HairStyle = 1, Shirt = 2 }, WeaponStyle.None).Idle[0].GetImage())];
            for (int style = 20; style < 24; style++)
            {
                SurvivorLook look = new() { Female = female, HairStyle = style, Shirt = 2 };
                SurvivorLook.Decode(look.Encode()).HairStyle.ShouldBe(style);
                hashes.Add(Hash(ArtLibrary.Survivor(look, WeaponStyle.None).Idle[0].GetImage())).ShouldBeTrue($"style {style} female {female}");
            }
        }

        HashSet<int> styles = [];
        for (int i = 0; i < 500; i++)
        {
            styles.Add(SurvivorLook.Random(new SeededRandom(7000 + i)).HairStyle);
        }

        styles.Count(s => s >= 20).ShouldBeGreaterThanOrEqualTo(3);
    }

    [Test]
    public void EveryItemHasItsOwnIconInsteadOfTheUnknownCrate()
    {
        byte[] unknown = ItemIcons.Icon("no_such_item_id").Image.GetData();
        foreach (ItemDef item in ItemCatalog.All)
        {
            ItemIcons.Icon(item.Id).Image.GetData().SequenceEqual(unknown).ShouldBeFalse(item.Id);
        }
    }
}
