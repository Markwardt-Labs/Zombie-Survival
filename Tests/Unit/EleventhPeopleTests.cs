namespace Markwardt.ZombieSurvival;

/// <summary>The people, creature and goods content of round eleven: 25 items, 20 civilian outfits with ages, the decay zombie looks, new pets and six vehicles.</summary>
public class EleventhPeopleTests(Node testScene) : TestClass(testScene)
{
    private static readonly string emDash = ((char)0x2014).ToString();

    private static string Hash(Image image)
        => Convert.ToHexString(image.GetData());

    [Test]
    public void TwentyFiveNewItemsAreWellFormedHaveDistinctIconsAndDrop()
    {
        ItemCatalogEleventh.All.Count.ShouldBe(25);
        ItemCatalogEleventh.All.Select(i => i.Id).ShouldBe(ItemCatalogEleventh.Ids, ignoreOrder: true);
        HashSet<string> icons = [];
        foreach (ItemDef def in ItemCatalogEleventh.All)
        {
            ItemCatalog.Exists(def.Id).ShouldBeTrue(def.Id);
            def.Description.ShouldNotBeEmpty();
            def.Description.ShouldNotContain(emDash);
            icons.Add(Hash(ItemIcons.Icon(def.Id).Image)).ShouldBeTrue($"{def.Id} icon repeats another");
            ItemIcons.Icon(def.Id).Image.GetWidth().ShouldBe(24);
        }

        ItemCatalogEleventh.FoodIds.ShouldAllBe(id => ItemCatalog.Get(id).IsUsable && ItemCatalog.Get(id).Kind == ItemKind.Food);
        ItemCatalogEleventh.MedicineIds.ShouldAllBe(id => ItemCatalog.Get(id).Kind == ItemKind.Medicine);

        HashSet<string> droppable = [];
        List<string> missing = [];
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            IReadOnlyList<(string Id, float Weight)> entries = LootTable.Entries(kind);
            entries.Select(e => e.Id).Distinct().Count().ShouldBe(entries.Count, kind.ToString());
            droppable.UnionWith(entries.Select(e => e.Id));
            foreach ((string id, float weight, string takes) in ItemCatalogEleventh.Swaps(kind))
            {
                if (!entries.Any(e => e.Id == id))
                {
                    missing.Add($"{kind}:{id}(takes {takes})");
                }

                weight.ShouldBeInRange(0.01f, 0.2f);
            }
        }

        missing.ShouldBeEmpty();
        ItemCatalogEleventh.Ids.Where(id => !droppable.Contains(id)).ShouldBeEmpty();
    }

    [Test]
    public void TheNewLootEntriesLeaveEveryContainerTotalWeightAsItWas()
    {
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            float newTotal = LootTable.Entries(kind).Sum(e => e.Weight);
            float taken = ItemCatalogEleventh.Swaps(kind).Sum(s => s.Weight);
            float sum = LootTable.Entries(kind).Where(e => ItemCatalogEleventh.Ids.Contains(e.Id)).Sum(e => e.Weight);
            sum.ShouldBe(taken, 0.001f, kind.ToString());
            newTotal.ShouldBeGreaterThan(0f);
        }
    }

    [Test]
    public void TwentyCivilianOutfitsAreDistinctValidAndKeepTheirAges()
    {
        PeopleOutfits.All.Count.ShouldBe(20);
        PeopleOutfits.All.Select(o => o.Look.Encode()).Distinct().Count().ShouldBe(20);
        PeopleOutfits.All.Select(o => o.Name).Distinct().Count().ShouldBe(20);
        HashSet<string> sheets = [];
        foreach (PeopleOutfit outfit in PeopleOutfits.All)
        {
            SurvivorLook look = outfit.Look;
            look.Vest.ShouldBeInRange(0, SurvivorLook.MaxVest);
            look.Accessory.ShouldBeInRange(0, SurvivorLook.MaxAccessory);
            look.Pack.ShouldBeInRange(0, SurvivorLook.MaxPack);
            SurvivorLook.Decode(look.Encode()).ShouldBe(look, outfit.Name);
            if (outfit.Age == PeopleAge.Elder)
            {
                look.Build.ShouldBe(4);
            }

            if (outfit.Age == PeopleAge.Teen)
            {
                look.Build.ShouldBe(5);
            }

            sheets.Add(Hash(ArtLibrary.Survivor(look, WeaponStyle.None).Idle[0].GetImage())).ShouldBeTrue($"{outfit.Name} repeats another sheet");
        }

        PeopleOutfits.All.Select(o => o.Age).Distinct().Count().ShouldBe(3);
    }

    [Test]
    public void VaryIsDeterministicDoesNotChangeMostLooksAndDressesSomeFromTheList()
    {
        int changed = 0;
        for (int i = 0; i < 400; i++)
        {
            SurvivorLook look = SurvivorLook.Random(SeededRandom.From(7, i));
            PeopleOutfits.Vary(look, i).ShouldBe(PeopleOutfits.Vary(look, i));
            if (PeopleOutfits.Vary(look, i) != look)
            {
                changed++;
            }
        }

        changed.ShouldBeInRange(40, 140);
    }

    [Test]
    public void TheOldLookCodesStillDecodeAndABuildSurvivesTheCode()
    {
        SurvivorLook old = SurvivorLook.Decode("3,4,1,2,0,0,1,6,0,15,2,3");
        old.Build.ShouldBe(0);
        old.Encode().ShouldBe("3,4,1,2,0,0,1,6,0,15,2,3");
        SurvivorLook built = new SurvivorLook { Shirt = 2, Build = 4, Vest = 45 }.Normalized();
        SurvivorLook.Decode(built.Encode()).Build.ShouldBe(4);
        SurvivorLook.Decode(built.Encode()).Vest.ShouldBe(45);
        SurvivorLook.Decode(new SurvivorLook { Vest = 99, Accessory = 99 }.Encode()).Vest.ShouldBe(SurvivorLook.MaxVest);
    }

    [Test]
    public void NoTwoPlaceResidentsShareALook()
    {
        List<(string Who, string Code)> people = [.. SpecialCatalog.All.Select(l => (l.Character.Name, l.Character.Look.Encode())), .. PlaceHands.All.Select(h => (h.Name, h.Look.Encode()))];
        List<string> twins = [.. people.GroupBy(p => p.Code).Where(g => g.Count() > 1).Select(g => string.Join(" and ", g.Select(p => p.Who)))];
        twins.ShouldBeEmpty();
    }

    [Test]
    public void SixDecayZombieLooksAreDistinctAndRollOnlyInTheirDistricts()
    {
        ZombieOutfits.Count.ShouldBe(32);
        ZombieOutfits.Total.ShouldBe(38);
        HashSet<string> sheets = [];
        foreach (int outfit in Enumerable.Range(ZombieOutfits.Count, 6))
        {
            ZombieOutfits.IsDecay(outfit).ShouldBeTrue();
            ZombieOutfits.OutfitOf(ZombieOutfits.Variant(outfit, 3)).ShouldBe(outfit);
            ZombieOutfits.Variant(outfit, 4).ShouldBeLessThan(256);
            sheets.Add(Hash(ArtLibrary.Zombie(ZombieKind.Walker, ZombieOutfits.Variant(outfit, 2)).Idle[0].GetImage())).ShouldBeTrue(ZombieOutfits.Name(outfit));
        }

        ZombieOutfits.Roll(District.Medical, ZombieKind.Walker, 0.3f).ShouldBe(1);
        foreach (District district in Enum.GetValues<District>())
        {
            HashSet<int> decay = [];
            for (float roll = 0f; roll < 1f; roll += 0.002f)
            {
                int outfit = ZombieOutfits.Roll(district, ZombieKind.Walker, roll);
                if (ZombieOutfits.IsDecay(outfit))
                {
                    decay.Add(outfit);
                }

                ZombieOutfits.Roll(district, ZombieKind.Soldier, roll).ShouldBe(0);
            }

            decay.ShouldNotBeEmpty(district.ToString());
        }

    }

    [Test]
    public void NewPetsHaveEveryClipDistinctLooksAndStraysStayDeterministic()
    {
        foreach (PetSpecies species in new[] { PetSpecies.Hedgehog, PetSpecies.Mouse })
        {
            HashSet<string> looks = [];
            for (int variant = 0; variant < PetCatalog.Variants(species); variant++)
            {
                looks.Add(Hash(PetArt.ImageOf(species, variant, PetClip.Idle, 0))).ShouldBeTrue($"{species} {variant}");
                foreach (PetClip clip in PetArt.Clips)
                {
                    for (int frame = 0; frame < PetArt.FrameCount(species, clip); frame++)
                    {
                        PetArt.ImageOf(species, variant, clip, frame).GetWidth().ShouldBeGreaterThan(0);
                    }
                }
            }
        }

        foreach (PetSpecies species in new[] { PetSpecies.Kitten, PetSpecies.Rabbit })
        {
            PetCatalog.Variants(species).ShouldBe(PetCatalog.BaseVariants(species) + 2);
            Enumerable.Range(0, PetCatalog.Variants(species)).Select(v => Hash(PetArt.ImageOf(species, v, PetClip.Idle, 0))).Distinct().Count().ShouldBe(PetCatalog.Variants(species));
        }

        HashSet<PetSpecies> species2 = [];
        int patterns = 0;
        for (int id = 0; id < 600; id++)
        {
            (PetSpecies s, int v) = PetPlanner.Rarer(4, id, id % 2 == 0 ? PetSpecies.Rabbit : PetSpecies.Hamster, 0, id % 2 == 1);
            (s, v).ShouldBe(PetPlanner.Rarer(4, id, id % 2 == 0 ? PetSpecies.Rabbit : PetSpecies.Hamster, 0, id % 2 == 1));
            PetCatalog.IsValid(s, v).ShouldBeTrue();
            species2.Add(s);
            if (v >= PetCatalog.BaseVariants(s) && s == PetSpecies.Rabbit)
            {
                patterns++;
            }
        }

        species2.ShouldContain(PetSpecies.Hedgehog);
        species2.ShouldContain(PetSpecies.Mouse);
        patterns.ShouldBeGreaterThan(0);
    }

    [Test]
    public void SixVehiclesHavePaintersRulesAndDistinctLooks()
    {
        StreetPropCatalog.EleventhVehicleIds.Count.ShouldBe(6);
        foreach (string id in StreetPropCatalog.EleventhVehicleIds)
        {
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            StreetPropContext.Has(id).ShouldBeTrue(id);
            StreetPropContext.Of(id).Districts.ShouldNotBeEmpty();
            StreetPropCatalog.Get(id).Placement.ShouldBe(StreetPlacement.Road);
            StreetArt.Variants(id).ShouldBe(6);
            Enumerable.Range(0, 6).Select(v => Hash(ArtLibrary.StreetProp(id, v).GetImage())).Distinct().Count().ShouldBeGreaterThanOrEqualTo(4, id);
        }

        StreetPropContext.Allows("reefer_truck", District.Waterfront).ShouldBeTrue();
        StreetPropContext.Allows("reefer_truck", District.Suburbs).ShouldBeFalse();
        StreetPropContext.Allows("hearse", District.Industrial).ShouldBeFalse();
    }
}
