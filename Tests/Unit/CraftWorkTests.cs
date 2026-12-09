namespace Markwardt.ZombieSurvival;

public class CraftWorkTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EachStationPicksItsTool()
    {
        CraftWork.ToolFor(BaseProjects.Kitchen, 0).ShouldBe(CrewTool.Ladle);
        CraftWork.ToolFor(BaseProjects.Purifier, 0).ShouldBe(CrewTool.Flask);
        CraftWork.ToolFor(BaseProjects.Loom, 0).ShouldBe(CrewTool.Bandage);
        CraftWork.ToolFor(BaseProjects.RadioRoom, 0).ShouldBe(CrewTool.Wrench);
        CraftWork.ToolFor(BaseProjects.Workbench, 0).ShouldBe(CrewTool.Hammer);
        CraftWork.ToolFor(BaseProjects.Workbench, 2).ShouldBe(CrewTool.Wrench);
        CraftWork.ToolFor(null, 0).ShouldBe(CrewTool.Hammer);
    }

    [Test]
    public void OnlyCookingAndDistillingSteam()
    {
        CraftWork.Steams(CrewTool.Ladle).ShouldBeTrue();
        CraftWork.Steams(CrewTool.Flask).ShouldBeTrue();
        CraftWork.Steams(CrewTool.Hammer).ShouldBeFalse();
    }

    [Test]
    public void EveryRecipeStationGetsAWorkTool()
    {
        foreach (Recipe recipe in Recipes.All)
        {
            CraftWork.ToolFor(recipe.Station, recipe.Engineers).ShouldNotBe(CrewTool.None);
        }
    }

    [Test]
    public void ThePieceLiesInsideTheStation()
    {
        foreach (BaseProp prop in new[] { BaseProp.Workbench, BaseProp.Stove, BaseProp.Forge, BaseProp.LabBench, BaseProp.Purifier })
        {
            BasePropInfo info = BaseCatalog.Info(prop);
            (float x, float y) = CraftWork.LaidAt(info.Width, info.Height);
            x.ShouldBeInRange(0f, info.Width);
            y.ShouldBeInRange(0f, info.Height);
        }
    }

    [Test]
    public void StationsWearWithTheDays()
    {
        BaseTally.Wear(1).ShouldBe(0);
        BaseTally.Wear(BaseTally.WornDay - 1).ShouldBe(0);
        BaseTally.Wear(BaseTally.WornDay).ShouldBe(1);
        BaseTally.Wear(BaseTally.OldDay).ShouldBe(2);
        BaseTally.Wear(900).ShouldBe(2);
    }

    [Test]
    public void TheGeneratorGrowsWithWhatHangsOnIt()
    {
        BaseTally.PowerTier([BaseProjects.Generator]).ShouldBe(0);
        BaseTally.PowerTier([BaseProjects.Generator, BaseProjects.ElectricFence, BaseProjects.Turret]).ShouldBe(1);
        BaseTally.PowerTier([BaseProjects.Generator, BaseProjects.ElectricFence, BaseProjects.Turret, BaseProjects.RadioRoom, BaseProjects.Floodlights, BaseProjects.Laboratory]).ShouldBe(2);
        BaseTally.PowerTier([BaseProjects.Kitchen, BaseProjects.Forge]).ShouldBe(0);
    }

    [Test]
    public void WornAndRoofLooksPaintAndDiffer()
    {
        foreach (BaseProp prop in new[] { BaseProp.Workbench, BaseProp.Stove, BaseProp.Forge, BaseProp.Armory, BaseProp.ToolWall, BaseProp.Generator, BaseProp.Planters })
        {
            int stages = BasePropArt.Stages(prop);
            PixelCanvas first = BasePropArt.Paint(prop, 0, 0);
            PixelCanvas last = BasePropArt.Paint(prop, 0, stages - 1);
            first.Image.GetData().SequenceEqual(last.Image.GetData()).ShouldBeFalse($"{prop} looks the same at every stage");
        }

        foreach (BaseProp prop in new[] { BaseProp.Planters, BaseProp.PotatoBed, BaseProp.RainBarrel, BaseProp.RainNetwork, BaseProp.Palisade })
        {
            BasePropArt.HasRoofLook(prop).ShouldBeTrue();
            BasePropArt.Paint(prop, 0, 1).Image.GetData().SequenceEqual(BasePropArt.Paint(prop, 1, 1).Image.GetData()).ShouldBeFalse($"{prop} has no roof look");
        }

        BasePropArt.HasRoofLook(BaseProp.Stash).ShouldBeFalse();
    }

    [Test]
    public void AReportedPieceOfWorkIsCheckedBeforeItIsShown()
    {
        CraftWork.ToolFromWire((int)CrewTool.Ladle).ShouldBe(CrewTool.Ladle);
        CraftWork.ToolFromWire((int)CrewTool.Flask).ShouldBe(CrewTool.Flask);
        CraftWork.ToolFromWire((int)CrewTool.Hoe).ShouldBe(CrewTool.Hammer);
        CraftWork.ToolFromWire(250).ShouldBe(CrewTool.Hammer);
        CraftWork.ToolFromWire(-3).ShouldBe(CrewTool.Hammer);
        CraftWork.Accepts(BaseProjects.Kitchen, "bandage").ShouldBe(ItemCatalog.Exists("bandage"));
        CraftWork.Accepts(BaseProjects.Kitchen, "no_such_item_x").ShouldBeFalse();
        CraftWork.Accepts("", "bandage").ShouldBeFalse();
        CraftWork.Accepts(new string('x', 200), "bandage").ShouldBeFalse();
    }
}
