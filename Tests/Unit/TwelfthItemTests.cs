namespace Markwardt.ZombieSurvival;

/// <summary>The twelfth wave of goods and the figure's hands when it uses an item.</summary>
public class TwelfthItemTests(Node testScene) : TestClass(testScene)
{
    private static readonly (string Id, string Twin)[] twins =
    [
        ("harborbeans", "beans"), ("orchardpeaches", "fruit"), ("springwater", "water"), ("fizzcola", "soda"), ("gingerale", "soda"), ("granolabar", "bar"), ("chowdertin", "soup"), ("beefstick", "jerky"),
        ("pocketaid", "bandage"), ("aspirin", "painkillers"),
    ];

    [Test]
    public void EachBrandedTwinKeepsTheStatsAndTheValueOfItsPlainTwin()
    {
        ItemCatalogTwelfth.All.Count.ShouldBe(10);
        ItemCatalogTwelfth.All.Select(i => i.Id).ShouldBe(ItemCatalogTwelfth.Ids, ignoreOrder: true);
        foreach ((string id, string twin) in twins)
        {
            ItemDef brand = ItemCatalog.Get(id);
            ItemDef plain = ItemCatalog.Get(twin);
            brand.Kind.ShouldBe(plain.Kind, id);
            brand.Heal.ShouldBe(plain.Heal, id);
            brand.Stamina.ShouldBe(plain.Stamina, id);
            brand.MaxStack.ShouldBe(plain.MaxStack, id);
            ItemValues.Of(id).ShouldBe(ItemValues.Of(twin), id);
            brand.Description.ShouldNotContain(((char)0x2014).ToString());
            VitalRules.Of(id).Count.ShouldBe(VitalRules.Of(twin).Count, id);
        }
    }

    [Test]
    public void EverySwapTakesFromItsTwinAndTheTotalWeightStays()
    {
        HashSet<string> droppable = [];
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            IReadOnlyList<(string Id, float Weight)> entries = LootTable.Entries(kind);
            droppable.UnionWith(entries.Select(e => e.Id));
            foreach ((string id, float weight, string takes) in ItemCatalogTwelfth.Swaps(kind))
            {
                entries.Any(e => e.Id == id).ShouldBeTrue($"{kind}:{id}");
                twins.ShouldContain((id, takes), $"{id} takes from {takes}");
                weight.ShouldBeInRange(0.01f, 0.3f);
            }
        }

        ItemCatalogTwelfth.Ids.Where(id => !droppable.Contains(id)).ShouldBeEmpty();
    }

    [Test]
    public void EveryFoodAndMedicineShowsSomethingInTheHand()
    {
        foreach (ItemDef def in ItemCatalog.All.Where(i => i.IsUsable))
        {
            FieldUseLook.Using(def.Id, def.Kind).ShouldNotBe(CrewTool.None, def.Id);
        }

        FieldUseLook.Using("water", ItemKind.Food).ShouldBe(CrewTool.Bottle);
        FieldUseLook.Using("fizzcola", ItemKind.Food).ShouldBe(CrewTool.Bottle);
        FieldUseLook.Using("beans", ItemKind.Food).ShouldBe(CrewTool.Tin);
        FieldUseLook.Using("harborbeans", ItemKind.Food).ShouldBe(CrewTool.Tin);
        FieldUseLook.Using("bar", ItemKind.Food).ShouldBe(CrewTool.Snack);
        FieldUseLook.Using("painkillers", ItemKind.Medicine).ShouldBe(CrewTool.Pills);
        FieldUseLook.Using("aspirin", ItemKind.Medicine).ShouldBe(CrewTool.Pills);
        FieldUseLook.Using("adrenaline", ItemKind.Medicine).ShouldBe(CrewTool.Syringe);
        FieldUseLook.Using("bandage", ItemKind.Medicine).ShouldBe(CrewTool.Bandage);
        FieldUseLook.Using("friedeggs", ItemKind.Food).ShouldBe(CrewTool.Plate);
        FieldUseLook.Using("eggs", ItemKind.Food).ShouldBe(CrewTool.RawPlate);
        FieldUseLook.Using("planks", ItemKind.Material).ShouldBe(CrewTool.None);
    }

    [Test]
    public void ToolsThatGoToTheMouthRiseAndFallAndABottleTilts()
    {
        FieldUseLook.ToMouth(CrewTool.Bottle).ShouldBeTrue();
        FieldUseLook.ToMouth(CrewTool.Hammer).ShouldBeFalse();
        FieldUseLook.Raised(CrewTool.Bottle).ShouldBeTrue();
        FieldUseLook.Raised(CrewTool.Rod).ShouldBeTrue();
        FieldUseLook.Raised(CrewTool.Coil).ShouldBeFalse();
        FieldUseLook.Swing(CrewTool.Coil).ShouldBe(CrewPose.Dress);
        FieldUseLook.Lift(CrewTool.Hammer, 0.5f).ShouldBe(0f);
        FieldUseLook.Lift(CrewTool.Pills, 0.49f).ShouldBeGreaterThan(FieldUseLook.Lift(CrewTool.Bottle, 0.49f));
        FieldUseLook.Lift(CrewTool.Bottle, 0f).ShouldBe(0f);
        FieldUseLook.Tilt(CrewTool.Bottle, 0.49f).ShouldBeGreaterThan(0.5f);
        FieldUseLook.Tilt(CrewTool.Tin, 0.49f).ShouldBe(0f);
        FieldUseLook.Gadget("whistle").ShouldBe(CrewTool.Whistle);
        FieldUseLook.Gadget("flare").ShouldBe(CrewTool.Flare);
        FieldUseLook.Gadget("lockpick").ShouldBe(CrewTool.None);
        foreach (CrewTool tool in Enum.GetValues<CrewTool>().Where(t => t != CrewTool.None))
        {
            FieldUseLook.Seconds(tool).ShouldBeGreaterThan(0f);
            ((int)tool).ShouldBeLessThan(0x80);
            BaseDetailArt.Paint(BaseDetailArt.Tool(tool)).Image.GetWidth().ShouldBeGreaterThan(2, tool.ToString());
        }
    }

    [Test]
    public void EveryNewIconIsPaintedAndDiffersFromItsTwin()
    {
        foreach ((string id, string twin) in twins)
        {
            Image brand = ItemIcons.Icon(id).Image;
            Image plain = ItemIcons.Icon(twin).Image;
            brand.GetData().SequenceEqual(plain.GetData()).ShouldBeFalse(id);
            brand.GetData().Any(b => b != 0).ShouldBeTrue(id);
        }
    }

    [Test]
    public void WeaponConditionTravelsAsWearStageAndBloodAndPaintsPieces()
    {
        int plain = ModLook.Combine(WeaponLooks.Code("bat"), ModLook.Mask("sharpened"));
        ModLook.WearOf(plain).ShouldBe(0);
        ModLook.BloodyOf(plain).ShouldBeFalse();
        int worn = ModLook.WithCondition(plain, 2, true);
        ModLook.WearOf(worn).ShouldBe(2);
        ModLook.BloodyOf(worn).ShouldBeTrue();
        ModLook.CodeOf(worn).ShouldBe(ModLook.CodeOf(plain));
        ModLook.MaskOf(worn).ShouldBe(ModLook.MaskOf(plain));
        ModLook.ToWire(worn).ShouldBe(ModLook.ToWire(plain));
        ModLook.WithCondition(0, 3, true).ShouldBe(0);

        FigureTell tells = FigureTellRules.WeaponTells(worn);
        tells.ShouldBe(FigureTell.WeaponWear2 | FigureTell.WeaponBloody);
        FigureTellRules.FromWire(FigureTellRules.ToWire(tells, false)).ShouldBe(tells);
        FigureTellRules.WeaponWearOf(FigureTellRules.WeaponTells(ModLook.WithCondition(plain, 3, false))).ShouldBe(3);
        FigureTellRules.WeaponWearOf(FigureTell.None).ShouldBe(0);

        WeaponLooks.Get(plain)!.Parts.HasFlag(WeaponParts.Worn).ShouldBeFalse();
        WeaponLooks.Get(worn)!.Parts.HasFlag(WeaponParts.Battered).ShouldBeTrue();
        WeaponLooks.Get(worn)!.Parts.HasFlag(WeaponParts.Bloodied).ShouldBeTrue();
        WeaponLooks.Get(worn)!.Parts.HasFlag(WeaponParts.Sharpened).ShouldBeTrue();
        WeaponLooks.Get(ModLook.WithCondition(plain, 3, false))!.Parts.HasFlag(WeaponParts.Worn | WeaponParts.Battered).ShouldBeTrue();
        WeaponLooks.Get(worn)!.Signature.ShouldNotBe(WeaponLooks.Get(plain)!.Signature);
        int gun = ModLook.WithCondition(WeaponLooks.Code("pistol"), 3, true);
        WeaponLooks.Get(gun)!.Parts.HasFlag(WeaponParts.Worn).ShouldBeFalse();
    }

    [Test]
    public void AHeldMeleeStackShowsItsWearAndGunsStayClean()
    {
        ItemStack bat = new() { Id = "bat", Durability = 5 };
        ModLook.WearOf(ModLook.Of(bat, false)).ShouldBe(3);
        ModLook.WearOf(ModLook.Of(bat with { Durability = 70 }, false)).ShouldBe(0);
        ModLook.BloodyOf(ModLook.Of(bat with { Durability = 70 }, true)).ShouldBeTrue();
        ModLook.Of(new ItemStack { Id = "pistol", Durability = 1 }, true).ShouldBe(ModLook.Of(new ItemStack { Id = "pistol", Durability = 1 }));
        ModLook.Of(null, true).ShouldBe(0);
    }

    [Test]
    public void AWornHelmetHidesAHatOrCapButNotGlasses()
    {
        SurvivorLook basic = SurvivorLook.Gallery[3] with { Helmet = 0, Vest = 0, Accessory = 0, Headwear = 0, Pack = 0 };
        byte[] Idle(SurvivorLook look) => ArtLibrary.Survivor(look, WeaponStyle.None).Idle[0].GetImage().GetData();
        Idle(basic with { Helmet = 3, Accessory = 23 }).SequenceEqual(Idle(basic with { Helmet = 3 })).ShouldBeTrue();
        Idle(basic with { Helmet = 3, Headwear = 1 }).SequenceEqual(Idle(basic with { Helmet = 3 })).ShouldBeTrue();
        Idle(basic with { Helmet = 0, Accessory = 23 }).SequenceEqual(Idle(basic)).ShouldBeFalse();
        Idle(basic with { Helmet = 1, Accessory = SurvivorLook.GlassesAccessory }).SequenceEqual(Idle(basic with { Helmet = 1 })).ShouldBeFalse();
    }
}
