namespace Markwardt.ZombieSurvival;

public class SurvivorLookTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void LooksRoundTripThroughText()
    {
        SurvivorLook look = new() { Female = true, Skin = 5, HairStyle = 7, HairColor = 3, Shirt = 11, Pant = 6, Headwear = 2 };
        SurvivorLook.Decode(look.Encode()).ShouldBe(look);
        SurvivorLook.Decode(new SurvivorLook().Encode()).Female.ShouldBeFalse();
    }

    [Test]
    public void WardrobeRoundTripsAndOlderCodesStayPlain()
    {
        SurvivorLook look = new() { HairStyle = 27, Beard = 7, Top = 9, Legs = 7, Shoes = 5, ShoeColor = 11, Eyewear = 5, Neck = 4 };
        SurvivorLook.Decode(look.Encode()).ShouldBe(look);
        SurvivorLook old = SurvivorLook.Decode("3,4,5,6,7,1,0,6,0,0,1,2,3");
        old.Encode().ShouldBe("3,4,5,6,7,1,0,6,0,0,1,2,3");
        (old.Top + old.Legs + old.Shoes + old.ShoeColor + old.Eyewear + old.Neck).ShouldBe(0);
        for (int seed = 0; seed < 100; seed++)
        {
            SurvivorLook random = SurvivorLook.Random(new SeededRandom(seed));
            (random.Top + random.Legs + random.Shoes + random.ShoeColor + random.Eyewear + random.Neck).ShouldBe(0);
            random.HairStyle.ShouldBeLessThan(24);
        }
    }

    [Test]
    public void EveryWardrobeChoiceShowsOnTheFigure()
    {
        SurvivorLook plain = new() { Shirt = 1, Pant = 4 };
        List<SurvivorLook> looks =
        [
            .. Enumerable.Range(1, SurvivorLook.TopNames.Length - 1).Select(i => plain with { Top = i }),
            .. Enumerable.Range(1, SurvivorLook.LegsNames.Length - 1).Select(i => plain with { Legs = i }),
            .. Enumerable.Range(1, SurvivorLook.ShoeNames.Length - 1).Select(i => plain with { Shoes = i }),
            .. Enumerable.Range(1, SurvivorLook.EyewearNames.Length - 1).Select(i => plain with { Eyewear = i }),
            .. Enumerable.Range(1, SurvivorLook.NeckNames.Length - 1).Select(i => plain with { Neck = i }),
        ];
        looks.Add(plain);
        foreach (SurvivorLook look in looks)
        {
            ArtLibrary.PrepareSurvivor(look, WeaponStyle.None);
        }

        List<string> drawn = [.. looks.Select(l => Convert.ToBase64String(ArtLibrary.Survivor(l, WeaponStyle.None).Idle[0].GetImage().GetData()))];
        drawn.Distinct().Count().ShouldBe(looks.Count);
    }

    [Test]
    public void EveryHatCanBeChosenAndOldGlassesStayOn()
    {
        for (int i = 0; i < SurvivorLook.HatChoices.Length; i++)
        {
            SurvivorLook.HatIndex(new SurvivorLook().WithHat(i)).ShouldBe(i);
        }

        SurvivorLook glasses = new() { Accessory = SurvivorLook.GlassesAccessory };
        glasses.WithHat(1).Eyewear.ShouldBe(1);
        new AppearanceDraft(glasses).Current.Eyewear.ShouldBe(1);
    }

    [Test]
    public void BadTextAndOutOfRangeChoicesFallBackToValidLooks()
    {
        SurvivorLook.Decode("nonsense").ShouldBe(new SurvivorLook());
        SurvivorLook look = SurvivorLook.Decode("99,-3,40,100,-9,7");
        look.Shirt.ShouldBeInRange(0, SurvivorLook.Shirts.Length - 1);
        look.Pant.ShouldBeInRange(0, SurvivorLook.Pants.Length - 1);
        look.HairStyle.ShouldBeInRange(0, SurvivorLook.HairStyleNames.Length - 1);
        look.HairColor.ShouldBeInRange(0, SurvivorLook.HairColors.Length - 1);
        look.Skin.ShouldBeInRange(0, SurvivorLook.Skins.Length - 1);
        look.Headwear.ShouldBeInRange(0, SurvivorLook.HeadwearNames.Length - 1);
    }

    [Test]
    public void RandomLooksCoverBothBodies()
    {
        List<SurvivorLook> looks = Enumerable.Range(0, 40).Select(i => SurvivorLook.Random(new SeededRandom(i))).ToList();
        looks.Any(l => l.Female).ShouldBeTrue();
        looks.Any(l => !l.Female).ShouldBeTrue();
    }

    [Test]
    public void FemaleAndMaleBodiesAreDrawnDifferently()
    {
        FigureFrames male = ArtLibrary.Survivor(new SurvivorLook(), WeaponStyle.Bat);
        FigureFrames female = ArtLibrary.Survivor(new SurvivorLook { Female = true }, WeaponStyle.Bat);
        male.Idle.Length.ShouldBe(female.Idle.Length);
        male.Idle[0].GetImage().GetData().SequenceEqual(female.Idle[0].GetImage().GetData()).ShouldBeFalse();
        FigureSpec.For(FigureKind.Survivor, true).PelvisR.ShouldBeGreaterThan(FigureSpec.For(FigureKind.Survivor, true).ChestR);
        FigureSpec.For(FigureKind.Survivor, false).PelvisR.ShouldBeLessThan(FigureSpec.For(FigureKind.Survivor, false).ChestR);
    }

    [Test]
    public void EveryHairStyleAndHeadwearCanBeDrawnOnBothBodies()
    {
        // Every look is painted on the worker threads at once, then each is taken in turn.
        List<SurvivorLook> looks = [];
        foreach (bool female in new[] { false, true })
        {
            for (int style = 0; style < SurvivorLook.HairStyleNames.Length; style++)
            {
                for (int headwear = 0; headwear < SurvivorLook.HeadwearNames.Length; headwear++)
                {
                    looks.Add(new SurvivorLook { Female = female, HairStyle = style, Headwear = headwear });
                }
            }
        }

        foreach (SurvivorLook look in looks)
        {
            ArtLibrary.PrepareSurvivor(look, WeaponStyle.None);
        }

        foreach (SurvivorLook look in looks)
        {
            ArtLibrary.Survivor(look, WeaponStyle.None).Walk.Length.ShouldBeGreaterThan(0);
        }
    }

    [Test]
    public void SkinKeepsItsColorInsteadOfTurningGrey()
    {
        foreach (int skinIndex in new[] { 0, 3, 7 })
        {
            Color skin = SurvivorLook.Skins[skinIndex];
            FigureSheet sheet = FigureSheet.Build(FigureLook.Survivor(new Color(0.2f, 0.4f, 0.8f), new Color(0.2f, 0.2f, 0.25f), 0, new Color(0.2f, 0.1f, 0.05f), skin), FigureWeapon.None);
            Image image = sheet.Idle[0].GetImage();
            List<Color> pixels = [];
            for (int y = 0; y < image.GetHeight(); y++)
            {
                for (int x = 0; x < image.GetWidth(); x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    if (pixel.A > 0.5f && FigureBuffer.IsSkin(pixel, skin))
                    {
                        pixels.Add(pixel);
                    }
                }
            }

            pixels.Count.ShouldBeGreaterThan(10);
            float average = pixels.Average(p => p.S);
            average.ShouldBeGreaterThan(skin.S * 0.85f);
        }
    }
}
