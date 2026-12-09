namespace Markwardt.ZombieSurvival;

public class ArmorTests(Node testScene) : TestClass(testScene)
{
    private static ItemStack Piece(string id)
        => ItemStack.Create(id);

    [Test]
    public void EveryWearablePieceIsAnItemWithItsOwnDurabilityAndLook()
    {
        ArmorRules.All.Count.ShouldBe(38);
        foreach (ArmorDef def in ArmorRules.All)
        {
            ItemCatalog.Exists(def.Id).ShouldBeTrue();
            if (ItemCatalog.Get(def.Id).Durability > 0)
            {
                ItemCatalog.Get(def.Id).Durability.ShouldBe(def.Durability);
            }

            ArmorRules.StartDurability(def.Id).ShouldBe(def.Durability);
            def.Reduction.ShouldBeInRange(0.02f, 0.3f);
            def.Look.ShouldBeGreaterThan(0);
        }

        ArmorRules.All.Where(a => a.Slot == ArmorSlot.Head).Select(a => a.Look).Distinct().Count().ShouldBe(ArmorRules.All.Count(a => a.Slot == ArmorSlot.Head));
        ArmorRules.All.Where(a => a.Slot == ArmorSlot.Body).Select(a => a.Look).Distinct().Count().ShouldBe(ArmorRules.All.Count(a => a.Slot == ArmorSlot.Body));
    }

    [Test]
    public void TheNewPiecesHaveTheDesignedReductions()
    {
        ArmorRules.Of("leatherjacket")!.Reduction.ShouldBe(0.10f);
        ArmorRules.Of("bikehelmet")!.Reduction.ShouldBe(0.08f);
        ArmorRules.Of("hockeymask")!.Reduction.ShouldBe(0.12f);
        ArmorRules.Of("motojacket")!.Reduction.ShouldBe(0.18f);
        ArmorRules.Of("riothelmet")!.Reduction.ShouldBe(0.20f);
        ArmorRules.Of("platecarrier")!.Reduction.ShouldBe(0.28f);
        ArmorRules.Of("bodyarmor")!.Slot.ShouldBe(ArmorSlot.Body);
        ArmorRules.IsWearable("bat").ShouldBeFalse();
        ArmorRules.IsWearable("waders").ShouldBeFalse();
    }

    [Test]
    public void WornReductionsAddUpAndAreCapped()
    {
        ArmorRules.Total([null, null], []).ShouldBe(0f);
        ArmorRules.Total([Piece("bikehelmet"), Piece("leatherjacket")], []).ShouldBe(0.18f, 0.001f);
        ArmorRules.Total([Piece("riothelmet"), Piece("platecarrier")], []).ShouldBe(0.48f, 0.001f);
        ArmorRules.Total([Piece("riothelmet"), Piece("platecarrier")], [Piece("waders")]).ShouldBeLessThanOrEqualTo(ArmorRules.MaxReduction);
        ArmorRules.Total([Piece("riothelmet"), Piece("platecarrier")], [Piece("waders")]).ShouldBeGreaterThanOrEqualTo(0.48f);
    }

    [Test]
    public void PassiveBagArmorStillCountsAndIsCapped()
    {
        ArmorRules.Total([null, null], [Piece("waders")]).ShouldBeInRange(0.01f, ArmorRules.MaxBagReduction);
        ArmorRules.Total([null, null], [Piece("platecarrier")]).ShouldBe(0f);
        ArmorRules.Total([Piece("platecarrier"), null], [Piece("platecarrier")]).ShouldBe(0.28f, 0.001f);
    }

    [Test]
    public void AbsorbingAHitWearsPiecesDownAndBreaksWornOutOnes()
    {
        (ItemStack?[] after, List<string> broken) = ArmorRules.Absorb([Piece("riothelmet"), Piece("platecarrier")], 20f);
        broken.ShouldBeEmpty();
        after[0]!.Durability.ShouldBeLessThan(110);
        after[1]!.Durability.ShouldBeLessThan(140);

        ItemStack nearlyGone = Piece("bikehelmet") with { Durability = 1 };
        (ItemStack?[] second, List<string> gone) = ArmorRules.Absorb([nearlyGone, null], 30f);
        gone.ShouldBe(["bikehelmet"]);
        second[0].ShouldBeNull();
        second[1].ShouldBeNull();
    }

    [Test]
    public void EveryHitWearsAPieceByAtLeastOne()
    {
        ArmorRules.WearFor(0.1f, 0.1f).ShouldBe(1);
        ArmorRules.WearFor(50f, 0.28f).ShouldBeGreaterThan(ArmorRules.WearFor(10f, 0.28f));
    }

    [Test]
    public void TheLookNumbersFollowTheWornSlots()
    {
        ArmorRules.HeadLook([Piece("riothelmet"), Piece("leatherjacket")]).ShouldBe(3);
        ArmorRules.BodyLook([Piece("riothelmet"), Piece("leatherjacket")]).ShouldBe(1);
        ArmorRules.HeadLook([null, null]).ShouldBe(0);
        ArmorRules.BodyLook([Piece("bikehelmet"), null]).ShouldBe(0);
        ArmorRules.IndexOf(ArmorSlot.Head).ShouldBe(0);
        ArmorRules.IndexOf(ArmorSlot.Body).ShouldBe(1);
    }

    [Test]
    public void WornArmorSurvivesTheInventorySaveRoundTrip()
    {
        Inventory inventory = new();
        inventory.Worn[0] = Piece("riothelmet") with { Durability = 77 };
        inventory.Worn[1] = Piece("platecarrier");
        inventory.Add("bandage");
        string json = JsonSerializer.Serialize(inventory.ToData());
        Inventory loaded = new();
        loaded.Load(JsonSerializer.Deserialize<InventoryData>(json)!);
        loaded.Worn[0]!.Id.ShouldBe("riothelmet");
        loaded.Worn[0]!.Durability.ShouldBe(77);
        loaded.Worn[1]!.Id.ShouldBe("platecarrier");
        loaded.CountOf("bandage").ShouldBe(1);
    }

    [Test]
    public void LoadingDropsArmorInTheWrongSlotAndOldSavesHaveNone()
    {
        InventoryData wrong = new() { Worn = [Piece("platecarrier"), Piece("riothelmet")] };
        Inventory inventory = new();
        inventory.Load(wrong);
        inventory.Worn[0].ShouldBeNull();
        inventory.Worn[1].ShouldBeNull();
        inventory.Load(JsonSerializer.Deserialize<InventoryData>("{\"Slots\":[],\"Held\":-1}")!);
        inventory.Worn.ShouldAllBe(w => w == null);
    }

    [Test]
    public void TheWornLookTravelsWithTheSurvivorLook()
    {
        SurvivorLook look = new() { Helmet = 3, Vest = 7 };
        SurvivorLook decoded = SurvivorLook.Decode(look.Encode());
        decoded.Helmet.ShouldBe(3);
        decoded.Vest.ShouldBe(7);
        SurvivorLook.Decode(new SurvivorLook().Encode()).Helmet.ShouldBe(0);
        SurvivorLook.Decode("1,2,3,4,0,0,0").Vest.ShouldBe(0);
        SurvivorLook.Decode(new SurvivorLook { Vest = 99 }.Encode()).Vest.ShouldBeLessThanOrEqualTo(SurvivorLook.MaxVest);
    }

    [Test]
    public void EveryArmorLookDrawsADifferentFigure()
    {
        HashSet<string> seen = [];
        foreach (int vest in ArmorRules.All.Where(a => a.Slot == ArmorSlot.Body).Select(a => a.Look).Prepend(0))
        {
            FigureFrames frames = ArtLibrary.Survivor(new SurvivorLook { Vest = vest }, WeaponStyle.None);
            seen.Add(Convert.ToHexString(frames.Idle[0].GetImage().GetData())).ShouldBeTrue($"vest {vest}");
        }

        foreach (int helmet in ArmorRules.All.Where(a => a.Slot == ArmorSlot.Head).Select(a => a.Look))
        {
            FigureFrames frames = ArtLibrary.Survivor(new SurvivorLook { Helmet = helmet }, WeaponStyle.None);
            seen.Add(Convert.ToHexString(frames.Idle[0].GetImage().GetData())).ShouldBeTrue($"helmet {helmet}");
        }
    }

    [Test]
    public void EveryRangedWeaponLookDrawsAFigure()
    {
        foreach (WeaponStyle weapon in new[] { WeaponStyle.Pistol, WeaponStyle.Rifle, WeaponStyle.Shotgun, WeaponStyle.Crossbow })
        {
            FigureFrames frames = ArtLibrary.Survivor(new SurvivorLook(), weapon);
            frames.Attack.Length.ShouldBeGreaterThan(3);
            frames.Idle.Length.ShouldBeGreaterThan(0);
        }
    }
}
