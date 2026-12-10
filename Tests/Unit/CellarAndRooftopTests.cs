namespace Markwardt.ZombieSurvival;

/// <summary>The dressing under and above the streets: the set pieces of the tunnel walls, the floor pieces of each kind of tunnel and the flat and standing things of the roofs.</summary>
public class CellarAndRooftopTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly string[] floorPieces = ["tomb_sarcophagus", "candle_shrine", "bone_cart", "sluice_pump", "drift_junk", "platform_luggage"];

    private static readonly string[] rooftopPieces = ["roof_solar", "roof_duct", "roof_garden", "roof_coop", "roof_grill", "roof_lounge", "roof_pipes", "roof_lean_to", "roof_tyres"];

    private static IEnumerable<ZoneInfo> Tunnels(CityMap city)
        => city.Zones.Where(z => z.Kind == ZoneKind.Tunnel);

    [Test]
    public void TunnelWallsAreTheSameForEveryPeerAndNeverOverlap()
    {
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo tunnel in Tunnels(TestCities.Get(seed)))
            {
                List<TunnelWallPiece> pieces = TunnelWall.Plan(tunnel);
                if (tunnel.Access == AccessType.Rubble)
                {
                    pieces.ShouldBeEmpty();
                    continue;
                }

                pieces.ShouldBe(TunnelWall.Plan(tunnel));
                pieces.Count.ShouldBeGreaterThan(8, $"{seed} {tunnel.Name}");
                for (int i = 0; i < pieces.Count; i++)
                {
                    TunnelWall.Get(pieces[i].Id).Access.ShouldBe(tunnel.Access);
                    pieces[i].Rect.End.Y.ShouldBeLessThanOrEqualTo(tunnel.Floor.Position.Y);
                    pieces[i].Rect.Position.X.ShouldBeGreaterThanOrEqualTo(0f);
                    pieces[i].Rect.End.X.ShouldBeLessThanOrEqualTo(tunnel.Width);
                    for (int j = i + 1; j < pieces.Count; j++)
                    {
                        pieces[i].Rect.Intersects(pieces[j].Rect).ShouldBeFalse($"{seed} {pieces[i].Id} {pieces[j].Id} at {pieces[i].At.X}");
                    }
                }

                foreach (GateInfo gate in tunnel.Gates.Where(g => g.Side == GateSide.North))
                {
                    pieces.ShouldAllBe(p => p.Rect.End.X <= gate.Position - 80f || p.Rect.Position.X >= gate.Position + 80f);
                }
            }
        }
    }

    [Test]
    public void PaintedTagsAndPipeRunsAreNeverLaidOverEachOther()
    {
        foreach (ZoneInfo tunnel in seeds.SelectMany(s => Tunnels(TestCities.Get(s))))
        {
            HashSet<int> hidden = StreetPropCatalog.Overpainted(tunnel.StreetProps);
            List<StreetProp> onWall = tunnel.StreetProps.Where((p, i) => p.Id is "tunnel_graffiti" or "pipe_bundle" && !hidden.Contains(i)).ToList();
            for (int i = 0; i < onWall.Count; i++)
            {
                for (int j = i + 1; j < onWall.Count; j++)
                {
                    float room = (StreetPropCatalog.Get(onWall[i].Id).Width + StreetPropCatalog.Get(onWall[j].Id).Width) / 2f;
                    Math.Abs(onWall[i].Position.X - onWall[j].Position.X).ShouldBeGreaterThanOrEqualTo(room, $"{tunnel.Name} {onWall[i].Id} {onWall[j].Id} at {onWall[i].Position.X}");
                }
            }
        }
    }

    [Test]
    public void EveryWallPieceTurnsUpAndPaints()
    {
        HashSet<string> seen = [.. seeds.SelectMany(s => Tunnels(TestCities.Get(s)).SelectMany(TunnelWall.Plan)).Select(p => p.Id)];
        foreach (TunnelWallDef def in TunnelWall.All)
        {
            seen.Contains(def.Id).ShouldBeTrue(def.Id);
            TunnelWallArt.HasPainter(def.Id).ShouldBeTrue(def.Id);
            for (int look = 0; look < TunnelWall.Variants; look++)
            {
                TunnelWallArt.Paint(def.Id, look).Image.IsInvisible().ShouldBeFalse(def.Id);
            }
        }

        foreach (AccessType access in new[] { AccessType.Subway, AccessType.Sewer, AccessType.LargeSewer, AccessType.Catacomb })
        {
            TunnelWallArt.Pillar(access, 0).Image.IsInvisible().ShouldBeFalse();
        }
    }

    [Test]
    public void EveryNewFloorAndRoofPieceStandsInAGeneratedCity()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            Dictionary<string, int> floor = floorPieces.ToDictionary(id => id, id => Tunnels(city).Sum(z => z.StreetProps.Count(p => p.Id == id)));
            Dictionary<string, int> roof = rooftopPieces.ToDictionary(id => id, id => city.Zones.Where(z => z.IsRoof).Sum(z => z.StreetProps.Count(p => p.Id == id)));
            GD.Print($"CELLARS {seed} {string.Join(" ", floor.Concat(roof).Select(p => $"{p.Key}={p.Value}"))} roofs={city.Zones.Count(z => z.IsRoof)} wall={Tunnels(city).Sum(z => TunnelWall.Plan(z).Count)} decals={city.Zones.Where(z => z.IsRoof).Sum(z => RoofDecals.Plan(z).Count)}");
            foreach ((string id, int count) in floor.Concat(roof))
            {
                count.ShouldBeGreaterThan(0, $"{id} in {seed}");
            }
        }
    }

    [Test]
    public void RooftopPiecesNeverRepeatOnOneRoofOrStandOnAnother()
    {
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo roof in TestCities.Get(seed).Zones.Where(z => z.IsRoof))
            {
                List<StreetProp> added = [.. roof.StreetProps.Where(p => rooftopPieces.Contains(p.Id))];
                added.Select(p => p.Id).Distinct().Count().ShouldBe(added.Count);
                for (int i = 0; i < added.Count; i++)
                {
                    for (int j = i + 1; j < added.Count; j++)
                    {
                        Colliders.Of(StreetPropCatalog.Get(added[i].Id), added[i].Position).Intersects(Colliders.Of(StreetPropCatalog.Get(added[j].Id), added[j].Position)).ShouldBeFalse();
                    }
                }
            }
        }
    }

    [Test]
    public void RoofSurfacesAreDressedFromTheSeedAndStayOnTheRoof()
    {
        HashSet<string> seen = [];
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo roof in TestCities.Get(seed).Zones.Where(z => z.IsRoof))
            {
                List<RoofDecal> decals = RoofDecals.Plan(roof);
                decals.ShouldBe(RoofDecals.Plan(roof));
                decals.ShouldAllBe(d => roof.Floor.Encloses(d.Rect));
                seen.UnionWith(decals.Select(d => d.Id));
            }
        }

        foreach (string id in RoofDecals.Ids)
        {
            seen.ShouldContain(id);
            for (int look = 0; look < RoofDecals.Variants; look++)
            {
                RoofDecalArt.Paint(id, look).Image.IsInvisible().ShouldBeFalse(id);
            }
        }
    }
}
