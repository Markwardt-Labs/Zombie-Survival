namespace Markwardt.ZombieSurvival;

public class WeaponIdleTests(Node testScene) : TestClass(testScene)
{
    private static byte[] Pixels(Image image)
        => image.GetData();

    private static readonly NpcIdleContext homeContext = new(true, false, true, true, true);

    private static readonly NpcIdleContext streetContext = new(false, false, false, false, false);

    private static readonly NpcIdleContext guardContext = new(true, true, false, false, false);

    [Test]
    public void EveryWeaponItemHasALookThatIsTheSameEveryTime()
    {
        WeaponLooks.Ids.Count.ShouldBeGreaterThan(90);
        foreach (string id in WeaponLooks.Ids)
        {
            int code = WeaponLooks.Code(id);
            code.ShouldBeGreaterThan(0);
            WeaponLook look = WeaponLooks.Get(code)!;
            look.Style.ShouldBe(ItemCatalog.Get(id).Style, id);
            look.Length.ShouldBeInRange(0.8f, 1.3f);
            look.Girth.ShouldBeInRange(0.85f, 1.2f);
            WeaponLooks.Of(id)!.Signature.ShouldBe(look.Signature);
            WeaponLooks.Get(code).ShouldBeSameAs(look);
        }

        WeaponLooks.Code("bandage").ShouldBe(0);
        WeaponLooks.Get(0).ShouldBeNull();
        WeaponLooks.Get(WeaponLooks.Ids.Count + 1).ShouldBeNull();
        WeaponLooks.Ids.Count.ShouldBeLessThan(65535);
    }

    [Test]
    public void NoTwoWeaponsOfOneStyleLookTheSame()
    {
        foreach (IGrouping<WeaponStyle, WeaponLook> group in WeaponLooks.Ids.Select(i => WeaponLooks.Of(i)!).GroupBy(l => l.Style))
        {
            string[] signatures = [.. group.Select(l => l.Signature)];
            signatures.Distinct().Count().ShouldBe(signatures.Length, group.Key.ToString());
        }
    }

    [Test]
    public void NamedWeaponsHaveDetailsOfTheirOwn()
    {
        string[] named = ["marshalrevolver", "stationaxe", "nailbat", "callowayrifle", "odessacleaver", "ferrymanhook", "governorsabre", "bullsledge", "sergeantknife", "wardenhalberd", "revenantblade"];
        foreach (string id in named)
        {
            WeaponLooks.Of(id)!.Unique.ShouldBe(id);
        }

        WeaponLooks.Of("bat")!.Unique.ShouldBeNull();
    }

    [Test]
    public void ALookRepaintsTheHeldWeaponAndKeepsItInsideTheFrame()
    {
        FigureLook figure = ArtLibrary.FigureOf(SurvivorLook.Gallery[0]);
        foreach (WeaponLook look in WeaponLooks.Ids.Select(i => WeaponLooks.Of(i)!).GroupBy(l => l.Style).Select(g => g.OrderByDescending(l => l.Length).First()))
        {
            string id = WeaponLooks.Ids[look.Code - 1];
            FigureWeapon weapon = Enum.Parse<FigureWeapon>(look.Style.ToString());
            Image[] plain = [.. FigureSheet.Paint(figure, weapon).Frames];
            Image[] styled = [.. FigureSheet.Paint(figure, weapon, look).Frames];
            styled.Zip(plain).Any(p => !Pixels(p.First).SequenceEqual(Pixels(p.Second))).ShouldBeTrue(id);
            for (int f = 0; f < styled.Length; f++)
            {
                int styledEdge = EdgePixels(styled[f]);
                int plainEdge = EdgePixels(plain[f]);
                styledEdge.ShouldBeLessThanOrEqualTo(plainEdge, $"{id} frame {f} touches the frame edge more than the plain weapon");
            }
        }
    }

    private static int EdgePixels(Image frame)
    {
        int w = frame.GetWidth();
        int h = frame.GetHeight();
        int count = 0;
        for (int i = 0; i < Math.Max(w, h); i++)
        {
            count += i < w && frame.GetPixel(i, 0).A > 0f ? 1 : 0;
            count += i < h && frame.GetPixel(w - 1, i).A > 0f ? 1 : 0;
            count += i < h && frame.GetPixel(0, i).A > 0f ? 1 : 0;
        }

        return count;
    }

    [Test]
    public void TheSurvivorSheetKeyTellsApartWeaponsOfOneStyleAndSyncsAsACode()
    {
        SurvivorLook look = SurvivorLook.Gallery[1];
        FigureFrames a = ArtLibrary.Survivor(look, WeaponStyle.Bat, WeaponLooks.Code("bat"));
        FigureFrames b = ArtLibrary.Survivor(look, WeaponStyle.Bat, WeaponLooks.Code("nailbat"));
        FigureFrames plain = ArtLibrary.Survivor(look, WeaponStyle.Bat);
        a.ShouldNotBeSameAs(b);
        a.ShouldNotBeSameAs(plain);
        ArtLibrary.Survivor(look, WeaponStyle.Bat, WeaponLooks.Code("bat")).ShouldBeSameAs(a);
        ArtLibrary.Survivor(look, WeaponStyle.Knife, WeaponLooks.Code("bat")).ShouldBeSameAs(ArtLibrary.Survivor(look, WeaponStyle.Knife));
        ((WeaponLooks.Code("nailbat") << 15) | ((int)WeaponStyle.Crossbow << 10)).ShouldBeGreaterThan(0);
    }

    [Test]
    public void AnIdlePoseIsTheSameForTheSamePersonAndTime()
    {
        for (int key = 1; key < 40; key++)
        {
            for (double t = 0; t < 600; t += 17.3)
            {
                NpcIdleRules.Pick(key, t, 12f, homeContext).ShouldBe(NpcIdleRules.Pick(key, t, 12f, homeContext));
            }
        }

        HashSet<NpcIdlePose> seen = [];
        int plain = 0;
        int total = 0;
        for (int key = 1; key < 60; key++)
        {
            for (double t = 0; t < 1200; t += 9)
            {
                NpcIdlePose pose = NpcIdleRules.Pick(key, t, 12f, homeContext);
                seen.Add(pose);
                total++;
                plain += pose == NpcIdlePose.None ? 1 : 0;
            }
        }

        seen.Count.ShouldBeGreaterThan(8);
        (plain / (float)total).ShouldBeInRange(0.3f, 0.5f);
        NpcIdleRules.Pick(5, 100, 12f, homeContext).ShouldBe(NpcIdleRules.Pick(5, 100, 12f, homeContext));
        Enumerable.Range(1, 30).Select(k => NpcIdleRules.Pick(k, 50, 12f, homeContext)).Distinct().Count().ShouldBeGreaterThan(2);
    }

    [Test]
    public void PeopleAtHomeSleepAtNightAndGuardsAndStreetFolkDoNot()
    {
        for (int key = 1; key < 20; key++)
        {
            NpcIdleRules.Pick(key, 30, 23.5f, homeContext).ShouldBe(NpcIdlePose.Sleep);
            NpcIdleRules.Pick(key, 30, 3f, homeContext).ShouldBe(NpcIdlePose.Sleep);
            NpcIdleRules.Pick(key, 30, 12f, homeContext).ShouldNotBe(NpcIdlePose.Sleep);
            NpcIdleRules.Pick(key, 30, 23.5f, guardContext).ShouldNotBe(NpcIdlePose.Sleep);
            NpcIdleRules.Pick(key, 30, 23.5f, streetContext).ShouldNotBe(NpcIdlePose.Sleep);
        }

        NpcIdleRules.Allowed(guardContext).ShouldNotContain(NpcIdlePose.Sit);
        NpcIdleRules.Allowed(guardContext).ShouldNotContain(NpcIdlePose.Hammer);
        NpcIdleRules.Allowed(streetContext).ShouldNotContain(NpcIdlePose.Stir);
        NpcIdleRules.Allowed(homeContext).ShouldContain(NpcIdlePose.Hammer);
        NpcIdleRules.Allowed(homeContext).ShouldContain(NpcIdlePose.Stir);
        NpcIdleRules.Allowed(homeContext).ShouldContain(NpcIdlePose.Write);
    }

    [Test]
    public void ATalkAFightAZombieOrAPlayerComingUpEndsThePose()
    {
        NpcIdleRules.Interrupted(false, false, 500f, 900f, false).ShouldBeFalse();
        NpcIdleRules.Interrupted(true, false, 500f, 900f, false).ShouldBeTrue();
        NpcIdleRules.Interrupted(false, true, 500f, 900f, false).ShouldBeTrue();
        NpcIdleRules.Interrupted(false, false, 500f, NpcIdleRules.ZombieDistance - 1f, false).ShouldBeTrue();
        NpcIdleRules.Interrupted(false, false, NpcIdleRules.StirDistance - 1f, 900f, false).ShouldBeTrue();
        NpcIdleRules.Interrupted(false, false, 110f, 900f, false).ShouldBeFalse();
        NpcIdleRules.Interrupted(false, false, 110f, 900f, true).ShouldBeTrue();
        NpcIdleRules.Interrupted(false, false, NpcIdleRules.SettleDistance + 1f, 900f, true).ShouldBeFalse();
    }

    [Test]
    public void APacingFigureNeverLeavesItsPost()
    {
        for (int key = 1; key < 30; key++)
        {
            for (double t = 0; t < 120; t += 0.37)
            {
                (float offset, bool _, bool _) = NpcIdleRules.Pace(key, t);
                MathF.Abs(offset).ShouldBeLessThanOrEqualTo(24f);
            }
        }

        NpcIdleRules.PaceRange.ShouldBeLessThanOrEqualTo(24f);
    }

    [Test]
    public void EveryIdlePoseIsPaintedAndLooksDifferent()
    {
        Texture2D[][] set = IdleArt.Build(SurvivorLook.Gallery[0]);
        set.Length.ShouldBe(Enum.GetValues<NpcIdlePose>().Length);
        set[(int)NpcIdlePose.None].ShouldBeEmpty();
        set[(int)NpcIdlePose.Pace].ShouldBeEmpty();
        List<string> hashes = [];
        foreach (NpcIdlePose pose in Enum.GetValues<NpcIdlePose>().Where(p => p is not (NpcIdlePose.None or NpcIdlePose.Pace)))
        {
            set[(int)pose].Length.ShouldBeGreaterThan(1, pose.ToString());
            hashes.Add(Convert.ToHexString(System.Security.Cryptography.MD5.HashData(Pixels(set[(int)pose][0].GetImage()))));
        }

        hashes.Distinct().Count().ShouldBe(hashes.Count);
    }

    [Test]
    public void DogsComeInManyBuildsFromTheirId()
    {
        DogArt.Traits.ShouldBeGreaterThanOrEqualTo(8);
        Enumerable.Range(1, 400).Select(DogRules.TraitFor).Distinct().Count().ShouldBe(DogArt.Traits);
        DogRules.TraitFor(17).ShouldBe(DogRules.TraitFor(17));
        foreach (DogBreed breed in Enum.GetValues<DogBreed>())
        {
            HashSet<string> looks = [];
            for (int trait = 0; trait < DogArt.Traits; trait++)
            {
                looks.Add(Convert.ToHexString(System.Security.Cryptography.MD5.HashData(Pixels(DogArt.Frames(breed, 0, trait).Idle[0].GetImage()))));
            }

            looks.Count.ShouldBe(DogArt.Traits, breed.ToString());
        }
    }
}
