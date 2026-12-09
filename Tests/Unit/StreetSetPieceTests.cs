namespace Markwardt.ZombieSurvival;

/// <summary>The third round street set pieces and props: every id exists with a painter, the pieces are placed in every district, stay off gates and the walking lane, and generation repeats.</summary>
public class StreetSetPieceTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void EveryThirdRoundPropExistsWithAPainterAndEveryPieceNamesOnlyKnownProps()
    {
        StreetPropCatalog.ThirdIds.Count.ShouldBeGreaterThanOrEqualTo(30);
        foreach (string id in StreetPropCatalog.ThirdIds.Concat(StreetSetPieces.Ids()).Distinct())
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            def!.Width.ShouldBeGreaterThan(8);
        }

        foreach (District district in Enum.GetValues<District>())
        {
            StreetSetPieces.PiecesOf(district).Count.ShouldBeGreaterThanOrEqualTo(2, district.ToString());
            foreach (StreetSetPieces.Piece piece in StreetSetPieces.PiecesOf(district))
            {
                piece.Width.ShouldBeInRange(40f, 400f, $"{district} {piece.Name}");
            }
        }

        StreetSetPieces.Names().Count().ShouldBeGreaterThanOrEqualTo(24);
    }

    [Test]
    public void SetPiecesAreThereInEveryDistrictAndStayOffGatesAndTheLane()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            HashSet<District> seen = [];
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                HashSet<string> hearts = [.. StreetSetPieces.PiecesOf(street.District).Select(p => p.Parts[0].Id).Except(["city_bus", "delivery_van", "ambulance"])];
                int placed = street.StreetProps.Count(p => hearts.Contains(p.Id));
                if (placed > 0)
                {
                    seen.Add(street.District);
                }

                foreach (StreetProp prop in street.StreetProps.Where(p => StreetPropCatalog.ThirdIds.Contains(p.Id)))
                {
                    StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                    StreetPlacements.Allows(def.Placement, prop.Position.Y).ShouldBeTrue($"seed {seed} {prop.Id} y {prop.Position.Y}");
                    if (!def.Blocks)
                    {
                        continue;
                    }

                    Rect2 rect = Colliders.Of(def, prop.Position);
                    if (prop.Position.Y < CityMap.LaneY)
                    {
                        List<float> openings = [.. street.Gates.Select(g => g.Position), .. city.Buildings.Where(b => b.Street == street.Id && !b.IsManor).Select(b => b.DoorX)];
                        openings.Any(o => o > rect.Position.X - 12f && o < rect.End.X + 12f).ShouldBeFalse($"seed {seed} street {street.Id} {prop.Id} covers a door or gate");
                    }

                    (rect.End.Y <= CityMap.LaneY - 8f || rect.Position.Y >= CityMap.LaneY + 10f).ShouldBeTrue($"seed {seed} street {street.Id} {prop.Id} blocks the walking lane");
                }
            }

            seen.Count.ShouldBeGreaterThanOrEqualTo(6, $"seed {seed} places set pieces in {string.Join(',', seen)}");
        }
    }

    [Test]
    public void EveryStreetOfEveryDistrictGetsASetPieceAcrossTwelveSeedsAndTheTestSeeds()
    {
        int[] all = [.. Enumerable.Range(1, 12), 4, 15, 12345];
        string[] misses = new string[all.Length];
        CityMap[] cities = TestCities.Get(all);
        Parallel.For(0, all.Length, i =>
        {
            CityMap city = cities[i];
            misses[i] = string.Join(", ", city.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.SetPieces.Count == 0).Select(z => $"{z.District} street {z.Id} (width {z.Width})"));
        });

        string report = string.Join("; ", all.Select((seed, i) => misses[i].Length == 0 ? "" : $"seed {seed}: {misses[i]}").Where(m => m.Length > 0));
        report.ShouldBeEmpty("streets without a set piece");
    }

    [Test]
    public void SetPiecePlacementRepeatsForTheSameSeed()
    {
        Task<CityMap> first = Task.Run(() => CityMap.Generate(15));
        CityMap b = CityMap.Generate(15);
        CityMap a = first.GetAwaiter().GetResult();
        foreach (ZoneInfo zone in a.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            ZoneInfo other = b.Zones[zone.Id];
            zone.StreetProps.Count.ShouldBe(other.StreetProps.Count);
            for (int i = 0; i < zone.StreetProps.Count; i++)
            {
                zone.StreetProps[i].Id.ShouldBe(other.StreetProps[i].Id);
                zone.StreetProps[i].Position.ShouldBe(other.StreetProps[i].Position);
                zone.StreetProps[i].Seed.ShouldBe(other.StreetProps[i].Seed);
            }
        }
    }

    [Test]
    public void ThirdRoundInteriorPropsExistAreNotSearchableAndEveryPoolNamesKnownProps()
    {
        PropCatalog.ThirdIds.Count.ShouldBeGreaterThanOrEqualTo(10);
        foreach (string id in PropCatalog.ThirdIds)
        {
            PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            def!.Container.ShouldBe(ContainerKind.None, id);
            InteriorGenerator.VarietyLayoutIds().ShouldContain(id);
        }

        foreach (string id in InteriorGenerator.VarietyLayoutIds())
        {
            PropCatalog.TryGet(id, out _).ShouldBeTrue(id);
        }
    }

    [Test]
    public void FacadesOfOneKindDifferAcrossSeedsAndRuinLevels()
    {
        foreach (BuildingKind kind in new[] { BuildingKind.Office, BuildingKind.Apartments, BuildingKind.CornerShop, BuildingKind.Warehouse })
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            HashSet<string> hashes = [];
            for (int i = 0; i < 6; i++)
            {
                Image image = FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 31 + (i * 13), Width = (range.X + range.Y) / 2, Ruin = i % 4 }).Texture.GetImage();
                hashes.Add(Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData())));
            }

            hashes.Count.ShouldBe(6, kind.ToString());
        }
    }
}
