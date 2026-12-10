namespace Markwardt.ZombieSurvival;

public class CarriedStateTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void StrengthFromFoodAndPlacesShowsAndReachesPeers()
    {
        FigureTellRules.ForVital(VitalKind.Rested).ShouldBe(FigureTell.Rested);
        FigureTellRules.ForVital(VitalKind.Steady).ShouldBe(FigureTell.Steady);
        FigureTellRules.ForBuff(PlaceBuffKind.Hearty).ShouldBe(FigureTell.Rested);
        FigureTellRules.ForBuff(PlaceBuffKind.Steady).ShouldBe(FigureTell.Steady);
        FigureTellRules.ForBuff(PlaceBuffKind.None).ShouldBe(FigureTell.None);
        FigureTell sent = FigureTell.Rested | FigureTell.Steady | FigureTell.Poncho | FigureTell.Umbrella | FigureTell.Greatcoat | FigureTell.Canteen | FigureTell.Flask | FigureTell.Wet;
        FigureTellRules.FromWire(FigureTellRules.ToWire(sent, true)).ShouldBe(sent);
        uint wire = FigureTellRules.ToWire(sent, true) | FuelGauge.ToWire(0, true);
        FigureTellRules.FromWire(wire).ShouldBe(sent);
        FuelGauge.StageOf(FigureTellRules.ToWire(sent, true)).ShouldBe(FuelGauge.MaxStage);
        FuelGauge.SpareOf(FigureTellRules.ToWire(sent, true)).ShouldBeFalse();
    }

    [Test]
    public void WeatherGearFollowsTheBagAndDressesTheFigure()
    {
        static Func<string, int> Bag(params string[] items) => id => items.Contains(id) ? 1 : 0;
        FigureTellRules.WeatherGear(WorldEventKind.Storm, Bag("poncho", "umbrella")).ShouldBe(FigureTell.Poncho);
        FigureTellRules.WeatherGear(WorldEventKind.Storm, Bag("umbrella")).ShouldBe(FigureTell.Umbrella);
        FigureTellRules.WeatherGear(WorldEventKind.ColdSnap, Bag("wintercoat", "thermos")).ShouldBe(FigureTell.Greatcoat | FigureTell.Flask);
        FigureTellRules.WeatherGear(WorldEventKind.Heatwave, Bag("canteen")).ShouldBe(FigureTell.Canteen);
        FigureTellRules.WeatherGear(WorldEventKind.None, Bag("poncho", "wintercoat", "canteen")).ShouldBe(FigureTell.None);

        SurvivorLook bare = new() { Helmet = 0, Headwear = 0, Accessory = 0, Vest = 3 };
        FigureTellRules.Dressed(bare, FigureTell.None).ShouldBe(bare);
        SurvivorLook wet = FigureTellRules.Dressed(bare, FigureTell.Poncho);
        wet.Vest.ShouldBe(FigureTellRules.PonchoGarment);
        wet.Accessory.ShouldNotBe(0);
        SurvivorLook helmeted = FigureTellRules.Dressed(bare with { Helmet = 3 }, FigureTell.Greatcoat);
        helmeted.Vest.ShouldBe(FigureTellRules.CoatGarment);
        helmeted.Accessory.ShouldBe(0);
    }

    [Test]
    public void BelongingsMarksTravelAndLieApart()
    {
        List<RestMark> marks = [new(7, BedrollRules.RespawnMarker), new(1, 12)];
        RestKitRules.Decode(RestKitRules.Encode(marks)).ShouldBe([new(1, 12), new(7, BedrollRules.RespawnMarker)]);
        Enumerable.Range(0, 4).Select(RestKitRules.BedOffset).Distinct().Count().ShouldBe(4);
        RestKitArt.Paint(Colors.Red).Image.GetData().ShouldNotBe(RestKitArt.Paint(Colors.Blue).Image.GetData());
    }

    [Test]
    public void NamedWeaponsWearTheirOwnIcons()
    {
        foreach (ItemDef named in ItemCatalogLegendary.All)
        {
            ItemIcons.Shown(named.Id).Image.GetData().ShouldNotBe(ItemIcons.Icon(LegendaryRules.IconOf(named.Id)).Image.GetData(), named.Id);
        }
    }

    [Test]
    public void TheBoardTheWreckAndTheStallShowTheirState()
    {
        ContractArt.SlipLine(3).Image.GetData().ShouldNotBe(ContractArt.SlipLine(2).Image.GetData());
        ContractArt.SlipLine(1).Image.GetData().ShouldNotBe(ContractArt.SlipLine(0).Image.GetData());
        ContractBoardView board = new();
        board.ShowOpen(5);
        board.SlipCount.ShouldBe(ContractRules.MaxActive);
        board.ShowOpen(1);
        board.SlipCount.ShouldBe(1);
        board.Free();

        ForageArt.StrippedParts(0).GetWidth().ShouldBeGreaterThan(40);
        TraderArt.PaintBundles().Width.ShouldBeGreaterThan(20);
        TradeVisit.FromJson(new TradeVisit { Id = 2, Closing = true }.ToJson())!.Closing.ShouldBeTrue();
        TradeVisit.FromJson("{\"Id\":2}")!.Closing.ShouldBeFalse();
    }
}
