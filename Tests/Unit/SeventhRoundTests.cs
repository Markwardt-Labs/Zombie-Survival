namespace Markwardt.ZombieSurvival;

/// <summary>The sixth round of art and world variety (named seventh in code): new street and interior props, set pieces, room layouts, facade styles and ambient loops exist, differ, repeat for a seed and keep streets and rooms passable.</summary>
public class SeventhRoundTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly FacadeStyle[] newStyles = [FacadeStyle.Patisserie, FacadeStyle.PawnShop, FacadeStyle.LaundryFront, FacadeStyle.TattooParlor, FacadeStyle.BankBranch, FacadeStyle.PostOffice, FacadeStyle.FireStation, FacadeStyle.SchoolGym];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EverySeventhStreetPropExistsWithAPainterAndIsPaintedToItsSizeAndRepeats()
    {
        StreetPropCatalog.SeventhIds.Count.ShouldBe(30);
        HashSet<string> hashes = [];
        foreach (string id in StreetPropCatalog.SeventhIds)
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            PixelCanvas canvas = StreetArt.Prop(id, 1);
            canvas.Width.ShouldBe(def!.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
            StreetArt.Prop(id, 1).Image.GetData().ShouldBe(canvas.Image.GetData(), id);
        }

        foreach (string id in new[] { "limo_wreck", "coffee_cart", "clothesline_yard", "boiler_tank", "barbed_coil", "parking_gate" })
        {
            HashSet<string> looks = [];
            for (int seed = 0; seed < StreetArt.Variants(id); seed++)
            {
                looks.Add(Hash(ArtLibrary.StreetProp(id, seed).GetImage()));
            }

            looks.Count.ShouldBeGreaterThanOrEqualTo(2, id);
        }
    }

    [Test]
    public void SeventhSetPiecesGiveEveryDistrictAtLeastNineTableauxAndTheCitiesPlaceTheNewProps()
    {
        StreetSetPieces.SeventhNames().Distinct().Count().ShouldBeGreaterThanOrEqualTo(10);
        foreach (District district in Enum.GetValues<District>())
        {
            StreetSetPieces.AllPiecesOf(district).Count.ShouldBeGreaterThanOrEqualTo(9, district.ToString());
        }

        foreach (string id in StreetSetPieces.SeventhPieceProps())
        {
            StreetPropCatalog.TryGet(id, out _).ShouldBeTrue(id);
        }

        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo street in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp prop in street.StreetProps.Where(p => StreetPropCatalog.SeventhIds.Contains(p.Id)))
                {
                    used.Add(prop.Id);
                    StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                    StreetPlacements.Allows(def.Placement, prop.Position.Y).ShouldBeTrue($"seed {seed} {prop.Id} y {prop.Position.Y}");
                    if (def.Blocks)
                    {
                        Rect2 rect = Colliders.Of(def, prop.Position);
                        (rect.End.Y <= CityMap.LaneY - 8f || rect.Position.Y >= CityMap.LaneY + 10f).ShouldBeTrue($"seed {seed} street {street.Id} {prop.Id} blocks the walking lane");
                    }
                }
            }
        }

        used.Count.ShouldBeGreaterThanOrEqualTo(14, string.Join(",", used));
    }

    [Test]
    public void EverySeventhInteriorPropIsInTheCatalogWithAPainterAndNoContainer()
    {
        PropCatalog.SeventhIds.Count.ShouldBe(30);
        HashSet<string> hashes = [];
        foreach (string id in PropCatalog.SeventhIds)
        {
            PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            def!.Container.ShouldBe(ContainerKind.None, id);
            PixelCanvas canvas = InteriorArt.Prop(id, 3);
            canvas.Width.ShouldBe(def.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
            PropCatalog.IsDistrict(id).ShouldBeFalse(id);
        }
    }

    [Test]
    public void SeventhLayoutsUseRealPropsInTheRightSlotAndAddVariantsToTheThinKinds()
    {
        List<string> wrong = [];
        foreach ((string id, char slot) in InteriorGenerator.SeventhLayoutTokens())
        {
            if (!PropCatalog.TryGet(id, out PropDef? def))
            {
                wrong.Add($"{id} missing");
                continue;
            }

            bool ok = slot switch
            {
                'b' => def.Placement == PropPlacement.Back,
                'w' => def.Placement == PropPlacement.Wall,
                _ => def.Placement is PropPlacement.Floor or PropPlacement.Flat or PropPlacement.Back,
            };
            if (!ok)
            {
                wrong.Add($"{id} is {def.Placement} in slot {slot}");
            }
        }

        wrong.Distinct().ShouldBeEmpty(string.Join(", ", wrong.Distinct()));
        InteriorGenerator.SeventhRecipeKeys().Sum(k => k.Count).ShouldBeGreaterThanOrEqualTo(16);
        BuildingType[] ordinary = [.. Enum.GetValues<BuildingType>().Where(t => t < BuildingType.Manor)];
        int grown = ordinary.Count(t => InteriorGenerator.LayoutVariantsAll(t) > InteriorGenerator.LayoutVariants(t, true));
        grown.ShouldBeGreaterThanOrEqualTo(8);
    }

    [Test]
    public void TheSharedCitiesUseTheNewInteriorPropsAndKeepRoomsConsistent()
    {
        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                foreach (int id in building.Rooms)
                {
                    foreach (PlacedProp prop in map.Zones[id].Props.Where(p => PropCatalog.SeventhIds.Contains(p.Def.Id)))
                    {
                        used.Add(prop.Def.Id);
                        map.Zones[id].Sections.Any(s => prop.Def.Rooms.Contains(s.Type)).ShouldBeTrue($"{prop.Def.Id} in a room it does not belong to");
                    }
                }
            }
        }

        used.Count.ShouldBeGreaterThanOrEqualTo(10, string.Join(",", used));
    }

    [Test]
    public void TheEightNewFacadeStylesPaintInsideTheBuildingLineWithDoorsNamesAndRooms()
    {
        foreach (FacadeStyle style in newStyles)
        {
            FacadeStyles.All.ShouldContain(style);
            FacadeStyles.Programs(style).ShouldNotBeNull(style.ToString());
            BuildingKind kind = FacadeStyles.KindOf(style);
            Vector2I range = FacadePainter.WidthRange(kind);
            HashSet<string> looks = [];
            int found = 0;
            for (int seed = 1; seed < 900 && found < 4; seed++)
            {
                District district = (District)(seed % 8);
                if (FacadeStyles.Of(kind, seed, district) != style)
                {
                    continue;
                }

                FacadeSpec spec = new() { Kind = kind, Seed = seed, Width = found % 2 == 0 ? range.X : range.Y, Ruin = found % 3, District = district };
                FacadeResult result = FacadePainter.Paint(spec);
                result.Size.Y.ShouldBeLessThanOrEqualTo(FacadePainter.MaxHeight, style.ToString());
                result.DoorWidth.ShouldBeGreaterThan(0, style.ToString());
                result.DoorOpening.Size.X.ShouldBeGreaterThan(4, style.ToString());
                (result.DoorOpening.End.X <= result.Size.X && result.DoorOpening.End.Y <= result.Size.Y).ShouldBeTrue(style.ToString());
                result.Name.ShouldNotBeNullOrWhiteSpace();
                Hash(FacadePainter.Paint(spec).Texture.GetImage()).ShouldBe(Hash(result.Texture.GetImage()), style.ToString());
                looks.Add(Hash(result.Texture.GetImage()));
                found++;
            }

            found.ShouldBeGreaterThanOrEqualTo(2, style.ToString());
            looks.Count.ShouldBe(found, style.ToString());
        }
    }

    [Test]
    public void TheNewStylesAppearInTheSharedCitiesAndTheirRoomsFollowTheStyleProgram()
    {
        HashSet<FacadeStyle> seen = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                FacadeStyle style = FacadeStyles.Of(building.Type, building.Seed, building.District);
                if (!newStyles.Contains(style))
                {
                    continue;
                }

                seen.Add(style);
                HashSet<RoomType> allowed = [.. FacadeStyles.Programs(style)!.SelectMany(p => p)];
                foreach (int id in building.Rooms.Where(r => map.Zones[r].Level == 0))
                {
                    foreach (RoomSection section in map.Zones[id].Sections)
                    {
                        allowed.ShouldContain(section.Type, $"{style} building {building.Id}");
                    }
                }
            }
        }

        seen.Count.ShouldBeGreaterThanOrEqualTo(6, string.Join(",", seen));
    }

    [Test]
    public void TheNewAmbientLoopsArePlannedAfterTheOldOnesBoundedSteadyAndDistinct()
    {
        HashSet<AmbientLoopKind> kinds = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind is ZoneKind.Street or ZoneKind.Tunnel))
            {
                IReadOnlyList<AmbientLoop> loops = AmbientLoops.Plan(city, zone);
                loops.Count.ShouldBeLessThanOrEqualTo(AmbientLoops.MaxPerZone);
                loops.Select(l => $"{l.Kind}{l.Position}{l.Seed}").ShouldBe(AmbientLoops.Plan(city, zone).Select(l => $"{l.Kind}{l.Position}{l.Seed}"));
                int firstNew = loops.ToList().FindIndex(l => l.Kind >= AmbientLoopKind.NeonFlicker);
                if (firstNew >= 0)
                {
                    loops.Skip(firstNew).All(l => l.Kind >= AmbientLoopKind.NeonFlicker).ShouldBeTrue("old loops stay in front");
                }

                foreach (AmbientLoop loop in loops.Where(l => l.Kind >= AmbientLoopKind.NeonFlicker))
                {
                    kinds.Add(loop.Kind);
                    loop.Position.X.ShouldBeInRange(-60f, zone.Width + 60f);
                    loop.Variant.ShouldBeLessThan(AmbientLoops.Variants(loop.Kind));
                }
            }
        }

        kinds.Count.ShouldBeGreaterThanOrEqualTo(6, string.Join(",", kinds));
        Enum.GetValues<AmbientLoopKind>().Count(k => k >= AmbientLoopKind.NeonFlicker && k <= AmbientLoopKind.TrafficCycle).ShouldBe(10);
        (1f / AmbientLoops.Pace(AmbientLoopKind.TrafficCycle)).ShouldBeLessThanOrEqualTo(1f);
        foreach (AmbientLoopKind kind in Enum.GetValues<AmbientLoopKind>().Where(k => k >= AmbientLoopKind.NeonFlicker))
        {
            HashSet<string> frames = [];
            for (int variant = 0; variant < AmbientLoops.Variants(kind); variant++)
            {
                for (int frame = 0; frame < AmbientLoops.Frames(kind); frame++)
                {
                    frames.Add(Hash(AmbientArt.ImageOf(AmbientArt.Loop(kind, frame, variant))));
                }
            }

            frames.Count.ShouldBe(AmbientLoops.Frames(kind) * AmbientLoops.Variants(kind), kind.ToString());
        }

        int changes = 0;
        int last = AmbientLoops.Frame(AmbientLoopKind.NeonFlicker, 0f, 3);
        for (float t = 0f; t < 20f; t += 0.02f)
        {
            int now = AmbientLoops.Frame(AmbientLoopKind.NeonFlicker, t, 3);
            if (now != last)
            {
                changes++;
                last = now;
            }
        }

        (changes / 20f).ShouldBeLessThan(2f);
        AmbientLoops.GlowStrength(AmbientLoopKind.NeonFlicker, 1f).ShouldBeGreaterThan(AmbientLoops.GlowStrength(AmbientLoopKind.NeonFlicker, 0f));
    }

    [Test]
    public void TheNewZombieOutfitsBuildsAndRipsAreDeterministicAndKeepEarlierRolls()
    {
        ZombieOutfits.Count.ShouldBe(32);
        HashSet<int> builds = [];
        HashSet<int> torn = [];
        for (int variant = 0; variant < 200; variant++)
        {
            builds.Add(ZombieOutfits.BuildOf(variant, ZombieKind.Walker));
            torn.Add(ZombieOutfits.TornOf(variant, ZombieKind.Walker));
            ZombieOutfits.BuildOf(variant, ZombieKind.Soldier).ShouldBe(0);
            ZombieOutfits.BuildOf(variant, ZombieKind.Walker).ShouldBe(ZombieOutfits.BuildOf(variant, ZombieKind.Walker));
        }

        builds.Count.ShouldBe(6);
        torn.Count.ShouldBe(3);
        HashSet<int> seen = [];
        foreach (District district in Enum.GetValues<District>())
        {
            for (float roll = 0f; roll < 1f; roll += 0.005f)
            {
                int outfit = ZombieOutfits.Roll(district, ZombieKind.Walker, roll);
                outfit.ShouldBeInRange(0, ZombieOutfits.Total - 1);
                seen.Add(outfit);
            }
        }

        seen.Count(o => o >= 15).ShouldBeGreaterThanOrEqualTo(6);
        HashSet<string> sheets = [];
        for (int outfit = 15; outfit < ZombieOutfits.Count; outfit++)
        {
            sheets.Add(Hash(ArtLibrary.Zombie(ZombieKind.Walker, ZombieOutfits.Variant(outfit, 1)).Idle[0].GetImage()));
        }

        sheets.Count.ShouldBe(ZombieOutfits.Count - 15);
    }

    [Test]
    public void NightSkiesShowSeveralMoonPhasesAndTheSameSeedGivesTheSameSky()
    {
        HashSet<int> phases = [];
        HashSet<string> moons = [];
        for (int seed = 0; seed < 40; seed++)
        {
            phases.Add(GroundSky.MoonPhase(seed * 37));
            GroundSky.MoonPhase(seed * 37).ShouldBe(GroundSky.MoonPhase(seed * 37));
        }

        phases.Count.ShouldBeGreaterThanOrEqualTo(5);
        foreach (int seed in new[] { 0, 37, 74, 111, 148, 185 })
        {
            moons.Add(Hash(GroundSky.Layers(seed, SkyPhase.Night).Backdrop.GetRegion(new Rect2I(470, 4, 76, 76))));
        }

        moons.Count.ShouldBeGreaterThanOrEqualTo(3);
        Hash(GroundSky.Layers(37, SkyPhase.Night).Backdrop).ShouldBe(Hash(GroundSky.Layers(37, SkyPhase.Night).Backdrop));
    }

    [Test]
    public void FacadesGainRoofClutterIvyTagsAndFuseBoxesDeterministically()
    {
        HashSet<string> seen = [];
        foreach (BuildingKind kind in new[] { BuildingKind.Office, BuildingKind.Apartments, BuildingKind.Warehouse, BuildingKind.Hotel })
        {
            for (int seed = 0; seed < 12; seed++)
            {
                FacadeSpec spec = new() { Kind = kind, Seed = seed, District = District.Downtown };
                Image a = FacadePainter.Paint(spec).Texture.GetImage();
                Hash(a).ShouldBe(Hash(FacadePainter.Paint(spec).Texture.GetImage()));
                a.GetHeight().ShouldBeLessThanOrEqualTo(FacadePainter.MaxHeight);
                seen.Add(Hash(a));
            }
        }

        seen.Count.ShouldBe(48);
    }

    [Test]
    public void TheCityIsTheSameWhenGeneratedTwiceWithTheSixthRoundContent()
    {
        Task<CityMap> first = Task.Run(() => CityMap.Generate(15));
        CityMap b = CityMap.Generate(15);
        CityMap a = first.GetAwaiter().GetResult();
        string Signature(CityMap map)
            => string.Join(";", map.Zones.Where(z => z.Kind is ZoneKind.Street or ZoneKind.Tunnel).SelectMany(z => z.StreetProps.Select(p => $"{z.Id}{p.Id}{p.Position}{p.Seed}{p.Flip}").Concat(z.SetPieces)).Concat(map.Buildings.SelectMany(x => x.Rooms.SelectMany(r => map.Zones[r].Props.Select(p => $"{r}{p.Def.Id}{p.X}{p.FootY}{p.Seed}")))));
        Signature(a).ShouldBe(Signature(b));
    }
}
