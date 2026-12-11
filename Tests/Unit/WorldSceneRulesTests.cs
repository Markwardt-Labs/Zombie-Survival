namespace Markwardt.ZombieSurvival;

public class WorldSceneRulesTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void FacadeMarkFollowsTheDeadInside()
    {
        WorldMarkRules.FacadeMarkOf(Infestation.Few, false, false, false).ShouldBe(FacadeMark.Scratched);
        WorldMarkRules.FacadeMarkOf(Infestation.Horde, false, false, false).ShouldBe(FacadeMark.Cracked);
        WorldMarkRules.FacadeMarkOf(Infestation.Hidden, false, false, false).ShouldBe(FacadeMark.None);
        WorldMarkRules.FacadeMarkOf(Infestation.Empty, false, false, false).ShouldBe(FacadeMark.None);
    }

    [Test]
    public void ClearedBuildingsShowTheChalkAndSpecialOnesNothing()
    {
        foreach (Infestation infestation in Enum.GetValues<Infestation>())
        {
            WorldMarkRules.FacadeMarkOf(infestation, true, false, false).ShouldBe(FacadeMark.Cleared);
            WorldMarkRules.FacadeMarkOf(infestation, true, true, false).ShouldBe(FacadeMark.None);
            WorldMarkRules.FacadeMarkOf(infestation, false, false, true).ShouldBe(FacadeMark.None);
        }
    }

    [Test]
    public void MarkSitsBesideTheDoorOnTheSideWithRoom()
    {
        WorldMarkRules.BesideDoor(40, 68, 120, 13, true).ShouldBe(71);
        WorldMarkRules.BesideDoor(40, 68, 120, 13, false).ShouldBe(24);
        WorldMarkRules.BesideDoor(4, 32, 60, 14, false).ShouldBe(35);
        WorldMarkRules.BesideDoor(30, 58, 70, 14, true).ShouldBe(13);
    }

    [Test]
    public void AMarkMovesUnderTheHouseNumberItWouldCover()
    {
        Rect2I plate = new(70, 20, 14, 9);
        WorldMarkRules.ClearOfPlate(new Vector2(71, 22), new Vector2(10, 12), plate).ShouldBe(new Vector2(71, 30));
        WorldMarkRules.ClearOfPlate(new Vector2(24, 22), new Vector2(10, 12), plate).ShouldBe(new Vector2(24, 22));
        WorldMarkRules.ClearOfPlate(new Vector2(71, 22), new Vector2(10, 12), default).ShouldBe(new Vector2(71, 22));
    }

    [Test]
    public void RouteRatingPicksTheLanternColour()
    {
        WorldMarkRules.PostLook(RoutePlan.Rate(0)).ShouldBe(0);
        WorldMarkRules.PostLook(RoutePlan.Rate(3)).ShouldBe(1);
        WorldMarkRules.PostLook(RoutePlan.Rate(6)).ShouldBe(2);
    }

    [Test]
    public void EveryNoiseCueAndFarEventHasAScene()
    {
        foreach (WorldCue cue in WorldCues.All.Concat(WorldCues.Seventh).Concat(WorldCues.Ninth))
        {
            WorldSceneRules.OfEvent(cue.Kind).ShouldNotBe(WorldSceneKind.None, cue.Kind.ToString());
        }

        foreach (WorldEventKind kind in new[] { WorldEventKind.BellsToll, WorldEventKind.GeneratorHum, WorldEventKind.WallCollapse, WorldEventKind.CarrionCrows })
        {
            WorldSceneRules.OfEvent(kind).ShouldNotBe(WorldSceneKind.None, kind.ToString());
        }

        WorldSceneRules.OfEvent(WorldEventKind.Storm).ShouldBe(WorldSceneKind.None);
    }

    [Test]
    public void EveryCueMapsToItsOwnScene()
    {
        List<WorldSceneKind> kinds = [.. WorldCues.All.Concat(WorldCues.Seventh).Concat(WorldCues.Ninth).Concat(WorldCues.Tenth).Select(c => WorldSceneRules.OfEvent(c.Kind))];
        kinds.Distinct().Count().ShouldBe(kinds.Count);
    }

    [Test]
    public void ScenesHaveTimesAnchorsAndHeights()
    {
        foreach (WorldSceneKind kind in Enum.GetValues<WorldSceneKind>().Where(k => k != WorldSceneKind.None))
        {
            WorldSceneRules.SecondsOf(kind).ShouldBeGreaterThan(0.5f, kind.ToString());
            WorldSceneRules.YOf(WorldSceneRules.AnchorOf(kind)).ShouldBeInRange(0f, CityMap.FloorBottom);
        }

        WorldSceneRules.Renewed(WorldSceneKind.ChurchBell).ShouldBeTrue();
        WorldSceneRules.Renewed(WorldSceneKind.FlareArc).ShouldBeFalse();
        WorldSceneRules.IsLight(WorldSceneKind.FlareArc).ShouldBeTrue();
        WorldSceneRules.IsLight(WorldSceneKind.PipeSpray).ShouldBeFalse();
    }

    [Test]
    public void AJoinerSeesOnlyTheReactionsStillRunning()
    {
        WorldSceneRules.Replays(WorldSceneKind.ChurchBell, 0f).ShouldBeTrue();
        WorldSceneRules.Replays(WorldSceneKind.ChurchBell, WorldSceneRules.SecondsOf(WorldSceneKind.ChurchBell)).ShouldBeFalse();
        WorldSceneRules.Replays(WorldSceneKind.LootBag, 0f).ShouldBeFalse();
        WorldSceneRules.Replays(WorldSceneKind.None, 0f).ShouldBeFalse();
    }

    [Test]
    public void FlashingNeverExceedsThreePerSecondAndSteadiesWhenReduced()
    {
        float lastChange = -1f;
        float previous = WorldSceneRules.Flash(0f, 9f, false);
        int changes = 0;
        for (float t = 0.001f; t < 1f; t += 0.001f)
        {
            float now = WorldSceneRules.Flash(t, 9f, false);
            if (Math.Abs(now - previous) > 0.01f)
            {
                changes++;
                lastChange = t;
            }

            previous = now;
        }

        changes.ShouldBeLessThanOrEqualTo(6);
        lastChange.ShouldBeGreaterThan(0f);
        WorldSceneRules.Flash(0.1f, 2f, true).ShouldBe(WorldSceneRules.Flash(0.6f, 2f, true));
    }

    [Test]
    public void SwingDiesAway()
    {
        Math.Abs(WorldSceneRules.Swing(0.3f, 4f, 0.5f, 6f)).ShouldBeGreaterThan(0.1f);
        WorldSceneRules.Swing(4f, 4f, 0.5f, 6f).ShouldBe(0f);
        WorldSceneRules.Swing(9f, 4f, 0.5f, 6f).ShouldBe(0f);
    }

    [Test]
    public void ArtPaintsEveryKey()
    {
        List<string> marks = [WorldMarkArt.Lantern(true), WorldMarkArt.Lantern(false), WorldMarkArt.Post(0), WorldMarkArt.Post(1), WorldMarkArt.Post(2)];
        for (int i = 0; i < WorldMarkArt.Variants; i++)
        {
            marks.AddRange([WorldMarkArt.Chalk(i), WorldMarkArt.Scratches(i, false), WorldMarkArt.Scratches(i, true), WorldMarkArt.Crack(i), WorldMarkArt.Pile(i), WorldMarkArt.Crates(i), WorldMarkArt.Bag(i)]);
        }

        foreach (string key in marks)
        {
            Image image = WorldMarkArt.ImageOf(key);
            image.GetWidth().ShouldBeGreaterThan(4, key);
            HasInk(image).ShouldBeTrue(key);
        }

        string[] scenes = [WorldSceneArt.Bell(0), WorldSceneArt.Bell(1), WorldSceneArt.Buoy, WorldSceneArt.Generator, WorldSceneArt.Gate, WorldSceneArt.Cart, WorldSceneArt.Tower, WorldSceneArt.Shutter, WorldSceneArt.Dog(0), WorldSceneArt.Dog(1), WorldSceneArt.Owl, WorldSceneArt.Can];
        foreach (string key in scenes)
        {
            Image image = WorldSceneArt.ImageOf(key);
            image.GetWidth().ShouldBeGreaterThan(4, key);
            HasInk(image).ShouldBeTrue(key);
        }
    }

    [Test]
    public void TheLootersRunWhereNothingInFrontHidesThem()
    {
        WorldSceneRules.LooterRun([], 900f).ShouldBe((CityMap.LaneY - 14f, 1));

        // A sign standing just in front of the first line moves them down into the road.
        List<StreetProp> sign = [new StreetProp { Id = "street_name_sign", Position = new Vector2(980f, CityMap.LaneY - 10f), Seed = 1 }];
        WorldSceneRules.HiddenSteps(sign, 900f, CityMap.LaneY - 14f, 1).ShouldBeGreaterThan(0);
        (float y, int way) = WorldSceneRules.LooterRun(sign, 900f);
        WorldSceneRules.HiddenSteps(sign, 900f, y, way).ShouldBe(0);

        // A wall of trucks on every line to the right sends them the other way.
        List<StreetProp> trucks = [.. Enumerable.Range(0, 4).Select(i => new StreetProp { Id = "truck", Position = new Vector2(1000f + (i * 90f), CityMap.LaneY + 30f), Seed = 1 })];
        WorldSceneRules.LooterRun(trucks, 900f).Way.ShouldBe(-1);
    }

    private static bool HasInk(Image image)
    {
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                if (image.GetPixel(x, y).A > 0.5f)
                {
                    return true;
                }
            }
        }

        return false;
    }

    [Test]
    public void ClawMarksKeepOffSprayedWords()
    {
        Vector2 size = new(13f, 20f);
        WorldMarkRules.ClearOfTags(40, 68, 120, size, 30f, true, []).ShouldBe(71);
        WorldMarkRules.ClearOfTags(40, 68, 120, size, 30f, true, [new Rect2I(70, 28, 30, 12)]).ShouldBe(24);
        WorldMarkRules.ClearOfTags(40, 68, 120, size, 30f, true, [new Rect2I(70, 28, 30, 12), new Rect2I(10, 28, 28, 12)]).ShouldBe(71);
    }
}
