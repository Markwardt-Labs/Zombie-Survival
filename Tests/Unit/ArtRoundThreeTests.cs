namespace Markwardt.ZombieSurvival;

public class ArtRoundThreeTests(Node testScene) : TestClass(testScene)
{
    private static readonly BuildingKind[] ordinaryKinds =
    [
        BuildingKind.House, BuildingKind.Cottage, BuildingKind.Apartments, BuildingKind.CornerShop, BuildingKind.Supermarket, BuildingKind.Diner, BuildingKind.Bar, BuildingKind.Office,
        BuildingKind.Clinic, BuildingKind.Pharmacy, BuildingKind.Warehouse, BuildingKind.Garage, BuildingKind.Church, BuildingKind.School, BuildingKind.Hotel, BuildingKind.PoliceStation,
        BuildingKind.Bank, BuildingKind.Bakery, BuildingKind.Laundromat, BuildingKind.Library, BuildingKind.Tenement, BuildingKind.Brownstone, BuildingKind.Highrise, BuildingKind.Theater, BuildingKind.Hardware,
    ];

    private static int Hash(Image image)
        => HashCode.Combine(image.GetWidth(), image.GetHeight(), Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData())));

    [Test]
    public void RoofShapePlansRepeatAndEveryShapeIsUsedByAKind()
    {
        HashSet<int> used = [];
        foreach (BuildingKind kind in ordinaryKinds)
        {
            int planned = 0;
            for (int seed = 1; seed <= 60; seed++)
            {
                (int Shape, int Variant, float Roll)? first = FacadeVariety.PlanRoof(kind, FacadeVariety.RoofRandom(seed * 131));
                first.ShouldBe(FacadeVariety.PlanRoof(kind, FacadeVariety.RoofRandom(seed * 131)));
                if (first is { } plan)
                {
                    planned++;
                    FacadeVariety.RoofShapesOf(kind).ShouldContain(plan.Shape);
                    used.Add(plan.Shape);
                }
            }

            if (FacadeVariety.RoofShapesOf(kind).Length == 0)
            {
                planned.ShouldBe(0, kind.ToString());
            }
            else
            {
                planned.ShouldBeInRange(10, 50, kind.ToString());
            }
        }

        used.Count.ShouldBe(FacadeRoofShapes.Count);
    }

    [Test]
    public void EveryRoofShapeDrawsInsideItsRectangleAndAboveItsBase()
    {
        HashSet<int> hashes = [];
        for (int shape = 0; shape < FacadeRoofShapes.Count; shape++)
        {
            for (int variant = 0; variant < 3; variant++)
            {
                FacadeContext f = new(new FacadeSpec { Kind = BuildingKind.Hotel, Seed = 7, Width = 200 }, 200, 140);
                (int width, int height) = FacadeRoofShapes.Size(shape, 0.5f);
                Rect2I box = FacadeRoofShapes.Draw(f, shape, 60, 80, width, height, variant);
                int painted = 0;
                for (int y = 0; y < f.H; y++)
                {
                    for (int x = 0; x < f.W; x++)
                    {
                        if (!f.C.Solid(x, y))
                        {
                            continue;
                        }

                        painted++;
                        y.ShouldBeLessThan(80, $"shape {shape} paints below its base");
                        box.HasPoint(new Vector2I(x, y)).ShouldBeTrue($"shape {shape} paints outside its rectangle at {x},{y}");
                    }
                }

                painted.ShouldBeGreaterThan(width * height / 4, $"shape {shape}");
                hashes.Add(Hash(f.C.ToImage()));
            }
        }

        hashes.Count.ShouldBe(FacadeRoofShapes.Count * 3);
    }

    [Test]
    public void FacadesWithRoofShapesStayAnchoredAndRepeat()
    {
        foreach (BuildingKind kind in new[] { BuildingKind.Hotel, BuildingKind.Warehouse, BuildingKind.Bank, BuildingKind.School })
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            for (int seed = 1; seed <= 8; seed++)
            {
                FacadeSpec spec = new() { Kind = kind, Seed = seed * 977, Width = range.X + (seed * 5), Ruin = seed % 4 };
                Image a = FacadePainter.Paint(spec).Texture.GetImage();
                Hash(a).ShouldBe(Hash(FacadePainter.Paint(spec).Texture.GetImage()));
                int bottom = -1;
                for (int y = a.GetHeight() - 1; y >= 0 && bottom < 0; y--)
                {
                    for (int x = 0; x < a.GetWidth(); x++)
                    {
                        if (a.GetPixel(x, y).A > 0.5f)
                        {
                            bottom = y;
                            break;
                        }
                    }
                }

                bottom.ShouldBe(a.GetHeight() - 1, $"{kind} {seed} must end on the last row");
            }
        }
    }

    [Test]
    public void NamesAreDeterministicFitTheSignAndNeverRepeatAmongNeighbours()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            foreach (BuildingKind kind in ordinaryKinds)
            {
                HashSet<string> row = [];
                for (int slot = 0; slot < 8; slot++)
                {
                    int seed = 1000 + (slot * 37);
                    string name = FacadeNames.Make(kind, seed, district, 9, slot);
                    name.ShouldBe(FacadeNames.Make(kind, seed, district, 9, slot));
                    name.ShouldNotBeNullOrWhiteSpace();
                    row.Add(name).ShouldBeTrue($"{district} {kind} repeats {name} at slot {slot}");
                    PixelFont.Measure(FacadeNames.Fit(name, 50)).ShouldBeLessThanOrEqualTo(50, name);
                    FacadeNames.Fit(name, 400).ShouldBe(name);
                }
            }
        }
    }

    [Test]
    public void DistrictsSoundDifferentAndKeepTheirOwnWords()
    {
        Dictionary<District, HashSet<string>> byDistrict = [];
        foreach (District district in Enum.GetValues<District>())
        {
            FacadeNamePool pool = FacadeNamePool.For(district);
            pool.Surnames.Length.ShouldBeGreaterThanOrEqualTo(12);
            pool.Streets.Length.ShouldBeGreaterThanOrEqualTo(12);
            pool.Adjectives.Length.ShouldBeGreaterThanOrEqualTo(12);
            pool.Nouns.Length.ShouldBeGreaterThanOrEqualTo(12);
            HashSet<string> names = [];
            foreach (BuildingKind kind in ordinaryKinds)
            {
                for (int slot = 0; slot < 6; slot++)
                {
                    names.Add(FacadeNames.Make(kind, 55 + slot, district, 3, slot));
                }
            }

            byDistrict[district] = names;
        }

        foreach ((District a, HashSet<string> first) in byDistrict)
        {
            foreach ((District b, HashSet<string> second) in byDistrict)
            {
                if (a < b && a >= District.Downtown)
                {
                    first.Intersect(second).Count().ShouldBeLessThan(first.Count / 4, $"{a} and {b} share too many names");
                }
            }
        }

        Enumerable.Range(1, 12).Select(seed => FacadeNames.Make(BuildingKind.Diner, seed, District.Waterfront, 0, 0)).ShouldContain(n => n.Contains("Chowder"));
        Enumerable.Range(1, 12).Select(seed => FacadeNames.Make(BuildingKind.Bar, seed, District.Military, 0, 0)).ShouldAllBe(n => n.Contains("Canteen"));
    }

    [Test]
    public void CityBuildingsOfOneKindOnAStreetNeverShareASignName()
    {
        foreach (int seed in new[] { 4, 15 })
        {
            CityMap city = TestCities.Get(seed);
            foreach (IGrouping<(int Street, BuildingType Type), BuildingInfo> group in city.Buildings.Where(b => !b.IsManor && b.CustomName == null).GroupBy(b => (b.Street, b.Type)))
            {
                BuildingInfo[] list = [.. group];
                list.Select(b => b.Name).Distinct().Count().ShouldBe(list.Length, $"street {group.Key.Street} {group.Key.Type}");
            }
        }
    }

    [Test]
    public void FreshSignsShowEveryLetterOfTheirNameOnOneLine()
    {
        Color text = new(0.9f, 0.85f, 0.4f);
        foreach (string name in new[] { "Henderson & Marlow Law", "Kowalski Supermarket", "Short Name", "The Weathered Compass Inn" })
        {
            FacadeContext f = new(new FacadeSpec { Kind = BuildingKind.Office, Seed = 3, Width = 200, Ruin = 0 }, 200, 80);
            int boardW = 64;
            FacadeDecor.SignBoard(f, 20, 20, boardW, 12, Ramp.Of(new Color(0.2f, 0.2f, 0.26f)), text, name, true, 1);
            string shown = FacadeNames.Fit(name, boardW - 6);
            int expected = shown.Sum(ch => PixelFont.Rows(ch)?.Sum(row => row.Count(p => p == '#')) ?? 0);
            int actual = 0;
            for (int y = 21; y < 31; y++)
            {
                for (int x = 21; x < 20 + boardW - 1; x++)
                {
                    Color p = f.C.Get(x, y);
                    if (Math.Abs(p.R - text.R) + Math.Abs(p.G - text.G) + Math.Abs(p.B - text.B) < 0.02f)
                    {
                        actual++;
                    }
                }
            }

            actual.ShouldBe(expected, name);
        }
    }

    [Test]
    public void WoundStagesGrowWithDamageAndMarksAreStablePerSeed()
    {
        WoundArt.Stage(1f).ShouldBe(0);
        WoundArt.Stage(0.76f).ShouldBe(0);
        WoundArt.Stage(0.7f).ShouldBe(1);
        WoundArt.Stage(0.4f).ShouldBe(2);
        WoundArt.Stage(0.1f).ShouldBe(3);
        for (int seed = 0; seed < 40; seed++)
        {
            for (int stage = 0; stage <= 3; stage++)
            {
                IReadOnlyList<(int Variant, float X, float Y)> marks = WoundArt.Marks(seed, stage);
                marks.Count.ShouldBe(stage);
                marks.ShouldBe(WoundArt.Marks(seed, stage));
                marks.ShouldBe(WoundArt.Marks(seed, 3).Take(stage));
                foreach ((int variant, float x, float y) in marks)
                {
                    variant.ShouldBeInRange(0, WoundArt.Variants - 1);
                    x.ShouldBeInRange(0.05f, 0.6f);
                    y.ShouldBeInRange(0.25f, 0.7f);
                }
            }
        }

        HashSet<int> hashes = [];
        for (int variant = 0; variant < WoundArt.Variants; variant++)
        {
            PixelCanvas canvas = WoundArt.Paint(variant);
            Vector2I size = WoundArt.SizeOf(variant);
            (canvas.Width, canvas.Height).ShouldBe((size.X, size.Y));
            hashes.Add(Hash(canvas.Image));
        }

        hashes.Count.ShouldBeGreaterThanOrEqualTo(4);
    }

    // The wound marks ride on the pose layer (the Node2D child that carries the body), so they squash and lean with it.
    private static IEnumerable<Sprite2D> PoseSprites(ActorSprite sprite)
    {
        return sprite.GetChildren().OfType<Node2D>().Where(n => n is not Sprite2D).SelectMany(n => n.GetChildren().OfType<Sprite2D>());
    }

    [Test]
    public void ActorSpriteShowsMoreWoundsAsHealthFallsAndHidesThemWhenDead()
    {
        ActorSprite sprite = new();
        int Shown() => PoseSprites(sprite).Count(s => s.Visible && s.Texture?.GetWidth() is > 0 and < 10 && s.Centered && s.Position.Y < -4);

        Shown().ShouldBe(0);
        sprite.SetWounds(0.9f, 7);
        Shown().ShouldBe(0);
        sprite.SetWounds(0.6f, 7);
        Shown().ShouldBe(1);
        sprite.SetWounds(0.1f, 7);
        Shown().ShouldBe(3);
        sprite.Play(AnimClip.Die);
        sprite.SetFrames(ArtLibrary.Zombie(ZombieKind.Walker, 0));
        Shown().ShouldBe(0);
        sprite.Play(AnimClip.Idle);
        Shown().ShouldBe(3);
        sprite.Free();
    }

    [Test]
    public void WoundMarksFollowTheTorsoOfEveryFrameWithinTheDriftLimit()
    {
        ActorSprite sprite = new();
        sprite.SetFrames(ArtLibrary.Zombie(ZombieKind.Brute, 0));
        sprite.SetWounds(0.1f, 11);
        List<Sprite2D> marks = PoseSprites(sprite).Where(s => s.Centered && s.Texture?.GetWidth() is > 0 and < 10 && s.Position.Y < -4).ToList();
        marks.Count.ShouldBe(3);
        Vector2[] idle = marks.Select(m => m.Position).ToArray();
        bool moved = false;
        foreach (AnimClip clip in new[] { AnimClip.Walk, AnimClip.Attack, AnimClip.Hurt })
        {
            for (int step = 0; step < 8; step++)
            {
                sprite.Play(clip, true);
                sprite.Step(step * 0.07f);
                for (int i = 0; i < marks.Count; i++)
                {
                    Vector2 shift = marks[i].Position - idle[i];
                    MathF.Abs(shift.X).ShouldBeLessThanOrEqualTo(WoundArt.MaxDrift + 1f);
                    MathF.Abs(shift.Y).ShouldBeLessThanOrEqualTo(WoundArt.MaxDrift + 1f);
                    moved |= shift != Vector2.Zero;
                }
            }
        }

        moved.ShouldBeTrue();
        sprite.Free();
    }

    [Test]
    public void TwoWheelersHaveSixLooksInEveryPaint()
    {
        foreach (string id in new[] { "bicycle", "bike_wreck", "scooter", "motorcycle" })
        {
            StreetArt.Variants(id).ShouldBe(6, id);
            StreetPropDef def = StreetPropCatalog.Get(id);
            HashSet<int> hashes = [];
            for (int look = 0; look < 6; look++)
            {
                PixelCanvas canvas = StreetArt.Prop(id, look);
                (canvas.Width, canvas.Height).ShouldBe((def.Width, def.Height), id);
                Hash(canvas.Image).ShouldBe(Hash(StreetArt.Prop(id, look).Image), $"{id} {look} must repeat");
                hashes.Add(Hash(canvas.Image));
                int bottom = -1;
                for (int y = canvas.Height - 1; y >= 0 && bottom < 0; y--)
                {
                    for (int x = 0; x < canvas.Width; x++)
                    {
                        if (canvas.Get(x, y).A > 0.5f)
                        {
                            bottom = y;
                            break;
                        }
                    }
                }

                bottom.ShouldBeGreaterThanOrEqualTo(canvas.Height - 3, $"{id} {look} must stand on its foot");
            }

            hashes.Count.ShouldBe(6, id);
        }

        Enumerable.Range(0, 6).Select(look => StreetBikes.PaintOf(look, 1)).Distinct().Count().ShouldBe(6);
    }
}
