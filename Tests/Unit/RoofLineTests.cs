namespace Markwardt.ZombieSurvival;

/// <summary>Everything on a roof stands on the measured roof line: the roof items of the facades, the animated roof sprites and the perched crows.</summary>
public class RoofLineTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static IEnumerable<FacadeSpec> Specs()
    {
        foreach (BuildingKind kind in Enum.GetValues<BuildingKind>())
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            foreach (int seed in seeds)
            {
                for (int ruin = 0; ruin < 4; ruin++)
                {
                    yield return new FacadeSpec { Kind = kind, Seed = seed + (ruin * 977), Width = ruin % 2 == 0 ? range.X : range.Y, Ruin = ruin, District = (District)((seed + ruin) % 8) };
                }
            }
        }

        foreach (FacadeStyle style in FacadeStyles.All)
        {
            BuildingKind kind = FacadeStyles.KindOf(style);
            Vector2I range = FacadePainter.WidthRange(kind);
            int found = 0;
            for (int seed = 1; seed < 6000 && found < 4; seed++)
            {
                District district = (District)(seed % 8);
                if (FacadeStyles.Of(kind, seed, district) == style)
                {
                    yield return new FacadeSpec { Kind = kind, Seed = seed, Width = found % 2 == 0 ? range.X : range.Y, Ruin = found, District = district };
                    found++;
                }
            }
        }
    }

    // The pieces of a composed facade that are not within two pixels (the outline of the finished picture closes a gap that small) of anything that reaches the ground and lie wholly above the roof silhouette of the rest: things that float in the sky over the building.
    private static List<Rect2I> Floating(FacadeCanvas c)
    {
        bool[] reached = new bool[c.Width * c.Height];
        Queue<(int X, int Y)> open = [];
        for (int x = 0; x < c.Width; x++)
        {
            for (int y = c.Height - 4; y < c.Height; y++)
            {
                if (c.Solid(x, y) && !reached[(y * c.Width) + x])
                {
                    reached[(y * c.Width) + x] = true;
                    open.Enqueue((x, y));
                }
            }
        }

        while (open.Count > 0)
        {
            (int x, int y) = open.Dequeue();
            for (int dy = -2; dy <= 2; dy++)
            {
                for (int dx = -2; dx <= 2; dx++)
                {
                    int nx = x + dx;
                    int ny = y + dy;
                    if (c.Solid(nx, ny) && !reached[(ny * c.Width) + nx])
                    {
                        reached[(ny * c.Width) + nx] = true;
                        open.Enqueue((nx, ny));
                    }
                }
            }
        }

        int[] grounded = new int[c.Width];
        for (int x = 0; x < c.Width; x++)
        {
            grounded[x] = c.Height;
            for (int y = 0; y < c.Height; y++)
            {
                if (reached[(y * c.Width) + x])
                {
                    grounded[x] = y;
                    break;
                }
            }
        }

        List<Rect2I> floating = [];
        bool[] seen = new bool[reached.Length];
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                if (!c.Solid(x, y) || reached[(y * c.Width) + x] || seen[(y * c.Width) + x])
                {
                    continue;
                }

                Rect2I box = new(x, y, 1, 1);
                seen[(y * c.Width) + x] = true;
                open.Enqueue((x, y));
                while (open.Count > 0)
                {
                    (int cx, int cy) = open.Dequeue();
                    box = box.Expand(new Vector2I(cx, cy));
                    for (int dy = -2; dy <= 2; dy++)
                    {
                        for (int dx = -2; dx <= 2; dx++)
                        {
                            int nx = cx + dx;
                            int ny = cy + dy;
                            if (c.Solid(nx, ny) && !reached[(ny * c.Width) + nx] && !seen[(ny * c.Width) + nx])
                            {
                                seen[(ny * c.Width) + nx] = true;
                                open.Enqueue((nx, ny));
                            }
                        }
                    }
                }

                if (Enumerable.Range(box.Position.X, box.Size.X + 1).All(col => col >= c.Width || box.End.Y < grounded[col]))
                {
                    floating.Add(new Rect2I(box.Position, box.Size + Vector2I.One));
                }
            }
        }

        return floating;
    }

    [Test]
    public void TheRoofLineIsTheHighestSolidRowOfEveryColumnAndFindsLevelStretches()
    {
        RoofLine line = RoofLine.From([255, 255, 20, 20, 21, 20, 30, 30, 30, 30, 30, 22, 22], 100);
        line.Width.ShouldBe(13);
        line.TopAt(4).ShouldBe(21);
        line.TopAt(-3).ShouldBe(RoofLine.None);
        line.Has(0).ShouldBeFalse();
        line.Level(2, 5, 1, out int feet).ShouldBeTrue();
        feet.ShouldBe(20);
        line.Level(5, 7, 1, out _).ShouldBeFalse();
        line.Level(0, 3, 1, out _).ShouldBeFalse();
        line.Find(6, 0, 2, 8, out int left, out int row).ShouldBeTrue();
        (left, row).ShouldBe((6, 30));
        line.Find(4, 0, 2, 0, out _, out _).ShouldBeFalse();
    }

    [Test]
    public void EveryRoofItemOfEveryFacadeStandsOnTheMeasuredRoofLineAndNothingFloats()
    {
        // The facades are composed side by side on the thread pool; nothing they read changes.
        System.Collections.Concurrent.ConcurrentBag<string> found = [];
        System.Collections.Concurrent.ConcurrentDictionary<string, byte> names = [];
        int items = 0;
        int measured = 0;
        Parallel.ForEach(Specs().ToList(), spec =>
        {
            FacadeContext f = FacadePainter.Compose(spec);
            string who = $"{spec.Kind} {FacadeStyles.Of(spec.Kind, spec.Seed, spec.District)} seed {spec.Seed} ruin {spec.Ruin} width {spec.Width} district {(int)spec.District!}";
            foreach (RoofItem item in f.RoofItems)
            {
                Interlocked.Increment(ref items);
                names[item.Name] = 0;
                bool slope = item.Name.EndsWith("OnSlope", StringComparison.Ordinal);
                if (item.Bottom >= f.H || item.Top < 0)
                {
                    found.Add($"{who}: {item.Name} outside the picture");
                }

                if (!item.Measured)
                {
                    continue;
                }

                Interlocked.Increment(ref measured);
                for (int x = item.X; x < item.X + item.Width; x++)
                {
                    int top = f.Roof.TopAt(x);
                    if (top == RoofLine.None || (slope ? item.Bottom < top - 1 : Math.Abs(item.Bottom - top) > 1))
                    {
                        found.Add($"{who}: {item.Name} feet row {item.Bottom} over column {x} whose roof is at {top}");
                        break;
                    }
                }
            }

            // The smoke plumes of the foundry and the power plant and the crane jib of the construction yard are drawn apart from their stacks and masts on purpose.
            bool apart = spec.Kind is BuildingKind.Foundry or BuildingKind.PowerPlant or BuildingKind.ConstructionYard;
            foreach (Rect2I piece in apart ? [] : Floating(f.C))
            {
                found.Add($"{who}: floating piece {piece} of {f.W}x{f.H}");
            }
        });

        List<string> bad = [.. found.Order(StringComparer.Ordinal)];
        items.ShouldBeGreaterThan(200);
        measured.ShouldBeGreaterThan(100);
        names.Count.ShouldBeGreaterThan(14, string.Join(", ", names.Keys));
        bad.Count.ShouldBe(0, $"{bad.Count} of {items}: {string.Join("; ", bad.Take(14))}");
    }

    [Test]
    public void TheFinishedRoofLineIsTheOutlinedSilhouetteOfThePicture()
    {
        foreach (BuildingKind kind in new[] { BuildingKind.House, BuildingKind.Office, BuildingKind.Pharmacy, BuildingKind.Warehouse })
        {
            FacadeSpec spec = new() { Kind = kind, Seed = 4, Width = FacadePainter.WidthRange(kind).X, Ruin = 1 };
            FacadeResult result = FacadePainter.Paint(spec);
            Image image = result.Texture.GetImage();
            result.Roof.Width.ShouldBe(image.GetWidth());
            result.Roof.Height.ShouldBe(image.GetHeight());
            for (int x = 0; x < image.GetWidth(); x++)
            {
                int top = 0;
                while (top < image.GetHeight() && image.GetPixel(x, top).A <= 0f)
                {
                    top++;
                }

                result.Roof.TopAt(x).ShouldBe(top == image.GetHeight() ? RoofLine.None : top, $"{kind} column {x}");
            }
        }
    }

    [Test]
    public void EveryPerchedCrowStandsOnTheRoofLineOfABuildingOrOnAWire()
    {
        List<string> bad = [];
        int roofs = 0;
        int wires = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            SpriteFoot foot = AmbientPlan.CrowFoot();
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlyList<Wire> streetWires = AmbientPlan.Wires(street);
                foreach (Perch perch in AmbientPlan.Perches(city, street))
                {
                    if (perch.Surface == PerchSurface.Wire)
                    {
                        wires++;
                        bool onWire = streetWires.Any(w =>
                        {
                            float t = (perch.Position.X - w.From.X) / (w.To.X - w.From.X);
                            return t is >= 0f and <= 1f && Math.Abs(AmbientPlan.WireY(w, t) - perch.Position.Y) <= 1f;
                        });
                        if (!onWire)
                        {
                            bad.Add($"seed {seed} street {street.Id}: crow at {perch.Position} is not on a wire");
                        }
                    }
                    else if (perch.Surface == PerchSurface.Roof)
                    {
                        roofs++;
                        (int first, int last) = foot.Facing(perch.Seed % 2 == 0);
                        float feetRow = perch.Position.Y - foot.Height + foot.FeetRow;
                        float left = perch.Position.X - (foot.Width / 2);
                        bool standing = city.Buildings.Where(b => b.Street == street.Id && !b.IsManor).Any(b =>
                        {
                            for (int col = first; col <= last; col++)
                            {
                                if (b.RoofYAt(left + col) is not { } y || Math.Abs(y - feetRow) > 1f)
                                {
                                    return false;
                                }
                            }

                            return true;
                        });
                        if (!standing)
                        {
                            bad.Add($"seed {seed} street {street.Id}: crow at {perch.Position} is not on a roof line");
                        }
                    }
                }
            }
        }

        roofs.ShouldBeGreaterThan(10);
        wires.ShouldBeGreaterThan(5);
        bad.Count.ShouldBe(0, $"{bad.Count}: {string.Join("; ", bad.Take(8))}");
    }

    [Test]
    public void EveryPlannedRoofLoopStandsOnTheRoofLineOfABuilding()
    {
        List<string> bad = [];
        int roofLoops = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (AmbientLoop loop in AmbientLoops.Plan(city, street).Where(l => AmbientLoops.StandsOnRoof(l.Kind) && l.Position.X > 0f))
                {
                    roofLoops++;
                    SpriteFoot foot = AmbientLoops.Foot(loop.Kind);
                    (int first, int last) = foot.Facing(loop.Flip);
                    float feetRow = loop.Position.Y + foot.FeetRow;
                    bool standing = city.Buildings.Where(b => b.Street == street.Id && !b.IsManor).Any(b =>
                    {
                        for (int col = first; col <= last; col++)
                        {
                            if (b.RoofYAt(loop.Position.X + col) is not { } y || Math.Abs(y - feetRow) > 1f)
                            {
                                return false;
                            }
                        }

                        return true;
                    });
                    if (!standing)
                    {
                        bad.Add($"seed {seed} street {street.Id}: {loop.Kind} at {loop.Position} is not on a roof line");
                    }
                }
            }
        }

        // The red light of a radio tower sits on the tip of its mast, which is the highest solid pixel of the building.
        int towers = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (BuildingInfo tower in city.Buildings.Where(b => b.Type == BuildingType.RadioTower))
            {
                AmbientLoop? blink = AmbientLoops.Plan(city, city.Zones[tower.Street]).FirstOrDefault(l => l.Kind == AmbientLoopKind.RadioBlink && l.Position.X > tower.PictureLeft && l.Position.X < tower.PictureLeft + tower.Width);
                blink.ShouldNotBeNull($"seed {seed} tower {tower.Id}");
                towers++;
                (tower.RoofYAt(blink.Position.X + 3f) is { } tip && Math.Abs(blink.Position.Y + 2f - tip) <= 1f).ShouldBeTrue($"seed {seed} tower {tower.Id}: light at {blink.Position}");
            }
        }

        towers.ShouldBeGreaterThan(0);
        roofLoops.ShouldBeGreaterThan(20);
        bad.Count.ShouldBe(0, $"{bad.Count}: {string.Join("; ", bad.Take(8))}");
    }
}
