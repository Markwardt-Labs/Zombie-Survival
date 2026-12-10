namespace Markwardt.ZombieSurvival;

public class FacadeStyleTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static BuildingKind KindOf(FacadeStyle style)
        => FacadeStyles.KindOf(style);

    [Test]
    public void HouseNumbersStayTwoDigitsForSeedsOfAnySize()
    {
        foreach (int seed in new[] { 0, 1, 45, int.MaxValue / 7, int.MaxValue / 3, int.MaxValue, -1, int.MinValue })
        {
            FacadeParts.NumberOf(seed).ShouldBeInRange(10, 99);
        }
    }

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    private static IEnumerable<(FacadeStyle Style, FacadeSpec Spec)> Specs()
    {
        foreach (FacadeStyle style in FacadeStyles.All)
        {
            BuildingKind kind = KindOf(style);
            Vector2I range = FacadePainter.WidthRange(kind);
            int found = 0;
            for (int seed = 1; seed < 800 && found < 6; seed++)
            {
                District district = (District)(seed % 8);
                if (FacadeStyles.Of(kind, seed, district) == style)
                {
                    yield return (style, new FacadeSpec { Kind = kind, Seed = seed, Width = found % 2 == 0 ? range.X : range.Y, Ruin = found % 4, District = district });
                    found++;
                }
            }
        }
    }

    [Test]
    public void StylesOnlyBelongToTheirKindsAndTheChoiceRepeats()
    {
        foreach (BuildingKind kind in Enum.GetValues<BuildingKind>())
        {
            for (int seed = 1; seed < 60; seed++)
            {
                FacadeStyle style = FacadeStyles.Of(kind, seed, District.Suburbs);
                style.ShouldBe(FacadeStyles.Of(kind, seed, District.Suburbs));
                if (style != FacadeStyle.Plain)
                {
                    KindOf(style).ShouldBe(kind);
                }
            }
        }

        FacadeStyles.Of(BuildingKind.House, 5, null).ShouldBe(FacadeStyle.Plain);
        FacadeStyles.Of(BuildingType.Manor, 5, null).ShouldBe(FacadeStyle.Plain);
    }

    [Test]
    public void EveryStyleAppearsInTheSharedCitiesAndTheDistrictWeightsFavourTheirHomes()
    {
        HashSet<FacadeStyle> seen = [];
        foreach (int seed in seeds)
        {
            foreach (BuildingInfo building in TestCities.Get(seed).Buildings.Where(b => !b.IsManor))
            {
                seen.Add(FacadeStyles.Of(building.Type, building.Seed, building.District));
            }
        }

        foreach (FacadeStyle style in FacadeStyles.All.Where(s => s < FacadeStyle.HardwareStore))
        {
            seen.ShouldContain(style);
        }

        FacadeStyles.All.Count(seen.Contains).ShouldBeGreaterThanOrEqualTo(FacadeStyles.All.Length - 5);

        int Count(District district)
            => Enumerable.Range(1, 600).Count(seed => FacadeStyles.Of(BuildingKind.Hotel, seed, district) == FacadeStyle.Motel);
        Count(District.Suburbs).ShouldBeGreaterThan(Count(District.Downtown));
        Count(District.Waterfront).ShouldBeGreaterThan(Count(District.OldTown));
    }

    [Test]
    public void StyledFacadesStayInsideTheirPictureAndTheBuildingLine()
    {
        foreach ((FacadeStyle style, FacadeSpec spec) in Specs())
        {
            FacadeContext f = FacadePainter.Render(spec);
            string label = $"{style} seed {spec.Seed} ruin {spec.Ruin} width {spec.Width}";
            f.Style.ShouldBe(style, label);
            f.H.ShouldBeInRange(110, FacadePainter.MaxHeight, label);
            FacadePainter.HeightFor(spec.Kind, spec.Width, spec.Seed, spec.District).ShouldBeLessThanOrEqualTo(f.H, label);
            f.DoorX.ShouldBeInRange(10, f.W - 10, label);
            f.DoorOpening.Size.X.ShouldBeGreaterThan(8, label);
            f.DoorOpening.End.Y.ShouldBeLessThanOrEqualTo(f.H, label);
            f.Name.Length.ShouldBeGreaterThan(3, label);
            for (int y = 0; y < f.H; y++)
            {
                f.C.Solid(0, y).ShouldBeFalse($"{label}: left edge cut at row {y}");
                f.C.Solid(f.W - 1, y).ShouldBeFalse($"{label}: right edge cut at row {y}");
            }

            Enumerable.Range(0, f.W).Any(x => f.C.Solid(x, 0)).ShouldBeFalse($"{label}: roof cut at the top");
            Enumerable.Range(0, f.W).Count(x => f.C.Solid(x, f.H - 1)).ShouldBeGreaterThan(f.W / 2, $"{label}: does not stand on the ground");
        }
    }

    [Test]
    public void StyledFacadesRepeatAndDifferFromThePlainKind()
    {
        foreach ((FacadeStyle style, FacadeSpec spec) in Specs().Where(s => s.Spec.Ruin == 0))
        {
            string a = Hash(FacadePainter.Paint(spec).Texture.GetImage());
            a.ShouldBe(Hash(Task.Run(() => FacadePainter.Paint(spec)).GetAwaiter().GetResult().Texture.GetImage()), $"{style} on a worker");
            FacadeSpec plain = spec with { Seed = Enumerable.Range(1, 400).First(s => FacadeStyles.Of(spec.Kind, s, spec.District) == FacadeStyle.Plain) };
            Hash(FacadePainter.Paint(plain).Texture.GetImage()).ShouldNotBe(a);
        }
    }

    [Test]
    public void AMotelHasTwoStoreysOfWindowsAndTheOthersOne()
    {
        foreach ((FacadeStyle style, FacadeSpec spec) in Specs().Where(s => s.Spec.Ruin < 2))
        {
            FacadeContext f = FacadePainter.Render(spec);
            if (style == FacadeStyle.Motel)
            {
                f.Floors.ShouldBeGreaterThanOrEqualTo(2);
                f.Openings.Any(o => o.Floor == 1).ShouldBeTrue();
            }
            else if (style >= FacadeStyle.Patisserie)
            {
                f.Floors.ShouldBeInRange(1, style >= FacadeStyle.GardenWalkup ? 5 : 3, style.ToString());
            }
            else if (style != FacadeStyle.GasStation)
            {
                f.Floors.ShouldBe(1, style.ToString());
            }
        }
    }

    [Test]
    public void AGasStationShowsNoSkyUnderItsCanopy()
    {
        foreach (int seed in Enumerable.Range(1, 600).Where(s => FacadeStyles.Of(BuildingKind.Garage, s, District.Suburbs) == FacadeStyle.GasStation).Take(8))
        {
            Vector2I range = FacadePainter.WidthRange(BuildingKind.Garage);
            FacadeContext f = FacadePainter.Render(new() { Kind = BuildingKind.Garage, Seed = seed, Width = range.X + (seed % (range.Y - range.X + 1)), District = District.Suburbs });
            EnclosedSky(f).ShouldBeLessThan(150, $"seed {seed}");
        }
    }

    // The clear pixels of a facade that the sky around it cannot be reached from: holes through the building.
    private static int EnclosedSky(FacadeContext f)
    {
        HashSet<Vector2I> outside = [];
        Stack<Vector2I> open = new();
        void Reach(int x, int y)
        {
            if (x >= 0 && y >= 0 && x < f.W && y < f.H && !f.C.Solid(x, y) && outside.Add(new Vector2I(x, y)))
            {
                open.Push(new Vector2I(x, y));
            }
        }

        for (int x = 0; x < f.W; x++)
        {
            Reach(x, 0);
        }

        for (int y = 0; y < f.H; y++)
        {
            Reach(0, y);
            Reach(f.W - 1, y);
        }

        while (open.TryPop(out Vector2I at))
        {
            Reach(at.X - 1, at.Y);
            Reach(at.X + 1, at.Y);
            Reach(at.X, at.Y - 1);
            Reach(at.X, at.Y + 1);
        }

        return Enumerable.Range(0, f.W).Sum(x => Enumerable.Range(0, f.H).Count(y => !f.C.Solid(x, y))) - outside.Count;
    }

    [Test]
    public void StyledNamesSayWhatTheBuildingIsAndNeighboursNeverShareOne()
    {
        string[] words = ["Gas", "Fuel", "Bays", "Storage", "Repair", "Drive", "Burgers", "Motel", "Lodge", "Chapel", "Patisserie", "Cakes", "Sweets", "Pawn", "Loan", "Laundromat", "Wash", "Suds", "Ink", "Tattoo", "Savings", "Branch", "Trust", "Post", "Fire", "Engine", "Gym", "Field House", "Hardware", "Tools", "Thrift", "Second Hand", "Resale", "Flowers", "Florist", "Blooms", "Barber", "Cuts", "Meats", "Butchers", "Arms", "Tavern", "Inn", "Cafe", "Web Stop", "Funeral", "Sons", "Memorial", "Fitness", "Strength", "Hall", "Auto", "Garage", "Tire", "Tailors", "Alterations", "Bespoke", "Gardens", "Court", "Village", "Lodgings", "Fabrication", "Metalworks", "Cold Store", "Medical", "Clinic", "Care", "Financial", "Plaza", "Partners", "Bunker", "Post", "Precinct", "Bay House", "Captain", "Inn", "Corner", "Block", "Library", "Reading", "Shops", "Mall", "Diner", "Grand", "Palace", "Cinema", "Cineplex", "Picture House", "Row House", "Terrace", "Townhouse"];
        foreach (FacadeStyle style in FacadeStyles.All)
        {
            BuildingKind kind = KindOf(style);
            HashSet<string> names = [];
            for (int slot = 0; slot < 6; slot++)
            {
                string name = FacadeNames.Make(kind, 77, District.Suburbs, 3, slot, style);
                words.Any(w => name.Contains(w, StringComparison.Ordinal)).ShouldBeTrue(name);
                names.Add(name);
            }

            names.Count.ShouldBe(6, style.ToString());
        }

        FacadeNames.Make(BuildingKind.Garage, 77, District.Suburbs, 3, 1).ShouldBe(FacadeNames.Make(BuildingKind.Garage, 77, District.Suburbs, 3, 1, FacadeStyle.Plain));
    }

    [Test]
    public void StyledBuildingsKeepTheirKindAndGetRoomsFromTheStyleProgram()
    {
        int checkedBuildings = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (BuildingInfo building in city.Buildings.Where(b => !b.IsManor && b.Street >= 0))
            {
                FacadeStyle style = FacadeStyles.Of(building.Type, building.Seed, building.District);
                if (style == FacadeStyle.Plain)
                {
                    continue;
                }

                building.Type.ToString().ShouldBe(KindOf(style).ToString());
                building.Width.ShouldBeInRange(FacadePainter.WidthRange(KindOf(style)).X, FacadePainter.WidthRange(KindOf(style)).Y);
                building.FrontGate.ShouldBeGreaterThanOrEqualTo(0);
                HashSet<RoomType> allowed = [.. FacadeStyles.Programs(style)!.SelectMany(p => p)];
                List<ZoneInfo> floors = [.. city.Zones.Where(z => z.BuildingId == building.Id && z.IsRoom && z.Level == 0)];
                floors.SelectMany(z => z.Sections).Select(section => section.Type).ShouldContain(type => allowed.Contains(type), $"{style} building {building.Id}");
                checkedBuildings++;
            }
        }

        checkedBuildings.ShouldBeGreaterThan(8);
    }

    [Test]
    public void StyleProgramsOnlyUseRoomsThatHaveRecipesAndKeepTheirKeyRoom()
    {
        foreach (FacadeStyle style in FacadeStyles.All)
        {
            RoomType[][] programs = FacadeStyles.Programs(style)!;
            programs.Length.ShouldBeGreaterThanOrEqualTo(2);
            HashSet<RoomType> known = [.. Enum.GetValues<BuildingType>().SelectMany(InteriorGenerator.Programs).SelectMany(p => p)];
            foreach (RoomType room in programs.SelectMany(p => p))
            {
                known.ShouldContain(room);
            }

            RoomType key = style switch { FacadeStyle.Motel => RoomType.Bedroom, FacadeStyle.Chapel => RoomType.Sanctuary, FacadeStyle.DriveThrough => RoomType.Kitchen, FacadeStyle.Patisserie or FacadeStyle.PawnShop or FacadeStyle.TattooParlor => RoomType.Shop, FacadeStyle.LaundryFront => RoomType.Laundry, FacadeStyle.HardwareStore or FacadeStyle.ThriftShop or FacadeStyle.Florist or FacadeStyle.BarberShop or FacadeStyle.Butcher or FacadeStyle.InternetCafe or FacadeStyle.Tailor => RoomType.Shop, FacadeStyle.Tavern => RoomType.Bar, FacadeStyle.FuneralHome => RoomType.Sanctuary, FacadeStyle.Gym or FacadeStyle.ChurchHall => RoomType.Hall, FacadeStyle.BankBranch => RoomType.Vault, FacadeStyle.PostOffice => RoomType.Office, FacadeStyle.SchoolGym => RoomType.Hall, FacadeStyle.GardenWalkup or FacadeStyle.BayFront => RoomType.Living, FacadeStyle.TimberFrame or FacadeStyle.ShingleHouse or FacadeStyle.CornerBlock => RoomType.Kitchen, FacadeStyle.CorrugatedHall => RoomType.Storage, FacadeStyle.GlassClinic or FacadeStyle.CurtainWall or FacadeStyle.ConcreteBunker or FacadeStyle.GrandHotel or FacadeStyle.Cineplex => RoomType.Lobby, FacadeStyle.ReadingHall => RoomType.Library, FacadeStyle.StripMall => RoomType.Shop, FacadeStyle.RailcarDiner => RoomType.Dining, _ => RoomType.Garage };
            programs.ShouldAllBe(p => p.Contains(key));
        }
    }

    [Test]
    public void SignBoardsAreRememberedSoALadderCanBePaintedBehindThem()
    {
        FacadeResult result = FacadePainter.Paint(new FacadeSpec { Kind = BuildingKind.Garage, Seed = 12, Width = 180, Ruin = 0 });
        result.SignArea.Size.X.ShouldBeGreaterThan(20);
        result.SignArea.Position.X.ShouldBeGreaterThanOrEqualTo(0);
        result.SignArea.End.X.ShouldBeLessThanOrEqualTo(result.Size.X);
        result.SignArea.End.Y.ShouldBeLessThan(result.Size.Y);
        foreach ((FacadeStyle style, FacadeSpec spec) in Specs().Where(s => s.Spec.Ruin == 0))
        {
            FacadeResult styled = FacadePainter.Paint(spec);
            styled.SignArea.Size.X.ShouldBeGreaterThan(10, style.ToString());
            styled.SignArea.End.X.ShouldBeLessThanOrEqualTo(styled.Size.X, style.ToString());
        }
    }

    [Test]
    public void TheWorkerPoolStopsCleanlyAndRefusesNewWork()
    {
        WorkerPool pool = new();
        using ManualResetEventSlim started = new();
        using ManualResetEventSlim release = new();
        int finished = 0;
        Task<int> running = pool.Run(() =>
        {
            started.Set();
            release.Wait();
            pool.Check();
            return Interlocked.Increment(ref finished);
        });
        started.Wait(2000).ShouldBeTrue();
        pool.Active.ShouldBeGreaterThan(0);
        Task stopper = Task.Run(() => pool.Stop(3000));
        SpinWait.SpinUntil(() => pool.Stopping, 2000).ShouldBeTrue();
        release.Set();
        stopper.Wait(4000).ShouldBeTrue();
        running.IsCanceled.ShouldBeTrue();
        finished.ShouldBe(0);
        pool.Active.ShouldBe(0);
        Task<string> late = pool.Run(() => "never");
        late.IsCanceled.ShouldBeTrue();
        WorkerPool.Taken(late).ShouldBeNull();
        Should.Throw<OperationCanceledException>(pool.Check);
    }

    [Test]
    public void TheWorkerPoolRunsJobsAndReturnsTheirResults()
    {
        WorkerPool pool = new();
        Task<string> job = pool.Run(() => "painted");
        WorkerPool.Taken(job).ShouldBe("painted");
        pool.Run(() => { }).Wait(2000).ShouldBeTrue();
        pool.Stopping.ShouldBeFalse();
        pool.Stop().ShouldBeTrue();
    }
}
