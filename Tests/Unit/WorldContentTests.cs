namespace Markwardt.ZombieSurvival;

/// <summary>Round eleven world content: the 24 street props, the set pieces, the wall and roof details of the facades, the four animals, the five loops, the three ground marks and the new sounds exist, differ, repeat for a seed and follow the street rules.</summary>
public class WorldContentTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EveryNewStreetPropHasAPainterARuleAndItsCatalogSizeAndRepeats()
    {
        StreetPropCatalog.EleventhIds.Count.ShouldBe(24);
        StreetPropCatalog.EleventhIds.Distinct().Count().ShouldBe(24);
        HashSet<string> hashes = [];
        foreach (string id in StreetPropCatalog.EleventhIds)
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetPropContext.Has(id).ShouldBeTrue(id);
            StreetPropContext.Of(id).Districts.ShouldNotBeEmpty(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            PixelCanvas canvas = StreetArt.Prop(id, 1);
            canvas.Width.ShouldBe(def!.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
            StreetArt.Prop(id, 1).Image.GetData().ShouldBe(canvas.Image.GetData(), id);
            (def.Blocks && def.Placement != StreetPlacement.Road && def.FootDepth > 0).ShouldBe(def.Blocks && def.Placement != StreetPlacement.Road, id);
        }
    }

    [Test]
    public void TheNewSetPiecesBelongToTheirDistrictsAndTheCitiesPlaceTheNewPropsClearOfTheWalkingLane()
    {
        StreetSetPieces.EleventhNames().Distinct().Count().ShouldBeGreaterThanOrEqualTo(6);
        foreach (string id in StreetSetPieces.EleventhPieceProps())
        {
            StreetPropCatalog.TryGet(id, out _).ShouldBeTrue(id);
        }

        foreach (District district in Enum.GetValues<District>())
        {
            foreach (StreetSetPieces.Piece piece in StreetSetPieces.AllPiecesOf(district).Where(p => StreetSetPieces.EleventhNames().Contains(p.Name)))
            {
                foreach (StreetSetPieces.Part part in piece.Parts)
                {
                    StreetPropContext.Allows(part.Id, district).ShouldBeTrue($"{piece.Name} {part.Id} in {district}");
                }
            }
        }

        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo street in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp prop in street.StreetProps.Where(p => StreetPropCatalog.EleventhIds.Contains(p.Id)))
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

        used.Count.ShouldBeGreaterThanOrEqualTo(14, $"{used.Count}: {string.Join(",", used)}");
    }

    [Test]
    public void TheWallAndRoofDetailsAreAllPaintedSomewhereAndRoofItemsStandOnTheRoof()
    {
        HashSet<string> features = [];
        HashSet<string> roofs = [];
        object gate = new();
        List<(BuildingKind Kind, int Seed)> specs = [.. Enum.GetValues<BuildingKind>().Where(k => !Landmarks.Is(k)).SelectMany(k => Enumerable.Range(1, 119).Select(seed => (k, seed)))];
        Parallel.ForEach(specs, entry =>
        {
            (BuildingKind kind, int seed) = entry;
            Vector2I range = FacadePainter.WidthRange(kind);
            FacadeSpec spec = new() { Kind = kind, Seed = seed * 31, Width = seed % 2 == 0 ? range.X : range.Y, District = (District)(seed % 8), Ruin = seed % 4 };
            FacadeContext f = FacadePainter.Compose(spec);
            lock (gate)
            {
                features.UnionWith(f.Features);
            }

            foreach (RoofItem item in f.RoofItems.Where(i => i.Name is "RoofGarden" or "WaterTank" or "Antenna" or "Lookout"))
            {
                lock (gate)
                {
                    roofs.Add(item.Name);
                }

                if (!item.Measured)
                {
                    continue;
                }

                for (int x = item.X; x < item.X + item.Width; x++)
                {
                    Math.Abs(item.Bottom - f.Roof.TopAt(x)).ShouldBeLessThanOrEqualTo(1, $"{kind} {seed} {item.Name} column {x}");
                }
            }
        });

        foreach (string name in new[] { "notice", "search", "tape", "aircon", "dish", "sandbags", "ghostsign", "washing" })
        {
            features.ShouldContain(name);
        }

        roofs.Count.ShouldBe(4, string.Join(",", roofs));
    }

    [Test]
    public void TheFiveNewLoopsAreDistinctSlowPlannedOnTheirPropsAfterTheOldOnesAndMirrorWithThem()
    {
        AmbientLoopKind[] added = [.. Enum.GetValues<AmbientLoopKind>().Where(k => k >= AmbientLoopKind.ScreenFlicker && k <= AmbientLoopKind.DriftSmoke)];
        added.Length.ShouldBe(5);
        foreach (AmbientLoopKind kind in added)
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
            (1f / AmbientLoops.Pace(kind)).ShouldBeLessThanOrEqualTo(7f, kind.ToString());
        }

        (1f / AmbientLoops.Pace(AmbientLoopKind.ScreenFlicker)).ShouldBeLessThanOrEqualTo(3f);
        AmbientLoops.Glows(AmbientLoopKind.ScreenFlicker).ShouldBeTrue();
        AmbientLoops.Glows(AmbientLoopKind.VentHiss).ShouldBeFalse();
        HashSet<AmbientLoopKind> seen = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlyList<AmbientLoop> loops = AmbientLoops.Plan(city, zone);
                loops.Count.ShouldBeLessThanOrEqualTo(AmbientLoops.MaxPerZone);
                loops.Select(l => $"{l.Kind}{l.Position}{l.Seed}").ShouldBe(AmbientLoops.Plan(city, zone).Select(l => $"{l.Kind}{l.Position}{l.Seed}"));
                int first = loops.ToList().FindIndex(l => l.Kind >= AmbientLoopKind.ScreenFlicker && l.Kind <= AmbientLoopKind.DriftSmoke);
                if (first >= 0)
                {
                    loops.Skip(first).All(l => l.Kind >= AmbientLoopKind.ScreenFlicker).ShouldBeTrue("older loops stay in front");
                }

                foreach (AmbientLoop loop in loops.Where(l => l.Kind >= AmbientLoopKind.ScreenFlicker && l.Kind <= AmbientLoopKind.DriftSmoke))
                {
                    seen.Add(loop.Kind);
                    zone.StreetProps.Any(p => Math.Abs(p.Position.X - loop.Position.X) < 90f && StreetPropCatalog.EleventhIds.Contains(p.Id)).ShouldBeTrue($"{loop.Kind} at {loop.Position}");
                }
            }
        }

        seen.Count.ShouldBeGreaterThanOrEqualTo(3, string.Join(",", seen));
    }

    [Test]
    public void TheFourNewAnimalsHaveFramesLooksAndRulesAndAreFoundInTheirDistricts()
    {
        CritterKind[] added = [.. Enum.GetValues<CritterKind>().Where(k => k >= CritterKind.Hen && k <= CritterKind.Goose)];
        added.Length.ShouldBe(4);
        foreach (CritterKind kind in added)
        {
            HashSet<string> frames = [];
            for (int frame = 0; frame < CritterRules.Frames(kind); frame++)
            {
                frames.Add(Hash(CritterArt.ImageOf(CritterArt.Key(kind, 0, frame))));
            }

            frames.Count.ShouldBeGreaterThanOrEqualTo(CritterRules.Frames(kind) - 1, kind.ToString());
            Hash(CritterArt.ImageOf(CritterArt.Key(kind, 0, 0))).ShouldNotBe(Hash(CritterArt.ImageOf(CritterArt.Key(kind, 1, 0))), kind.ToString());
            CritterRules.Walk(kind).A.ShouldBeLessThan(CritterRules.Frames(kind));
            CritterRules.Walk(kind).B.ShouldBeLessThan(CritterRules.Frames(kind));
            CritterRules.Speeds(kind).Flee.ShouldBeGreaterThan(CritterRules.Speeds(kind).Stroll);
            if (CritterRules.Flies(kind))
            {
                CritterRules.Frames(kind).ShouldBeGreaterThanOrEqualTo(5);
            }
        }

        CritterRules.Flies(CritterKind.Heron).ShouldBeTrue();
        CritterRules.Flies(CritterKind.Goose).ShouldBeFalse();
        CritterRules.Active(CritterKind.Opossum, 12f, 0f, 0f).ShouldBeFalse();
        CritterRules.Active(CritterKind.Opossum, 23f, 1f, 0f).ShouldBeTrue();
        CritterRules.Active(CritterKind.Hen, 12f, 0f, 0f).ShouldBeTrue();
        Dictionary<CritterKind, HashSet<District>> where = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlyList<CritterSpot> spots = AmbientCritters.Plan(city, street);
                spots.Select(s => $"{s.Kind}{s.Position}{s.Seed}").ShouldBe(AmbientCritters.Plan(city, street).Select(s => $"{s.Kind}{s.Position}{s.Seed}"));
                foreach (CritterSpot spot in spots.Where(s => s.Kind >= CritterKind.Hen && s.Kind <= CritterKind.Goose))
                {
                    where.TryAdd(spot.Kind, []);
                    where[spot.Kind].Add(street.District);
                }
            }
        }

        where.Keys.Count.ShouldBe(4, string.Join(",", where.Keys));
        where[CritterKind.Heron].ShouldBe([District.Waterfront]);
    }

    [Test]
    public void TheThreeNewGroundMarksAreDistinctAndStayInTheirDistricts()
    {
        GroundMark[] added = [.. Enum.GetValues<GroundMark>().Where(m => m >= GroundMark.ChalkTally && m <= GroundMark.DebrisScatter)];
        added.Length.ShouldBe(3);
        HashSet<string> hashes = [];
        foreach (GroundMark mark in added)
        {
            PixelCanvas painted = GroundDetail.Mark(mark);
            painted.Width.ShouldBeGreaterThan(20);
            hashes.Add(Hash(painted.Image)).ShouldBeTrue(mark.ToString());
        }

        HashSet<GroundMark> planned = [];
        foreach (District district in Enum.GetValues<District>())
        {
            for (int chunk = 0; chunk < 80; chunk++)
            {
                List<GroundMarkAt> marks = GroundPlan.Marks((chunk * 31) + 7, chunk, 0f, 900f, 900f, district);
                int first = marks.FindIndex(m => m.Mark >= GroundMark.ChalkTally);
                if (first >= 0)
                {
                    marks.Skip(first).All(m => m.Mark >= GroundMark.ChalkTally).ShouldBeTrue("older marks stay in front");
                }

                foreach (GroundMarkAt mark in marks.Where(m => m.Mark >= GroundMark.ChalkTally && m.Mark <= GroundMark.DebrisScatter))
                {
                    planned.Add(mark.Mark);
                    StreetPropContext.AllowsMark(mark.Mark, district).ShouldBeTrue($"{mark.Mark} in {district}");
                    mark.Y.ShouldBeInRange(CityMap.BaseY, CityMap.BaseY + 150f);
                }
            }
        }

        planned.Count.ShouldBe(3);
        StreetPropContext.AllowsMark(GroundMark.ChalkTally, District.Suburbs).ShouldBeFalse();
        StreetPropContext.AllowsMark(GroundMark.TireTracks, District.OldTown).ShouldBeFalse();
    }

    [Test]
    public void TheNewSoundsAreSilentNoiseFreeAndDoNotClipAndTheHarborBedIsALayerOfTheWaterfront()
    {
        SoundBank.Eleventh.Count.ShouldBe(9);
        foreach (string name in SoundBank.Eleventh)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
            byte[] data = SoundBank.Synthesize(name);
            data.ShouldBe(SoundBank.Synthesize(name), name);
            short[] samples = new short[data.Length / 2];
            Buffer.BlockCopy(data, 0, samples, 0, data.Length);
            samples.Length.ShouldBeGreaterThan(SoundBank.SampleRate / 10, name);
            int peak = samples.Max(s => Math.Abs((int)s));
            peak.ShouldBeInRange(3000, 32000, name);
        }

        SoundBank.IsLoop("bed_harbor").ShouldBeTrue();
        SoundBank.Beds.ShouldContain(AmbiencePlan.Bed(AmbienceLayer.Harbor));
        float[] levels = new float[AmbiencePlan.LayerCount];
        float[] pitches = new float[AmbiencePlan.LayerCount];
        AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Street, AccessType.Street, District.Waterfront, false, RideKind.None, false), levels, pitches);
        levels[(int)AmbienceLayer.Harbor].ShouldBeGreaterThan(0.4f);
        AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Street, AccessType.Street, District.Industrial, false, RideKind.None, false), levels, pitches);
        levels[(int)AmbienceLayer.Harbor].ShouldBe(0f);
        foreach (District district in Enum.GetValues<District>())
        {
            foreach (float hour in new[] { 7f, 13f, 22f })
            {
                for (float roll = 0f; roll < 1f; roll += 0.05f)
                {
                    string? accent = AccentPlan.Accent(ZoneKind.Street, AccessType.Street, district, hour, false, roll);
                    (accent == null || SoundBank.Has(accent)).ShouldBeTrue($"{district} {hour} {accent}");
                }
            }
        }

        AccentPlan.Accent(ZoneKind.Street, AccessType.Street, District.Waterfront, 13f, false, 0.99f).ShouldBe("rope_creak");
    }
}
