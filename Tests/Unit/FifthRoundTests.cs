namespace Markwardt.ZombieSurvival;

public class FifthRoundTests(Node testScene) : TestClass(testScene)
{
    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    private static string Look(SurvivorLook look)
        => Hash(ArtLibrary.Survivor(look, WeaponStyle.None).Idle[0].GetImage());

    [Test]
    public void FacialHairAppendsToTheEncodingAndOldTextStillDecodes()
    {
        SurvivorLook.Decode("3,4,2,1,5,0,1").Beard.ShouldBe(0);
        SurvivorLook old = SurvivorLook.Decode("3,4,2,1,5,0,1,6,0,15,2");
        old.Pack.ShouldBe(2);
        old.Beard.ShouldBe(0);
        new SurvivorLook { Pack = 2 }.Encode().Split(',').Length.ShouldBe(11);
        new SurvivorLook { Shirt = 3 }.Encode().Split(',').Length.ShouldBe(7);
        SurvivorLook bearded = new SurvivorLook { Shirt = 3, HairStyle = 13, Beard = 5 };
        bearded.Encode().Split(',').Length.ShouldBe(12);
        SurvivorLook.Decode(bearded.Encode()).ShouldBe(bearded);
        SurvivorLook.Decode("1,1,99,1,1,0,0,0,0,0,9,40").Beard.ShouldBeInRange(0, SurvivorLook.BeardNames.Length - 1);
        SurvivorLook.HairStyleNames.Length.ShouldBeGreaterThanOrEqualTo(24);
    }

    [Test]
    public void RandomSurvivorsKeepTheirOldDrawsAndReachTheNewStylesFromTheExtrasStream()
    {
        List<SurvivorLook> looks = [];
        for (int i = 0; i < 400; i++)
        {
            SeededRandom first = new(i);
            bool female = first.Chance(0.5f);
            SurvivorLook look = SurvivorLook.Random(new SeededRandom(i));
            look.Female.ShouldBe(female);
            looks.Add(look);
        }

        looks.Count(l => l.HairStyle >= 8).ShouldBeGreaterThan(40);
        looks.Count(l => l.HairStyle < 8).ShouldBeGreaterThan(200);
        looks.Count(l => l.Beard > 0).ShouldBeGreaterThan(15);
        looks.Where(l => l.Female).All(l => l.Beard == 0).ShouldBeTrue();
        looks.Any(l => l.Accessory >= 16).ShouldBeTrue();
        looks.Any(l => l.Vest >= 35).ShouldBeTrue();
        looks.Any(l => l.Pack >= 3).ShouldBeTrue();
        looks.All(l => l.HairStyle < SurvivorLook.HairStyleNames.Length && l.Pack <= SurvivorLook.MaxPack && l.Vest <= SurvivorLook.MaxVest).ShouldBeTrue();
        foreach (SurvivorLook look in looks.Take(60))
        {
            SurvivorLook.Decode(look.Encode()).ShouldBe(look.Normalized());
        }
    }

    [Test]
    public void EveryNewHairStyleAndBeardIsDrawnOnBothBodies()
    {
        foreach (bool female in new[] { false, true })
        {
            ArtLibrary.PrepareSurvivor(new SurvivorLook { Female = female, HairStyle = 1 }, WeaponStyle.None);
            ArtLibrary.PrepareSurvivor(new SurvivorLook { Female = female }, WeaponStyle.None);
            for (int style = 8; style < SurvivorLook.HairStyleNames.Length; style++)
            {
                ArtLibrary.PrepareSurvivor(new SurvivorLook { Female = female, HairStyle = style }, WeaponStyle.None);
            }

            for (int beard = 1; beard < SurvivorLook.BeardNames.Length; beard++)
            {
                ArtLibrary.PrepareSurvivor(new SurvivorLook { Female = female, Beard = beard }, WeaponStyle.None);
            }

            string plain = Look(new SurvivorLook { Female = female, HairStyle = 1 });
            HashSet<string> seen = [];
            for (int style = 8; style < SurvivorLook.HairStyleNames.Length; style++)
            {
                string drawn = Look(new SurvivorLook { Female = female, HairStyle = style });
                drawn.ShouldNotBe(plain, style.ToString());
                seen.Add(drawn).ShouldBeTrue(style.ToString());
            }

            string bare = Look(new SurvivorLook { Female = female });
            for (int beard = 1; beard < SurvivorLook.BeardNames.Length; beard++)
            {
                Look(new SurvivorLook { Female = female, Beard = beard }).ShouldNotBe(bare, beard.ToString());
            }
        }

        FigureLook.MaxHairStyle.ShouldBe(SurvivorLook.HairStyleNames.Length - 1);
    }

    [Test]
    public void TheNewHatsGarmentsAndPacksShowOnTheFigure()
    {
        string plain = Look(new SurvivorLook());
        for (int accessory = 16; accessory <= SurvivorLook.MaxAccessory; accessory++)
        {
            Look(new SurvivorLook { Accessory = accessory }).ShouldNotBe(plain, $"hat {accessory}");
        }

        for (int vest = 35; vest <= SurvivorLook.MaxVest; vest++)
        {
            Look(new SurvivorLook { Vest = vest }).ShouldNotBe(plain, $"vest {vest}");
        }

        for (int pack = 3; pack <= SurvivorLook.MaxPack; pack++)
        {
            Look(new SurvivorLook { Pack = pack }).ShouldNotBe(plain, $"pack {pack}");
        }

        SurvivorLook.MaxPack.ShouldBe(5);
        SurvivorLook.Decode(new SurvivorLook { Pack = 5 }.Encode()).Pack.ShouldBe(5);
    }

    [Test]
    public void TradersPlacesAndSpecialistsAreDressedForTheirRoleAndStayTheSame()
    {
        TradeRules.LookOf(5, 3).ShouldBe(TradeRules.LookOf(5, 3));
        List<SurvivorLook> traders = Enumerable.Range(1, 12).Select(v => TradeRules.LookOf(5, v)).ToList();
        traders.All(l => l.Accessory == TradeRules.HatAccessory && l.Pack > 0 && l.Vest > 0).ShouldBeTrue();
        traders.Select(l => l.Vest).Distinct().Count().ShouldBeGreaterThan(1);
        List<SurvivorLook> places = [.. SpecialCatalog.All.Select(l => l.Character.Look)];
        places.Count(l => l.Pack > 0).ShouldBeGreaterThanOrEqualTo(8);
        places.Count(l => l.Beard > 0).ShouldBeGreaterThanOrEqualTo(5);
        places.Count(l => l.Accessory > 0).ShouldBeGreaterThanOrEqualTo(14);
        places.Select(l => (l.Accessory, l.Vest, l.Pack, l.Headwear)).Distinct().Count().ShouldBeGreaterThanOrEqualTo(16);
        foreach (SurvivorLook look in places)
        {
            SurvivorLook.Decode(look.Encode()).ShouldBe(look.Normalized());
        }

        Enum.GetValues<Specialist>().Select(k => SpecialistCatalog.Look(k, SeededRandom.From(5, (int)k)).Vest).Distinct().Count().ShouldBe(4);
    }

    [Test]
    public void FacadesGetFireEscapesAwningsAndPassagesWithoutLosingTheirGroundLine()
    {
        int escapes = 0;
        int canopies = 0;
        int shopAwnings = 0;
        int upperAwnings = 0;
        int passages = 0;
        BuildingKind[] kinds = [BuildingKind.Office, BuildingKind.Hotel, BuildingKind.School, BuildingKind.Library, BuildingKind.Warehouse, BuildingKind.Bar, BuildingKind.Hardware, BuildingKind.Brownstone, BuildingKind.Theater, BuildingKind.House, BuildingKind.Bakery];
        foreach (BuildingKind kind in kinds)
        {
            for (int seed = 1; seed <= 24; seed++)
            {
                FacadeSpec spec = new() { Kind = kind, Seed = seed * 131, Width = FacadePainter.WidthRange(kind).Y, Ruin = seed % 3, District = seed % 2 == 0 ? District.OldTown : District.Industrial };
                FacadeContext f = FacadePainter.Render(spec);
                escapes += f.Features.Count(x => x.StartsWith("escape"));
                canopies += f.Features.Count(x => x.StartsWith("canopy"));
                shopAwnings += f.Features.Count(x => x.StartsWith("shop"));
                upperAwnings += f.Features.Count(x => x.StartsWith("upper"));
                passages += f.Features.Count(x => x.StartsWith("passage"));
                f.H.ShouldBeLessThanOrEqualTo(FacadePainter.MaxHeight);
                bool grounded = false;
                for (int x = 0; x < f.W && !grounded; x++)
                {
                    grounded = f.C.Solid(x, f.H - 1) || f.C.Solid(x, f.H - 2);
                }

                grounded.ShouldBeTrue($"{kind} {seed}");
                if (f.Features.Any(x => x.StartsWith("escape")) && f.DoorX > 0)
                {
                    f.Used.Count(u => u.HasPoint(new Vector2I(f.DoorX, f.H - 12)) && u.Size.Y > 100).ShouldBe(0, $"{kind} {seed} escape over the door");
                }
            }
        }

        escapes.ShouldBeGreaterThan(20);
        canopies.ShouldBeGreaterThan(0);
        shopAwnings.ShouldBeGreaterThan(0);
        upperAwnings.ShouldBeGreaterThan(5);
        passages.ShouldBeGreaterThan(0);
        FacadeSpec again = new() { Kind = BuildingKind.Hotel, Seed = 262, Width = 300, Ruin = 1, District = District.OldTown };
        Hash(FacadePainter.Render(again).C.ToImage()).ShouldBe(Hash(FacadePainter.Render(again).C.ToImage()));
    }

    [Test]
    public void EveryDistrictHasAHorizonCloudsSmokeAndBirdsPlan()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            float[] weights = SkyDetail.CloudWeights(district);
            weights.Length.ShouldBe(Enum.GetValues<SkyDetail.CloudForm>().Length);
            weights.Sum().ShouldBeGreaterThan(0f);
            SkyDetail.HorizonTop(district).ShouldBeInRange(20, 80);
            SkyDetail.BirdFlocks(district).ShouldBeGreaterThan(0);
        }

        Enum.GetValues<District>().Select(SkyDetail.HorizonOf).Distinct().Count().ShouldBe(Enum.GetValues<SkyDetail.Horizon>().Length);
        SkyDetail.SmokeColumns(District.Medical).ShouldBe(0);
        SkyDetail.SmokeColumns(District.Industrial).ShouldBeGreaterThan(SkyDetail.SmokeColumns(District.Downtown));
        SkyDetail.BirdFlocks(District.Waterfront).ShouldBeGreaterThan(SkyDetail.BirdFlocks(District.Industrial));
        SkyDetail.BirdLight(SkyPhase.Day).ShouldBe(1f);
        SkyDetail.BirdLight(SkyPhase.Night).ShouldBe(0f);
    }

    [Test]
    public void DistrictSkiesPaintTilingHorizonsSmokeAndOwnClouds()
    {
        HashSet<string> clouds = [];
        foreach (District district in Enum.GetValues<District>())
        {
            Image[] layers = GroundSky.DistrictSky(1, SkyPhase.Day, district);
            layers.Length.ShouldBe(5);
            layers.All(i => i.GetWidth() == 640 && i.GetHeight() == 200).ShouldBeTrue();
            Image horizon = layers[3];
            int translucent = 0;
            int opaque = 0;
            for (int y = 0; y < 200; y++)
            {
                for (int x = 0; x < 640; x++)
                {
                    float a = horizon.GetPixel(x, y).A;
                    opaque += a > 0.99f ? 1 : 0;
                    translucent += a is > 0.02f and < 0.9f ? 1 : 0;
                }
            }

            opaque.ShouldBeGreaterThan(2000, district.ToString());
            (translucent > 50).ShouldBe(SkyDetail.SmokeColumns(district) > 0 || district == District.Waterfront, district.ToString());
            clouds.Add(Hash(layers[4])).ShouldBeTrue(district.ToString());
            if (district is District.Suburbs or District.Military or District.OldTown)
            {
                int Top(int x)
                {
                    for (int y = 0; y < 200; y++)
                    {
                        if (horizon.GetPixel(x, y).A > 0.99f)
                        {
                            return y;
                        }
                    }

                    return 200;
                }

                Math.Abs(Top(0) - Top(639)).ShouldBeLessThanOrEqualTo(12, $"{district} seam");
            }
        }

        SkyLayers[] skies = ArtLibrary.Skies(District.Waterfront);
        skies.Length.ShouldBe(4);
        skies.All(s => s.Horizon != null && s.Skyline.Length == 3).ShouldBeTrue();
        ArtLibrary.Skies(District.Downtown)[(int)SkyPhase.Day].Horizon.ShouldNotBeNull();
    }

    [Test]
    public void SkyBirdsFlyByDayAndFadeAtNightAndInStorms()
    {
        SkyBirds birds = new(District.Waterfront);
        birds.Apply(1f, 1f);
        birds.Visible.ShouldBeTrue();
        birds.Modulate.A.ShouldBe(1f, 0.01f);
        birds.Apply(0f, 1f);
        birds.Visible.ShouldBeFalse();
        birds.Apply(1f, 0f);
        birds.Visible.ShouldBeFalse();
        birds.Free();
        Enumerable.Range(0, SkyBirdArt.Poses).Select(p => Hash(SkyBirdArt.ImageOf(p))).Distinct().Count().ShouldBe(SkyBirdArt.Poses);
        SkyBirdArt.ImageOf(1).GetWidth().ShouldBeLessThan(AmbientArt.ImageOf(AmbientArt.Crow(2)).GetWidth());
    }
}
