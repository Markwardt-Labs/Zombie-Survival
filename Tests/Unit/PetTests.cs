namespace Markwardt.ZombieSurvival;

public class PetTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly JsonSerializerOptions options = new() { WriteIndented = false, IncludeFields = false };

    private static T Again<T>(T value)
        => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, options), options)!;

    private static int EmptyRowsBelow(Image image)
    {
        for (int y = image.GetHeight() - 1; y >= 0; y--)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                if (image.GetPixel(x, y).A >= 0.5f)
                {
                    return image.GetHeight() - 1 - y;
                }
            }
        }

        return image.GetHeight();
    }

    private static PetSense Sense(bool owner = true, bool moving = false, float still = 0f, bool perch = false, bool shoulder = true, bool danger = false, float roll = 0.5f)
        => new(owner, moving, still, perch, shoulder, true, danger, roll);

    [Test]
    public void EverySpeciesHasThreeLooksAFrameSetAndAGroundedSprite()
    {
        List<string> bad = [];
        PetCatalog.All.Count.ShouldBeGreaterThanOrEqualTo(10);
        PetCatalog.All.Select(i => i.Species).ShouldBe(Enum.GetValues<PetSpecies>());
        foreach (PetSpeciesInfo info in PetCatalog.All)
        {
            info.Variants.ShouldBeGreaterThanOrEqualTo(3, info.Name);
            info.Name.ShouldNotBeNullOrWhiteSpace();
            SoundBank.Pets.ShouldContain(info.Voice, info.Name);
            PetCatalog.CanAppear(info.Species).ShouldBeTrue(info.Name);
            HashSet<string> looks = [];
            for (int variant = 0; variant < info.Variants; variant++)
            {
                foreach (PetClip clip in PetArt.Clips)
                {
                    int frames = PetArt.FrameCount(info.Species, clip);
                    frames.ShouldBeInRange(2, 4);
                    for (int frame = 0; frame < frames; frame++)
                    {
                        Image image = PetArt.ImageOf(info.Species, variant, clip, frame);
                        if (EmptyRowsBelow(image) > 2 || image.GetWidth() > 20 || image.GetHeight() > 20)
                        {
                            bad.Add($"{info.Name}/{variant}/{clip}/{frame}:{image.GetWidth()}x{image.GetHeight()} gap {EmptyRowsBelow(image)}");
                        }
                    }
                }

                looks.Add(Convert.ToHexString(PetArt.ImageOf(info.Species, variant, PetClip.Idle, 0).GetData())).ShouldBeTrue($"{info.Name} look {variant} repeats another");
            }
        }

        bad.ShouldBeEmpty();
    }

    [Test]
    public void ThePetSoundsExistAndAreBetweenSixAndTen()
    {
        SoundBank.Pets.Count.ShouldBeInRange(6, 10);
        foreach (string name in SoundBank.Pets)
        {
            SoundBank.Samples(name).Length.ShouldBeGreaterThan(1000, name);
        }
    }

    [Test]
    public void NewPetsFollowUntilTheCapThenGoToTheBaseAndAreRefusedWithoutOne()
    {
        PetRules.Join(0, 0, false).ShouldBe(PetJoin.Follow);
        PetRules.Join(PetRules.MaxFollowing - 1, 0, false).ShouldBe(PetJoin.Follow);
        PetRules.Join(PetRules.MaxFollowing, 0, true).ShouldBe(PetJoin.Base);
        PetRules.Join(PetRules.MaxFollowing, 0, false).ShouldBe(PetJoin.Refused);
        PetRules.Join(PetRules.MaxFollowing, PetRules.MaxAtBase, true).ShouldBe(PetJoin.Refused);
        PetRules.CanSendHome(PetRules.MaxAtBase, true).ShouldBeFalse();
        PetRules.CanSendHome(0, false).ShouldBeFalse();
        PetRules.CanTakeAlong(PetRules.MaxFollowing).ShouldBeFalse();
        PetRules.MaxFollowing.ShouldBeInRange(4, 8);
        PetRules.MaxAtBase.ShouldBeInRange(16, 32);
    }

    [Test]
    public void FoodOnlyShortensTheHoldAndPetsAreNeverTargets()
    {
        PetRules.TameTime(true).ShouldBeLessThan(PetRules.TameTime(false));
        PetRules.TameTime(false).ShouldBeLessThan(3f);
        PetRules.LikedFood(PetSpecies.Cat, id => id == "tuna" ? 1 : 0).ShouldBe("tuna");
        PetRules.LikedFood(PetSpecies.Cat, _ => 0).ShouldBeNull();
        foreach (PetSpeciesInfo info in PetCatalog.All)
        {
            info.Food.ShouldAllBe(id => ItemCatalog.Exists(id), info.Name);
        }

        PetRules.Targetable.ShouldBeFalse();
        typeof(PetActor).IsAssignableTo(typeof(CollisionObject2D)).ShouldBeFalse("a pet has no collider, so nothing blocks on it and zombies cannot target it");
        PetRules.MayCall(true, 100f).ShouldBeFalse();
        PetRules.MayCall(false, 1f).ShouldBeFalse();
        PetRules.MayCall(false, PetRules.CallInterval).ShouldBeTrue();
        PetRules.CallVolume.ShouldBeLessThan(0.5f);
    }

    [Test]
    public void TheTrailIsAFixedDistanceBehindTheOwnerAndSpacingGrowsByIndex()
    {
        PetRules.TrailDistance(1).ShouldBeGreaterThan(PetRules.TrailDistance(0));
        PetRules.TrailDistance(5).ShouldBe(PetRules.FirstGap + (5 * PetRules.Spacing));
        for (int id = 0; id < 40; id++)
        {
            PetRules.Lateral(id, id % 6).ShouldBeInRange(-6f, 6f);
            PetRules.Lateral(id, id % 6).ShouldBe(PetRules.Lateral(id, id % 6));
        }

        PetTrail trail = new();
        for (int x = 0; x <= 200; x += 4)
        {
            trail.Add(new Vector2(x, 100f));
        }

        trail.PointBehind(30f, new Vector2(200f, 100f)).X.ShouldBe(170f, 0.5f);
        trail.PointBehind(10000f, new Vector2(200f, 100f)).X.ShouldBe(0f, 0.5f);
        trail.Reset(new Vector2(5f, 5f));
        trail.Count.ShouldBe(1);
        trail.PointBehind(40f, new Vector2(5f, 5f)).ShouldBe(new Vector2(5f, 5f));
        for (int i = 0; i < 1000; i++)
        {
            trail.Add(new Vector2(i * 5f, 0f));
        }

        trail.Count.ShouldBeLessThanOrEqualTo(220);
        Vector2 gather = PetRules.GatherOffset(0, 1);
        gather.X.ShouldBeLessThan(0f);
        PetRules.GatherOffset(1, 1).X.ShouldBeGreaterThan(0f);
    }

    [Test]
    public void TheBehaviorMachineIsDeterministicAndFollowsTheRules()
    {
        foreach (PetState state in Enum.GetValues<PetState>())
        {
            foreach (float roll in new[] { 0f, 0.3f, 0.7f, 0.99f })
            {
                PetSense sense = Sense(roll: roll, still: 3f, perch: true);
                PetBehaviorRules.Next(state, 50f, 4f, sense).ShouldBe(PetBehaviorRules.Next(state, 50f, 4f, sense));
            }
        }

        // A fight hides every state, and the pet stays hidden for a few seconds after it ends.
        foreach (PetState state in Enum.GetValues<PetState>())
        {
            PetBehaviorRules.Next(state, 1f, 5f, Sense(danger: true)).State.ShouldBe(PetState.Hide);
        }

        PetBehaviorRules.Next(PetState.Hide, 1f, 3.5f, Sense()).State.ShouldBe(PetState.Hide);
        PetBehaviorRules.Next(PetState.Hide, PetBehaviorRules.HideSeconds + 0.1f, 3.5f, Sense()).State.ShouldBe(PetState.Follow);
        PetBehaviorRules.Next(PetState.Hide, PetBehaviorRules.HideSeconds + 0.1f, 3.5f, Sense(owner: false)).State.ShouldBe(PetState.Idle);

        // A walking owner pulls everything but a perched bird back to following.
        foreach (PetState state in new[] { PetState.Idle, PetState.Nap, PetState.Wander })
        {
            PetBehaviorRules.Next(state, 1f, 20f, Sense(moving: true)).State.ShouldBe(PetState.Follow);
        }

        PetBehaviorRules.Next(PetState.Perch, 1f, 40f, Sense(moving: true)).State.ShouldBe(PetState.Perch);
        PetBehaviorRules.Next(PetState.Perch, 41f, 40f, Sense(moving: true)).State.ShouldBe(PetState.Follow);

        // A follower waits for its owner to stand still before it settles.
        PetBehaviorRules.Next(PetState.Follow, 0f, 0f, Sense(still: 0.3f)).State.ShouldBe(PetState.Follow);
        PetBehaviorRules.Next(PetState.Follow, 0f, 0f, Sense(still: 2f)).State.ShouldBe(PetState.Idle);

        // Only a perching species with a free shoulder lands on it.
        PetBehaviorRules.Next(PetState.Follow, 0f, 0f, Sense(still: 2f, perch: true, roll: 0.1f)).State.ShouldBe(PetState.Perch);
        PetBehaviorRules.Next(PetState.Follow, 0f, 0f, Sense(still: 2f, perch: false, roll: 0.1f)).State.ShouldBe(PetState.Idle);
        PetBehaviorRules.Next(PetState.Follow, 0f, 0f, Sense(still: 2f, perch: true, shoulder: false, roll: 0.1f)).State.ShouldBe(PetState.Idle);

        // A stray and a pet of the base never follow.
        PetBehaviorRules.Start(false, 0.5f).State.ShouldBe(PetState.Idle);
        PetBehaviorRules.Start(true, 0.5f).State.ShouldBe(PetState.Follow);
        HashSet<PetState> seen = [];
        PetState now = PetState.Idle;
        for (int i = 0; i < 400; i++)
        {
            PetStep step = PetBehaviorRules.Next(now, 100f, 1f, Sense(owner: false, roll: (i * 0.137f) % 1f));
            now = step.State;
            seen.Add(now);
        }

        seen.ShouldNotContain(PetState.Follow);
        seen.ShouldNotContain(PetState.Perch);
        seen.ShouldContain(PetState.Nap);
        seen.ShouldContain(PetState.Wander);
        PetBehaviorRules.ClipFor(PetState.Nap, false, false, 0.5f).ShouldBe(PetClip.Nap);
        PetBehaviorRules.ClipFor(PetState.Follow, true, false, 0.5f).ShouldBe(PetClip.Walk);
        PetBehaviorRules.Seconds(PetState.Idle, 0f).ShouldBeLessThan(PetBehaviorRules.Seconds(PetState.Nap, 0f));
    }

    [Test]
    public void NamesComeFromThePoolOfTheSpeciesAndAreTheSameForASeed()
    {
        foreach (PetSpecies species in Enum.GetValues<PetSpecies>())
        {
            PetNames.Pool(species).Count.ShouldBeGreaterThanOrEqualTo(8, species.ToString());
            PetNames.Pool(species).Distinct().Count().ShouldBe(PetNames.Pool(species).Count, species.ToString());
            HashSet<string> names = [];
            for (int seed = 1; seed < 200; seed++)
            {
                string name = PetNames.For(species, seed);
                PetNames.Pool(species).ShouldContain(name);
                PetNames.For(species, seed).ShouldBe(name);
                names.Add(name);
                name.ShouldNotContain((char)0x2014);
            }

            names.Count.ShouldBeGreaterThan(3, species.ToString());
        }
    }

    [Test]
    public void TheRosterKeepsItsLimitsAndOwnership()
    {
        PetRoster roster = new();
        for (int i = 0; i < PetRules.MaxFollowing; i++)
        {
            roster.Add(i, PetSpecies.Cat, 0, $"Cat{i}", "Ann", false)!.AtBase.ShouldBeFalse();
        }

        roster.Add(100, PetSpecies.Cat, 0, "Over", "Ann", false).ShouldBeNull();
        roster.Add(0, PetSpecies.Cat, 0, "Again", "Bea", true).ShouldBeNull("an id can only be befriended once");
        roster.Add(101, PetSpecies.Cat, 99, "Bad", "Bea", true).ShouldBeNull("the look must exist");
        roster.Add(102, PetSpecies.Cat, 0, " ", "Bea", true).ShouldBeNull();
        roster.Add(103, PetSpecies.Rabbit, 1, "Bun", "Ann", true)!.AtBase.ShouldBeTrue("a full follower list sends the new pet to the base");
        roster.FollowingCount("Ann").ShouldBe(PetRules.MaxFollowing);
        roster.BaseCount.ShouldBe(1);
        roster.Add(104, PetSpecies.Hamster, 2, "Ham", "Bea", false)!.Owner.ShouldBe("Bea");
        roster.FollowingCount("Bea").ShouldBe(1);

        // Only the owner sends a pet home; anyone may take a pet of the base along when they have room.
        roster.SendHome(1, "Bea", true).ShouldBeFalse();
        roster.SendHome(1, "Ann", false).ShouldBeFalse("there is no base");
        roster.SendHome(1, "Ann", true).ShouldBeTrue();
        roster.Find(1)!.Owner.ShouldBeEmpty();
        roster.TakeAlong(1, "Ann").ShouldBeTrue();
        roster.TakeAlong(1, "Ann").ShouldBeFalse("it already follows");
        roster.TakeAlong(103, "Ann").ShouldBeFalse("Ann has all the followers she can have");
        roster.TakeAlong(103, "Bea").ShouldBeTrue();
        roster.Find(103)!.Owner.ShouldBe("Bea");
        roster.Find(103)!.Befriender.ShouldBe("Ann");
        roster.KeptBy("Ann").Count.ShouldBe(PetRules.MaxFollowing);
        roster.KeptBy("Bea").Select(p => p.Id).ShouldBe([103, 104]);

        PetRoster base24 = new();
        for (int i = 0; i < PetRules.MaxFollowing + PetRules.MaxAtBase; i++)
        {
            base24.Add(i, PetSpecies.Cat, 0, $"C{i}", "Solo", true);
        }

        base24.BaseCount.ShouldBe(PetRules.MaxAtBase);
        base24.Add(999, PetSpecies.Cat, 0, "Extra", "Solo", true).ShouldBeNull();
    }

    [Test]
    public void ASavedRosterComesBackAndBadSavesAreCleanedUp()
    {
        PetRoster roster = new();
        roster.Add(7, PetSpecies.Parrot, 3, "Echo", "Ann", true);
        roster.Add(8, PetSpecies.Turtle, 2, "Moss", "Ann", true);
        roster.SendHome(8, "Ann", true);
        PetRoster back = new();
        back.Load(Again(roster.ToData()));
        back.Members.Count.ShouldBe(2);
        back.Find(7)!.Species.ShouldBe(PetSpecies.Parrot);
        back.Find(7)!.Variant.ShouldBe(3);
        back.Find(7)!.Name.ShouldBe("Echo");
        back.Find(7)!.Owner.ShouldBe("Ann");
        back.Find(8)!.AtBase.ShouldBeTrue();
        back.Find(8)!.Befriender.ShouldBe("Ann");
        back.EverBefriended.ShouldBe(2);
        back.HasBefriended(7).ShouldBeTrue();
        back.Version.ShouldNotBe(0);
        roster.ToData().ShouldBeEquivalentTo(back.ToData());

        PetRoster messy = new();
        messy.Load(new PetData
        {
            Members =
            [
                new PetSave { Id = 1, Species = "Dragon", Name = "Bad", Owner = "Ann" },
                new PetSave { Id = 2, Species = "Cat", Variant = 40, Name = "Bad", Owner = "Ann" },
                new PetSave { Id = 3, Species = "Cat", Name = "", Owner = "Ann" },
                new PetSave { Id = 4, Species = "Cat", Name = "Ok", Owner = "Ann" },
                new PetSave { Id = 4, Species = "Cat", Name = "Dup", Owner = "Ann" },
                new PetSave { Id = 5, Species = "Rabbit", Name = "Homeless" },
            ],
        });
        messy.Members.Select(m => m.Id).ShouldBe([4, 5]);
        messy.Find(5)!.AtBase.ShouldBeTrue("a pet with nobody to follow stays at the base");
        PetRoster over = new();
        over.Load(new PetData { Members = Enumerable.Range(0, 20).Select(i => new PetSave { Id = i, Species = "Cat", Name = $"C{i}", Owner = "Ann" }).ToList() });
        over.FollowingCount("Ann").ShouldBe(PetRules.MaxFollowing);
        PetRoster nothing = new();
        nothing.Load(null);
        nothing.Members.ShouldBeEmpty();
    }

    [Test]
    public void AnOldSaveHasNoPetsAndTheNewFieldIsRead()
    {
        SaveData old = JsonSerializer.Deserialize<SaveData>("{\"Name\":\"old\",\"Seed\":5}", options)!;
        old.Pets.Members.ShouldBeEmpty();
        PetRoster roster = new();
        roster.Add(1, PetSpecies.Cat, 2, "Soot", "Ann", true);
        SaveData saved = Again(new SaveData { Name = "new", Pets = roster.ToData() });
        saved.Pets.Members.Count.ShouldBe(1);
        saved.Pets.Members[0].Name.ShouldBe("Soot");
        JsonSerializer.Deserialize<PetData>("{\"Members\":[{\"Id\":3,\"Species\":\"Cat\",\"Name\":\"Rex\",\"Owner\":\"Ann\"}]}", options)!.Members[0].Befriender.ShouldBeEmpty();
    }

    [Test]
    public void StraysAreTheSameOnEveryMachineAndStandWhereTheyCan()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<PetSpot> first = [];
            List<PetSpot> second = [];
            foreach (ZoneInfo zone in city.Zones)
            {
                first.AddRange(PetPlanner.ForZone(city, seed, zone, []));
                second.AddRange(PetPlanner.ForZone(city, seed, zone, []));
            }

            string Describe(IEnumerable<PetSpot> spots)
                => string.Join(";", spots.Select(s => $"{s.Id}:{s.Zone}:{s.Position}:{s.Species}:{s.Variant}:{s.Name}"));

            Describe(first).ShouldBe(Describe(second));
            first.Count.ShouldBeInRange(3, 80, $"seed {seed}");
            first.Select(s => s.Id).Distinct().Count().ShouldBe(first.Count);
            first.Count(s => !s.Indoor).ShouldBeGreaterThan(0, $"seed {seed}");
            foreach (PetSpot spot in first)
            {
                ZoneInfo zone = city.Zones[spot.Zone];
                spot.Id.ShouldBeInRange(zone.Id * PetPlanner.IdsPerZone, ((zone.Id + 1) * PetPlanner.IdsPerZone) - 1);
                zone.CanStandBody(spot.Position).ShouldBeTrue($"{spot.Id} in zone {zone.Id}");
                PetCatalog.IsValid(spot.Species, spot.Variant).ShouldBeTrue();
                PetNames.Pool(spot.Species).ShouldContain(spot.Name);
                spot.Indoor.ShouldBe(zone.IsRoom);
                if (spot.Indoor)
                {
                    city.Buildings[zone.BuildingId].Type.ShouldBeOneOf(BuildingType.House, BuildingType.Cottage, BuildingType.Apartments, BuildingType.Brownstone, BuildingType.Tenement);
                }
            }

            first.Where(s => s.Indoor).ShouldAllBe(s => PetCatalog.Info(s.Species).RoomWeight > 0f || s.Species == PetSpecies.Mouse);
            first.Where(s => !s.Indoor).ShouldAllBe(s => PetCatalog.Info(s.Species).StreetWeight > 0f || s.Species == PetSpecies.Hedgehog);
            first.Select(s => s.Species).Distinct().Count().ShouldBeGreaterThanOrEqualTo(2);
        }
    }

    [Test]
    public void StraysAvoidTheStrayDogsAndTheBaseHasASpotForEveryPet()
    {
        CityMap city = TestCities.Get(4);
        List<DogSpot> dogs = DogPlanner.Plan(city, 4);
        foreach (DogSpot dog in dogs)
        {
            foreach (PetSpot spot in PetPlanner.ForZone(city, 4, city.Zones[dog.Zone], dogs.Where(d => d.Zone == dog.Zone).Select(d => d.Position)))
            {
                spot.Position.DistanceTo(dog.Position).ShouldBeGreaterThan(40f);
            }
        }

        BuildingInfo house = city.Buildings.First(b => b.FrontGate >= 0 && b.Type == BuildingType.House);
        int houseIndex = city.Buildings.IndexOf(house);
        HashSet<string> places = [];
        for (int slot = 0; slot < PetRules.MaxAtBase; slot++)
        {
            (int zone, Vector2 position) = PetPlanner.BaseSpot(city, houseIndex, slot)!.Value;
            city.Zones[zone].IsRoom.ShouldBeTrue();
            city.Zones[zone].CanStandBody(position).ShouldBeTrue();
            PetPlanner.BaseSpot(city, houseIndex, slot)!.Value.Position.ShouldBe(position);
            places.Add(position.ToString());
        }

        places.Count.ShouldBeGreaterThan(10);
        PetPlanner.BaseSpot(city, -1, 0).ShouldBeNull();
    }

    [Test]
    public void ThePetsPageOfTheJournalAppearsOnlyAfterTheFirstPet()
    {
        Discovery found = new();
        found.Observe(new DiscoveryFacts());
        found.Has(DiscoveryFlag.Pets).ShouldBeFalse();
        DiscoveryRules.VisibleSections(found).ShouldBeEmpty();
        DiscoveryRules.TabUnlocked(MenuTab.Journal, found).ShouldBeFalse();
        found.Observe(new DiscoveryFacts { Pets = 1 });
        DiscoveryRules.SectionUnlocked(7, found).ShouldBeTrue();
        DiscoveryRules.VisibleSections(found).ShouldBe([7]);
        DiscoveryRules.TabUnlocked(MenuTab.Journal, found).ShouldBeTrue();
        DiscoveryRules.SectionFlag(7).ShouldBe(DiscoveryFlag.Pets);
        for (int section = 0; section < 7; section++)
        {
            DiscoveryRules.SectionUnlocked(section, found).ShouldBeFalse();
        }

        JournalSections.Name(7).ShouldBe("Pets");
        JournalSections.Name(7).Any(char.IsDigit).ShouldBeFalse();
        Discovery everything = new();
        everything.Observe(new DiscoveryFacts { Pets = 2, NotesRead = 1 });
        DiscoveryRules.VisibleSections(everything).ShouldBe([1, 7]);
        Discovery quiet = new();
        quiet.Backfill(new DiscoveryFacts { Pets = 1 });
        quiet.IsFresh(MenuTab.Journal).ShouldBeFalse();
    }

    [Test]
    public void PetsHaveTheLowestImportanceAndNeverTakeTheMarkerFromAnythingElse()
    {
        Enum.GetValues<InteractionImportance>().Max().ShouldBe(InteractionImportance.Pet);
        InteractionPriority.PetWins(false, false).ShouldBeTrue();
        InteractionPriority.PetWins(true, false).ShouldBeFalse();
        InteractionPriority.PetWins(false, true).ShouldBeFalse();
        foreach (InteractionImportance other in Enum.GetValues<InteractionImportance>().Where(i => i != InteractionImportance.Pet))
        {
            InteractionPriority.Beats(new InteractionCandidate(20f, InteractionImportance.Pet), new InteractionCandidate(20f, other)).ShouldBeFalse(other.ToString());
            InteractionPriority.Beats(new InteractionCandidate(20f, other), new InteractionCandidate(20f, InteractionImportance.Pet)).ShouldBeTrue(other.ToString());
        }

        InteractionPriority.Pick([new InteractionCandidate(12f, InteractionImportance.Pet), new InteractionCandidate(60f, InteractionImportance.Trap)]).ShouldBe(0, "a much nearer stray still wins");
    }

    [Test]
    public void TheCosmeticFeatsAreReachableAndChangeNothingElse()
    {
        Achievement? friend = AchievementCatalog.Find("new_friend");
        Achievement? menagerie = AchievementCatalog.Find("menagerie");
        friend.ShouldNotBeNull();
        menagerie.ShouldNotBeNull();
        friend.Stat.ShouldBe(PlayStat.PetsBefriended);
        menagerie.Target.ShouldBe(5);
        friend.IsMet(new Dictionary<PlayStat, int> { [PlayStat.PetsBefriended] = 1 }).ShouldBeTrue();
        menagerie.IsMet(new Dictionary<PlayStat, int> { [PlayStat.PetsBefriended] = 4 }).ShouldBeFalse();
    }

    [Test]
    public void AWalkingPetStaysOnTheFloorAndSlidesAroundBlockers()
    {
        ZoneInfo zone = new() { Id = 0, Kind = ZoneKind.Room, Width = 400f, Height = 300f, Floor = new Rect2(20f, 102f, 360f, 160f) };
        zone.Blockers.Add(new Rect2(180f, 150f, 30f, 60f));

        // Straight at the blocker: it stops in front of it instead of crossing.
        Vector2 stopped = PetRules.Step(zone, new Vector2(100f, 180f), new Vector2(300f, 180f));
        stopped.X.ShouldBeLessThan(180f);
        zone.CanStandBody(stopped).ShouldBeTrue();

        // Along the blocker: it slides and goes on.
        Vector2 slid = PetRules.Step(zone, new Vector2(100f, 180f), new Vector2(300f, 140f));
        zone.CanStandBody(slid).ShouldBeTrue();
        slid.Y.ShouldBeLessThan(180f);

        // Toward the front wall and away from the floor: clamped to the floor.
        Vector2 low = PetRules.Step(zone, new Vector2(60f, 250f), new Vector2(60f, 420f));
        zone.Floor.HasPoint(low).ShouldBeTrue();
        low.Y.ShouldBeGreaterThan(250f);
        Vector2 left = PetRules.Step(zone, new Vector2(40f, 120f), new Vector2(-50f, 120f));
        zone.Floor.HasPoint(left).ShouldBeTrue();

        // A long walk of steps in every direction never ends in a blocker or off the floor.
        SeededRandom random = SeededRandom.From(5, 8399);
        Vector2 at = new(100f, 180f);
        for (int i = 0; i < 400; i++)
        {
            at = PetRules.Step(zone, at, at + new Vector2(random.Range(-30f, 30f), random.Range(-20f, 20f)));
            zone.CanStandBody(at).ShouldBeTrue($"step {i} at {at}");
        }

        // A pet that cannot go anywhere stays where it is.
        PetRules.Step(zone, new Vector2(100f, 180f), new Vector2(100f, 180f)).ShouldBe(new Vector2(100f, 180f));
    }
}
