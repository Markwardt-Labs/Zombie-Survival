namespace Markwardt.ZombieSurvival;

public class DistrictContentTests(Node testScene) : TestClass(testScene)
{
    private static readonly District[] planned = [District.Downtown, District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown];

    private static IEnumerable<PropDef> DistrictProps()
        => PropCatalog.All.Where(p => PropCatalog.IsDistrict(p.Id));

    [Test]
    public void DistrictPropsHaveArtThatMatchesTheirSize()
    {
        DistrictProps().Count().ShouldBeGreaterThanOrEqualTo(40);
        foreach (PropDef def in DistrictProps())
        {
            InteriorArt.HasPainter(def.Id).ShouldBeTrue(def.Id);
            PixelCanvas canvas = InteriorArt.Prop(def.Id, 0);
            canvas.Width.ShouldBe(def.Width, def.Id);
            canvas.Height.ShouldBe(def.Height, def.Id);
        }
    }

    [Test]
    public void DistrictLayoutsOnlyUseKnownPropsAndRealRooms()
    {
        foreach (string id in InteriorGenerator.DistrictLayoutIds())
        {
            PropCatalog.TryGet(id, out _).ShouldBeTrue(id);
        }

        string[] districts = planned.Select(d => d.ToString()).ToArray();
        string[] rooms = Enum.GetNames<RoomType>();
        foreach (string key in InteriorGenerator.DistrictLayoutKeys())
        {
            string[] parts = key.Split(':');
            districts.ShouldContain(parts[0], key);
            rooms.ShouldContain(parts[^1], key);
        }
    }

    [Test]
    public void EveryPlannedDistrictHasItsOwnProps()
    {
        foreach (District district in planned)
        {
            InteriorGenerator.DistrictLayoutKeys().Count(k => k.StartsWith($"{district}:", StringComparison.Ordinal)).ShouldBeGreaterThan(0, district.ToString());
        }
    }

    [Test]
    public void DistrictStreetPropsHavePaintersAndSizes()
    {
        foreach (string id in StreetPropCatalog.DistrictIds)
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            PixelCanvas canvas = StreetArt.Prop(id, 0);
            canvas.Width.ShouldBe(def!.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
        }

        StreetPropCatalog.DistrictIds.Count.ShouldBeGreaterThanOrEqualTo(20);
    }

    [Test]
    public void DistrictItemsExistWithIcons()
    {
        ItemCatalogDistricts.All.Count.ShouldBeGreaterThanOrEqualTo(20);
        foreach (ItemDef def in ItemCatalogDistricts.All)
        {
            ItemCatalog.Exists(def.Id).ShouldBeTrue(def.Id);
            ItemIcons.Icon(def.Id).Image.GetData().Any(b => b != 0).ShouldBeTrue(def.Id);
        }

        foreach (District district in planned.Where(d => d != District.Downtown))
        {
            ItemCatalogDistricts.Of(district).ShouldNotBeEmpty(district.ToString());
            foreach (string id in ItemCatalogDistricts.Of(district))
            {
                ItemCatalog.Exists(id).ShouldBeTrue(id);
            }
        }
    }

    [Test]
    public void EachDistrictHasSeveralWeaponsOfRisingPower()
    {
        foreach (District district in new[] { District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown })
        {
            float[] damage = ItemCatalogDistricts.Of(district).Select(ItemCatalog.Get).Where(i => i.IsWeapon).Select(i => i.Damage).ToArray();
            damage.Length.ShouldBeGreaterThanOrEqualTo(2, district.ToString());
            damage.Order().ToArray().ShouldBe(damage.Order().ToArray());
            damage.Max().ShouldBeGreaterThan(damage.Min());
        }
    }

    [Test]
    public void DistrictLootFavoursTheDistrict()
    {
        string[] medical = ItemCatalogDistricts.Of(District.Medical).ToArray();
        int suburbs = 0;
        int ward = 0;
        for (int i = 0; i < 400; i++)
        {
            SeededRandom a = SeededRandom.From(3, i);
            suburbs += LootTable.Roll(a, ContainerKind.Medical, BuildingType.Clinic, District.Suburbs).Count(l => medical.Contains(l.Id));
            SeededRandom b = SeededRandom.From(3, i);
            ward += LootTable.Roll(b, ContainerKind.Medical, BuildingType.Clinic, District.Medical).Count(l => medical.Contains(l.Id));
        }

        ward.ShouldBeGreaterThan(suburbs);
        LootTable.DistrictPool(District.Suburbs).ShouldBeEmpty();
        LootTable.DistrictPool(District.Midtown).ShouldBeEmpty();
    }

    [Test]
    public void EventLootIsLargeAndMadeOfRealItems()
    {
        List<(string Id, int Count)> loot = LootTable.Event(SeededRandom.From(1, 2), District.Military, 9);
        loot.Count.ShouldBeGreaterThanOrEqualTo(4);
        loot.Sum(l => l.Count).ShouldBeGreaterThan(9);
        foreach ((string id, int count) in loot)
        {
            ItemCatalog.Exists(id).ShouldBeTrue(id);
            count.ShouldBeGreaterThan(0);
        }
    }

    [Test]
    public void DistrictRecipesUseRealItems()
    {
        List<Recipe> mine = Recipes.All.Where(r => r.Inputs.Keys.Concat([r.Output]).Any(id => ItemCatalogDistricts.All.Any(i => i.Id == id))).ToList();
        mine.Count.ShouldBeGreaterThanOrEqualTo(15);
        foreach (Recipe recipe in Recipes.All)
        {
            ItemCatalog.Exists(recipe.Output).ShouldBeTrue(recipe.Output);
            recipe.Inputs.Keys.ShouldAllBe(id => ItemCatalog.Exists(id));
        }
    }

    [Test]
    public void SuburbsAndMidtownContainNoDistrictProps()
    {
        CityMap map = CityMap.Generate(12345);
        foreach (ZoneInfo room in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
        {
            District district = map.Zones[map.Buildings[room.BuildingId].Street].District;
            if (district < District.Downtown)
            {
                room.Props.Any(p => PropCatalog.IsDistrict(p.Def.Id)).ShouldBeFalse(room.Name);
            }
        }
    }

    [Test]
    public void DistrictBuildingsUseDistrictProps()
    {
        CityMap map = CityMap.Generate(12345);
        foreach (District district in planned)
        {
            DistrictInfo? info = map.Info(district);
            info.ShouldNotBeNull();
            map.Buildings.Where(b => !b.IsManor && info!.Streets.Contains(b.Street))
                .SelectMany(b => b.Rooms.Select(id => map.Zones[id]))
                .Count(r => r.Props.Any(p => PropCatalog.IsDistrict(p.Def.Id))).ShouldBeGreaterThan(0, district.ToString());
        }
    }
}
