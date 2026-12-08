namespace Markwardt.ZombieSurvival;

/// <summary>Round seven visual bug fixes that are pure rules: where small animals may sit.</summary>
public class VisualBugTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void CrittersNeverSitInsideABlockingProp()
    {
        int checkedSpots = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                List<Rect2> blockers = [.. street.StreetProps.Select(p => StreetPropCatalog.TryGet(p.Id, out StreetPropDef? def) && def.Blocks ? Colliders.Of(def, p.Position) : default).Where(r => r.Size.X > 0f)];
                foreach (CritterSpot spot in AmbientCritters.Plan(city, street))
                {
                    checkedSpots++;
                    blockers.Count(b => b.HasPoint(spot.Position)).ShouldBe(0, $"{spot.Kind} at {spot.Position} in street {street.Id}");
                }
            }
        }

        checkedSpots.ShouldBeGreaterThan(100);
    }

    [Test]
    public void EveryZombieBuildStandsOnItsFeetInEveryClipItPlays()
    {
        List<string> bad = [];
        foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Crawler })
        {
            for (int build = 0; build <= 5; build++)
            {
                int variant = Enumerable.Range(23, 400).FirstOrDefault(v => ZombieOutfits.BuildOf(v, kind) == build);
                if (variant == 0)
                {
                    continue;
                }

                FigureFrames frames = ArtLibrary.Zombie(kind, variant);
                foreach ((string clip, Texture2D[] list) in new[] { ("idle", frames.Idle), ("walk", frames.Walk) })
                {
                    for (int i = 0; i < list.Length; i++)
                    {
                        Image image = list[i].GetImage();
                        int bottom = image.GetHeight() - 1;
                        while (bottom > 0 && Enumerable.Range(0, image.GetWidth()).All(x => image.GetPixel(x, bottom).A < 0.5f))
                        {
                            bottom--;
                        }

                        if (Math.Abs(bottom - frames.Feet.Y) > 3f)
                        {
                            bad.Add($"{kind} build {build} variant {variant} {clip}{i}: lowest row {bottom} feet {frames.Feet.Y}");
                            break;
                        }
                    }
                }
            }
        }

        bad.Count.ShouldBe(0, string.Join("; ", bad));
    }

    [Test]
    public void WoundMarksSnapOntoTheBodyOfEveryBuild()
    {
        List<string> floating = [];
        foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner })
        {
            for (int build = 0; build <= 5; build++)
            {
                int variant = Enumerable.Range(23, 400).FirstOrDefault(v => ZombieOutfits.BuildOf(v, kind) == build);
                FigureFrames frames = ArtLibrary.Zombie(kind, variant);
                Image image = frames.Idle[0].GetImage();
                (float left, float span, float top, float bottom) = WoundArt.BodyOf(image);
                for (int seed = 1; seed <= 24; seed++)
                {
                    foreach ((int _, float x, float y) in WoundArt.Marks(seed, 3))
                    {
                        Vector2 point = WoundArt.Snap(image, new Vector2(left + (x * span), bottom - (y * (bottom - top))));
                        foreach (Vector2I step in new[] { Vector2I.Zero, Vector2I.Left, Vector2I.Right, Vector2I.Up, Vector2I.Down })
                        {
                            if (image.GetPixel((int)point.X + step.X, (int)point.Y + step.Y).A < 0.5f)
                            {
                                floating.Add($"{kind} build {build} seed {seed} at {point}");
                                break;
                            }
                        }
                    }
                }
            }
        }

        floating.Count.ShouldBe(0, string.Join("; ", floating.Take(8)));
    }

    [Test]
    public void SnapKeepsAPointOnTheBodyAndPullsOneInFromTheAir()
    {
        Image image = Image.CreateEmpty(30, 30, false, Image.Format.Rgba8);
        image.FillRect(new Rect2I(10, 5, 8, 20), Colors.White);
        WoundArt.Snap(image, new Vector2(14, 15)).ShouldBe(new Vector2(14, 15));
        Vector2 pulled = WoundArt.Snap(image, new Vector2(24, 15));
        pulled.X.ShouldBeLessThanOrEqualTo(15f);
        pulled.X.ShouldBeGreaterThanOrEqualTo(12f);
        WoundArt.Snap(image, new Vector2(1, 1)).ShouldBe(new Vector2(1, 1));
    }

    [Test]
    public void NoSignBoardIsHiddenBehindTheDoorOfItsFacade()
    {
        List<string> covered = [];
        HashSet<string> seen = [];
        foreach (BuildingType type in Enum.GetValues<BuildingType>().Where(t => t != BuildingType.Manor))
        {
            BuildingKind kind = Enum.Parse<BuildingKind>(type.ToString());
            Vector2I range = FacadePainter.WidthRange(kind);
            foreach (District district in new[] { District.Suburbs, District.Downtown, District.Industrial })
            {
                for (int seed = 1; seed <= 6; seed++)
                {
                    FacadeSpec spec = new() { Kind = kind, Seed = seed * 131, Width = range.X + (seed * 9 % Math.Max(1, range.Y - range.X)), Ruin = seed % 4, District = district, NameSlot = seed };
                    FacadeResult facade = FacadePainter.Paint(spec);
                    Rect2I sign = facade.SignArea;
                    if (sign.Size.X > 0 && sign.Size.Y > 2 && new Rect2I(sign.Position, sign.Size - new Vector2I(0, 2)).Intersects(facade.DoorOpening) && seen.Add($"{kind}/{FacadeStyles.Of(type, spec.Seed, district)}"))
                    {
                        covered.Add($"{kind} {FacadeStyles.Of(type, spec.Seed, district)} seed {spec.Seed} sign {sign} door {facade.DoorOpening}");
                    }
                }
            }
        }

        covered.Count.ShouldBe(0, string.Join("; ", covered));
    }
}
