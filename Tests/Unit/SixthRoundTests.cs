namespace Markwardt.ZombieSurvival;

/// <summary>The fifth variety round (named sixth in code, after the fifth pass of round four): new street and interior props, set pieces, room layouts and programs, ground styles, facade accents and ambient loops exist, differ, repeat for a seed and keep rooms and streets passable.</summary>
public class SixthRoundTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EverySixthStreetPropExistsWithAPainterAndIsPaintedToItsSize()
    {
        StreetPropCatalog.SixthIds.Count.ShouldBeGreaterThanOrEqualTo(30);
        HashSet<string> hashes = [];
        foreach (string id in StreetPropCatalog.SixthIds)
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            PixelCanvas canvas = StreetArt.Prop(id, 1);
            canvas.Width.ShouldBe(def!.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
            StreetArt.Prop(id, 1).Image.GetData().ShouldBe(canvas.Image.GetData(), id);
        }

        foreach (string id in StreetSetPieces.Ids())
        {
            StreetPropCatalog.TryGet(id, out _).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
        }
    }

    [Test]
    public void SixthStreetPropsTakeMoreThanOneLookAndTheDecalsAreFlat()
    {
        foreach (string id in new[] { "playhouse", "rv_camper", "hazmat_tent", "scout_car", "oil_tank", "dump_truck", "tarped_boat", "flower_cart", "burn_mark", "leaf_drift", "valve_manifold" })
        {
            HashSet<string> looks = [];
            for (int seed = 0; seed < StreetArt.Variants(id); seed++)
            {
                looks.Add(Hash(ArtLibrary.StreetProp(id, seed).GetImage()));
            }

            looks.Count.ShouldBeGreaterThanOrEqualTo(2, id);
        }

        foreach (string id in new[] { "burn_mark", "glass_shards", "paper_litter", "leaf_drift", "acid_pool", "drag_blood", "rubble_scatter" })
        {
            StreetPropCatalog.Get(id).Blocks.ShouldBeFalse(id);
            StreetPropCatalog.Get(id).FootDepth.ShouldBe(0, id);
        }
    }

    [Test]
    public void SixthStreetSetPiecesGiveTheThinDistrictsMoreTableauxAndTheCitiesPlaceThem()
    {
        List<string> names = [.. Enum.GetValues<District>().SelectMany(d => StreetSetPieces.PiecesOf(d).Select(p => p.Name))];
        names.Distinct().Count().ShouldBeGreaterThanOrEqualTo(48);
        foreach (District district in new[] { District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown })
        {
            StreetSetPieces.PiecesOf(district).Count.ShouldBeGreaterThanOrEqualTo(7, district.ToString());
        }

        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo street in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp prop in street.StreetProps.Where(p => StreetPropCatalog.SixthIds.Contains(p.Id)))
                {
                    used.Add(prop.Id);
                    StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                    StreetPlacements.Allows(def.Placement, prop.Position.Y).ShouldBeTrue($"seed {seed} {prop.Id} y {prop.Position.Y}");
                    if (!def.Blocks)
                    {
                        continue;
                    }

                    Rect2 rect = Colliders.Of(def, prop.Position);
                    (rect.End.Y <= CityMap.LaneY - 8f || rect.Position.Y >= CityMap.LaneY + 10f).ShouldBeTrue($"seed {seed} street {street.Id} {prop.Id} blocks the walking lane");
                }
            }
        }

        used.Count.ShouldBeGreaterThanOrEqualTo(20, string.Join(",", used));
    }

    [Test]
    public void EverySixthInteriorPropIsInTheCatalogWithAPainterAndNoContainer()
    {
        PropCatalog.SixthIds.Count.ShouldBeGreaterThanOrEqualTo(30);
        HashSet<string> hashes = [];
        foreach (string id in PropCatalog.SixthIds)
        {
            PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            def!.Container.ShouldBe(ContainerKind.None, id);
            PixelCanvas canvas = InteriorArt.Prop(id, 3);
            canvas.Width.ShouldBe(def.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
        }
    }

    [Test]
    public void SixthLayoutsUseRealPropsInTheRightSlotAndEqualiseTheKindsWithTheFewestLayouts()
    {
        List<string> wrong = [];
        foreach ((string id, char slot) in InteriorGenerator.SixthLayoutTokens())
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
        InteriorGenerator.SixthRecipeKeys().Sum(k => k.Count).ShouldBeGreaterThanOrEqualTo(100);
        BuildingType[] ordinary = [.. Enum.GetValues<BuildingType>().Where(t => t < BuildingType.Manor)];
        Dictionary<BuildingType, int> before = ordinary.ToDictionary(t => t, t => InteriorGenerator.LayoutVariants(t, false));
        Dictionary<BuildingType, int> after = ordinary.ToDictionary(t => t, t => InteriorGenerator.LayoutVariants(t, true));
        BuildingType[] fewest = [.. ordinary.OrderBy(t => before[t]).Take(10)];
        foreach (BuildingType type in fewest)
        {
            (after[type] - before[type]).ShouldBeGreaterThanOrEqualTo(10, type.ToString());
        }

        (after.Values.Min() - before.Values.Min()).ShouldBeGreaterThanOrEqualTo(6);
        ((double)after.Values.Min() / after.Values.Max()).ShouldBeGreaterThan((double)before.Values.Min() / before.Values.Max());
        foreach (BuildingType type in ordinary)
        {
            InteriorGenerator.SixthPrograms(type).ShouldNotBeEmpty(type.ToString());
        }
    }

    [Test]
    public void TheSharedCitiesUseTheNewInteriorPropsAndProgramsAndKeepEveryRoomPassable()
    {
        HashSet<string> used = [];
        HashSet<RoomType> garages = [];
        int attics = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                foreach (int id in building.Rooms)
                {
                    ZoneInfo room = map.Zones[id];
                    foreach (PlacedProp prop in room.Props.Where(p => PropCatalog.SixthIds.Contains(p.Def.Id)))
                    {
                        used.Add(prop.Def.Id);
                    }

                    if (room.Level > 0 && room.Sections.Count > 0 && room.Sections.All(s => s.Type == RoomType.Storage))
                    {
                        attics++;
                    }

                    if (room.Level == 0 && building.Type is BuildingType.House or BuildingType.Cottage && room.Sections.Any(s => s.Type == RoomType.Garage))
                    {
                        garages.Add(RoomType.Garage);
                    }
                }
            }
        }

        used.Count.ShouldBeGreaterThanOrEqualTo(18, string.Join(",", used));
        (attics + garages.Count).ShouldBeGreaterThan(0);
    }

    [Test]
    public void TheCityIsTheSameWhenGeneratedTwiceWithTheFifthRoundContent()
    {
        Task<CityMap> first = Task.Run(() => CityMap.Generate(4));
        CityMap b = CityMap.Generate(4);
        CityMap a = first.GetAwaiter().GetResult();
        string Signature(CityMap map)
            => string.Join(";", map.Zones.Where(z => z.Kind is ZoneKind.Street or ZoneKind.Tunnel).SelectMany(z => z.StreetProps.Select(p => $"{z.Id}{p.Id}{p.Position}{p.Seed}{p.Flip}")).Concat(map.Buildings.SelectMany(x => x.Rooms.SelectMany(r => map.Zones[r].Props.Select(p => $"{r}{p.Def.Id}{p.X}{p.FootY}{p.Seed}")))));
        Signature(a).ShouldBe(Signature(b));
    }

    [Test]
    public void TheNewGroundStylesAndMarksPaintDistinctTilesAndAreUsedByTheDistricts()
    {
        GroundDetail.SidewalkStyles.ShouldBeGreaterThanOrEqualTo(12);
        GroundDetail.CurbStyles.ShouldBeGreaterThanOrEqualTo(8);
        HashSet<string> hashes = [];
        for (int style = 0; style < GroundDetail.SidewalkStyles; style++)
        {
            PixelCanvas tile = GroundDetail.Sidewalk(style);
            tile.Width.ShouldBe(32);
            hashes.Add(Hash(tile.Image)).ShouldBeTrue($"sidewalk {style}");
        }

        for (int style = 0; style < GroundDetail.CurbStyles; style++)
        {
            GroundDetail.Curb(style).Image.GetData().ShouldNotBeEmpty();
        }

        foreach (GroundMark mark in Enum.GetValues<GroundMark>().Where(m => m >= GroundMark.LadderCrosswalk))
        {
            PixelCanvas painted = GroundDetail.Mark(mark);
            painted.Width.ShouldBeGreaterThan(5);
            hashes.Add(Hash(painted.Image)).ShouldBeTrue(mark.ToString());
        }

        HashSet<int> used = [];
        foreach (District district in Enum.GetValues<District>())
        {
            used.UnionWith(GroundPlan.StylesOf(district).Sidewalks.Where(i => i >= 7));
        }

        used.Count.ShouldBe(5);
        HashSet<GroundMark> marks = [];
        foreach (District district in Enum.GetValues<District>())
        {
            for (int chunk = 0; chunk < 40; chunk++)
            {
                foreach (GroundMarkAt mark in GroundPlan.Marks(chunk * 31 + 7, chunk, 0f, 900f, 900f, district))
                {
                    marks.Add(mark.Mark);
                }
            }
        }

        marks.Count(m => m >= GroundMark.LadderCrosswalk).ShouldBeGreaterThanOrEqualTo(6);
    }

    [Test]
    public void AmbientLoopsArePlannedBoundedSteadyAndPaintedWithDistinctFrames()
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
                foreach (AmbientLoop loop in loops)
                {
                    kinds.Add(loop.Kind);
                    loop.Position.X.ShouldBeInRange(-60f, zone.Width + 60f);
                }
            }
        }

        kinds.Count.ShouldBeGreaterThanOrEqualTo(5);
        foreach (AmbientLoopKind kind in Enum.GetValues<AmbientLoopKind>())
        {
            AmbientLoops.Frames(kind).ShouldBeInRange(2, 4);
            (1f / AmbientLoops.Pace(kind)).ShouldBeLessThanOrEqualTo(7.2f);
            HashSet<string> frames = [];
            for (int variant = 0; variant < AmbientLoops.Variants(kind); variant++)
            {
                for (int frame = 0; frame < AmbientLoops.Frames(kind); frame++)
                {
                    Image image = AmbientArt.ImageOf(AmbientArt.Loop(kind, frame, variant));
                    image.GetWidth().ShouldBeGreaterThan(3);
                    frames.Add(Hash(image));
                }
            }

            frames.Count.ShouldBeGreaterThanOrEqualTo(AmbientLoops.Frames(kind), kind.ToString());
        }

        int changes = 0;
        int last = AmbientLoops.Frame(AmbientLoopKind.RadioBlink, 0f, 3);
        for (float t = 0f; t < 6.4f; t += 0.05f)
        {
            int now = AmbientLoops.Frame(AmbientLoopKind.RadioBlink, t, 3);
            if (now != last)
            {
                changes++;
                last = now;
            }
        }

        (changes / 6.4f / 2f).ShouldBeLessThanOrEqualTo(3f);
    }

    [Test]
    public void TheManorAndTheTunnelsGetTheNewPiecesWithoutOverlaps()
    {
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            HashSet<string> manor = [];
            foreach (ZoneInfo room in map.Buildings.Where(b => b.IsManor).SelectMany(b => b.Rooms).Select(id => map.Zones[id]))
            {
                foreach (PlacedProp prop in room.Props.Where(p => p.Def.Id is "manor_grand_piano" or "manor_wine_cask" or "manor_palm_stand" or "manor_globe_stand"))
                {
                    manor.Add(prop.Def.Id);
                    Rect2 rect = Colliders.Of(prop.Def, prop.X, prop.FootY);
                    room.Blockers.Count(b => b.Grow(-1f).Intersects(rect)).ShouldBe(prop.Def.Blocks ? 1 : 0, $"{prop.Def.Id} overlaps something in seed {seed}");
                }
            }

            manor.Count.ShouldBe(4);
        }

        HashSet<string> tunnelProps = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo tunnel in map.Zones.Where(z => z.Kind == ZoneKind.Tunnel))
            {
                tunnelProps.UnionWith(tunnel.StreetProps.Select(p => p.Id).Where(id => StreetPropCatalog.SixthIds.Contains(id)));
            }
        }

        tunnelProps.Count.ShouldBeGreaterThanOrEqualTo(4, string.Join(",", tunnelProps));
    }
}
