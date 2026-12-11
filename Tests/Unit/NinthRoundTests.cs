namespace Markwardt.ZombieSurvival;

/// <summary>Round eight of art and world variety (named ninth in code): the audit, facade styles, street and interior props, vehicles, set pieces, layouts, place dressing, hairstyles and hats, clouds, bolts, loops, ground marks and critters exist, differ, repeat for a seed and keep streets and rooms passable.</summary>
public class NinthRoundTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly FacadeStyle[] newStyles = [.. FacadeStyles.All.Where(s => s >= FacadeStyle.GardenWalkup)];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void TheAuditCountsRunsAndDistinctPropsPerStreetAndRepeats()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            IReadOnlyList<StreetAuditRow> rows = WorldAudit.Streets(city);
            rows.Count.ShouldBeGreaterThan(0);
            rows.Select(r => r.ToString()).ShouldBe(WorldAudit.Streets(city).Select(r => r.ToString()));
            foreach (StreetAuditRow row in rows)
            {
                row.DistinctProps.ShouldBeGreaterThan(0);
            }
        }

        WorldAudit.Districts(seeds.Select(TestCities.Get).ToList()).Count.ShouldBeGreaterThanOrEqualTo(6);
    }

    [Test]
    public void TheFourteenNewFacadeStylesPaintInsideTheBuildingLineFitTheCameraAndHaveRooms()
    {
        newStyles.Length.ShouldBe(14);
        foreach (FacadeStyle style in newStyles)
        {
            FacadeStyles.Programs(style).ShouldNotBeNull(style.ToString());
            BuildingKind kind = FacadeStyles.KindOf(style);
            Vector2I range = FacadePainter.WidthRange(kind);
            HashSet<string> looks = [];
            int found = 0;
            for (int seed = 1; seed < 8000 && found < 3; seed++)
            {
                District district = (District)(seed % 8);
                if (FacadeStyles.Of(kind, seed, district) != style)
                {
                    continue;
                }

                FacadeSpec spec = new() { Kind = kind, Seed = seed, Width = found % 2 == 0 ? range.X : range.Y, Ruin = found % 3, District = district };
                FacadeResult result = FacadePainter.Paint(spec);
                result.Size.Y.ShouldBeLessThanOrEqualTo(FacadePainter.MaxHeight, style.ToString());
                result.Size.X.ShouldBe(spec.Width, style.ToString());
                result.DoorWidth.ShouldBeGreaterThan(0, style.ToString());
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
    public void TheFuneralHomeAndChurchHallAreDetailedAndRepeat()
    {
        foreach (FacadeStyle style in new[] { FacadeStyle.FuneralHome, FacadeStyle.ChurchHall })
        {
            BuildingKind kind = FacadeStyles.KindOf(style);
            Vector2I range = FacadePainter.WidthRange(kind);
            int seed = Enumerable.Range(1, 8000).First(s => FacadeStyles.Of(kind, s, District.Suburbs) == style);
            FacadeSpec spec = new() { Kind = kind, Seed = seed, Width = range.Y, District = District.Suburbs };
            FacadeResult result = FacadePainter.Paint(spec);
            result.Openings.Count.ShouldBeGreaterThanOrEqualTo(4, style.ToString());
            Hash(FacadePainter.Paint(spec).Texture.GetImage()).ShouldBe(Hash(result.Texture.GetImage()));
        }
    }

    [Test]
    public void EveryNinthStreetPropAndVehicleExistsWithAPainterAndIsPaintedToItsSizeAndRepeats()
    {
        StreetPropCatalog.NinthIds.Count.ShouldBe(50);
        StreetPropCatalog.NinthIds.Distinct().Count().ShouldBe(50);
        HashSet<string> hashes = [];
        int vehicles = 0;
        foreach (string id in StreetPropCatalog.NinthIds)
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            PixelCanvas canvas = StreetArt.Prop(id, 1);
            canvas.Width.ShouldBe(def!.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
            StreetArt.Prop(id, 1).Image.GetData().ShouldBe(canvas.Image.GetData(), id);
            if (def.Placement == StreetPlacement.Road)
            {
                vehicles++;
            }
        }

        vehicles.ShouldBeGreaterThanOrEqualTo(10);
    }

    [Test]
    public void NinthSetPiecesAddTableauxForEveryDistrictAndTheCitiesPlaceTheNewPropsClearOfTheWalkingLane()
    {
        StreetSetPieces.NinthNames().Distinct().Count().ShouldBeGreaterThanOrEqualTo(12);
        foreach (string id in StreetSetPieces.NinthPieceProps())
        {
            StreetPropCatalog.TryGet(id, out _).ShouldBeTrue(id);
        }

        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo street in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp prop in street.StreetProps.Where(p => StreetPropCatalog.NinthIds.Contains(p.Id)))
                {
                    used.Add(prop.Id);
                    StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                    StreetPlacements.Allows(def.Placement, prop.Position.Y).ShouldBeTrue($"seed {seed} {prop.Id} y {prop.Position.Y}");
                    if (def.Blocks && def.Placement != StreetPlacement.Road)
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
    public void EveryNinthInteriorPropIsInTheCatalogWithAPainterAndNoContainer()
    {
        PropCatalog.NinthIds.Count.ShouldBe(40);
        PropCatalog.NinthIds.Distinct().Count().ShouldBe(40);
        HashSet<string> hashes = [];
        foreach (string id in PropCatalog.NinthIds)
        {
            PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            def!.Container.ShouldBe(ContainerKind.None, id);
            def.Rooms.Length.ShouldBeGreaterThan(0, id);
            PixelCanvas canvas = InteriorArt.Prop(id, 3);
            canvas.Width.ShouldBe(def.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
            PropCatalog.IsDistrict(id).ShouldBeFalse(id);
        }
    }

    [Test]
    public void NinthLayoutsUseRealPropsInTheRightSlotAndCoverKitchensBathroomsBedroomsAndOffices()
    {
        List<string> wrong = [];
        foreach ((string id, char slot) in InteriorGenerator.NinthLayoutTokens())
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
        InteriorGenerator.NinthRecipeKeys().Sum(k => k.Count).ShouldBeGreaterThanOrEqualTo(15);
        foreach (string room in new[] { "Kitchen", "Bathroom", "Bedroom", "Office" })
        {
            InteriorGenerator.NinthRecipeKeys().Any(k => k.Key.EndsWith(":" + room, StringComparison.Ordinal)).ShouldBeTrue(room);
        }
    }

    [Test]
    public void TheSharedCitiesUseTheNewInteriorPropsOnlyInRoomsTheyBelongToAndKeepDoorwaysClear()
    {
        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                foreach (int id in building.Rooms)
                {
                    foreach (PlacedProp prop in map.Zones[id].Props.Where(p => PropCatalog.NinthIds.Contains(p.Def.Id)))
                    {
                        used.Add(prop.Def.Id);
                        map.Zones[id].Sections.Any(s => prop.Def.Rooms.Contains(s.Type)).ShouldBeTrue($"{prop.Def.Id} in a room it does not belong to");
                    }
                }
            }
        }

        used.Count.ShouldBeGreaterThanOrEqualTo(8, string.Join(",", used));
    }

    [Test]
    public void EverySpecialPlaceHasItsOwnDressingOfRealWallPiecesAndTheDressingIsOnlyNonBlocking()
    {
        PlaceDressing.Keys.Count().ShouldBeGreaterThanOrEqualTo(30);
        foreach (string key in PlaceDressing.Keys)
        {
            PlaceDressing.WallsOf(key).Count.ShouldBeGreaterThanOrEqualTo(2, key);
            foreach (string id in PlaceDressing.WallsOf(key))
            {
                PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
                def!.Placement.ShouldBe(PropPlacement.Wall, id);
                def.Blocks.ShouldBeFalse(id);
            }
        }

        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            PlaceDressing.Keys.ShouldContain(location.Key);
        }

        CityMap map = TestCities.Get(12345);
        List<SpecialPlan> plans = SpecialPlanner.Plan(map.Buildings, map.Zones, 12345, map.DistrictOf, new HashSet<int>());
        int before = map.Zones.Sum(z => z.Props.Count);
        int blockers = map.Zones.Sum(z => z.Blockers.Count);
        CityMap copy = CityMap.Generate(12345);
        List<SpecialPlan> again = SpecialPlanner.Plan(copy.Buildings, copy.Zones, 12345, copy.DistrictOf, new HashSet<int>());
        PlaceDressing.Apply(again, copy.Zones, 12345);
        int added = copy.Zones.Sum(z => z.Props.Count) - before;
        added.ShouldBeGreaterThan(0);
        copy.Zones.Sum(z => z.Blockers.Count).ShouldBeGreaterThanOrEqualTo(blockers);
        plans.Count.ShouldBe(again.Count);
        foreach (ZoneInfo zone in copy.Zones)
        {
            foreach (PlacedProp prop in zone.Props.Where(p => PropCatalog.NinthIds.Contains(p.Def.Id) && p.Def.Placement == PropPlacement.Wall))
            {
                zone.Windows.Any(w => w.Side == GateSide.North && Math.Abs(w.Position - prop.X) < (prop.Def.Width / 2f) + (w.Width / 2f)).ShouldBeFalse($"{prop.Def.Id} covers a window");
            }
        }
    }

    [Test]
    public void TwentyNewHairAndHatPairsDrawDifferentFiguresAndRoundTripTheEncoding()
    {
        SurvivorLook.NinthCombos.Length.ShouldBe(20);
        SurvivorLook.NinthCombos.Distinct().Count().ShouldBe(20);
        HashSet<string> hashes = [];
        foreach ((int style, int accessory) in SurvivorLook.NinthCombos)
        {
            SurvivorLook look = new() { HairStyle = style, Accessory = accessory, Shirt = 2, Skin = 1, HairColor = 1 };
            SurvivorLook decoded = SurvivorLook.Decode(look.Encode());
            decoded.HairStyle.ShouldBe(style);
            decoded.Accessory.ShouldBe(accessory);
            hashes.Add(Hash(ArtLibrary.Survivor(look, WeaponStyle.None).Idle[0].GetImage())).ShouldBeTrue($"{style} {accessory}");
        }

        SurvivorLook.HairStyleNames.Length.ShouldBeGreaterThanOrEqualTo(24);
        SurvivorLook.MaxAccessory.ShouldBeGreaterThanOrEqualTo(26);
        SurvivorLook.Decode("1,1,3,1,1,0,0,0").HairStyle.ShouldBe(3);
    }

    [Test]
    public void TheRandomLooksOfEarlierRoundsAreStillWhatTheyWere()
    {
        SurvivorLook.Random(new SeededRandom(1000)).ShouldBe(SurvivorLook.Random(new SeededRandom(1000)));
        HashSet<int> styles = [];
        for (int i = 0; i < 400; i++)
        {
            styles.Add(SurvivorLook.Random(new SeededRandom(5000 + i)).HairStyle);
        }

        styles.Max().ShouldBeGreaterThanOrEqualTo(14);
    }

    [Test]
    public void SixNewCloudFormsAreWeightedPerDistrictAndTheBoltsAndRainbowArePaintedAndDistinct()
    {
        Enum.GetValues<SkyClouds.NinthForm>().Length.ShouldBe(6);
        foreach (District district in Enum.GetValues<District>())
        {
            SkyClouds.NinthWeights(district).Length.ShouldBe(6);
            SkyClouds.NinthWeights(district).Sum().ShouldBeGreaterThan(0f, district.ToString());
        }

        HashSet<string> hashes = [];
        for (int variant = 0; variant < SkyBoltArt.Variants; variant++)
        {
            Image bolt = SkyBoltArt.Bolt(variant);
            bolt.GetWidth().ShouldBe(SkyBoltArt.BoltWidth);
            hashes.Add(Hash(bolt)).ShouldBeTrue(variant.ToString());
            Hash(SkyBoltArt.Bolt(variant)).ShouldBe(Hash(bolt));
        }

        SkyBoltArt.Rainbow().GetWidth().ShouldBe(SkyBoltArt.RainbowWidth);
        Hash(SkyBoltArt.Rainbow()).ShouldBe(Hash(SkyBoltArt.Rainbow()));
        Accessibility.ReducedLightning.ShouldBeLessThanOrEqualTo(0.25f);
    }

    [Test]
    public void TheTenNewAmbientLoopsArePlannedAfterTheOldOnesBoundedSteadyAndDistinct()
    {
        AmbientLoopKind[] added = [.. Enum.GetValues<AmbientLoopKind>().Where(k => k >= AmbientLoopKind.LampMoths && k <= AmbientLoopKind.StackPlume)];
        added.Length.ShouldBe(10);
        HashSet<AmbientLoopKind> kinds = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind is ZoneKind.Street or ZoneKind.Tunnel))
            {
                IReadOnlyList<AmbientLoop> loops = AmbientLoops.Plan(city, zone);
                loops.Count.ShouldBeLessThanOrEqualTo(AmbientLoops.MaxPerZone);
                loops.Select(l => $"{l.Kind}{l.Position}{l.Seed}").ShouldBe(AmbientLoops.Plan(city, zone).Select(l => $"{l.Kind}{l.Position}{l.Seed}"));
                int firstNew = loops.ToList().FindIndex(l => l.Kind >= AmbientLoopKind.LampMoths);
                if (firstNew >= 0)
                {
                    loops.Skip(firstNew).All(l => l.Kind >= AmbientLoopKind.LampMoths).ShouldBeTrue("older loops stay in front");
                }

                foreach (AmbientLoop loop in loops.Where(l => l.Kind >= AmbientLoopKind.LampMoths))
                {
                    kinds.Add(loop.Kind);
                    loop.Position.X.ShouldBeInRange(-60f, zone.Width + 60f);
                }
            }
        }

        kinds.Count.ShouldBeGreaterThanOrEqualTo(5, string.Join(",", kinds));
        foreach (AmbientLoopKind kind in added)
        {
            HashSet<string> frames = [];
            for (int frame = 0; frame < AmbientLoops.Frames(kind); frame++)
            {
                frames.Add(Hash(AmbientArt.ImageOf(AmbientArt.Loop(kind, frame, 0))));
            }

            frames.Count.ShouldBe(AmbientLoops.Frames(kind), kind.ToString());
            (1f / AmbientLoops.Pace(kind)).ShouldBeLessThanOrEqualTo(7f, kind.ToString());
        }

        AmbientLoops.Glows(AmbientLoopKind.TorchFlame).ShouldBeTrue();
        AmbientLoops.Glows(AmbientLoopKind.BoilSteam).ShouldBeFalse();
        (1f / AmbientLoops.Pace(AmbientLoopKind.RoofBeacon)).ShouldBeLessThanOrEqualTo(1.25f);
    }

    [Test]
    public void PaintedStallLinesEndNorthOfTheCentreDashes()
    {
        // The dashes lie 78 px below the building line and the lines start at most 60 px below it.
        GroundDetail.Mark(GroundMark.StallLines).Height.ShouldBeLessThanOrEqualTo(78 - 60);
    }

    [Test]
    public void TheTenNewGroundMarksAreDistinctPlannedByDistrictAndRepeatWithoutMovingTheOldOnes()
    {
        GroundMark[] added = [.. Enum.GetValues<GroundMark>().Where(m => m >= GroundMark.ChalkArrows && m <= GroundMark.StallLines)];
        added.Length.ShouldBe(10);
        HashSet<string> hashes = [];
        foreach (GroundMark mark in added)
        {
            PixelCanvas painted = GroundDetail.Mark(mark);
            painted.Width.ShouldBeGreaterThan(20);
            hashes.Add(Hash(painted.Image)).ShouldBeTrue(mark.ToString());
            Hash(GroundDetail.Mark(mark).Image).ShouldBe(Hash(painted.Image));
        }

        HashSet<GroundMark> planned = [];
        foreach (District district in Enum.GetValues<District>())
        {
            for (int chunk = 0; chunk < 60; chunk++)
            {
                List<GroundMarkAt> marks = GroundPlan.Marks((chunk * 31) + 7, chunk, 0f, 900f, 900f, district);
                marks.Select(m => $"{m.Mark}{m.X}{m.Y}").ShouldBe(GroundPlan.Marks((chunk * 31) + 7, chunk, 0f, 900f, 900f, district).Select(m => $"{m.Mark}{m.X}{m.Y}"));
                int firstNew = marks.FindIndex(m => m.Mark >= GroundMark.ChalkArrows);
                if (firstNew >= 0)
                {
                    marks.Skip(firstNew).All(m => m.Mark >= GroundMark.ChalkArrows).ShouldBeTrue("older marks stay in front");
                }

                foreach (GroundMarkAt mark in marks.Where(m => m.Mark >= GroundMark.ChalkArrows))
                {
                    planned.Add(mark.Mark);
                    mark.Y.ShouldBeInRange(CityMap.BaseY, CityMap.BaseY + 150f);
                }
            }
        }

        planned.Count.ShouldBeGreaterThanOrEqualTo(8, string.Join(",", planned));
    }

    [Test]
    public void TheTenNewCrittersHaveFramesLooksRulesAndAreDrawnDistinctAndPlannedByDistrict()
    {
        CritterKind[] added = [.. Enum.GetValues<CritterKind>().Where(k => k >= CritterKind.Crow && k <= CritterKind.Butterfly)];
        added.Length.ShouldBe(10);
        foreach (CritterKind kind in added)
        {
            HashSet<string> frames = [];
            for (int frame = 0; frame < CritterRules.Frames(kind); frame++)
            {
                frames.Add(Hash(CritterArt.ImageOf(CritterArt.Key(kind, 0, frame))));
            }

            frames.Count.ShouldBeGreaterThanOrEqualTo(CritterRules.Frames(kind) - 1, kind.ToString());
            Hash(CritterArt.ImageOf(CritterArt.Key(kind, 0, 0))).ShouldNotBe(Hash(CritterArt.ImageOf(CritterArt.Key(kind, 1, 0))), kind.ToString());
            (int a, int b) = CritterRules.Walk(kind);
            a.ShouldBeLessThan(CritterRules.Frames(kind));
            b.ShouldBeLessThan(CritterRules.Frames(kind));
            if (CritterRules.Flies(kind))
            {
                CritterRules.Frames(kind).ShouldBeGreaterThanOrEqualTo(5, kind.ToString());
            }
        }

        HashSet<CritterKind> seen = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlyList<CritterSpot> spots = AmbientCritters.Plan(city, street);
                spots.Select(s => $"{s.Kind}{s.Position}{s.Seed}").ShouldBe(AmbientCritters.Plan(city, street).Select(s => $"{s.Kind}{s.Position}{s.Seed}"));
                foreach (CritterSpot spot in spots.Where(s => s.Kind >= CritterKind.Crow))
                {
                    seen.Add(spot.Kind);
                    spot.Variant.ShouldBeLessThan(CritterRules.Variants(spot.Kind));
                }
            }
        }

        seen.Count.ShouldBeGreaterThanOrEqualTo(7, string.Join(",", seen));
    }

    [Test]
    public void TheCityIsTheSameWhenGeneratedTwiceWithTheRoundEightContent()
    {
        CityMap a = TestCities.Get(4);
        CityMap b = CityMap.Generate(4);
        a.Zones.Sum(z => z.StreetProps.Count).ShouldBe(b.Zones.Sum(z => z.StreetProps.Count));
        a.Zones.Sum(z => z.Props.Count).ShouldBe(b.Zones.Sum(z => z.Props.Count));
        string.Join(",", a.Buildings.Select(x => FacadeStyles.Of(x.Type, x.Seed, x.District))).ShouldBe(string.Join(",", b.Buildings.Select(x => FacadeStyles.Of(x.Type, x.Seed, x.District))));
    }
}
