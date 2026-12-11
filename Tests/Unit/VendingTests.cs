namespace Markwardt.ZombieSurvival;

public class VendingTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void MachinesAreLootedAndBrokenOpenAsVendingMachines()
    {
        foreach (string id in new[] { VendingRules.IndoorProp, VendingRules.SidewalkProp })
        {
            VendingRules.LootKind(id, ContainerKind.Counter).ShouldBe(ContainerKind.Vending);
            ContainerLooks.OpeningOf(id, ContainerKind.Counter).ShouldBe(ContainerOpening.Smash);
            LitterArt.Of(ContainerKind.Counter, id).ShouldBe(LitterKind.Vending);
        }

        VendingRules.LootKind("kitchen_counter", ContainerKind.Counter).ShouldBe(ContainerKind.Counter);
        ContainerLooks.OpeningOf("kitchen_counter", ContainerKind.Counter).ShouldBe(ContainerOpening.Drawer);
    }

    [Test]
    public void TheMachinesOfACityKeepTheirGeneratedKindButHoldSnacks()
    {
        CityMap city = TestCities.Get(15);
        int found = 0;
        foreach (ZoneInfo zone in city.Zones.Where(z => z.IsRoom))
        {
            foreach (ContainerInfo box in zone.Containers.Where(c => VendingRules.PropIdOf(zone, c) == VendingRules.IndoorProp))
            {
                box.Kind.ShouldBe(ContainerKind.Counter);
                VendingRules.LootKind(zone, box).ShouldBe(ContainerKind.Vending);
                found++;
            }
        }

        found.ShouldBeGreaterThan(0);
    }

    [Test]
    public void ADoubleMachineNeverStandsFull()
    {
        for (int look = 0; look < 6; look++)
        {
            (VendingRules.PairBroken(look, 0) || VendingRules.PairBroken(look, 1)).ShouldBeTrue();
        }

        VendingRules.PairBroken(0, 0).ShouldBeFalse();
        VendingRules.PairBroken(2, 1).ShouldBeFalse();
    }

    [Test]
    public void ABrokenFrontCoversTheGoodsOfBothMachinesWithinTheirPictures()
    {
        foreach ((Rect2I window, Rect2I bin, int width, int height) in new[]
        {
            (VendingArt.IndoorWindow, VendingArt.IndoorBin, 30, 62),
            (VendingArt.SidewalkWindow, VendingArt.SidewalkBin, 30, 56),
        })
        {
            PixelCanvas shut = new(width, height);
            VendingArt.Stock(shut, window, 7);
            PixelCanvas broken = new(width, height);
            VendingArt.Smashed(broken, window, bin, 7);
            broken.Spilled.ShouldBe(0);
            int changed = 0;
            for (int y = window.Position.Y; y < window.End.Y; y++)
            {
                for (int x = window.Position.X; x < window.End.X; x++)
                {
                    broken.Get(x, y).A.ShouldBe(1f, 0.01f);
                    changed += broken.Get(x, y).IsEqualApprox(shut.Get(x, y)) ? 0 : 1;
                }
            }

            changed.ShouldBeGreaterThan(window.Area / 2);
        }
    }
}
