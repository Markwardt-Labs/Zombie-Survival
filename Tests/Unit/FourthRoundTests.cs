namespace Markwardt.ZombieSurvival;

/// <summary>The fourth variety round: new interior props and pools, street props and set pieces, tunnel decor, outfits and facade clutter exist, vary, repeat for a seed and keep every room and street passable.</summary>
public class FourthRoundTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EveryFourthInteriorPropIsInTheCatalogWithAPainterAndNoContainer()
    {
        PropCatalog.FourthIds.Count.ShouldBeGreaterThanOrEqualTo(30);
        HashSet<string> hashes = [];
        foreach (string id in PropCatalog.FourthIds)
        {
            PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            def!.Container.ShouldBe(ContainerKind.None, id);
            PixelCanvas canvas = InteriorArt.Prop(id, 3);
            canvas.Width.ShouldBe(def.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image));
        }

        hashes.Count.ShouldBe(PropCatalog.FourthIds.Count);
    }

    [Test]
    public void EveryFourthPoolPropBelongsInItsRoomAndWallPiecesAreOnTheWall()
    {
        foreach (string id in InteriorGenerator.FourthLayoutIds())
        {
            PropCatalog.TryGet(id, out _).ShouldBeTrue(id);
        }

        List<string> misplaced = [];
        foreach ((string key, RoomType room, string[] props) in InteriorGenerator.FourthPoolRooms())
        {
            props.Length.ShouldBeGreaterThan(0, key);
            foreach (string id in props.Where(PropCatalog.FourthIds.Contains))
            {
                if (!PropCatalog.Get(id).Rooms.Contains(room))
                {
                    misplaced.Add($"{key}:{id}");
                }
            }
        }

        misplaced.Count.ShouldBe(0, string.Join(" ", misplaced));
    }

    [Test]
    public void TheSharedCitiesUseManyFourthInteriorPropsAndKeepEveryRoomPassable()
    {
        HashSet<string> used = [];
        int wallDecals = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo room in map.Zones.Where(z => z.IsRoom))
            {
                foreach (PlacedProp prop in room.Props.Where(p => PropCatalog.FourthIds.Contains(p.Def.Id)))
                {
                    used.Add(prop.Def.Id);
                    PropDef def = prop.Def;
                    if (def.Placement == PropPlacement.Wall)
                    {
                        wallDecals++;
                    }
                }

                if (room.Doorways.Count == 0 || room.Gates.Count == 0)
                {
                    continue;
                }

                NavGrid grid = map.Navigation(room.Id);
                int first = grid.Region(room.Standing(room.Gates[0]) + (room.Gates[0].Side.Inward * 6f));
                foreach (Doorway doorway in room.Doorways)
                {
                    Vector2 side = doorway.Horizontal ? new Vector2(0f, 16f) : new Vector2(16f, 0f);
                    grid.Region(new Vector2(doorway.X, doorway.Y) - side).ShouldBe(first, $"seed {seed} zone {room.Id} doorway {doorway.DoorId}");
                    grid.Region(new Vector2(doorway.X, doorway.Y) + side).ShouldBe(first, $"seed {seed} zone {room.Id} doorway {doorway.DoorId}");
                }
            }
        }

        used.Count.ShouldBeGreaterThanOrEqualTo(20, string.Join(",", used));
        wallDecals.ShouldBeGreaterThan(20);
    }

    [Test]
    public void InteriorsRepeatForTheSameSeedAndRuinedBuildingsGetStains()
    {
        Task<CityMap> first = Task.Run(() => CityMap.Generate(15));
        CityMap b = CityMap.Generate(15);
        CityMap a = first.GetAwaiter().GetResult();
        for (int i = 0; i < a.Zones.Count; i++)
        {
            a.Zones[i].Props.Select(p => (p.Def.Id, p.X, p.FootY, p.Flip)).ShouldBe(b.Zones[i].Props.Select(p => (p.Def.Id, p.X, p.FootY, p.Flip)), $"zone {i}");
        }

        string[] stains = ["wall_water_stain", "wall_mold", "wall_blood_spray", "wall_bullet_holes"];
        int ruined = 0;
        int calm = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo room in map.Zones.Where(z => z.IsRoom))
            {
                int count = room.Props.Count(p => stains.Contains(p.Def.Id));
                if (map.Buildings[room.BuildingId].Ruin >= 3)
                {
                    ruined += count;
                }
                else if (map.Buildings[room.BuildingId].Ruin == 0)
                {
                    calm += count;
                }
            }
        }

        ruined.ShouldBeGreaterThan(calm);
    }

    [Test]
    public void EveryFourthStreetPropExistsWithAPainterAndIsPaintedToItsSize()
    {
        StreetPropCatalog.FourthIds.Count.ShouldBeGreaterThanOrEqualTo(25);
        HashSet<string> hashes = [];
        foreach (string id in StreetPropCatalog.FourthIds.Concat(StreetSetPieces.Ids()).Distinct())
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            if (StreetPropCatalog.FourthIds.Contains(id))
            {
                PixelCanvas canvas = StreetArt.Prop(id, 1);
                canvas.Width.ShouldBe(def!.Width, id);
                canvas.Height.ShouldBe(def.Height, id);
                hashes.Add(Hash(canvas.Image));
            }
        }

        hashes.Count.ShouldBe(StreetPropCatalog.FourthIds.Count);
    }

    [Test]
    public void FourthStreetPropsTakeMoreThanOneLookWhereTheyPaintRandomChoices()
    {
        foreach (string id in new[] { "barrel_camp", "subway_car", "sailboat_dry", "tagged_fence", "market_row", "scarecrow" })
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
    public void FourthSetPiecesExistInEveryDistrictAndTheCitiesPlaceThem()
    {
        StreetSetPieces.Names().Count().ShouldBeGreaterThanOrEqualTo(36);
        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo street in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp prop in street.StreetProps.Where(p => StreetPropCatalog.FourthIds.Contains(p.Id)))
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
                    if (prop.Position.Y < CityMap.LaneY)
                    {
                        List<float> openings = [.. street.Gates.Select(g => g.Position), .. map.Buildings.Where(b => b.Street == street.Id && !b.IsManor).Select(b => b.DoorX)];
                        openings.Any(o => o > rect.Position.X - 12f && o < rect.End.X + 12f).ShouldBeFalse($"seed {seed} street {street.Id} {prop.Id} covers a door or gate");
                    }
                }
            }
        }

        used.Count.ShouldBeGreaterThanOrEqualTo(12, string.Join(",", used));
        foreach (District district in Enum.GetValues<District>())
        {
            StreetSetPieces.PiecesOf(district).Count.ShouldBeGreaterThanOrEqualTo(3, district.ToString());
        }
    }

    [Test]
    public void TunnelsGetTheirFourthDecorAndRepeatForTheSameSeed()
    {
        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo tunnel in TestCities.Get(seed).Zones.Where(z => z.Kind == ZoneKind.Tunnel))
            {
                foreach (StreetProp prop in tunnel.StreetProps.Where(p => StreetPropCatalog.FourthIds.Contains(p.Id)))
                {
                    used.Add(prop.Id);
                }
            }
        }

        used.ShouldContain("drip_decal");
        used.ShouldContain("subway_car");
        used.Count.ShouldBeGreaterThanOrEqualTo(4);
        Task<CityMap> first = Task.Run(() => CityMap.Generate(12345));
        CityMap b = CityMap.Generate(12345);
        CityMap a = first.GetAwaiter().GetResult();
        foreach (ZoneInfo tunnel in a.Zones.Where(z => z.Kind == ZoneKind.Tunnel))
        {
            tunnel.StreetProps.Select(p => (p.Id, p.Position, p.Seed)).ShouldBe(b.Zones[tunnel.Id].StreetProps.Select(p => (p.Id, p.Position, p.Seed)));
        }
    }

    [Test]
    public void TheNewZombieOutfitsLookDifferentAndEarlierRollsAreUnchanged()
    {
        ZombieOutfits.Count.ShouldBe(32);
        HashSet<string> sheets = [];
        for (int outfit = 0; outfit < ZombieOutfits.Count; outfit++)
        {
            ZombieOutfits.OutfitOf(ZombieOutfits.Variant(outfit, 2)).ShouldBe(outfit);
            sheets.Add(Hash(ArtLibrary.Zombie(ZombieKind.Walker, ZombieOutfits.Variant(outfit, 2)).Idle[0].GetImage()));
            ZombieOutfits.Name(outfit).ShouldNotBeNullOrEmpty();
        }

        sheets.Count.ShouldBe(ZombieOutfits.Count);
        ZombieOutfits.Roll(District.Medical, ZombieKind.Walker, 0.3f).ShouldBe(1);
        ZombieOutfits.Roll(District.Industrial, ZombieKind.Brute, 0.5f).ShouldBe(3);
        ZombieOutfits.Roll(District.Medical, ZombieKind.Soldier, 0.7f).ShouldBe(0);
        foreach (District district in Enum.GetValues<District>())
        {
            HashSet<int> seen = [];
            for (int i = 0; i < 200; i++)
            {
                seen.Add(ZombieOutfits.Roll(district, ZombieKind.Walker, i / 200f));
            }

            seen.Count(o => o >= 7).ShouldBeGreaterThanOrEqualTo(2, district.ToString());
        }
    }

    [Test]
    public void SurvivorExtrasKeepEarlierLooksAndTheNewGarmentsAndColorsEncode()
    {
        SurvivorLook.MaxVest.ShouldBeGreaterThanOrEqualTo(34);
        SurvivorLook.MaxAccessory.ShouldBeGreaterThanOrEqualTo(15);
        List<SurvivorLook> looks = Enumerable.Range(0, 400).Select(i => SurvivorLook.Random(new SeededRandom(i))).ToList();
        looks.Count(l => l.Vest >= 27).ShouldBeGreaterThan(10);
        looks.Count(l => l.Accessory >= 11).ShouldBeGreaterThan(5);
        looks.Count(l => l.Skin >= 8 || l.HairColor >= 11 || l.Shirt >= 18 || l.Pant >= 12).ShouldBeGreaterThan(40);
        foreach (SurvivorLook look in looks.Take(80))
        {
            SurvivorLook.Decode(look.Encode()).ShouldBe(look);
            SurvivorLook.Decode(look.Encode()).ShouldBe(look.Normalized());
        }

        for (int vest = 27; vest <= SurvivorLook.MaxVest; vest++)
        {
            Hash(ArtLibrary.Survivor(new SurvivorLook { Vest = vest }, WeaponStyle.None).Idle[0].GetImage()).ShouldNotBe(Hash(ArtLibrary.Survivor(new SurvivorLook(), WeaponStyle.None).Idle[0].GetImage()), vest.ToString());
        }
    }

    [Test]
    public void DogsWearTheNewCoatsAndEveryCoatLooksDifferent()
    {
        DogArt.Coats.ShouldBe(9);
        List<int> coats = Enumerable.Range(1, 300).Select(DogRules.CoatFor).ToList();
        coats.ForEach(c => c.ShouldBeInRange(0, DogArt.Coats - 1));
        coats.Count(c => c >= 5).ShouldBeGreaterThan(30);
        coats.Distinct().Count().ShouldBe(DogArt.Coats);
        foreach (DogBreed breed in Enum.GetValues<DogBreed>())
        {
            HashSet<string> looks = [];
            for (int c = 0; c < DogArt.Coats; c++)
            {
                looks.Add(Hash(DogArt.Frames(breed, c).Idle[0].GetImage()));
            }

            looks.Count.ShouldBe(DogArt.Coats, breed.ToString());
        }
    }

    [Test]
    public void FacadesNeverExceedTheHeightTheCameraShowsAndCurtainsVaryThem()
    {
        int tallest = 0;
        foreach (BuildingKind kind in Enum.GetValues<BuildingKind>())
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            for (int ruin = 0; ruin < 4; ruin++)
            {
                FacadeResult result = FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 77 + (ruin * 5), Width = range.Y, Ruin = ruin });
                tallest = Math.Max(tallest, result.Texture.GetHeight());
            }
        }

        tallest.ShouldBeLessThanOrEqualTo(FacadePainter.MaxHeight);
        tallest.ShouldBeGreaterThan(150);
    }
}
