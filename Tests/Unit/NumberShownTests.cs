namespace Markwardt.ZombieSurvival;

public class NumberShownTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void OnlyBadlyWornArmorMarksTheFigure()
    {
        string piece = ArmorRules.All[0].Id;
        int start = ArmorRules.StartDurability(piece);
        FigureKitRules.Armor([null, new ItemStack { Id = piece, Count = 1, Durability = start }]).ShouldBe(FigureKit.None);
        FigureKitRules.Armor([new ItemStack { Id = piece, Count = 1, Durability = start / 2 }]).ShouldBe(FigureKit.None);
        FigureKitRules.Armor([null, new ItemStack { Id = piece, Count = 1, Durability = start / 5 }]).ShouldBe(FigureKit.Battered);
    }

    [Test]
    public void AnOpenCrossDoorLeafCoversWhoeverStandsBehindIt()
    {
        foreach (int swing in new[] { 1, -1 })
        {
            Vector2 origin = new(200f, 300f);
            Rect2 area = CrossDoorLeaf.OpenArea(origin, 44f, swing);
            float hinge = origin.X + (swing > 0 ? 0f : 44f);
            Rect2 behind = OcclusionRules.Box(new Vector2(hinge + (swing * 7f), origin.Y - 10f), 12f, ActionMarkerLayout.FigureHeight);
            (behind.Intersection(area).Area / behind.Area).ShouldBeGreaterThanOrEqualTo(OcclusionRules.FigureShare);
            area.End.Y.ShouldBe(origin.Y);
        }
    }

    [Test]
    public void EveryReputationLevelPinsOneMoreRibbonOnTheBoard()
    {
        int Painted(int level)
        {
            Image image = ContractArt.RankPins(level).Image;
            int count = 0;
            for (int x = 0; x < image.GetWidth(); x++)
            {
                count += image.GetPixel(x, 0).A > 0.5f ? 1 : 0;
            }

            return count / 3;
        }

        for (int level = 1; level <= ContractRules.MaxLevel; level++)
        {
            Painted(level).ShouldBe(level - 1);
        }
    }

    [Test]
    public void AHelperShowsTheirShoulderOnlyBehindTheCartAndFacingItsWay()
    {
        Vector2 pusher = new(500f, 300f);
        HaulRules.LendsShoulder(pusher, true, pusher + new Vector2(-30f, 0f), true).ShouldBeTrue();
        HaulRules.LendsShoulder(pusher, false, pusher + new Vector2(30f, 0f), false).ShouldBeTrue();
        HaulRules.LendsShoulder(pusher, true, pusher + new Vector2(30f, 0f), true).ShouldBeFalse();
        HaulRules.LendsShoulder(pusher, true, pusher + new Vector2(-30f, 0f), false).ShouldBeFalse();
        HaulRules.LendsShoulder(pusher, true, pusher + new Vector2(-90f, 0f), true).ShouldBeFalse();
    }

    [Test]
    public void ASnappedPickDropsItsTwoHalves()
        => SpentRounds.Pieces(CrewTool.Lockpick).ShouldBe(2);
}
