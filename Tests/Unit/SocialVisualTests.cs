namespace Markwardt.ZombieSurvival;

public class SocialVisualTests(Node testScene) : TestClass(testScene)
{
    private static TradeOffer Offer(string give, int stock, bool special = false, params string[] ask)
        => new() { Give = new TradeStack(give, 1), Ask = [.. ask.Select(a => new TradeStack(a, 1))], Stock = stock, Special = special };

    [Test]
    public void EveryHidingPlaceGivesACue()
    {
        foreach (string id in new[] { "wardrobe", "lockers", "closet", "supply_closet", "shower_stall", "porta_potty" })
        {
            SocialVisualRules.CueOf(id).ShouldBe(HideCue.Door);
        }

        foreach (string id in new[] { "bed", "bunk_bed", "hospital_bed" })
        {
            SocialVisualRules.CueOf(id).ShouldBe(HideCue.Bed);
        }

        foreach (string id in new[] { "big_crate", "dumpster", "shipping_container" })
        {
            SocialVisualRules.CueOf(id).ShouldBe(HideCue.Lid);
        }

        foreach (string id in new[] { "car", "car_wreck", "car_van", "truck" })
        {
            SocialVisualRules.CueOf(id).ShouldBe(HideCue.Vehicle);
        }
    }

    [Test]
    public void ACarDoorHangsAjarBetweenTheWindowsAndTheSill()
    {
        // A car body from row 10 to 39 under empty sky.
        Image car = Image.CreateEmpty(60, 40, false, Image.Format.Rgba8);
        car.FillRect(new Rect2I(2, 10, 56, 30), Colors.Gray);

        Image tell = SocialArt.FitHide("car", car).Image;

        List<Vector2I> painted = [.. Enumerable.Range(0, 40).SelectMany(y => Enumerable.Range(0, 60).Select(x => new Vector2I(x, y))).Where(p => tell.GetPixel(p.X, p.Y).A > 0.5f)];
        painted.ShouldNotBeEmpty();
        painted.Min(p => p.Y).ShouldBeGreaterThanOrEqualTo(16);
        painted.Max(p => p.Y).ShouldBeLessThanOrEqualTo(32);
    }

    [Test]
    public void TheHideTellPaintsAtTheSizeOfTheProp()
    {
        foreach (HideCue cue in Enum.GetValues<HideCue>())
        {
            Image image = SocialArt.ImageOf(SocialArt.Hide(cue, 40, 60));
            image.GetWidth().ShouldBe(40);
            image.GetHeight().ShouldBe(60);
            Enumerable.Range(0, 40).Any(x => Enumerable.Range(0, 60).Any(y => image.GetPixel(x, y).A > 0.5f)).ShouldBeTrue();
        }
    }

    [Test]
    public void EachRoleWearsItsOwnBand()
    {
        List<int> looks = [.. Enum.GetValues<SurvivorRole>().Select(SocialVisualRules.BandOf)];
        looks.Distinct().Count().ShouldBe(looks.Count);
        SocialArt.BandColors.Distinct().Count().ShouldBe(SocialArt.BandColors.Length);
        SocialArt.ImageOf(SocialArt.Band(2)).GetWidth().ShouldBeGreaterThan(3);
    }

    [Test]
    public void ARequestIsSaidAloudInWordsNotShownAsAnIcon()
    {
        SocialVisualRules.RequestLine(new SurvivorRequest { Kind = RequestKind.Fetch, Item = "beans" }).ShouldContain(ItemCatalog.Get("beans").Name.ToLowerInvariant());
        SocialVisualRules.RequestLine(new SurvivorRequest { Kind = RequestKind.Medicine, Item = "bandage" }).ShouldContain(ItemCatalog.Get("bandage").Name.ToLowerInvariant());
        SocialVisualRules.AskedFor("bandage").ShouldBe("a bandage");
        SocialVisualRules.AskedFor("energy bar").ShouldBe("an energy bar");
        SocialVisualRules.AskedFor("clean water").ShouldBe("some clean water");
        SocialVisualRules.AskedFor("canned beans").ShouldBe("some canned beans");
        SocialVisualRules.Counted("bandage", 2).ShouldBe("bandages");
        SocialVisualRules.Counted("bandage", 1).ShouldBe("bandage");
        SocialVisualRules.Counted("canned beans", 3).ShouldBe("canned beans");
        SocialVisualRules.Counted("clean water", 2).ShouldBe("clean water");
        SocialVisualRules.Counted("Jar of Jam", 2).ShouldBe("Jars of Jam");
        SocialVisualRules.AskedFor("jar of pickles").ShouldBe("a jar of pickles");
        foreach (RequestKind kind in Enum.GetValues<RequestKind>())
        {
            string line = SocialVisualRules.RequestLine(new SurvivorRequest { Kind = kind, Item = "nosuchthing" });
            line.ShouldNotBeNullOrWhiteSpace();
            line.Length.ShouldBeLessThan(70);
            line.ShouldNotContain("\u2014");
        }
    }

    [Test]
    public void ASurvivorOnlySpeaksUpNearAndWhileOpen()
    {
        SocialVisualRules.BubbleShows(true, false, 80f).ShouldBeTrue();
        SocialVisualRules.BubbleShows(true, false, SocialVisualRules.BubbleRange + 1f).ShouldBeFalse();
        SocialVisualRules.BubbleShows(true, true, 40f).ShouldBeFalse();
        SocialVisualRules.BubbleShows(false, false, 40f).ShouldBeFalse();
    }

    [Test]
    public void EachSpecialistHasItsOwnWorkProp()
    {
        List<int> tools = [.. Enum.GetValues<Specialist>().Select(SocialVisualRules.ToolOf)];
        tools.Distinct().Count().ShouldBe(4);
        foreach (int tool in tools)
        {
            SocialArt.ImageOf(SocialArt.Tool(tool)).GetWidth().ShouldBe(24);
        }
    }

    [Test]
    public void StandingDressesTheStallInTiers()
    {
        SocialVisualRules.StallTier(StandingTier.Stranger).ShouldBe(0);
        SocialVisualRules.StallTier(StandingTier.Known).ShouldBe(1);
        SocialVisualRules.StallTier(StandingTier.Respected).ShouldBe(1);
        SocialVisualRules.StallTier(StandingTier.Trusted).ShouldBe(2);
        SocialVisualRules.StallTier(StandingTier.Renowned).ShouldBe(3);
        SocialVisualRules.Pennants(0).ShouldBe(0);
        SocialVisualRules.Pennants(9).ShouldBe(4);
        SocialArt.ImageOf(SocialArt.StallDress(3)).GetWidth().ShouldBe(TraderArt.StallWidth);
        SocialArt.ImageOf(SocialArt.Pennants(1, 3)).GetWidth().ShouldBeGreaterThan(SocialArt.ImageOf(SocialArt.Pennants(1, 1)).GetWidth());
    }

    [Test]
    public void TheChalkboardLeansWithTheDaysPrices()
    {
        List<TradeOffer> offers = [Offer("beans", 2), Offer("bandage", 3, false, "scrap")];
        for (int day = 1; day < 60; day++)
        {
            float wobble = TradeMarket.DayMood(7, day, offers.Select(o => o.Give.Item));
            SocialVisualRules.TrendOf(7, day, offers).ShouldBe(SocialVisualRules.Lean(wobble));
        }

        SocialVisualRules.Lean(0.08f).ShouldBe(StallTrend.Up);
        SocialVisualRules.Lean(-0.08f).ShouldBe(StallTrend.Down);
        SocialVisualRules.Lean(0.01f).ShouldBe(StallTrend.Level);

        Enumerable.Range(1, 60).Select(d => SocialVisualRules.TrendOf(7, d, offers)).Distinct().Count().ShouldBe(3);
        SocialVisualRules.TrendOf(7, 3, []).ShouldBe(StallTrend.Level);
    }

    [Test]
    public void StockAndPressureDecideTheCrates()
    {
        List<TradeOffer> few = [Offer("beans", 1), Offer("bandage", 1)];
        List<TradeOffer> many = [Offer("beans", 4), Offer("bandage", 4)];
        SocialVisualRules.CratesOf(few, 0).ShouldBeLessThan(SocialVisualRules.CratesOf(many, 0));
        SocialVisualRules.CratesOf(many, 1).ShouldBeGreaterThan(SocialVisualRules.CratesOf(many, -1));
        SocialVisualRules.CratesOf(many, 1).ShouldBeLessThanOrEqualTo(SocialVisualRules.MostCrates);
        SocialVisualRules.CratesOf([], 0).ShouldBe(0);
        MarketMemory memory = new();
        SocialVisualRules.PressureOf(5, many, memory).ShouldBe(0);
        memory.Note("beans", 3, 0, 5);
        SocialVisualRules.PressureOf(5, many, memory).ShouldBe(-1);
        MarketMemory glut = new();
        glut.Note("scrap", 0, 3, 5);
        SocialVisualRules.PressureOf(5, [Offer("beans", 2, false, "scrap")], glut).ShouldBe(1);
        foreach (int crates in new[] { 0, 3, 5 })
        {
            foreach (int pressure in new[] { -1, 0, 1 })
            {
                SocialArt.ImageOf(SocialArt.Stock(crates, pressure)).GetHeight().ShouldBe(38);
            }
        }
    }

    [Test]
    public void TheDaysLeaveMoreMarksAsTheyPass()
    {
        int tallied = 0;
        int later = 0;
        for (int building = 0; building < 200; building++)
        {
            SocialVisualRules.TallyGroups(9, building, 4).ShouldBe(0);
            int early = SocialVisualRules.TallyGroups(9, building, 10);
            int late = SocialVisualRules.TallyGroups(9, building, 40);
            late.ShouldBeGreaterThanOrEqualTo(early);
            late.ShouldBeLessThanOrEqualTo(6);
            tallied += early > 0 ? 1 : 0;
            later += late > 0 ? 1 : 0;
            SocialVisualRules.TallyGroups(9, building, 40).ShouldBe(late);
        }

        tallied.ShouldBeInRange(30, 110);
        later.ShouldBe(tallied);
        Enumerable.Range(0, 200).Count(b => SocialVisualRules.PosterOf(9, b, 30).Posted).ShouldBeGreaterThan(Enumerable.Range(0, 200).Count(b => SocialVisualRules.PosterOf(9, b, 5).Posted));
        Enumerable.Range(0, 200).Any(b => SocialVisualRules.PosterOf(9, b, 2).Posted).ShouldBeFalse();
        Enumerable.Range(0, 200).Any(b => SocialVisualRules.PosterOf(9, b, 30).Torn).ShouldBeTrue();
        Enumerable.Range(0, 200).Any(b => SocialVisualRules.PosterOf(9, b, 6).Torn).ShouldBeFalse();
    }

    [Test]
    public void WreckageComesWithTheEscalationTiers()
    {
        Enumerable.Range(0, 200).Any(b => SocialVisualRules.BoardsOf(9, b, 0) >= 0).ShouldBeFalse();
        Enumerable.Range(0, 200).Count(b => SocialVisualRules.BoardsOf(9, b, 4) >= 0).ShouldBeGreaterThan(Enumerable.Range(0, 200).Count(b => SocialVisualRules.BoardsOf(9, b, 1) >= 0));
        Enumerable.Range(0, 200).Any(b => SocialVisualRules.SootOf(9, b, 2) >= 0).ShouldBeFalse();
        Enumerable.Range(0, 200).Any(b => SocialVisualRules.SootOf(9, b, 5) >= 0).ShouldBeTrue();
        for (int tier = 0; tier <= EscalationRules.MaxTier; tier++)
        {
            for (int building = 0; building < 40; building++)
            {
                SocialVisualRules.BoardsOf(9, building, tier).ShouldBe(SocialVisualRules.BoardsOf(9, building, tier));
            }
        }
    }

    [Test]
    public void EveryKeyPaintsSomething()
    {
        List<string> keys =
        [
            SocialArt.Flag(0), SocialArt.Flag(1), SocialArt.Flag(2), SocialArt.Tent(0), SocialArt.Tent(1), SocialArt.Tent(2), SocialArt.Fire(true), SocialArt.Fire(false),
            SocialArt.Board(-1), SocialArt.Board(0), SocialArt.Board(1), SocialArt.Tally(1), SocialArt.Tally(6), SocialArt.Poster(1, false), SocialArt.Poster(2, true),
            SocialArt.Boards(0), SocialArt.Boards(2), SocialArt.Soot(1), SocialArt.Spark(0), SocialArt.Spark(1), SocialArt.Spark(2), SocialArt.Lamp(true), SocialArt.Lamp(false),
            SocialArt.Victory(0), SocialArt.Victory(1), SocialArt.Victory(2), SocialArt.Column(false), SocialArt.Column(true),
        ];
        foreach (string key in keys)
        {
            Image image = SocialArt.ImageOf(key);
            image.GetWidth().ShouldBeGreaterThan(1);
            Enumerable.Range(0, image.GetWidth()).Any(x => Enumerable.Range(0, image.GetHeight()).Any(y => image.GetPixel(x, y).A > 0.05f)).ShouldBeTrue(key);
        }

        SocialArt.ImageOf(SocialArt.Lamp(true)).GetPixel(2, 2).ShouldNotBe(SocialArt.ImageOf(SocialArt.Lamp(false)).GetPixel(2, 2));
        SocialArt.ImageOf(SocialArt.Board(1)).GetPixel(4, 8).ShouldNotBe(SocialArt.ImageOf(SocialArt.Board(-1)).GetPixel(4, 8));
    }

    [Test]
    public void CampsAreAshenAndTentsVary()
    {
        SocialVisualRules.CampFaction().ShouldBe((int)Faction.Ashen);
        Enumerable.Range(0, 12).Select(b => SocialVisualRules.TentLook(District.Industrial, b)).Distinct().Count().ShouldBe(3);
        foreach (District district in Enum.GetValues<District>())
        {
            SocialVisualRules.StallTint(district).A.ShouldBe(1f);
        }

        Enum.GetValues<District>().Select(SocialVisualRules.StallTint).Distinct().Count().ShouldBeGreaterThan(4);
    }
}
