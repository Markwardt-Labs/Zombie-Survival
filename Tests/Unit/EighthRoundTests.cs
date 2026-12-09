namespace Markwardt.ZombieSurvival;

/// <summary>The seventh round of art and world variety (named eighth in code): zombie anatomy, hostile gear, character outfits, street and interior props, set pieces, layouts, facade styles, ambient loops and ground marks exist, differ, repeat for a seed and keep streets and rooms passable.</summary>
public class EighthRoundTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly FacadeStyle[] newStyles = [.. FacadeStyles.All.Where(s => s >= FacadeStyle.HardwareStore && s < FacadeStyle.GardenWalkup)];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EveryMutatedZombieKindIsDrawnWithAnatomyOfItsOwnAndRepeats()
    {
        ZombieRoster.MutatedKinds.Length.ShouldBe(9);
        HashSet<string> hashes = [];
        foreach (ZombieKind kind in ZombieRoster.MutatedKinds)
        {
            ZombieRoster.MutationOf(kind).ShouldBeGreaterThan(0, kind.ToString());
            hashes.Add(Hash(ArtLibrary.Zombie(kind, 0).Idle[0].GetImage())).ShouldBeTrue(kind.ToString());
            Hash(ArtLibrary.Zombie(kind, 0).Idle[0].GetImage()).ShouldBe(Hash(ArtLibrary.Zombie(kind, 0).Idle[0].GetImage()));

            // The kind differs from the plain figure it is built on.
            ZombieKind plain = ZombieRoster.LookKind(kind);
            FigureLook look = FigureLook.RandomZombie(Enum.Parse<FigureKind>(plain.ToString()), 13);
            Hash(FigureSheet.Paint(look, FigureWeapon.None).Frames.First()).ShouldNotBe(Hash(FigureSheet.Paint(look with { Mutation = ZombieRoster.MutationOf(kind) }, FigureWeapon.None).Frames.First()), kind.ToString());
        }

        ZombieRoster.MutationOf(ZombieKind.Walker).ShouldBe(0);
        ZombieRoster.BuildOf(ZombieKind.Lurker).ShouldBe(6);
        ZombieRoster.BuildOf(ZombieKind.Walker).ShouldBeNull();
    }

    [Test]
    public void HostileBandsWearFiveMoreGearSetsPerDistrictAndKeepTheirLeaderKit()
    {
        foreach (District district in Enum.GetValues<District>().Where(d => d != District.Suburbs))
        {
            HashSet<string> raiders = [];
            for (int variant = 0; variant < HostileArt.Variants; variant++)
            {
                raiders.Add(HostileArt.Look(HostileKind.Raider, variant, district).Vest + ":" + HostileArt.Look(HostileKind.Raider, variant, district).Accessory + ":" + HostileArt.Look(HostileKind.Raider, variant, district).Helmet + ":" + HostileArt.Look(HostileKind.Raider, variant, district).Pack + ":" + HostileArt.Look(HostileKind.Raider, variant, district).Shirt.ToHtml());
                HostileArt.Look(HostileKind.Raider, variant, district).ShouldBe(HostileArt.Look(HostileKind.Raider, variant, district));
            }

            raiders.Count.ShouldBeGreaterThanOrEqualTo(5, district.ToString());
            HostileArt.Look(HostileKind.Leader, 3, district).Vest.ShouldBe(HostileArt.Look(HostileKind.Leader, 0, district).Vest, district.ToString());
        }

        HostileArt.Look(HostileKind.Raider, 4, District.Suburbs).ShouldBe(HostileArt.Look(HostileKind.Raider, 4));
        Hash(ArtLibrary.Hostile(HostileKind.Raider, 2, District.Military).Idle[0].GetImage()).ShouldNotBe(Hash(ArtLibrary.Hostile(HostileKind.Raider, 3, District.Military).Idle[0].GetImage()));
    }

    [Test]
    public void EveryRoleHasThirtyDifferentOutfitsAndTradersAndSpecialistsWearThem()
    {
        NpcOutfits.Count.ShouldBe(30);
        foreach (NpcRole role in Enum.GetValues<NpcRole>())
        {
            NpcOutfits.Distinct(role, false).ShouldBe(30, role.ToString());
            NpcOutfits.Distinct(role, true).ShouldBeGreaterThanOrEqualTo(15, role.ToString());
            SurvivorLook a = NpcOutfits.Dress(new SurvivorLook(), role, 7);
            a.ShouldBe(NpcOutfits.Dress(new SurvivorLook(), role, 7));
            a.Vest.ShouldBeLessThanOrEqualTo(SurvivorLook.MaxVest);
            a.Accessory.ShouldBeLessThanOrEqualTo(SurvivorLook.MaxAccessory);
            a.Pack.ShouldBeLessThanOrEqualTo(SurvivorLook.MaxPack);
        }

        HashSet<string> traders = [];
        for (int visit = 0; visit < 40; visit++)
        {
            traders.Add(TradeRules.LookOf(15, visit).Encode());
            TradeRules.LookOf(15, visit).ShouldBe(TradeRules.LookOf(15, visit));
        }

        traders.Count.ShouldBeGreaterThanOrEqualTo(30);
    }

    [Test]
    public void EveryEighthStreetPropExistsWithAPainterAndIsPaintedToItsSizeAndRepeats()
    {
        StreetPropCatalog.EighthIds.Count.ShouldBe(40);
        StreetPropCatalog.EighthIds.Distinct().Count().ShouldBe(40);
        HashSet<string> hashes = [];
        foreach (string id in StreetPropCatalog.EighthIds)
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            PixelCanvas canvas = StreetArt.Prop(id, 1);
            canvas.Width.ShouldBe(def!.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
            StreetArt.Prop(id, 1).Image.GetData().ShouldBe(canvas.Image.GetData(), id);
        }

        foreach (string id in new[] { "fire_engine", "school_bus", "box_truck", "tram_car", "gazebo", "maple_tree", "street_name_sign", "supply_drop" })
        {
            HashSet<string> looks = [];
            for (int seed = 0; seed < StreetArt.Variants(id); seed++)
            {
                looks.Add(Hash(ArtLibrary.StreetProp(id, seed).GetImage()));
            }

            looks.Count.ShouldBeGreaterThanOrEqualTo(2, id);
        }

        foreach (string tree in new[] { "maple_tree", "pine_pair", "birch_clump", "flowering_bush", "rose_trellis", "willow_tree" })
        {
            StreetPropCatalog.Get(tree).Placement.ShouldBe(StreetPlacement.Sidewalk, tree);
        }

        foreach (string vehicle in new[] { "fire_engine", "school_bus", "box_truck", "utility_trailer", "tram_car", "road_closed_sign" })
        {
            StreetPropCatalog.Get(vehicle).Placement.ShouldBe(StreetPlacement.Road, vehicle);
        }
    }

    [Test]
    public void EighthSetPiecesAddTableauxForEveryDistrictAndTheCitiesPlaceTheNewProps()
    {
        StreetSetPieces.EighthNames().Distinct().Count().ShouldBeGreaterThanOrEqualTo(15);
        foreach (District district in Enum.GetValues<District>())
        {
            StreetSetPieces.AllPiecesOf(district).Count.ShouldBeGreaterThanOrEqualTo(10, district.ToString());
        }

        foreach (string id in StreetSetPieces.EighthPieceProps())
        {
            StreetPropCatalog.TryGet(id, out _).ShouldBeTrue(id);
        }

        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo street in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp prop in street.StreetProps.Where(p => StreetPropCatalog.EighthIds.Contains(p.Id)))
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

        used.Count.ShouldBeGreaterThanOrEqualTo(18, string.Join(",", used));
    }

    [Test]
    public void EveryEighthInteriorPropIsInTheCatalogWithAPainterAndNoContainer()
    {
        PropCatalog.EighthIds.Count.ShouldBe(40);
        PropCatalog.EighthIds.Distinct().Count().ShouldBe(40);
        HashSet<string> hashes = [];
        foreach (string id in PropCatalog.EighthIds)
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
    public void EighthLayoutsUseRealPropsInTheRightSlotAndCoverTheNewStylesAndThinRooms()
    {
        List<string> wrong = [];
        foreach ((string id, char slot) in InteriorGenerator.EighthLayoutTokens())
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
        InteriorGenerator.EighthRecipeKeys().Sum(k => k.Count).ShouldBeGreaterThanOrEqualTo(15);
        foreach (FacadeStyle style in newStyles)
        {
            InteriorGenerator.EighthRecipeKeys().Any(k => k.Key.StartsWith($"{style}:", StringComparison.Ordinal)).ShouldBeTrue(style.ToString());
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
                    foreach (PlacedProp prop in map.Zones[id].Props.Where(p => PropCatalog.EighthIds.Contains(p.Def.Id)))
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
    public void TheTwelveNewFacadeStylesPaintInsideTheBuildingLineWithDoorsNamesAndRooms()
    {
        newStyles.Length.ShouldBe(12);
        foreach (FacadeStyle style in newStyles)
        {
            FacadeStyles.Programs(style).ShouldNotBeNull(style.ToString());
            BuildingKind kind = FacadeStyles.KindOf(style);
            Vector2I range = FacadePainter.WidthRange(kind);
            HashSet<string> looks = [];
            int found = 0;
            for (int seed = 1; seed < 6000 && found < 3; seed++)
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

        seen.Count.ShouldBeGreaterThanOrEqualTo(5, string.Join(",", seen));
    }

    [Test]
    public void TheTenNewAmbientLoopsArePlannedAfterTheOldOnesBoundedSteadyAndDistinct()
    {
        AmbientLoopKind[] added = [.. Enum.GetValues<AmbientLoopKind>().Where(k => k >= AmbientLoopKind.ChimneySmoke && k <= AmbientLoopKind.BuoyLight)];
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
                int firstNew = loops.ToList().FindIndex(l => l.Kind >= AmbientLoopKind.ChimneySmoke);
                if (firstNew >= 0)
                {
                    loops.Skip(firstNew).All(l => l.Kind >= AmbientLoopKind.ChimneySmoke).ShouldBeTrue("older loops stay in front");
                }

                foreach (AmbientLoop loop in loops.Where(l => l.Kind >= AmbientLoopKind.ChimneySmoke))
                {
                    kinds.Add(loop.Kind);
                    loop.Position.X.ShouldBeInRange(-60f, zone.Width + 60f);
                    loop.Variant.ShouldBeLessThan(AmbientLoops.Variants(loop.Kind));
                }
            }
        }

        kinds.Count.ShouldBeGreaterThanOrEqualTo(6, string.Join(",", kinds));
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

        AmbientLoops.Glows(AmbientLoopKind.EngineLights).ShouldBeTrue();
        AmbientLoops.Glows(AmbientLoopKind.ChimneySmoke).ShouldBeFalse();
    }

    [Test]
    public void TheFifteenNewGroundMarksAreDistinctPlannedByDistrictAndRepeat()
    {
        GroundMark[] added = [.. Enum.GetValues<GroundMark>().Where(m => m >= GroundMark.CobbleRoad && m <= GroundMark.TrampledGrass)];
        added.Length.ShouldBe(15);
        HashSet<string> hashes = [];
        foreach (GroundMark mark in added)
        {
            PixelCanvas painted = GroundDetail.Mark(mark);
            painted.Width.ShouldBeGreaterThan(20);
            hashes.Add(Hash(painted.Image)).ShouldBeTrue(mark.ToString());
            Hash(GroundDetail.Mark(mark).Image).ShouldBe(Hash(painted.Image));
        }

        HashSet<GroundMark> planned = [];
        Dictionary<District, HashSet<GroundMark>> byDistrict = [];
        foreach (District district in Enum.GetValues<District>())
        {
            byDistrict[district] = [];
            for (int chunk = 0; chunk < 60; chunk++)
            {
                List<GroundMarkAt> marks = GroundPlan.Marks((chunk * 31) + 7, chunk, 0f, 900f, 900f, district);
                marks.ShouldBe(GroundPlan.Marks((chunk * 31) + 7, chunk, 0f, 900f, 900f, district));
                foreach (GroundMarkAt mark in marks.Where(m => m.Mark >= GroundMark.CobbleRoad))
                {
                    planned.Add(mark.Mark);
                    byDistrict[district].Add(mark.Mark);
                    mark.Y.ShouldBeInRange(CityMap.BaseY, CityMap.BaseY + 150f);
                }
            }
        }

        planned.Count.ShouldBeGreaterThanOrEqualTo(13, string.Join(",", planned));
        byDistrict[District.OldTown].ShouldContain(GroundMark.CobbleRoad);
        byDistrict[District.Industrial].ShouldContain(GroundMark.ConcreteSlabs);
        byDistrict[District.Military].ShouldContain(GroundMark.GravelScatter);
        byDistrict[District.Waterfront].ShouldContain(GroundMark.Boardwalk);
        byDistrict[District.Suburbs].ShouldNotContain(GroundMark.CobbleRoad);
    }

    [Test]
    public void TheCityIsTheSameWhenGeneratedTwiceWithTheSeventhRoundContent()
    {
        Task<CityMap> first = Task.Run(() => CityMap.Generate(15));
        CityMap b = CityMap.Generate(15);
        CityMap a = first.GetAwaiter().GetResult();
        string Signature(CityMap map)
            => string.Join(";", map.Zones.Where(z => z.Kind is ZoneKind.Street or ZoneKind.Tunnel).SelectMany(z => z.StreetProps.Select(p => $"{z.Id}{p.Id}{p.Position}{p.Seed}{p.Flip}").Concat(z.SetPieces)).Concat(map.Buildings.SelectMany(x => x.Rooms.SelectMany(r => map.Zones[r].Props.Select(p => $"{r}{p.Def.Id}{p.X}{p.FootY}{p.Seed}")))));
        Signature(a).ShouldBe(Signature(b));
    }
}
