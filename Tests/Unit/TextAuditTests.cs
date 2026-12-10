namespace Markwardt.ZombieSurvival;

public class TextAuditTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheLampInUseIsTheChargedAndThenTheTacticalOne()
    {
        ItemStack plain = ItemStack.Create(GearRules.Flashlight);
        ItemStack tactical = ItemStack.Create(GearRules.TacticalLamp);
        GearRules.LampSlot([null, plain, tactical]).ShouldBe(2);
        GearRules.LampSlot([plain, tactical with { Durability = 0 }]).ShouldBe(0);
        GearRules.LampSlot([null, ItemStack.Create("bat")]).ShouldBe(-1);
        ItemCatalog.Get(GearRules.TacticalLamp).Durability.ShouldBeGreaterThan(ItemCatalog.Get(GearRules.Flashlight).Durability);
    }

    [Test]
    public void AMarshalTakesAFieldRadioAsEvidenceOnlyFromSomeoneWhoCarriesOne()
    {
        SpecialLocation marshal = SpecialCatalog.All.First(l => l.Noun == "marshal");
        DialogueChoice radio = DialogueCatalog.All[marshal.TreeKey].Find("svc.report")!.Choices.Single(c => c.Text == "Hand over a field radio");
        Dictionary<string, int> carried = new() { ["fieldradio"] = 1 };
        radio.When!(new() { Speaker = new() { Id = marshal.SpeakerId, Kind = DialogueKind.Place, Name = marshal.Noun }, Bag = carried }).ShouldBeTrue();
        radio.When!(new() { Speaker = new() { Id = marshal.SpeakerId, Kind = DialogueKind.Place, Name = marshal.Noun } }).ShouldBeFalse();
        radio.Effects.ShouldContain(e => e.Kind == DialogueEffectKind.Take && e.Arg == "fieldradio");
        radio.Effects.ShouldContain(e => e.Kind == DialogueEffectKind.Reputation);
    }

    [Test]
    public void HerbBrewsAreRemediesAndOrdinaryFoodIsNot()
    {
        foreach (string brew in new[] { "willowtea", "chamomile", "feverbrew", "elderberrycordial", "bandage" })
        {
            GearRules.IsRemedy(brew).ShouldBeTrue(brew);
        }

        GearRules.IsRemedy("jerky").ShouldBeFalse();
        GearRules.IsRemedy("nothing").ShouldBeFalse();
    }

    [Test]
    public void AWarPickAlwaysStrikesAHeavyBlowAsItSays()
    {
        ItemDef pick = ItemCatalog.Get("warpick");
        (pick.Damage * 0.85f).ShouldBeGreaterThanOrEqualTo(ZombieStats.HeavyHit);
    }
}
